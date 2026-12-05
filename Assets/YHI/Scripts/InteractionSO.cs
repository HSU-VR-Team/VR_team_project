using UnityEngine;
namespace YHI{
    [CreateAssetMenu(menuName="InterationSO", fileName ="Interaction")]
    public class InteractionSO : ScriptableObject
    {
        [SerializeField][TextArea]
        [Tooltip("손이 닿거나 가리키는 동안 시야 UI에 표시할 내용.")]
        public string viewText;
        [SerializeField][TextArea]
        [Tooltip("완료 후에 표시할 내용")]
        public string doneText;
        [Tooltip("완료하면 스테이지 매니저에 보낼 액션.")]
        public Action action;
        [Tooltip("끄면 완료해도 액션을 기록하지 않는다. 핸드폰처럼 다른 곳에서 기록할 때.")]
        public bool recordAction = true;
        [Tooltip("켜면 퀘스트에서 이 행동을 할 차례일 때만 반응한다. 표지판처럼.")]
        public bool onlyOnQuestStep;
    }
}