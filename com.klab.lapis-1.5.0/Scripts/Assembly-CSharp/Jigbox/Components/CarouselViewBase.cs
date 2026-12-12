using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public abstract class CarouselViewBase
    {
        protected int offsetIndex; // 0x10
        protected CarouselViewProperty property; // 0x18
        protected Vector3 contentBasePos; // 0x20
        protected float tempDelta; // 0x2C
        protected float startTempDelta; // 0x30

        // RVA: 0x1E11D70
        public virtual Vector3 ContentLocalPosition => property.ContentLocalPosition;

        public virtual Vector3 ContentBasePosition
        {
            // RVA: 0x1E11D90
            get => contentBasePos;
            // RVA: 0x1E11D9C
            protected set
            {
                contentBasePos = value;
                if (property.Layout != null)
                    property.Layout.transform.localPosition = contentBasePos;
            }
        }

        // RVA: 0x1E11E98
        public virtual void Initialize(CarouselViewProperty property)
        {
            this.property = property;
            offsetIndex = 0;
            tempDelta = startTempDelta = 0f;
            ContentBasePosition = CalculateContentBasePosition(property.CellCount);
        }

        public abstract Vector3 CalculateNewContentLocalPosition();
        public abstract Vector3 GetAmountOfMovement(int offset);

        // RVA: 0x1E11F00
        public virtual float GetHalfCellSize(Vector2 size)
        {
            float value = GetValueByAxis(size);
            return value != 0f ? value * 0.5f : value;
        }

        // RVA: 0x1E11F2C
        public virtual float GetValueByAxis(Vector2 vec)
        {
            return property.Axis == GridLayoutGroup.Axis.Horizontal ? vec.x : vec.y;
        }

        public abstract void InitNoLoopViewData();
        public abstract int MoveContentByDelta(Vector3 delta);
        public abstract Vector3 DistanceToCenteringPosition();
        public abstract bool CheckDeltaPrevVector(Vector3 vec);
        public abstract bool CheckDeltaNextVector(Vector3 vec);
        public abstract Vector3 GetValidDeltaPrev(Vector3 delta);
        public abstract Vector3 GetValidDeltaNext(Vector3 delta);

        // RVA: 0x1E11F6C
        public virtual Vector3 GetContentMoveAmountByOffsetIndex(int offset)
        {
            return DistanceToCenteringPosition() - GetAmountOfMovement(offset);
        }

        protected abstract Vector3 CalculateContentBasePosition(int cellCount);

        // RVA: 0x1E1204C
        protected CarouselViewBase() { }
    }
}
