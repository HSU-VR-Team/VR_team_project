using UnityEngine;

namespace YHI
{
    /// <summary>
    /// 화면 중앙에 표시되는 원형 프로그레스 바. 시야 UI처럼 카메라 앞을 따라다닌다.
    /// </summary>
    [RequireComponent(typeof(Canvas))]
    public class ProgressRing : MonoBehaviour
    {
        [SerializeField]
        UnityEngine.UI.Image m_Fill;

        [SerializeField]
        Color m_ProgressColor = Color.white;

        [SerializeField]
        Color m_CompleteColor = new Color(0.2f, 0.9f, 0.4f);

        [SerializeField]
        [Tooltip("카메라 기준 위치(m). 기본은 화면 중앙.")]
        Vector3 m_Offset = new Vector3(0f, 0f, 0.8f);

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

        void LateUpdate()
        {
            var mainCamera = Camera.main;
            if (mainCamera == null)
                return;

            var cameraTransform = mainCamera.transform;
            transform.SetPositionAndRotation(cameraTransform.TransformPoint(m_Offset), cameraTransform.rotation);
        }
    }
}
