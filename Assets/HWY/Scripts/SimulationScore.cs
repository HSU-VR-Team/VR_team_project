using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

public enum Action
{
    CheckResponse, // 반응 확인 -> 어깨 터치 정도로 생각
    Call119, // 119 신고
    RequestAed, // AED 요청
    CheckBreathing, // 호흡 확인
    StartChestCompressions, // 비정상 호흡이면 가슴압박 시작
    UseAed, // AED 사용
    Shake, // 환자를 흔드는 잘못된 행동
    //희일 추가. 위치(주소) 확인. 채점 대상은 아님. 에셋에 숫자로 저장되므로 맨 뒤에 추가.
    CheckLocation,
    None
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
    private readonly Dictionary<Action, float> completedAt = new Dictionary<Action, float>();
    private readonly bool requiresAed;
    private float? aedArrivalAt;

    public SimulationScore(bool requiresAed = false)
    {
        this.requiresAed = requiresAed;
    }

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

    public bool Record(Action action, float elapsedSeconds)
    {
        // 잘못된 시간과 같은 행동의 중복 기록은 받지 않는다.
        if (float.IsNaN(elapsedSeconds) || float.IsInfinity(elapsedSeconds) || elapsedSeconds < 0f || completedAt.ContainsKey(action)
            || !Enum.IsDefined(typeof(Action), action)
            || (action == Action.UseAed && (!AedHasArrived || elapsedSeconds < aedArrivalAt.Value)))
            return false;

        completedAt.Add(action, elapsedSeconds);
        return true;
    } // 행동과 완료 시각을 저장하고, 저장에 성공했는지 반환한다.

    //희일 추가. 이미 기록된 행동인지 조회.
    public bool IsRecorded(Action action) => completedAt.ContainsKey(action);

    public ScoreResult Evaluate(MentalResult mental, BreathingResult breathing)
    {
        var required = new List<Action>
        {
            Action.CheckResponse
        };

        if (mental == MentalResult.Unconscious)
        {
            required.Add(Action.Call119);
            required.Add(Action.RequestAed);
            required.Add(Action.CheckBreathing);
            if (breathing == BreathingResult.Abnormal)
            {
                required.Add(Action.StartChestCompressions);
                if (AedHasArrived)
                    required.Add(Action.UseAed);
            }
        }

        int completed = 0;
        int orderErrors = 0;
        var missingActions = new List<Action>();
        var outOfOrderActions = new List<Action>();
        float lastTime = -1f;
        foreach (Action action in required)
        {
            if (!completedAt.TryGetValue(action, out float time))
            {
                missingActions.Add(action);
                continue;
            }

            completed++;
            // 119 신고와 AED 요청은 같은 상호작용에서 기록할 수 있다.
            bool outOfOrder = action == Action.RequestAed
                && completedAt.TryGetValue(Action.CheckResponse, out float responseTime)
                && time < responseTime;
            if (action != Action.RequestAed && time < lastTime)
                outOfOrder = true;
            if (outOfOrder)
            {
                orderErrors++;
                outOfOrderActions.Add(action);
            }
            if (action != Action.RequestAed)
                lastTime = Math.Max(lastTime, time);
        }

        // 배점은 게임 규칙이다. CPR 4분 기준은 첫 가슴압박 시작에만 적용한다.
        // 상태 확인 결과가 빠졌다면 해당 분기는 채점하지 않고 누락으로 센다.
        int missingResults = (mental == MentalResult.Unknown ? 1 : 0)
            + (mental == MentalResult.Unconscious && breathing == BreathingResult.Unknown ? 1 : 0);

        int recordedResults = (mental == MentalResult.Unknown ? 0 : 1)
            + (mental == MentalResult.Unconscious && breathing != BreathingResult.Unknown ? 1 : 0);

        int actionPoints = (int)Math.Round(60f * (completed + recordedResults)
            / (required.Count + missingResults + recordedResults));

        int orderPoints = completed == 0 ? 0 : Math.Max(0, 20 - 5 * orderErrors);

        int timePoints = 0;
        if (breathing == BreathingResult.Abnormal && completedAt.TryGetValue(Action.StartChestCompressions, out float cprTime))
            timePoints = (int)Math.Round(20f * Math.Max(0f, 1f - cprTime / CprGoalSeconds));

        // 의식이 있거나 정상 호흡이면 CPR 시간 점수가 없으므로 80점을 100점으로 환산한다.
        int total = mental == MentalResult.Conscious || breathing == BreathingResult.Normal
            ? (int)Math.Round((actionPoints + orderPoints) * 1.25f)
            : actionPoints + orderPoints + timePoints;

        int shakePenalty = completedAt.ContainsKey(Action.Shake) ? 5 : 0;
        return new ScoreResult(Math.Max(0, Math.Min(100, total - shakePenalty)), actionPoints, orderPoints, timePoints,
            missingActions.Count + missingResults, orderErrors, shakePenalty,
            missingActions.AsReadOnly(), new ReadOnlyDictionary<Action, float>(new Dictionary<Action, float>(completedAt)),
            mental == MentalResult.Unknown, mental == MentalResult.Unconscious && breathing == BreathingResult.Unknown,
            required.AsReadOnly(), outOfOrderActions.AsReadOnly());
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
    public readonly int ShakePenalty;
    public readonly IReadOnlyList<Action> MissingActionTypes;
    public readonly IReadOnlyDictionary<Action, float> RecordedActions;
    public readonly bool MissingMentalResult;
    public readonly bool MissingBreathingResult;
    public readonly IReadOnlyList<Action> RequiredActions;
    public readonly IReadOnlyList<Action> OutOfOrderActions;

    public ScoreResult(int total, int actionPoints, int orderPoints, int timePoints, int missingActions, int orderErrors,
        int shakePenalty, IReadOnlyList<Action> missingActionTypes, IReadOnlyDictionary<Action, float> recordedActions,
        bool missingMentalResult, bool missingBreathingResult,
        IReadOnlyList<Action> requiredActions, IReadOnlyList<Action> outOfOrderActions)
    {
        Total = total;
        ActionPoints = actionPoints;
        OrderPoints = orderPoints;
        TimePoints = timePoints;
        MissingActions = missingActions;
        OrderErrors = orderErrors;
        ShakePenalty = shakePenalty;
        MissingActionTypes = missingActionTypes;
        RecordedActions = recordedActions;
        MissingMentalResult = missingMentalResult;
        MissingBreathingResult = missingBreathingResult;
        RequiredActions = requiredActions;
        OutOfOrderActions = outOfOrderActions;
    }
}
