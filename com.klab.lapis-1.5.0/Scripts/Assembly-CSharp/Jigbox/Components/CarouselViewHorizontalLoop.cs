using UnityEngine;

namespace Jigbox.Components
{
    public class CarouselViewHorizontalLoop : CarouselViewLoopBase
    {
        // RVA: 0x1E12428
        public override Vector3 CalculateNewContentLocalPosition()
        {
            return new Vector3(tempDelta + contentBasePos.x, ContentLocalPosition.y, ContentLocalPosition.z);
        }

        // RVA: 0x1E124A8
        public override Vector3 GetAmountOfMovement(int offset)
        {
            return new Vector3((property.CellSizeXValue + property.CellSpacingXValue) * offset, 0f);
        }

        // RVA: 0x1E12534
        public override Vector3 DistanceToCenteringPosition()
        {
            return new Vector3(-tempDelta, 0f, 0f);
        }

        // RVA: 0x1E12578
        public override bool CheckDeltaPrevVector(Vector3 vec)
        {
            return vec.x > 0f;
        }

        // RVA: 0x1E12584
        public override bool CheckDeltaNextVector(Vector3 vec)
        {
            return vec.x < 0f;
        }

        // RVA: 0x1E12590
        protected override Vector3 CalculateContentBasePosition(int cellCount)
        {
            Vector3 half = GetAmountOfMovement(1) / 2f;
            Vector3 position = new Vector3(half.x, 0f, 0f);
            return (cellCount & 1) == 0 ? position : Vector3.zero;
        }

        // RVA: 0x1E11BA0
        public CarouselViewHorizontalLoop()
        {
        }
    }
}
