using System.Collections.Generic;
using UnityEngine;

public sealed class GameSessionManager : MonoBehaviour
{
    private readonly List<ScoreResult> stageResults = new List<ScoreResult>();
    public IReadOnlyList<ScoreResult> StageResults => stageResults;

    public void BeginSession() => stageResults.Clear();

    public void RecordStageResult(ScoreResult result) => stageResults.Add(result);
}
