using Oculus.Interaction;
using Oculus.Interaction.HandGrab;
using UnityEngine;

namespace YHI
{
    /// <summary>
    /// 손. 가리키거나 대거나 잡은 <see cref="HandTarget"/>과 상호작용한다.
    /// 래퍼 이벤트 없이, 씬의 인터랙터를 직접 찾아 매 프레임 무엇을 대고 있는지 확인한다.
    /// </summary>
    public class HandAction_Interactor : MonoBehaviour
    {
        // 손이 떨려 접촉이 잠깐 끊겨도 유지하는 시간(초).
        const float k_ReleaseDelay = 0.15f;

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
        float m_LastSeenTime;
        float m_HeldTime;
        bool m_Done;

        // 양손 인터랙터. 꺼져 있는 것도 포함해 시작할 때 한 번 찾는다.
        RayInteractor[] m_Rays;
        TouchHandGrabInteractor[] m_Touches;
        HandGrabInteractor[] m_Grabs;
        DistanceHandGrabInteractor[] m_DistanceGrabs;

        public System.Action<HandTarget> OnActionDone;

        void Start()
        {
            m_ViewUI = FindAnyObjectByType<ViewUI>();
            m_StageManager = FindAnyObjectByType<StageManager>();
            m_Ring = m_Ring == null ? GetComponentInChildren<ProgressRing>() : m_Ring;

            m_Rays = FindObjectsByType<RayInteractor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            m_Touches = FindObjectsByType<TouchHandGrabInteractor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            m_Grabs = FindObjectsByType<HandGrabInteractor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            m_DistanceGrabs = FindObjectsByType<DistanceHandGrabInteractor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        }

        void OnDisable()
        {
            End();
        }

        // 지금 손이 대고 있는 대상. 잡기는 손으로 직접 쥐었을 때, 가리키기·닿기는 Hover 중일 때.
        // 멀리서 가져오기(DistanceHandGrab)는 물건이 손에 도착한 뒤부터 센다. 날아오는 동안은 세지 않는다.
        // 상호작용 중이면 그 대상만 본다. 손을 뗄 때까지 다른 대상은 받지 않는다.
        HandTarget FindCurrent()
        {
            HandTarget first = null;
            foreach (var i in m_Grabs)
                if (IsCurrent(TargetOf(i.SelectedInteractable), ref first)) return m_Target;
            foreach (var i in m_DistanceGrabs)
                if (i.Movement != null && i.Movement.Stopped
                    && IsCurrent(TargetOf(i.SelectedInteractable), ref first)) return m_Target;
            foreach (var i in m_Touches)
                if (IsCurrent(TargetOf(i.Interactable), ref first)) return m_Target;
            foreach (var i in m_Rays)
                if (IsCurrent(TargetOf(i.Interactable), ref first)) return m_Target;
            return m_Target != null ? null : first;
        }

        // 지금 상호작용 중인 대상이면 true. 아니면 처음 찾은 대상만 기억해 둔다.
        bool IsCurrent(HandTarget target, ref HandTarget first)
        {
            if (target == null)
                return false;
            if (target == m_Target)
                return true;
            if (first == null)
                first = target;
            return false;
        }

        static HandTarget TargetOf(Component interactable)
        {
            var target = interactable != null ? interactable.GetComponentInParent<HandTarget>() : null;
            if (target == null || !target.enabled)
                return null;

            // 퀘스트 차례에만 반응하는 대상은 그 차례가 아니면 없는 것으로 본다.
            if (target.onlyOnQuestStep && (QuestManager.instance == null || !QuestManager.instance.IsCurrentStep(target.action)))
                return null;

            return target;
        }

        void Update()
        {
            var current = FindCurrent();

            if (current != null)
            {
                m_LastSeenTime = Time.time;

                // 상호작용 중이 아닐 때만 새 대상으로 시작한다.
                if (current != m_Target)
                    Begin(current);
            }
            else if (m_Target != null && Time.time - m_LastSeenTime > k_ReleaseDelay)
            {
                End();
            }

            if (m_Target == null)
                return;

            // 한 번 실행하면 손을 뗄 때까지 다시 실행하지 않는다.
            // 잠깐 끊긴 동안(current == null)은 채우지 않고 기다린다.
            if (m_Done || current == null)
                return;

            m_HeldTime += Time.deltaTime;
            var progress = m_HoldTime > 0f ? Mathf.Clamp01(m_HeldTime / m_HoldTime) : 1f;

            if (m_Ring != null)
                m_Ring.Show(progress);

            if (progress >= 1f)
            {
                m_Done = true;

                // 다 차면 링은 숨긴다. 완료는 시야 UI 메시지로 알린다.
                if (m_Ring != null)
                    m_Ring.Hide();
                if (m_ViewUI != null)
                    m_ViewUI.ShowDoneMsg(m_Target);

                // 스테이지 매니저가 없는 테스트 씬에서는 보내지 않는다.
                if (m_StageManager != null && m_Target.recordAction)
                    m_StageManager.RecordAction(m_Target.action);

                m_Target.OnInteract.Invoke();
                OnActionDone?.Invoke(m_Target);
            }
        }

        void Begin(HandTarget target)
        {
            End();
            m_Target = target;

            if (m_ViewUI != null)
                m_ViewUI.ShowContectMsg(target);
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
