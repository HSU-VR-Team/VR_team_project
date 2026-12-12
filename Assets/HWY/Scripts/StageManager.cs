using UnityEngine;

public sealed class StageManager : MonoBehaviour
{
    public event System.Action StageStarted;
    public event System.Action<ScoreResult> StageEnded;
    [SerializeField] private GameSessionManager gameSessionManager;
    [SerializeField] private MentalResult scenarioMental = MentalResult.Unconscious;
    [SerializeField] private BreathingResult scenarioBreathing = BreathingResult.Abnormal;
    [SerializeField] private bool requiresAed = false;

    private SimulationScore score;
    private float startedAt;
    private MentalResult mental = MentalResult.Unknown;
    private BreathingResult breathing = BreathingResult.Unknown;

    public bool IsRunning { get; private set; }
    public bool HasResult { get; private set; }
    public ScoreResult LastResult { get; private set; }
    public MentalResult Mental => mental;
    public BreathingResult Breathing => breathing;
    public bool AedHasArrived => score != null && score.AedHasArrived;
    public float? AedArrivalSeconds => score != null ? score.AedArrivalSeconds : null;
    public float ElapsedSeconds => IsRunning ? Time.realtimeSinceStartup - startedAt : 0f;

    public bool BeginStage()
    {
        if (IsRunning)
            return false;

        score = new SimulationScore(requiresAed);
        mental = MentalResult.Unknown;
        breathing = BreathingResult.Unknown;
        startedAt = Time.realtimeSinceStartup;
        IsRunning = true;
        HasResult = false;
        StageStarted?.Invoke();
        return true;
    }

    public bool RecordAction(Action action)
    {
        if (!IsRunning || (action == Action.CheckBreathing && mental != MentalResult.Unconscious)
            || !score.Record(action, ElapsedSeconds))
            return false;
        //희일 추가.
        Debug.Log($"Action recorded: {action}");
        
        if (action == Action.CheckResponse)
            mental = scenarioMental;
        else if (action == Action.CheckBreathing)
            breathing = scenarioBreathing;
        return true;
    }

    //희일 추가. 퀘스트 진행 중 이미 한 행동인지 조회.
    public bool HasDone(Action action) => score != null && score.IsRecorded(action);

    public MentalResult CheckResponse()
    {
        return Mental;
    }

    public BreathingResult CheckBreathing()
    {
        return Breathing;
    }

    public bool NotifyAedArrived() => IsRunning && score.RecordAedArrival(ElapsedSeconds);

    [ContextMenu("Test End Stage")]
    private void TestEndStage()
    {
        if (EndStage())
            Debug.Log($"스테이지 종료: {LastResult.Total}점, 누락 {LastResult.MissingActions}개, 순서 오류 {LastResult.OrderErrors}개", this);
    }

    public bool EndStage()
    {
        if (!IsRunning)
            return false;

        if (gameSessionManager == null)
            gameSessionManager = FindFirstObjectByType<GameSessionManager>();
        if (gameSessionManager == null)
        {
            Debug.LogError("GameSessionManager가 없어 스테이지 결과를 저장할 수 없습니다.", this);
            return false;
        }

        LastResult = score.Evaluate(mental, breathing);
        IsRunning = false;
        HasResult = true;
        gameSessionManager.RecordStageResult(LastResult);
        StageEnded?.Invoke(LastResult);
        return true;
    }
}
