using UnityEngine;
using UnityEngine.Playables;

public sealed class GameSceneEntryCutscene : MonoBehaviour
{
    private PlayableDirector introDirector;
    private cutsceen_signal postCutsceneAction;

    private void Awake()
    {
        introDirector = GetComponent<PlayableDirector>();
        postCutsceneAction = FindFirstObjectByType<cutsceen_signal>();
    }

    private void OnEnable()
    {
        if (introDirector != null)
            introDirector.stopped += HandleIntroStopped;
    }

    private void OnDisable()
    {
        if (introDirector != null)
            introDirector.stopped -= HandleIntroStopped;
    }

    private void Start()
    {
        if (introDirector == null)
        {
            Debug.LogError("GameScene 인트로 PlayableDirector가 연결되지 않았습니다.", this);
            return;
        }

        if (postCutsceneAction == null)
        {
            Debug.LogError("컷씬 종료 후 시작 처리 대상이 연결되지 않았습니다.", this);
            return;
        }

        introDirector.Play();
    }

    private void HandleIntroStopped(PlayableDirector director)
    {
        if (director == introDirector && postCutsceneAction != null)
            postCutsceneAction.gamestart();
    }
}
