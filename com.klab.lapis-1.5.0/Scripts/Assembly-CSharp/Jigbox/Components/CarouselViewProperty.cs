using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class CarouselViewProperty
    {
        protected Carousel carousel; // 0x10

        // RVA: 0x1E12F2C
        public virtual GridLayoutGroup Layout => carousel.CellLayoutGroup;
        // RVA: 0x1E12F48
        public virtual GridLayoutGroup.Axis Axis => carousel.CellLayoutGroup.startAxis;
        // RVA: 0x1E12F70
        public virtual int ShowIndex => carousel.ShowIndex;
        // RVA: 0x1E12F94
        public virtual int CellCount => carousel.CellCount;
        // RVA: 0x1E12FB8
        public virtual Vector3 ContentLocalPosition => carousel.CellLayoutGroup.transform.localPosition;
        // RVA: 0x1E12FEC
        public virtual float CellSizeXValue => carousel.CellLayoutGroup.cellSize.x;
        // RVA: 0x1E13014
        public virtual float CellSizeYValue => carousel.CellLayoutGroup.cellSize.y;
        // RVA: 0x1E1303C
        public virtual float CellSpacingXValue => carousel.CellLayoutGroup.spacing.x;
        // RVA: 0x1E13064
        public virtual float CellSpacingYValue => carousel.CellLayoutGroup.spacing.y;

        // RVA: 0x1E10850
        public CarouselViewProperty(Carousel carousel)
        {
            this.carousel = carousel;
        }
    }
}
