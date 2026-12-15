using System.Collections;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Canvas, Text와 배경 및 결과 패널 CanvasGroup를 지정하면 스테이지 종료 시 필수 행동 순서대로 결과를 재생한다.
public sealed class ScoreResultUI : MonoBehaviour
{
    [SerializeField] private StageManager stageManager;
    [SerializeField] private Canvas resultCanvas;
    [SerializeField] private Text resultText;
    [SerializeField] private CanvasGroup backdrop;
    [SerializeField] private CanvasGroup resultPanel;
    [SerializeField] private QuestUI questUI;
    [SerializeField] private GameObject returnToTitleRay;
    [SerializeField, Min(0f)] private float dimDuration = 0.8f;
    [SerializeField, Min(0f)] private float panelDuration = 0.25f;
    [SerializeField, Min(0f)] private float stepDelay = 0.6f;
    [SerializeField, Min(0f)] private float verdictDelay = 0.45f;

    private Coroutine revealRoutine;

    private void Awake() => HideResult();

    [ContextMenu("Test Show Score Result")]
    private void TestShowScoreResult()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("점수판 테스트는 Play 모드에서 실행하세요.", this);
            return;
        }

        var sample = new SimulationScore(true);
        sample.Record(Action.Call119, 3f);
        sample.Record(Action.RequestAed, 3f);
        sample.Record(Action.CheckLocation, 5f);
        sample.Record(Action.CheckResponse, 8f);
        sample.Record(Action.CheckBreathing, 12f);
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
        HideResult();
    }

    public void ShowResult(ScoreResult result)
    {
        if (resultCanvas == null || resultText == null || backdrop == null || resultPanel == null)
        {
            Debug.LogError("점수 UI에 Canvas, Text와 배경 및 결과 패널 CanvasGroup를 연결해야 합니다.", this);
            return;
        }

        if (revealRoutine != null)
            StopCoroutine(revealRoutine);
        if (returnToTitleRay != null)
            returnToTitleRay.SetActive(false);
        backdrop.alpha = resultPanel.alpha = 0f;
        resultCanvas.enabled = true;
        revealRoutine = StartCoroutine(Reveal(result));
    }

    public void HideResult()
    {
        if (revealRoutine != null)
            StopCoroutine(revealRoutine);
        revealRoutine = null;
        if (returnToTitleRay != null)
            returnToTitleRay.SetActive(false);
        if (resultCanvas != null)
            resultCanvas.enabled = false;
    }

    public void ReturnToTitle()
    {
        if (returnToTitleRay == null || !returnToTitleRay.activeInHierarchy)
            return;

        returnToTitleRay.SetActive(false);
        SceneManager.LoadScene("TitleScene");
    }

    private static IEnumerator FadeIn(CanvasGroup group, float duration)
    {
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            yield return null;
        }
        group.alpha = 1f;
    }

    private IEnumerator Reveal(ScoreResult result)
    {
        resultText.text = string.Empty;
        yield return FadeIn(backdrop, dimDuration);
        if (questUI != null)
            questUI.HideQuestMessage();
        yield return FadeIn(resultPanel, panelDuration);
        var lines = new StringBuilder();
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
        yield return null;
        if (returnToTitleRay != null)
            returnToTitleRay.SetActive(true);
        revealRoutine = null;
    }

    private static string ActionName(Action action)
    {
        switch (action)
        {
            case Action.CheckResponse: return "반응 확인";
            case Action.Call119: return "119 부르기";
            case Action.RequestAed: return "AED 요청";
            case Action.CheckLocation: return "위치 전달 (표지판)";
            case Action.CheckBreathing: return "호흡 확인";
            case Action.StartChestCompressions: return "가슴압박 시작";
            case Action.UseAed: return "AED 사용";
            default: return action.ToString();
        }
    }
}
