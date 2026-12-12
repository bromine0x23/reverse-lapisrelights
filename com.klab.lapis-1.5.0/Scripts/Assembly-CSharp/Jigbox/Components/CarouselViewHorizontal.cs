using UnityEngine;

namespace Jigbox.Components
{
    public class CarouselViewHorizontal : CarouselViewNoLoopBase
    {
        // RVA: 0x1E12054
        public override Vector3 CalculateNewContentLocalPosition()
        {
            return new Vector3(tempDelta + contentBasePos.x, ContentLocalPosition.y, ContentLocalPosition.z);
        }

        // RVA: 0x1E120D4
        public override Vector3 GetAmountOfMovement(int offset)
        {
            return new Vector3((property.CellSizeXValue + property.CellSpacingXValue) * offset, 0f);
        }

        // RVA: 0x1E12160
        public override Vector3 DistanceToCenteringPosition()
        {
            return new Vector3(startTempDelta - GetAmountOfMovement(property.ShowIndex).x - tempDelta, 0f, 0f);
        }

        // RVA: 0x1E121E0
        public override bool CheckDeltaPrevVector(Vector3 vec)
        {
            return vec.x > 0f;
        }

        // RVA: 0x1E121EC
        public override bool CheckDeltaNextVector(Vector3 vec)
        {
            return vec.x < 0f;
        }

        // RVA: 0x1E121F8
        public override Vector3 GetValidDeltaPrev(Vector3 delta)
        {
            float limit = startTempDelta;
            if (delta.x + tempDelta > limit)
                return new Vector3(limit - tempDelta, delta.y, delta.z);
            return delta;
        }

        // RVA: 0x1E1224C
        public override Vector3 GetValidDeltaNext(Vector3 delta)
        {
            float limit = startTempDelta - GetAmountOfMovement(property.CellCount - 1).x;
            if (delta.x + tempDelta < limit)
                return new Vector3(limit - tempDelta, delta.y, delta.z);
            return delta;
        }

        // RVA: 0x1E12310
        protected override Vector3 CalculateContentBasePosition(int cellCount)
        {
            Vector3 half = GetAmountOfMovement(1) / 2f;
            Vector3 position = new Vector3(half.x, 0f, 0f);
            return (cellCount & 1) == 0 ? position : Vector3.zero;
        }

        // RVA: 0x1E12418
        protected override int ChangeOffsetIndexByCalcIndex(int calcIndex)
        {
            return calcIndex;
        }

        // RVA: 0x1E11BA8
        public CarouselViewHorizontal()
        {
        }
    }
}
