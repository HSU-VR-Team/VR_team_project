using UnityEngine;
using UnityEngine.Events;

namespace YHI
{
    /// <summary>
    /// 부위. Collider가 있는 오브젝트에 붙이고, 태그(Selectable / Touchable / Pointable)로 상호작용 방식을 정한다.
    /// </summary>
    public class HandTarget : MonoBehaviour
    {
        [SerializeField]
        [TextArea]
        [Tooltip("손이 닿거나 가리키는 동안 시야 UI에 표시할 내용.")]
        string m_ViewText;
        [SerializeField]
        [TextArea]
        [Tooltip("완료 후에 표시할 내용")]
        string m_DoneText;

        [SerializeField]
        UnityEvent m_OnInteract = new UnityEvent();

        public string viewText => m_ViewText;
        public string doneTest => m_DoneText;
        public UnityEvent onInteract => m_OnInteract;
    }
}
