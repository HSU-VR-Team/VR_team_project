using UnityEngine;

namespace YHI
{
    /// <summary>
    /// 손 위에 표시되는 원형 프로그레스 바.
    /// </summary>
    [RequireComponent(typeof(Canvas))]
    public class HandProgressRing : MonoBehaviour
    {
        [SerializeField]
        UnityEngine.UI.Image m_Fill;

        [SerializeField]
        Color m_ProgressColor = Color.white;

        [SerializeField]
        Color m_CompleteColor = new Color(0.2f, 0.9f, 0.4f);

        [SerializeField]
        [Tooltip("손바닥에서 위로 띄우는 거리(m).")]
        float m_HeightOffset = 0.1f;

        Canvas m_Canvas;

        public bool visible => canvas.enabled;

        public float progress => m_Fill.fillAmount;

        Canvas canvas
        {
            get
            {
                if (m_Canvas == null)
                    m_Canvas = GetComponent<Canvas>();
                return m_Canvas;
            }
        }

        void Awake()
        {
            Hide();
        }

        public void Show(float progress)
        {
            m_Fill.fillAmount = progress;
            m_Fill.color = progress >= 1f ? m_CompleteColor : m_ProgressColor;
            canvas.enabled = true;
        }

        public void Hide()
        {
            canvas.enabled = false;
        }

        public void Follow(Vector3 palm)
        {
            var position = palm + Vector3.up * m_HeightOffset;
            transform.position = position;

            var mainCamera = Camera.main;
            if (mainCamera == null)
                return;

            // 캔버스의 앞면이 항상 카메라를 향하게 한다.
            var direction = position - mainCamera.transform.position;
            if (direction.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(direction);
        }
    }
}
