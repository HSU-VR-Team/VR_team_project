using UnityEngine;

public sealed class GameSessionManager : MonoBehaviour
{
    // 씬당 하나를 두고, 시뮬레이션 시작 시 채점 기록을 새로 만든다.
    [SerializeField] private MentalResult scenarioMental = MentalResult.Unconscious;
    [SerializeField] private BreathingResult scenarioBreathing = BreathingResult.Abnormal;
    [SerializeField] private bool requiresAed = false;

    private SimulationScore score;
    private float startedAt;

    public bool IsRunning { get; private set; }
    public bool HasResult { get; private set; }
    public ScoreResult LastResult { get; private set; }
    public MentalResult Mental => score != null ? score.Mental : MentalResult.Unknown;
    public BreathingResult Breathing => score != null ? score.Breathing : BreathingResult.Unknown;
    public bool AedHasArrived => score != null && score.AedHasArrived;
    public float? AedArrivalSeconds => score != null ? score.AedArrivalSeconds : null;
    public float ElapsedSeconds => IsRunning ? Time.realtimeSinceStartup - startedAt : 0f;

    public bool BeginSession()
    {
        if (IsRunning)
            return false;

        score = new SimulationScore(requiresAed);
        startedAt = Time.realtimeSinceStartup;
        IsRunning = true;
        HasResult = false;
        return true;
    }

    public bool RecordAction(ResponseAction action)
    {
        // 상호작용이 완료된 시점에 호출한다. 경과 시간은 관리자가 계산한다.
        if (!IsRunning || !score.Record(action, ElapsedSeconds))
            return false;

        if (action == ResponseAction.CheckResponse && scenarioMental != MentalResult.Unknown)
            score.SetMental(scenarioMental);
        if (action == ResponseAction.CheckBreathing && scenarioBreathing != BreathingResult.Unknown)
            score.SetBreathing(scenarioBreathing);
        return true;
    }

    public bool NotifyAedArrived()
    {
        // AED 모델이 실제로 도착한 순간 씬 이벤트에서 호출한다. 요청 여부와 무관하다.
        return IsRunning && score.RecordAedArrival(ElapsedSeconds);
    }

    public bool EndSession()
    {
        if (!IsRunning)
            return false;

        LastResult = score.Evaluate();
        IsRunning = false;
        HasResult = true;
        return true;
    }
}
