using UnityEngine;

namespace Jigbox.Components
{
    public abstract class ScrollSelectNoneLoopLogicBase : IScrollSelectLoopTypeLogic
    {
        protected static readonly Vector2 CachedScrollOriginPoint; // 0x0
        protected ScrollSelectLoopTypeLogicProperty property;      // 0x10

        // RVA: 0x1C1B5D4
        public ScrollSelectNoneLoopLogicBase(ScrollSelectLoopTypeLogicProperty property)
        {
            this.property = property;
        }

        // RVA: 0x1C1E198
        public Vector2 ScrollOriginPoint => CachedScrollOriginPoint;

        // RVA: 0x1C1E200
        public virtual float ContentPreferredSize
        {
            get
            {
                int count = Mathf.Max(0, property.VirtualCellCount - 1);
                return (property.CellSize + property.Spacing) * count + property.ViewportLength;
            }
        }

        // RVA: 0x1C1E2D0
        public virtual int GetCellIndexByOffset(int index, int offset) => index + offset;

        // RVA: 0x1C1E2D8
        public int GetValidCellIndex(int index) => Mathf.Clamp(index, 0, property.VirtualCellCount - 1);

        public abstract Vector3 CalculateJumpPositionBySelectedIndex(int index);

        // RVA: 0x1C1E36C
        static ScrollSelectNoneLoopLogicBase()
        {
            CachedScrollOriginPoint = Vector2.zero;
        }
    }
}
