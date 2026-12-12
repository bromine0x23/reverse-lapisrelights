using UnityEngine.UI;

namespace Jigbox.Components
{
    public class CarouselModelProperty
    {
        protected Carousel carousel; // 0x10

        // RVA: 0x1E11BC0
        public virtual GridLayoutGroup.Axis Axis => carousel.CellLayoutGroup.startAxis;
        // RVA: 0x1E11BE8
        public virtual bool IsLoop => carousel.IsLoop;
        // RVA: 0x1E11C0C
        public virtual int CellCount => carousel.CellCount;
        // RVA: 0x1E11C30
        public virtual int ShowIndex => carousel.ShowIndex;

        // RVA: 0x1E115EC
        public CarouselModelProperty(Carousel carousel)
        {
            this.carousel = carousel;
        }
    }
}
