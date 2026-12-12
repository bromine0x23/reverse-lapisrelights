using UnityEngine;

namespace Jigbox.Components
{
    public abstract class CarouselViewNoLoopBase : CarouselViewBase
    {
        // RVA: 0x1E12C58
        public override int MoveContentByDelta(Vector3 delta)
        {
            int previous = offsetIndex;
            Vector2 size = new Vector2(property.CellSizeXValue + property.CellSpacingXValue,
                                       property.CellSizeYValue + property.CellSpacingYValue);
            float half = GetHalfCellSize(size);
            tempDelta += GetValueByAxis(delta);
            float distance = tempDelta - startTempDelta;
            int calcIndex = 0;
            if (distance > 0f)
            {
                int steps = Mathf.FloorToInt(distance / half);
                if (steps >= 1) calcIndex = (steps - 1) / 2 + 1;
            }
            else if (distance <= 0f)
            {
                int steps = Mathf.CeilToInt(distance / half);
                if (steps < 0) calcIndex = (steps + 1) / 2 - 1;
            }

            offsetIndex = ChangeOffsetIndexByCalcIndex(calcIndex);
            Vector3 position = CalculateNewContentLocalPosition();
            if (property.Layout != null)
                property.Layout.transform.localPosition = position;
            return previous - offsetIndex;
        }

        // RVA: 0x1E12F1C
        public override void InitNoLoopViewData()
        {
            offsetIndex = 0;
            startTempDelta = tempDelta;
        }

        protected abstract int ChangeOffsetIndexByCalcIndex(int calcIndex);

        // RVA: 0x1E12420
        protected CarouselViewNoLoopBase() { }
    }
}
