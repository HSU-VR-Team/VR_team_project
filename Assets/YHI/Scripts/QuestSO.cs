using UnityEngine;

[CreateAssetMenu(fileName = "QuestSO", menuName = "QuestSO")]
public class QuestSO : ScriptableObject
{
    [System.Serializable]
    public class Quest
    {
        public string questDescription;
        // 완료 조건. 주소나 가게를 알려주는 내용. 
        // 동작을 전달하는 내용은 있지만 점검하는 내용은 없음. 이번 퀘스트에서 요구하는 태그를 요구해야할까?
        // 태그 = 주소, 간판, 
        public bool needAction;
        [Tooltip("이 행동이 스테이지 매니저에 기록돼 있으면 완료.")]
        public Action action;
    }

    [SerializeField] public Quest[] quests;
}
