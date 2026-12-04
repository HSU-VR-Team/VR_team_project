using UnityEngine;
using UnityEngine.Events;

namespace YHI
{
    /// <summary>
    /// 부위. Collider가 있는 오브젝트에 붙이고, 태그를 Selectable로 지정한다.
    /// </summary>
    public class HandTarget : MonoBehaviour
    {
        [SerializeField]InteractionSO interactionSO;
        public string doneText => interactionSO.doneText;
        public string viewText => interactionSO.viewText;
        public Action action => interactionSO.action;
        public bool recordAction => interactionSO.recordAction;

        [SerializeField] public UnityEvent OnInteract = new UnityEvent();
    }
}
