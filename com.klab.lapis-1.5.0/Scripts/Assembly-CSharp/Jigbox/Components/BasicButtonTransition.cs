using Jigbox.Tween;
using UnityEngine;

namespace Jigbox.Components
{
    public class BasicButtonTransition : ButtonTransitionBase
    {
        protected TweenVector3 scaleTween; // 0x18
        protected bool isPressTransition;  // 0x20

        // RVA: 0x22B2EE0
        public override void NoticeAutoUnlock() => ReleaseTransition();

        // RVA: 0x22B2EF0
        protected override void OnSelect() => PressTransition();

        // RVA: 0x22B2F00
        protected override void OnDeselect() => ReleaseTransition();

        // RVA: 0x22B2F10
        protected override void StopTransition()
        {
            if (scaleTween != null) scaleTween.Kill();
        }

        // RVA: 0x22B2F34
        protected virtual void PressTransition()
        {
            if (isPressTransition) return;
            isPressTransition = true;
            scaleTween.Kill();
            scaleTween.Begin = transform.localScale;
            const float scale = 0.95f;
            scaleTween.Final = new Vector3(scale, scale, scale);
            scaleTween.Duration = 0.12f;
            scaleTween.Start();
        }

        // RVA: 0x22B305C
        protected virtual void ReleaseTransition()
        {
            if (!isPressTransition) return;
            isPressTransition = false;
            scaleTween.Kill();
            scaleTween.Begin = transform.localScale;
            scaleTween.Final = Vector3.one;
            scaleTween.Duration = 0.12f;
            scaleTween.Start();
        }

        // RVA: 0x22B317C
        protected virtual void Awake()
        {
            scaleTween = new TweenVector3();
            scaleTween.OnUpdate(OnUpdateTween);
            scaleTween.Begin = transform.localScale;
            scaleTween.Final = transform.localScale;
        }

        // RVA: 0x22B3280
        public BasicButtonTransition()
        {
            scaleTween = new TweenVector3();
        }

        // RVA: 0x22B32E8
        private void OnUpdateTween(ITween<Vector3> tween) => transform.localScale = tween.Value;
    }
}
