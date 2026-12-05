using UnityEngine;
using UnityEngine.Events;

namespace YHI
{
    /// <summary>
    /// 부위. Collider와 Touch/Ray 인터랙터블이 있는 오브젝트에 붙인다.
    /// </summary>
    public class HandTarget : MonoBehaviour
    {
        [SerializeField]InteractionSO interactionSO;
        public string doneText => interactionSO.doneText;
        public string viewText => interactionSO.viewText;
        public Action action => interactionSO.action;
        public bool recordAction => interactionSO.recordAction;
        public bool onlyOnQuestStep => interactionSO.onlyOnQuestStep;

        [SerializeField] public UnityEvent OnInteract = new UnityEvent();
    }
}
