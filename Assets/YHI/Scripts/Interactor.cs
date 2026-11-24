using UnityEngine;

namespace YHI
{
    /// <summary>
    /// 손과 손가락의 공통 부분. <see cref="HandTarget"/>을 찾는 방법만 자식이 정하고, 찾으면 <see cref="Contact"/>를 부른다.
    /// </summary>
    public abstract class Interactor : MonoBehaviour
    {
        // 손이 떨려 접촉이 잠깐 끊겨도 유지하는 시간(초).
        const float k_ReleaseDelay = 0.15f;

        [SerializeField]
        [Tooltip("상호작용할 태그.")]
        protected string m_TargetTag = "Selectable";

        [SerializeField]
        [Min(0f)]
        [Tooltip("유지해야 하는 시간(초). 0이면 닿는 즉시 실행한다.")]
        float m_HoldTime = 1.5f;

        [SerializeField]
        [Tooltip("진행을 보여 줄 링. 비워 두면 자식에서 찾는다.")]
        HandProgressRing m_Ring;

        ViewUI m_ViewUI;
        HandTarget m_Target;
        float m_LastContactTime;
        float m_HeldTime;
        bool m_Done;

        void Start()
        {
            m_ViewUI = FindAnyObjectByType<ViewUI>();
            m_Ring = m_Ring == null ? GetComponentInChildren<HandProgressRing>() : m_Ring;
        }

        void OnDisable()
        {
            End();
        }

        void Update()
        {
            if (m_Target is null)
                return;

            if (m_Target == null || Time.time - m_LastContactTime > k_ReleaseDelay)
            {
                End();
                return;
            }

            if (m_Ring != null)
                m_Ring.Follow(transform.position);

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
                Done();
                m_Target.onInteract.Invoke();
            }
        }

        protected void Contact(Collider other)
        {
            if (!enabled || !other.CompareTag(m_TargetTag))
                return;

            var target = other.GetComponentInParent<HandTarget>();
            if (target == null || !target.enabled)
                return;

            if (m_Target is null)
                Begin(target);

            if (target == m_Target)
                m_LastContactTime = Time.time;
        }

        void Begin(HandTarget target)
        {
            m_Target = target;

            // ui에 보여주는 코드. 타겟을 넘기니 텍스트도 ui가 탐색 후 표시함.
            if (m_ViewUI != null)
                m_ViewUI.ShowContectMsg(target);
        }

        void Done()
        {
            if (m_ViewUI != null)
                m_ViewUI.ShowDoneMsg(m_Target);
        }

        void End()
        {
            if (m_ViewUI != null)
                m_ViewUI.Hide(m_Target);

            if (m_Ring != null)
                m_Ring.Hide();

            m_Target = null;
            m_HeldTime = 0f;
            m_Done = false;
        }
    }
}
