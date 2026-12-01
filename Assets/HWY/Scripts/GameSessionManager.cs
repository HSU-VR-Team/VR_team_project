using System.Collections.Generic;
using UnityEngine;

public sealed class GameSessionManager : MonoBehaviour
{
    private readonly List<ScoreResult> stageResults = new List<ScoreResult>();
    public IReadOnlyList<ScoreResult> StageResults => stageResults;

    private void Start()
    {
        StageManager stageManager = FindFirstObjectByType<StageManager>();
        if (stageManager == null)
        {
            Debug.LogError("StageManager가 없어 게임을 시작할 수 없습니다.", this);
            return;
        }

        BeginSession();
        stageManager.BeginStage();
    }

    public void BeginSession() => stageResults.Clear();

    public void RecordStageResult(ScoreResult result) => stageResults.Add(result);
}
