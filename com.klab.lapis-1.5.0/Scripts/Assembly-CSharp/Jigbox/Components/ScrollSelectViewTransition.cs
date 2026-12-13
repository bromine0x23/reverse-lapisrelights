using System;
using Jigbox.Tween;
using UnityEngine;

namespace Jigbox.Components
{
    public class ScrollSelectViewTransition : MonoBehaviour
    {
        protected static readonly float DefaultDuration; // 0x0
        protected static readonly float DefaultTolerance; // 0x4

        protected float tolerance;          // 0x18
        protected RectTransform content;    // 0x20
        protected TweenVector3 tween;       // 0x28
        protected Vector3 basePosition;     // 0x30
        protected Action onCompleteAdjust;  // 0x40

        // RVA: 0x19111DC
        protected virtual float Duration => DefaultDuration;

        // RVA: 0x1911244
        public virtual bool IsWorkingAdjust
            => tween != null && tween.State == TweenState.Working;

        // RVA: 0x19112A8
        public virtual void Init(RectTransform content, Action onCompleteAdjust)
        {
            this.content = content;
            if (tween == null) tween = new TweenVector3();

            tween.Duration = Duration;
            tween.OnUpdate(OnUpdate);
            tween.OnComplete(OnComplete);
            this.onCompleteAdjust = onCompleteAdjust;
        }

        // RVA: 0x191140C
        public virtual void Adjust(Vector3 delta) => Adjust(delta, Duration);

        // RVA: 0x191146C
        public virtual void Adjust(Vector3 delta, float duration)
        {
            if (duration < tolerance)
            {
                if (content != null) content.localPosition = basePosition + delta;
                onCompleteAdjust?.Invoke();
                return;
            }

            if (content == null || tween == null) return;

            basePosition = content.localPosition;
            tween.Duration = duration;
            tween.Begin = basePosition;
            tween.Final = basePosition + delta;
            tween.Play();
        }

        // RVA: 0x19115D8
        public virtual void Stop() => tween?.Stop();

        // RVA: 0x19115FC
        public virtual void UpdateBasePosition()
        {
            if (tween == null || tween.State != TweenState.Working) return;
            basePosition = content.localPosition - tween.Value;
        }

        // RVA: 0x1911700
        protected virtual void OnUpdate(ITween<Vector3> tween)
        {
            if (content == null) return;
            content.localPosition = basePosition + tween.Value;
        }

        // RVA: 0x1911838
        protected virtual void OnComplete(ITween<Vector3> tween) => onCompleteAdjust?.Invoke();

        // RVA: 0x191184C
        public ScrollSelectViewTransition()
        {
            tolerance = DefaultTolerance;
            tween = new TweenVector3();
            basePosition = Vector3.zero;
        }

        // RVA: 0x1911914
        static ScrollSelectViewTransition()
        {
            DefaultDuration = 0.2f;
            DefaultTolerance = 0.01f;
        }
    }
}
