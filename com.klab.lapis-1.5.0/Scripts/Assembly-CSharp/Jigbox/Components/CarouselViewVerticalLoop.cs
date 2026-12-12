using UnityEngine;

namespace Jigbox.Components
{
    public class CarouselViewVerticalLoop : CarouselViewLoopBase
    {
        // RVA: 0x1E1345C
        public override Vector3 CalculateNewContentLocalPosition()
        {
            return new Vector3(ContentLocalPosition.x, tempDelta + contentBasePos.y, ContentLocalPosition.z);
        }

        // RVA: 0x1E134DC
        public override Vector3 GetAmountOfMovement(int offset)
        {
            return new Vector3(0f, (property.CellSizeYValue + property.CellSpacingYValue) * -offset);
        }

        // RVA: 0x1E1356C
        public override Vector3 DistanceToCenteringPosition()
        {
            return new Vector3(0f, -tempDelta, 0f);
        }

        // RVA: 0x1E135B0
        public override bool CheckDeltaPrevVector(Vector3 vec)
        {
            return vec.y < 0f;
        }

        // RVA: 0x1E135BC
        public override bool CheckDeltaNextVector(Vector3 vec)
        {
            return vec.y > 0f;
        }

        // RVA: 0x1E135C8
        protected override Vector3 CalculateContentBasePosition(int cellCount)
        {
            Vector3 half = GetAmountOfMovement(1) / 2f;
            Vector3 position = new Vector3(0f, half.y, 0f);
            return (cellCount & 1) == 0 ? position : Vector3.zero;
        }

        // RVA: 0x1E11BB0
        public CarouselViewVerticalLoop()
        {
        }
    }
}
