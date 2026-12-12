using Jigbox.Tween;
using UnityEngine;

namespace Jigbox.Components
{
    [DisallowMultipleComponent]
    public abstract class CarouselTransitionBase : MonoBehaviour
    {
        protected TweenVector3 tween = new TweenVector3(); // 0x18
        protected Carousel carousel; // 0x20
        protected CarouselViewBase view; // 0x28

        // RVA: 0x1E11C54
        public virtual TweenVector3 Tween => tween;

        public abstract void StopTransition();
        public abstract void MoveContent(Vector3 to);
        public abstract void Initialize(Carousel carouselComponent, CarouselViewBase viewBase);

        // RVA: 0x1E11C5C
        protected virtual void OnDisable()
        {
            StopTransition();
            if (carousel != null) carousel.OnCompleteTransition();
        }

        // RVA: 0x1E11D08
        protected CarouselTransitionBase() { }
    }
}
