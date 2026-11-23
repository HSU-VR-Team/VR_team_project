using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Hands;

namespace YHI
{
    /// <summary>
    /// 손바닥과 검지 끝 오브젝트를 실제 손 위치로 옮긴다. 손이 추적되지 않으면 끈다.
    /// </summary>
    public class HandTracker : MonoBehaviour
    {
        static readonly List<XRHandSubsystem> s_Subsystems = new List<XRHandSubsystem>();

        [SerializeField]
        Handedness m_Handedness = Handedness.Right;

        [SerializeField]
        Transform m_Palm;

        [SerializeField]
        Transform m_IndexTip;

        XROrigin m_XROrigin;

        void Update()
        {
            UpdateJoint(XRHandJointID.Palm, m_Palm);
            UpdateJoint(XRHandJointID.IndexTip, m_IndexTip);
        }

        void UpdateJoint(XRHandJointID jointID, Transform joint)
        {
            var tracked = TryGetJointPose(jointID, out var pose);
            if (tracked)
                joint.SetPositionAndRotation(pose.position, pose.rotation);
            joint.gameObject.SetActive(tracked);
        }

        bool TryGetJointPose(XRHandJointID jointID, out Pose pose)
        {
            pose = Pose.identity;

            if (m_XROrigin == null)
                m_XROrigin = FindAnyObjectByType<XROrigin>();
            if (m_XROrigin == null)
                return false;

            SubsystemManager.GetSubsystems(s_Subsystems);
            foreach (var subsystem in s_Subsystems)
            {
                var hand = m_Handedness == Handedness.Left ? subsystem.leftHand : subsystem.rightHand;
                if (subsystem.running && hand.isTracked && hand.GetJoint(jointID).TryGetPose(out var jointPose))
                {
                    // 관절 좌표는 트래킹 공간 기준이므로 월드 좌표로 변환한다.
                    pose = jointPose.GetTransformedBy(m_XROrigin.CameraFloorOffsetObject.transform);
                    return true;
                }
            }

            return false;
        }
    }
}
