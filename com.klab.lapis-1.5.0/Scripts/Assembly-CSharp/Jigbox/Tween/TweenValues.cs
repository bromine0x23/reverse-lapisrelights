using System;
using UnityEngine;

namespace Jigbox.Tween
{
    public class TweenSingle : TweenBase<float>
    {
        // RVA: 0x168FF04
        public TweenSingle() { }
        // RVA: 0x168FF54
        public TweenSingle(Action<ITween<float>> onUpdate) { if (onUpdate != null) OnUpdate(t => onUpdate(t)); }
        // RVA: 0x168FFB4
        public TweenSingle(ITween<float> other) { CopyFrom(other); }
        // RVA: 0x1690014
        public TweenSingle(ITween<float> other, Action<ITween<float>> onUpdate)
        {
            CopyFrom(other);
            if (onUpdate != null) OnUpdate(t => onUpdate(t));
        }

        // RVA: 0x169007C / 0x16900CC
        public override float Change { get => Final - Begin; set => Final = Begin + value; }
        // RVA: 0x1690118
        public override float ValueAt(float time) => Begin + Change * Evaluate(time);

        private void CopyFrom(ITween<float> other)
        {
            if (other == null) return;
            Begin = other.Begin; Final = other.Final;
            Duration = other.Duration; Delay = other.Delay;
            FollowTimeScale = other.FollowTimeScale;
            MotionType = other.MotionType; EasingType = other.EasingType;
            LoopMode = other.LoopMode; LoopCount = other.LoopCount; Interval = other.Interval;
        }
    }

    public class TweenVector2 : TweenBase<Vector2>
    {
        // RVA: 0x1ECB454
        public TweenVector2() { }
        // RVA: 0x1ECB4A4
        public TweenVector2(Action<ITween<Vector2>> onUpdate) { if (onUpdate != null) OnUpdate(t => onUpdate(t)); }
        // RVA: 0x1ECB504
        public TweenVector2(ITween<Vector2> other) { CopyFrom(other); }
        // RVA: 0x1ECB564
        public TweenVector2(ITween<Vector2> other, Action<ITween<Vector2>> onUpdate)
        {
            CopyFrom(other);
            if (onUpdate != null) OnUpdate(t => onUpdate(t));
        }

        // RVA: 0x1ECB5CC / 0x1ECB688
        public override Vector2 Change { get => Final - Begin; set => Final = Begin + value; }
        // RVA: 0x1ECB744
        public override Vector2 ValueAt(float time) => Begin + Change * Evaluate(time);

        private void CopyFrom(ITween<Vector2> other)
        {
            if (other == null) return;
            Begin = other.Begin; Final = other.Final;
            Duration = other.Duration; Delay = other.Delay;
            FollowTimeScale = other.FollowTimeScale;
            MotionType = other.MotionType; EasingType = other.EasingType;
            LoopMode = other.LoopMode; LoopCount = other.LoopCount; Interval = other.Interval;
        }
    }

    public class TweenVector3 : TweenBase<Vector3>
    {
        // RVA: 0x1ECB82C
        public TweenVector3() { }
        // RVA: 0x1ECB87C
        public TweenVector3(Action<ITween<Vector3>> onUpdate) { if (onUpdate != null) OnUpdate(t => onUpdate(t)); }
        // RVA: 0x1ECB8DC
        public TweenVector3(ITween<Vector3> other) { CopyFrom(other); }
        // RVA: 0x1ECB93C
        public TweenVector3(ITween<Vector3> other, Action<ITween<Vector3>> onUpdate)
        {
            CopyFrom(other);
            if (onUpdate != null) OnUpdate(t => onUpdate(t));
        }

        // RVA: 0x1ECB9A4 / 0x1ECBA78
        public override Vector3 Change { get => Final - Begin; set => Final = Begin + value; }
        // RVA: 0x1ECBB4C
        public override Vector3 ValueAt(float time) => Begin + Change * Evaluate(time);

        private void CopyFrom(ITween<Vector3> other)
        {
            if (other == null) return;
            Begin = other.Begin; Final = other.Final;
            Duration = other.Duration; Delay = other.Delay;
            FollowTimeScale = other.FollowTimeScale;
            MotionType = other.MotionType; EasingType = other.EasingType;
            LoopMode = other.LoopMode; LoopCount = other.LoopCount; Interval = other.Interval;
        }
    }

