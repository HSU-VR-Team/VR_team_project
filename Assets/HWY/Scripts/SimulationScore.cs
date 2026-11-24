using System;
using System.Collections.Generic;

public enum ResponseAction
{
    CheckSafety, // 주변 안전 확인
    CheckResponse, // 반응 확인 -> 어깨 터치 정도로 생각
    Call119, // 119 신고
    RequestAed, // AED 요청
    CheckBreathing, // 호흡 확인
    StartChestCompressions, // 비정상 호흡이면 가슴압박 시작
    UseAed // AED 사용
}

public enum MentalResult
{
    Unknown, // 의식 확인 X , 디폴트 값
    Conscious, // 의식 있음
    Unconscious // 의식 없음
}

public enum BreathingResult
{
    Unknown, // 호흡 확인 X , 디폴트 값
    Normal, // 정상 호흡
    Abnormal // 비정상 호흡
}

public sealed class SimulationScore
{
    private const float CprGoalSeconds = 240f; // 골든 타임 4분으로 설정 -> 가슴 압박을 시작하는 시점까지의 시간
    private readonly Dictionary<ResponseAction, float> completedAt = new Dictionary<ResponseAction, float>();
    private readonly bool requiresAed;
    private float? aedArrivalAt;

    public SimulationScore(bool requiresAed = false)
    {
        this.requiresAed = requiresAed;
    }

    public MentalResult Mental { get; private set; } = MentalResult.Unknown;
    public BreathingResult Breathing { get; private set; } = BreathingResult.Unknown; 
    public bool AedHasArrived => aedArrivalAt.HasValue;
    public float? AedArrivalSeconds => aedArrivalAt;

    public bool RecordAedArrival(float elapsedSeconds)
    {
        // AED 도착은 플레이어 행동이 아닌 상황 이벤트로 따로 기록한다.
        if (!requiresAed || AedHasArrived || float.IsNaN(elapsedSeconds)
            || float.IsInfinity(elapsedSeconds) || elapsedSeconds < 0f)
            return false;

        aedArrivalAt = elapsedSeconds;
        return true;
    }

    public bool Record(ResponseAction action, float elapsedSeconds)
    {
        // 잘못된 시간과 같은 행동의 중복 기록은 받지 않는다.
        if (float.IsNaN(elapsedSeconds) || float.IsInfinity(elapsedSeconds) || elapsedSeconds < 0f || completedAt.ContainsKey(action)
            || (action == ResponseAction.UseAed && (!AedHasArrived || elapsedSeconds < aedArrivalAt.Value)))
            return false;

        completedAt.Add(action, elapsedSeconds);
        return true;
    } // 행동과 완료 시각을 저장하고, 저장에 성공했는지 반환한다.

    public bool SetMental(MentalResult result)
    {
        // 반응 확인을 기록한 뒤 의식 상태를 한 번만 정할 수 있다.
        if (result == MentalResult.Unknown || Mental != MentalResult.Unknown || !completedAt.ContainsKey(ResponseAction.CheckResponse))
            return false;

        Mental = result;
        return true;
    }

    public bool SetBreathing(BreathingResult result)
    {
        // 의식이 없고 호흡 확인을 기록한 뒤 결과를 한 번만 정할 수 있다.
        if (result == BreathingResult.Unknown || Breathing != BreathingResult.Unknown
            || Mental != MentalResult.Unconscious || !completedAt.ContainsKey(ResponseAction.CheckBreathing))
            return false;

        Breathing = result;
        return true;
    }

    public ScoreResult Evaluate()
    {
        var required = new List<ResponseAction>
        {
            ResponseAction.CheckSafety,
            ResponseAction.CheckResponse
        };

        if (Mental == MentalResult.Unconscious)
        {
            required.Add(ResponseAction.Call119);
            required.Add(ResponseAction.RequestAed);
            required.Add(ResponseAction.CheckBreathing);
            if (Breathing == BreathingResult.Abnormal)
            {
                required.Add(ResponseAction.StartChestCompressions);
                if (AedHasArrived)
                    required.Add(ResponseAction.UseAed);
            }
        }

        int completed = 0;
        int orderErrors = 0;
        float lastTime = -1f;
        foreach (ResponseAction action in required)
        {
            if (!completedAt.TryGetValue(action, out float time))
                continue;

            completed++;
            // 119 신고와 AED 요청은 서로 순서를 강제하지 않지만 반응 확인 뒤에 한다.
            if (action == ResponseAction.RequestAed
                && completedAt.TryGetValue(ResponseAction.CheckResponse, out float responseTime)
                && time < responseTime)
                orderErrors++;
            else if (action != ResponseAction.RequestAed && time < lastTime)
                orderErrors++;
            lastTime = Math.Max(lastTime, time);
        }

        // 배점은 게임 규칙이다. CPR 4분 기준은 첫 가슴압박 시작에만 적용한다.
        // 상태 확인 결과가 빠졌다면 해당 분기는 채점하지 않고 누락으로 센다.
        int missingResults = (Mental == MentalResult.Unknown ? 1 : 0)
            + (Mental == MentalResult.Unconscious && Breathing == BreathingResult.Unknown ? 1 : 0);

        int recordedResults = (Mental == MentalResult.Unknown ? 0 : 1)
            + (Mental == MentalResult.Unconscious && Breathing != BreathingResult.Unknown ? 1 : 0);

        int actionPoints = (int)Math.Round(60f * (completed + recordedResults)
            / (required.Count + missingResults + recordedResults));

        int orderPoints = completed == 0 ? 0 : Math.Max(0, 20 - 5 * orderErrors);

        int timePoints = 0;
        if (Breathing == BreathingResult.Abnormal && completedAt.TryGetValue(ResponseAction.StartChestCompressions, out float cprTime))
            timePoints = (int)Math.Round(20f * Math.Max(0f, 1f - cprTime / CprGoalSeconds));

        // 의식이 있거나 정상 호흡이면 CPR 시간 점수가 없으므로 80점을 100점으로 환산한다.
        int total = Mental == MentalResult.Conscious || Breathing == BreathingResult.Normal
            ? (int)Math.Round((actionPoints + orderPoints) * 1.25f)
            : actionPoints + orderPoints + timePoints;

        return new ScoreResult(Math.Min(100, total), actionPoints, orderPoints, timePoints,
            required.Count - completed + missingResults, orderErrors);
    }
}

public readonly struct ScoreResult
{
    public readonly int Total;
    public readonly int ActionPoints;
    public readonly int OrderPoints;
    public readonly int TimePoints;
    public readonly int MissingActions;
    public readonly int OrderErrors;

    public ScoreResult(int total, int actionPoints, int orderPoints, int timePoints, int missingActions, int orderErrors)
    {
        Total = total;
        ActionPoints = actionPoints;
        OrderPoints = orderPoints;
        TimePoints = timePoints;
        MissingActions = missingActions;
        OrderErrors = orderErrors;
    }
}
