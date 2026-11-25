using Oculus.Interaction;
using UnityEngine;

namespace YHI
{
    /// <summary>
    /// 손. 가리키거나 댄 <see cref="HandTarget"/>과 상호작용한다. 래퍼 이벤트가 호출한다.
    /// </summary>
    public class HandAction_Interactor : MonoBehaviour
    {
        // 손이 떨려 접촉이 잠깐 끊겨도 유지하는 시간(초).
        const float k_ReleaseDelay = 0.15f;

        [SerializeField] RayInteractor m_Ray;
        [SerializeField] TouchHandGrabInteractor m_Touch;

        [SerializeField]
        [Min(0f)]
        [Tooltip("유지해야 하는 시간(초). 0이면 닿는 즉시 실행한다.")]
        float m_HoldTime = 1.5f;

        [SerializeField]
        [Tooltip("진행을 보여 줄 링. 비워 두면 자식에서 찾는다.")]
        ProgressRing m_Ring;
        ViewUI m_ViewUI;
        StageManager m_StageManager;
        HandTarget m_Target;
        bool m_Contact;
        float m_ReleaseTime;
        float m_HeldTime;
        bool m_Done;

        void Start()
        {
            m_ViewUI = FindAnyObjectByType<ViewUI>();
            m_StageManager = FindAnyObjectByType<StageManager>();
            m_Ring = m_Ring == null ? GetComponentInChildren<ProgressRing>() : m_Ring;
        }

        void OnDisable()
        {
            End();
        }

        public void BeginRay() => Begin(m_Ray.Interactable);
        public void BeginTouch() => Begin(m_Touch.Interactable);

        public void Release()
        {
            m_Contact = false;
            m_ReleaseTime = Time.time;
        }

        void Begin(Component hovered)
        {
            var target = hovered != null ? hovered.GetComponentInParent<HandTarget>() : null;
            if (target == null || !target.enabled)
                return;

            m_Contact = true;

            // 잠깐 끊겼다가 같은 대상으로 돌아오면 이어서 채운다.
            if (target == m_Target)
                return;

            End();
            m_Contact = true;
            m_Target = target;

            if (m_ViewUI != null)
                m_ViewUI.ShowContectMsg(target);
        }

        void Update()
        {
            if (m_Target is null)
                return;

            if (m_Target == null || (!m_Contact && Time.time - m_ReleaseTime > k_ReleaseDelay))
            {
                End();
                return;
            }

            if (m_Ring != null)
                m_Ring.Follow(m_Ring.transform.parent.position);

            // 한 번 실행하면 손을 뗄 때까지 다시 실행하지 않는다.
            if (m_Done)
                return;

            m_HeldTime += Time.deltaTime;
            var progress = m_HoldTime > 0f ? Mathf.Clamp01(m_HeldTime / m_HoldTime) : 1f;

            if (m_Ring != null)
                m_Ring.Show(progress);

            if (progress >= 1f)
            {
                m_Done = true;
                if (m_ViewUI != null)
                    m_ViewUI.ShowDoneMsg(m_Target);

                // 스테이지 매니저가 없는 테스트 씬에서는 보내지 않는다.
                if (m_StageManager != null)
                    m_StageManager.RecordAction(m_Target.action);

                m_Target.OnInteract.Invoke();
            }
        }

        void End()
        {
            if (m_ViewUI != null)
                m_ViewUI.Hide(m_Target);

            if (m_Ring != null)
                m_Ring.Hide();

            m_Target = null;
            m_Contact = false;
            m_HeldTime = 0f;
            m_Done = false;
        }
    }
}