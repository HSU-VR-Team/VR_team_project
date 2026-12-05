using UnityEngine.UI;
using UnityEngine;

/// <summary>
/// 퀘스트 안내. 시야 UI처럼 카메라 앞을 따라다닌다. 기본 위치는 시야 왼쪽 위.
/// </summary>
public class QuestUI : MonoBehaviour
{
    [SerializeField]
    [Tooltip("카메라 기준 위치(m). 시야 UI와 겹치지 않게 둔다.")]
    Vector3 offset = new Vector3(-0.3f, 0.2f, 0.8f);

    private Text m_QuestText;

    // 꺼진 채로 시작해 Start가 아직 안 불렸어도 쓸 수 있게 처음 쓸 때 찾는다.
    Text questText
    {
        get
        {
            if (m_QuestText == null)
                m_QuestText = GetComponentInChildren<Text>(true);
            return m_QuestText;
        }
    }

    void LateUpdate()
    {
        var mainCamera = Camera.main;
        if (mainCamera == null)
            return;

        var cameraTransform = mainCamera.transform;
        transform.SetPositionAndRotation(cameraTransform.TransformPoint(offset), cameraTransform.rotation);
    }

    public void ShowQuestMessage(string message)
    {
        // 메시지를 표시하는 로직을 구현합니다.
        Debug.Log($"Quest Message: {message}");
        gameObject.SetActive(true);
        questText.color = Color.white;
        questText.text = message;
    }
    public void DoneEffect()
    {
        Debug.Log("Quest Completed!");
        questText.color = Color.green; // 예시: 텍스트 색상을 초록색으로 변경
    }
    public void HideQuestMessage()
    {
        // 메시지를 숨기는 로직을 구현합니다.
        Debug.Log("Quest Message Hidden");
        questText.text = "";
        gameObject.SetActive(false);
    }
}
