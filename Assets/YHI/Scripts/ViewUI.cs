using UnityEngine;

namespace YHI
{
    /// <summary>
    /// 시야 UI. 카메라 앞을 따라다니며 <see cref="HandTarget"/>의 내용을 보여 준다.
    /// </summary>
    [RequireComponent(typeof(Canvas))]
    public class ViewUI : MonoBehaviour
    {
        [SerializeField]
        UnityEngine.UI.Text m_Text;

        [SerializeField]
        [Tooltip("카메라 기준 위치(m).")]
        Vector3 m_Offset = new Vector3(0f, 0.18f, 0.8f);

        HandTarget m_Target;

        public string text => m_Text.text;

        void Awake()
        {
            GetComponent<Canvas>().enabled = false;
        }

        void LateUpdate()
        {
            var mainCamera = Camera.main;
            if (mainCamera == null)
                return;

            var cameraTransform = mainCamera.transform;
            transform.SetPositionAndRotation(cameraTransform.TransformPoint(m_Offset), cameraTransform.rotation);
        }
        public void ShowContectMsg(string msg)
        {
            // 퀘스트 안내처럼 대상 없는 내용은 손을 떼도 지우지 않는다.
            m_Target = null;
            m_Text.text = msg;
            GetComponent<Canvas>().enabled = !string.IsNullOrEmpty(msg);
        }

        public void ShowContectMsg(HandTarget target)
        {
            ShowContectMsg(target.viewText);
            m_Target = target;
        }
        public void ShowDoneMsg(HandTarget target)
        {
            // 완료 문구가 없으면 시작 문구를 그대로 둔다.
            if (string.IsNullOrEmpty(target.doneText))
                return;

            ShowContectMsg(target.doneText);
            m_Target = target;
        }
        public void Hide(HandTarget target)
        {
            // 다른 손이 새로 띄운 내용은 지우지 않는다.
            if (!ReferenceEquals(m_Target, target))
                return;

            m_Target = null;
            GetComponent<Canvas>().enabled = false;
        }
    }
}
