using Jigbox.Gesture;
using UnityEngine;

namespace Jigbox.VirtualPad
{
    public class VirtualPadData : IGestureEventData
    {
        // RVA: 0x1ED45A8 / 0x1ED45B0
        public bool IsEnabled { get; set; }
        // RVA: 0x1ED45BC / 0x1ED45C4
        public Camera EventCamera { get; set; }
        // RVA: 0x1ED45CC / 0x1ED45D4
        public RectTransform EventTarget { get; set; }
        // RVA: 0x1ED45DC / 0x1ED45E4
        public Vector2 BeginPosition { get; set; }
        // RVA: 0x1ED45EC / 0x1ED45F4
        public Vector2 Position { get; set; }
        // RVA: 0x1ED45FC / 0x1ED4604
        public Vector2 Axis { get; set; }
        // RVA: 0x1ED460C / 0x1ED4614
        public Vector2 AxisDelta { get; set; }
        // RVA: 0x1ED4790 / 0x1ED4798
        public float AngleDelta { get; set; }

        // RVA: 0x1ED461C
        public Vector2 Direction => (Position - BeginPosition).normalized;

        // RVA: 0x1ED46C8
        public float Angle
            => Mathf.Atan2(Direction.y, Direction.x) * (180f / (float)System.Math.PI);

        // RVA: 0x1ED47A0
        // [推断] 欧拉角按 0..360 规范化
        public float EulerAngle
            => Mathf.Repeat(Angle, 360f);

        // RVA: 0x1ED482C
        // [推断] 欧拉角增量按 0..360 规范化
        public float EulerAngleDelta
            => Mathf.Repeat(AngleDelta, 360f);

        // RVA: 0x1ED48B0
        public VirtualPadData() { }
    }

    public enum VirtualPadEventType
    {
        OnActivate = 0,
        OnAxisChanged = 1,
        OnUpdate = 2,
        OnDeactivate = 3,
    }

    public class VirtualPadEventHandler : GestureEventHandler<VirtualPadEventType>
    {
        // RVA: 0x1ED48B8
        public VirtualPadEventHandler(VirtualPadEventType type) : base(type) { }
    }

    public abstract class VirtualPadUpdateReceiver : MonoBehaviour
    {
        // RVA: 0x1ED4918
        public virtual void OnActivate(VirtualPadData data) { }
        // RVA: 0x1ED491C
        public virtual void OnAxisChanged(VirtualPadData data) { }
        // RVA: 0x1ED4920
        public virtual void OnUpdate(VirtualPadData data) { }
        // RVA: 0x1ED4924
        public virtual void OnDeactivate(VirtualPadData data) { }
        // RVA: 0x1ED4928
        protected VirtualPadUpdateReceiver() { }
    }
}
