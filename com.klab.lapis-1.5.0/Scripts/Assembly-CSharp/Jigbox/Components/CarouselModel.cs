using System;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class CarouselModel
    {
        protected CarouselModelProperty property; // 0x10

        // RVA: 0x1E11618
        public CarouselModel(CarouselModelProperty property)
        {
            this.property = property;
        }

        // RVA: 0x1E106D0
        public bool CreateView(ref CarouselViewBase view)
        {
            if (view != null) return false;
            switch (property.Axis)
            {
                case GridLayoutGroup.Axis.Horizontal:
                    view = property.IsLoop
                        ? (CarouselViewBase)new CarouselViewHorizontalLoop()
                        : new CarouselViewHorizontal();
                    break;
                case GridLayoutGroup.Axis.Vertical:
                    view = property.IsLoop
                        ? (CarouselViewBase)new CarouselViewVerticalLoop()
                        : new CarouselViewVertical();
                    break;
                default:
                    throw new ArgumentException(property.Axis + " is not defined.");
            }
            return true;
        }

        // RVA: 0x1E1087C
        public int GetStartCellIndex()
        {
            int count = property.CellCount;
            if (count < 1) return 0;
            return Mathf.FloorToInt(count / 2) + (count & 1) - 1;
        }

        // RVA: 0x1E110D0
        public int GetNearOffsetIndex(int toIndex)
        {
            int current = property.ShowIndex;
            int count = property.CellCount;
            if (count < 1) return 0;
            int delta = toIndex - current;
            if (!property.IsLoop) return delta;

            // ARM64 比较 Abs(backward) 与 forward，距离相等时取 forward。
            int backward = (delta - count) % count;
            int forward = (delta + count) % count;
            return Mathf.Abs(backward) < forward ? backward : forward;
        }

        // RVA: 0x1E0FF94
        public int ValidateIndex(int index)
        {
            int count = property.CellCount;
            if (count < 1) return 0;
            int remainder = index % count;
            return remainder < 0 ? remainder + count : remainder;
        }
    }
}
