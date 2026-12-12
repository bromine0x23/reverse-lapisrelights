using Jigbox.Tween;
using UnityEngine;

namespace Jigbox.Components
{
    public class BasicCarouselTransition : CarouselTransitionBase
    {
        protected readonly MotionType DefaultMotionType = MotionType.Sine; // 0x30
        protected readonly EasingType DefaultEasingType; // 0x34, zero-initialized (EaseIn)
        protected readonly float DefaultDuration = 0.2f; // 0x38
        protected Vector3 lastTweenPosition; // 0x3C

        // RVA: 0x22B33C0
        public override void Initialize(Carousel carouselComponent, CarouselViewBase viewBase)
        {
            Tween.RemoveOnUpdate(OnUpdateTween);
            Tween.RemoveOnComplete(OnCompleteTween);
            carousel = carouselComponent;
            view = viewBase;
            Tween.MotionType = DefaultMotionType;
            Tween.EasingType = DefaultEasingType;
            Tween.Duration = DefaultDuration;
            Tween.OnComplete(OnCompleteTween);
            Tween.OnUpdate(OnUpdateTween);
        }

        // RVA: 0x22B3600
        public override void MoveContent(Vector3 to)
        {
            StopTransition();
            if (carousel == null || carousel.CellLayoutGroup == null) return;
            lastTweenPosition = Vector3.zero;
            Tween.Begin = Vector3.zero;
            Tween.Final = to;
            Tween.Start();
        }

        // RVA: 0x22B37B4
        public override void StopTransition() => Tween.Kill();

        // RVA: 0x22B37E4
        protected virtual void OnCompleteTween(ITween<Vector3> tw)
        {
            if (carousel != null) carousel.OnCompleteTransition();
        }

        // RVA: 0x22B3880
        protected virtual void OnUpdateTween(ITween<Vector3> tw)
        {
            carousel.OnMoveFromTransition(tw.Value - lastTweenPosition);
            lastTweenPosition = tw.Value;
        }

        // RVA: 0x22B3A28
        public BasicCarouselTransition() { }
    }
}
