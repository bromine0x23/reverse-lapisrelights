using UnityEngine;

namespace Jigbox.Components
{
    public class CarouselViewVertical : CarouselViewNoLoopBase
    {
        // RVA: 0x1E1308C
        public override Vector3 CalculateNewContentLocalPosition()
        {
            return new Vector3(ContentLocalPosition.x, tempDelta + contentBasePos.y, ContentLocalPosition.z);
        }

        // RVA: 0x1E1310C
        public override Vector3 GetAmountOfMovement(int offset)
        {
            return new Vector3(0f, (property.CellSizeYValue + property.CellSpacingYValue) * -offset);
        }

        // RVA: 0x1E1319C
        public override Vector3 DistanceToCenteringPosition()
        {
            return new Vector3(0f, startTempDelta - GetAmountOfMovement(property.ShowIndex).y - tempDelta, 0f);
        }

        // RVA: 0x1E1321C
        public override bool CheckDeltaPrevVector(Vector3 vec)
        {
            return vec.y < 0f;
        }

        // RVA: 0x1E13228
        public override bool CheckDeltaNextVector(Vector3 vec)
        {
            return vec.y > 0f;
        }

        // RVA: 0x1E13234
        public override Vector3 GetValidDeltaPrev(Vector3 delta)
        {
            float limit = startTempDelta;
            if (delta.y + tempDelta < limit)
                return new Vector3(delta.x, limit - tempDelta, delta.z);
            return delta;
        }

        // RVA: 0x1E13288
        public override Vector3 GetValidDeltaNext(Vector3 delta)
        {
            float limit = startTempDelta - GetAmountOfMovement(property.CellCount - 1).y;
            if (delta.y + tempDelta > limit)
                return new Vector3(delta.x, limit - tempDelta, delta.z);
            return delta;
        }

        // RVA: 0x1E1334C
        protected override Vector3 CalculateContentBasePosition(int cellCount)
        {
            Vector3 half = GetAmountOfMovement(1) / 2f;
            Vector3 position = new Vector3(0f, half.y, 0f);
            return (cellCount & 1) == 0 ? position : Vector3.zero;
        }

        // RVA: 0x1E13454
        protected override int ChangeOffsetIndexByCalcIndex(int calcIndex)
        {
            return -calcIndex;
        }

        // RVA: 0x1E11BB8
        public CarouselViewVertical()
        {
        }
    }
}