    public class TweenVector4 : TweenBase<Vector4>
    {
        // RVA: 0x1ECBC4C
        public TweenVector4() { }
        // RVA: 0x1ECBC9C
        public TweenVector4(Action<ITween<Vector4>> onUpdate) { if (onUpdate != null) OnUpdate(t => onUpdate(t)); }
        // RVA: 0x1ECBCFC
        public TweenVector4(ITween<Vector4> other) { CopyFrom(other); }
        // RVA: 0x1ECBD5C
        public TweenVector4(ITween<Vector4> other, Action<ITween<Vector4>> onUpdate)
        {
            CopyFrom(other);
            if (onUpdate != null) OnUpdate(t => onUpdate(t));
        }

        // RVA: 0x1ECBDC4 / 0x1ECBEB0
        public override Vector4 Change { get => Final - Begin; set => Final = Begin + value; }
        // RVA: 0x1ECBF9C
        public override Vector4 ValueAt(float time) => Begin + Change * Evaluate(time);

        private void CopyFrom(ITween<Vector4> other)
        {
            if (other == null) return;
            Begin = other.Begin; Final = other.Final;
            Duration = other.Duration; Delay = other.Delay;
            FollowTimeScale = other.FollowTimeScale;
            MotionType = other.MotionType; EasingType = other.EasingType;
            LoopMode = other.LoopMode; LoopCount = other.LoopCount; Interval = other.Interval;
        }
    }

    public class TweenQuaternion : TweenBase<Quaternion>
    {
        // RVA: 0x168F460
        public TweenQuaternion() { }
        // RVA: 0x168F4B0
        public TweenQuaternion(Action<ITween<Quaternion>> onUpdate) { if (onUpdate != null) OnUpdate(t => onUpdate(t)); }
        // RVA: 0x168F510
        public TweenQuaternion(ITween<Quaternion> other) { CopyFrom(other); }
        // RVA: 0x168F570
        public TweenQuaternion(ITween<Quaternion> other, Action<ITween<Quaternion>> onUpdate)
        {
            CopyFrom(other);
            if (onUpdate != null) OnUpdate(t => onUpdate(t));
        }

        // RVA: 0x168F5D8 / 0x168F724
        public override Quaternion Change
        {
            get => Quaternion.Inverse(Begin) * Final;
            set => Final = Begin * value;
        }

        // RVA: 0x168F870
        public override Quaternion ValueAt(float time) => Quaternion.Slerp(Begin, Final, Evaluate(time));

        private void CopyFrom(ITween<Quaternion> other)
        {
            if (other == null) return;
            Begin = other.Begin; Final = other.Final;
            Duration = other.Duration; Delay = other.Delay;
            FollowTimeScale = other.FollowTimeScale;
            MotionType = other.MotionType; EasingType = other.EasingType;
            LoopMode = other.LoopMode; LoopCount = other.LoopCount; Interval = other.Interval;
        }
    }

    public class TweenColor : TweenBase<Color>
    {
        // RVA: 0x168DA58
        public TweenColor() { }
        // RVA: 0x168DAA8
        public TweenColor(Action<ITween<Color>> onUpdate) { if (onUpdate != null) OnUpdate(t => onUpdate(t)); }
        // RVA: 0x168DB08
        public TweenColor(ITween<Color> other) { CopyFrom(other); }
        // RVA: 0x168DB68
        public TweenColor(ITween<Color> other, Action<ITween<Color>> onUpdate)
        {
            CopyFrom(other);
            if (onUpdate != null) OnUpdate(t => onUpdate(t));
        }

        // RVA: 0x168DBD0 / 0x168DC54
        public override Color Change
        {
            get => new Color(Final.r - Begin.r, Final.g - Begin.g, Final.b - Begin.b, Final.a - Begin.a);
            set => Final = new Color(Begin.r + value.r, Begin.g + value.g, Begin.b + value.b, Begin.a + value.a);
        }

        // RVA: 0x168DCC8
        public override Color ValueAt(float time) => Color.Lerp(Begin, Final, Evaluate(time));

        private void CopyFrom(ITween<Color> other)
        {
            if (other == null) return;
            Begin = other.Begin; Final = other.Final;
            Duration = other.Duration; Delay = other.Delay;
            FollowTimeScale = other.FollowTimeScale;
            MotionType = other.MotionType; EasingType = other.EasingType;
            LoopMode = other.LoopMode; LoopCount = other.LoopCount; Interval = other.Interval;
        }
    }
}
