using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public sealed class GameSceneEntryCutscene : MonoBehaviour
{
    [SerializeField, Min(0f)] private float transitionFadeDuration = 0.45f;

    private PlayableDirector introDirector;
    private cutsceen_signal postCutsceneAction;
    private CanvasGroup fadeGroup;
    private bool transitionHandled;

    private void Awake()
    {
        introDirector = GetComponent<PlayableDirector>();
        postCutsceneAction = FindFirstObjectByType<cutsceen_signal>();

        GameObject fadePanel = GameObject.Find("fadePanel");
        if (fadePanel != null)
            fadeGroup = fadePanel.GetComponent<CanvasGroup>();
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

        if (fadeGroup != null)
        {
            fadeGroup.alpha = 0f;
            fadeGroup.interactable = false;
            fadeGroup.blocksRaycasts = false;
        }

        introDirector.Play();
    }

    private void HandleIntroStopped(PlayableDirector director)
    {
        if (director != introDirector || postCutsceneAction == null || transitionHandled)
            return;

        transitionHandled = true;
        StartCoroutine(CompleteIntroTransition());
    }

    private IEnumerator CompleteIntroTransition()
    {
        yield return FadeTo(1f);

        // Existing scene logic moves My Camera Rig to GameplayPosition and starts the stage.
        postCutsceneAction.gamestart();

        // Let the XR rig apply its new origin before revealing the view.
        yield return null;
        yield return FadeTo(0f);
    }

    private IEnumerator FadeTo(float targetAlpha)
    {
        if (fadeGroup == null)
            yield break;

        float startAlpha = fadeGroup.alpha;
        if (transitionFadeDuration <= 0f)
        {
            fadeGroup.alpha = targetAlpha;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < transitionFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            fadeGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / transitionFadeDuration);
            yield return null;
        }

        fadeGroup.alpha = targetAlpha;
    }
}
