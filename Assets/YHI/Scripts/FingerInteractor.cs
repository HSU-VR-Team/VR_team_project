using UnityEngine;

namespace YHI
{
    /// <summary>
    /// 손가락. 앞 방향(파란 축)으로 가리킨 <see cref="HandTarget"/>과 상호작용한다.
    /// </summary>
    public class FingerInteractor : Interactor
    {
        [SerializeField]
        [Tooltip("가리킬 수 있는 거리(m).")]
        float m_RayLength = 5f;

        [SerializeField]
        [Tooltip("지시선")]
        LineRenderer m_RayLine;

        // 지금은 상시. 추후 손가락 포인팅 자세를 받는다.
        [SerializeField] bool isPointing = true;

        // 컴포넌트를 처음 붙일 때의 기본값.
        void Reset()
        {
            m_TargetTag = "Selectable";
        }

        void FixedUpdate()
        {
            if (Physics.Raycast(transform.position, transform.forward, out var hit, m_RayLength))
                Contact(hit.collider);
        }

        void LateUpdate()
        {
            if (m_RayLine != null)
                m_RayLine.enabled = isPointing;
        }
    }
}
