using TMPro;
using UnityEngine;

/// <summary>
/// 퀘스트 안내. 핸드폰 위에 떠서 항상 카메라 쪽으로 정면을 보인다.
/// </summary>
public class QuestUI : MonoBehaviour
{
    [SerializeField]
    [Tooltip("따라갈 핸드폰. 비워 두면 부모를 따라간다.")]
    Transform phone;

    [SerializeField]
    [Tooltip("핸드폰에서 월드 위쪽으로 띄울 거리(m).")]
    float height = 0.1f;

    private TextMeshProUGUI questText;
    void Start()
    {
        questText = GetComponentInChildren<TextMeshProUGUI>();
        phone = phone == null ? transform.parent : phone;
    }

    void LateUpdate()
    {
        var mainCamera = Camera.main;
        if (phone == null || mainCamera == null)
            return;

        transform.position = phone.position + Vector3.up * height;
        // UI는 뒤에서 앞으로 볼 때 정면이 보이므로 카메라 반대 방향을 바라보게 한다.
        transform.rotation = Quaternion.LookRotation(transform.position - mainCamera.transform.position);
    }

    public void ShowQuestMessage(string message)
    {
        // 메시지를 표시하는 로직을 구현합니다.
        Debug.Log($"Quest Message: {message}");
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
