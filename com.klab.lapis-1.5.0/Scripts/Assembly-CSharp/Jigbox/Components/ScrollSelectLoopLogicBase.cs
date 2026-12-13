using UnityEngine;

namespace Jigbox.Components
{
    public abstract class ScrollSelectLoopLogicBase : IScrollSelectLoopTypeLogic
    {
        protected ScrollSelectLoopTypeLogicProperty property; // 0x10

        // RVA: 0x1C1B404
        public ScrollSelectLoopLogicBase(ScrollSelectLoopTypeLogicProperty property)
        {
            this.property = property;
        }

        public abstract Vector2 ScrollOriginPoint { get; }

        // RVA: 0x1C1B7E0
        public virtual float ContentPreferredSize => property.ViewportLength * 4f;

        // RVA: 0x1C1B808
        public virtual int GetCellIndexByOffset(int index, int offset) => GetValidCellIndex(index + offset);

        // RVA: 0x1C1B820
        public virtual int GetValidCellIndex(int index) => GetNormalizedIndex(index);

        // RVA: 0x1C1B830
        public virtual Vector3 CalculateJumpPositionBySelectedIndex(int index) => (Vector3)ScrollOriginPoint;

        // RVA: 0x1C1B8BC
        protected virtual int GetNormalizedIndex(int index)
        {
            if (property.VirtualCellCount < 1) return 0;
            int count = property.VirtualCellCount;
            int remainder = index % count;
            if (remainder < 0) remainder += count;
            return remainder;
        }
    }
}
