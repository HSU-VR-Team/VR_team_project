using System.Collections;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

// Canvas와 Text를 지정하면 스테이지 종료 시 필수 행동 순서대로 결과를 재생한다.
public sealed class ScoreResultUI : MonoBehaviour
{
    [SerializeField] private StageManager stageManager;
    [SerializeField] private Canvas resultCanvas;
    [SerializeField] private Text resultText;
    [SerializeField] private Image background;
    [SerializeField, Min(0f)] private float stepDelay = 0.6f;
    [SerializeField, Min(0f)] private float verdictDelay = 0.45f;

    private Coroutine revealRoutine;

    private void Awake()
    {
        if (resultCanvas == null && resultText == null)
            CreateDefaultCanvas();
        if (resultCanvas == null)
            resultCanvas = GetComponent<Canvas>();
        if (resultText == null)
            resultText = GetComponentInChildren<Text>(true);
        if (background != null)
            background.color = new Color(0.2f, 0.2f, 0.2f, 0.7f);
        if (resultCanvas != null)
            resultCanvas.enabled = false;
    }

    private void LateUpdate()
    {
        if (resultCanvas == null || !resultCanvas.enabled || resultCanvas.renderMode != RenderMode.WorldSpace)
            return;
        Camera camera = Camera.main;
        if (camera == null)
            return;
        resultCanvas.transform.SetPositionAndRotation(
            camera.transform.TransformPoint(new Vector3(0f, 0f, 1.2f)), camera.transform.rotation);
    }

    private void CreateDefaultCanvas()
    {
        var canvasObject = new GameObject("Score Result Canvas", typeof(RectTransform), typeof(Canvas));
        canvasObject.transform.SetParent(transform, false);
        resultCanvas = canvasObject.GetComponent<Canvas>();
        resultCanvas.renderMode = RenderMode.WorldSpace;
        var canvasRect = canvasObject.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(800f, 600f);
        canvasRect.localScale = Vector3.one * 0.0015f;

        var panelObject = new GameObject("Gray Background", typeof(RectTransform), typeof(Image));
        panelObject.transform.SetParent(canvasObject.transform, false);
        var panelRect = panelObject.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        background = panelObject.GetComponent<Image>();

        var textObject = new GameObject("Score Lines", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(panelObject.transform, false);
        var textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(35f, 25f);
        textRect.offsetMax = new Vector2(-35f, -25f);
        resultText = textObject.GetComponent<Text>();
        resultText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        resultText.fontSize = 32;
        resultText.color = Color.white;
        resultText.alignment = TextAnchor.UpperLeft;
        resultText.horizontalOverflow = HorizontalWrapMode.Wrap;
        resultText.verticalOverflow = VerticalWrapMode.Overflow;
    }

    [ContextMenu("Test Show Score Result")]
    private void TestShowScoreResult()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("점수판 테스트는 Play 모드에서 실행하세요.", this);
            return;
        }

        var sample = new SimulationScore(true);
        sample.Record(Action.CheckResponse, 1f);
        sample.Record(Action.CheckBreathing, 2f);
        sample.Record(Action.Call119, 3f);
        sample.Record(Action.RequestAed, 3f);
        sample.Record(Action.StartChestCompressions, 60f);
        sample.RecordAedArrival(90f);
        sample.Record(Action.UseAed, 100f);
        ShowResult(sample.Evaluate(MentalResult.Unconscious, BreathingResult.Abnormal));
    }

    private void OnEnable()
    {
        if (stageManager == null)
            stageManager = FindFirstObjectByType<StageManager>();
        if (stageManager != null)
            stageManager.StageEnded += ShowResult;
    }

    private void OnDisable()
    {
        if (stageManager != null)
            stageManager.StageEnded -= ShowResult;
        if (revealRoutine != null)
            StopCoroutine(revealRoutine);
        revealRoutine = null;
    }

    public void ShowResult(ScoreResult result)
    {
        if (resultCanvas == null || resultText == null)
        {
            Debug.LogError("점수 UI에 Canvas와 Text를 연결해야 합니다.", this);
            return;
        }

        if (revealRoutine != null)
            StopCoroutine(revealRoutine);
        resultCanvas.enabled = true;
        revealRoutine = StartCoroutine(Reveal(result));
    }

    public void HideResult()
    {
        if (revealRoutine != null)
            StopCoroutine(revealRoutine);
        revealRoutine = null;
        if (resultCanvas != null)
            resultCanvas.enabled = false;
    }

    private IEnumerator Reveal(ScoreResult result)
    {
        var lines = new StringBuilder();
        resultText.text = string.Empty;
        foreach (Action action in result.RequiredActions)
        {
            lines.Append(ActionName(action));
            resultText.text = lines.ToString();
            yield return new WaitForSecondsRealtime(stepDelay);

            bool completed = result.RecordedActions.ContainsKey(action);
            bool wrongOrder = result.OutOfOrderActions.Contains(action);
            lines.Append(" → ");
            lines.Append(completed ? (wrongOrder ? "수행함 (순서 오류)" : "수행함") : "미수행");
            lines.AppendLine();
            resultText.text = lines.ToString();
            yield return new WaitForSecondsRealtime(verdictDelay);
        }

        if (result.MissingMentalResult)
            lines.AppendLine("의식 확인 결과 누락");
        if (result.MissingBreathingResult)
            lines.AppendLine("호흡 확인 결과 누락");
        lines.AppendLine();
        lines.AppendLine($"행동 점수 {result.ActionPoints}/60점");
        lines.AppendLine($"순서 점수 {result.OrderPoints}/20점 (오류 {result.OrderErrors}회)");
        if (result.RequiredActions.Contains(Action.StartChestCompressions))
            lines.AppendLine($"시간 점수 {result.TimePoints}/20점");
        else
            lines.AppendLine("시간 점수 해당 없음 (총점은 100점 기준 환산)");
        if (result.ShakePenalty > 0)
            lines.AppendLine($"환자를 흔듦 -{result.ShakePenalty}점");
        // 정상 호흡/의식 있음 분기는 내부 점수를 100점 기준으로 환산한다.
        lines.Append($"총점 {result.Total}점!");
        resultText.text = lines.ToString();
        revealRoutine = null;
    }

    private static string ActionName(Action action)
    {
        switch (action)
        {
            case Action.CheckResponse: return "반응 확인";
            case Action.Call119: return "119 부르기";
            case Action.RequestAed: return "AED 요청";
            case Action.CheckBreathing: return "호흡 확인";
            case Action.StartChestCompressions: return "가슴압박 시작";
            case Action.UseAed: return "AED 사용";
            default: return action.ToString();
        }
    }
}
