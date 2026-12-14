using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

// 첫 컷씬 종료 후 시작된 스테이지를 기준으로 앰뷸런스 도착 시점을 결정한다.
public sealed class AmbulanceArrivalController : MonoBehaviour
{
    [SerializeField] private StageManager stageManager;
    [SerializeField] private PlayableDirector ambulanceDirector;
    [SerializeField] private ScoreResultUI scoreResultUI;
    [SerializeField, Min(0f)] private float goldenTimeSeconds = 240f;

    private bool arrived;
    private Coroutine showResultRoutine;

    private void OnEnable()
    {
        if (stageManager == null)
            stageManager = GetComponent<StageManager>();
        if (scoreResultUI == null)
            scoreResultUI = GetComponent<ScoreResultUI>();
        if (stageManager != null)
        {
            stageManager.StageStarted += OnStageStarted;
            stageManager.StageEnded += OnStageEnded;
        }
    }

    private void OnDisable()
    {
        if (showResultRoutine != null)
            StopCoroutine(showResultRoutine);
        showResultRoutine = null;
        if (stageManager != null)
        {
            stageManager.StageStarted -= OnStageStarted;
            stageManager.StageEnded -= OnStageEnded;
        }
    }

    private void OnStageStarted() => arrived = false;

    private void Update()
    {
        if (arrived || stageManager == null || !stageManager.IsRunning
            || stageManager.ElapsedSeconds < goldenTimeSeconds)
            return;

        // 119 신고 여부와 관계없이 제한 시간이 끝나면 현재까지의 행동으로 채점한다.
        if (stageManager.EndStage())
            PlayArrival();
    }

    private void OnStageEnded(ScoreResult result)
    {
        // 퀘스트 종료 등으로 먼저 끝났다면 119 신고를 포함해 필수 행동이 모두 완료된 경우에만 도착한다.
        if (result.MissingActions == 0 && result.RecordedActions.ContainsKey(Action.Call119))
            PlayArrival();
    }

    private void PlayArrival()
    {
        if (arrived)
            return;
        if (ambulanceDirector == null)
        {
            Debug.LogError("앰뷸런스 컷씬 PlayableDirector가 연결되지 않았습니다.", this);
            return;
        }

        arrived = true;
        if (scoreResultUI != null)
            scoreResultUI.HideResult();
        ambulanceDirector.gameObject.SetActive(true);
        ambulanceDirector.time = 0;
        ambulanceDirector.Play();
        if (scoreResultUI != null && stageManager.HasResult)
            showResultRoutine = StartCoroutine(ShowResultAfterCutscene(stageManager.LastResult));
    }

    private IEnumerator ShowResultAfterCutscene(ScoreResult result)
    {
        // Hold 모드에서는 마지막 프레임에 멈춰 있을 수 있으므로 재생 시간으로 종료를 판정한다.
        while (ambulanceDirector != null && ambulanceDirector.state == PlayState.Playing
            && ambulanceDirector.time < ambulanceDirector.duration - 0.05d)
            yield return null;

        if (scoreResultUI != null)
            scoreResultUI.ShowResult(result);
        showResultRoutine = null;
    }
}
