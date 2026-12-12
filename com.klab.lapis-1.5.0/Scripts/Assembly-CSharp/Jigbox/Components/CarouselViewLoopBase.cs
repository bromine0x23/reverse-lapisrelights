using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public abstract class CarouselViewLoopBase : CarouselViewBase
    {
        // RVA: 0x1E126A0
        public override int MoveContentByDelta(Vector3 delta)
        {
            int previous = offsetIndex;
            Vector2 size = new Vector2(property.CellSizeXValue + property.CellSpacingXValue,
                                       property.CellSizeYValue + property.CellSpacingYValue);
            float half = GetHalfCellSize(size);
            tempDelta += GetValueByAxis(delta);
            int loops = 0;
            bool plus = tempDelta >= half;
            if (plus)
            {
                int steps = Mathf.FloorToInt(tempDelta / half);
                if (steps >= 1) loops = (steps - 1) / 2 + 1;
            }
            else if (tempDelta <= -half)
            {
                int steps = Mathf.CeilToInt(tempDelta / half);
                if (steps < 0) loops = (steps + 1) / 2 - 1;
            }

            tempDelta -= GetValueByAxis(size) * loops;
            ChangeCellSiblingIndex(loops, plus);
            Vector3 position = CalculateNewContentLocalPosition();
            if (property.Layout != null)
                property.Layout.transform.localPosition = position;
            return previous - offsetIndex;
        }

        // RVA: 0x1E12B94
        public override Vector3 GetValidDeltaPrev(Vector3 delta) => Vector3.zero;
        // RVA: 0x1E12BF4
        public override Vector3 GetValidDeltaNext(Vector3 delta) => Vector3.zero;
        // RVA: 0x1E12C54
        public override void InitNoLoopViewData() { }

        // RVA: 0x1E129A0
        protected void ChangeCellSiblingIndex(int loopCount, bool isPlusVector)
        {
            if (property.Layout == null || loopCount == 0) return;
            int count = Mathf.Abs(loopCount);
            if ((property.Axis == GridLayoutGroup.Axis.Horizontal && isPlusVector) ||
                (property.Axis == GridLayoutGroup.Axis.Vertical && !isPlusVector))
            {
                int last = property.CellCount - 1;
                for (int i = 0; i < count; i++)
                {
                    property.Layout.transform.GetChild(last).SetAsFirstSibling();
                    offsetIndex++;
                }
            }
            else
            {
                for (int i = 0; i < count; i++)
                {
                    property.Layout.transform.GetChild(0).SetAsLastSibling();
                    offsetIndex--;
                }
            }
        }

        // RVA: 0x1E12698
        protected CarouselViewLoopBase() { }
    }
}
