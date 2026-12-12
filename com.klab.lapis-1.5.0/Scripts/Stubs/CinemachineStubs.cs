// =============================================================================
//  Lapis Re:Lights 1.5.0 — Stubs
//  Cinemachine 运行时最小桩（ScenarioCamera / ScenarioTrackRef / 事件监听使用）
//  仅保留反汇编与已还原代码实际引用的成员。
// =============================================================================

using UnityEngine;
using UnityEngine.Events;

namespace Cinemachine
{
    public interface ICinemachineCamera
    {
        Transform LookAt { get; set; }
        Transform Follow { get; set; }
    }

    public class CinemachineVirtualCameraBase : MonoBehaviour, ICinemachineCamera
    {
        public int Priority { get; set; }
        public virtual Transform LookAt { get; set; }
        public virtual Transform Follow { get; set; }

        public void MoveToTopOfPrioritySubqueue()
        {
        }
    }

    public class CinemachineVirtualCamera : CinemachineVirtualCameraBase
    {
    }

    public class CinemachineBrain : MonoBehaviour
    {
        public class BrainEvent : UnityEvent<CinemachineBrain>
        {
        }

        public class VcamActivatedEvent : UnityEvent<ICinemachineCamera, ICinemachineCamera>
        {
        }

        public BrainEvent m_CameraCutEvent;
        public VcamActivatedEvent m_CameraActivatedEvent;

        public ICinemachineCamera ActiveVirtualCamera { get; }
        public bool IsBlending { get; }
    }

    public class CinemachineTrack : UnityEngine.Timeline.TrackAsset
    {
    }
}
