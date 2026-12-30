using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public class ScrollSelectViewInputProxy : ScrollSelectViewInputProxyBase
    {
        protected static readonly float DefaultTolerance; // 0x0

        [UnityEngine.SerializeField] protected float tolerance;         // 0x2C
        protected Vector3 pressPosition;   // 0x30
        protected bool movedOutOfTolerance; // 0x3C

        // RVA: 0x19106B0
        public override void OnInitializePotentialDrag(PointerEventData eventData)
        {
            base.OnInitializePotentialDrag(eventData);
            pressPosition = GetWorldPoint(eventData);
        }

        // RVA: 0x19108E4
        public override void OnDrag(PointerEventData eventData)
        {
            base.OnDrag(eventData);
            if (eventData == null) return;
            if (eventData.pointerId != PressedPointerId) return;
            if (movedOutOfTolerance) return;

            movedOutOfTolerance = !IsValidPosition(eventData.pressPosition, eventData.position);
        }

        // RVA: 0x1910B10
        public override void OnEndDrag(PointerEventData eventData)
        {
            if (eventData == null) return;

            if (eventData.pointerId == PressedPointerId)
            {
                base.OnEndDrag(eventData);
                if (movedOutOfTolerance)
                {
                    ScrollSelectView.AdjustPositionIfNeeded();
                }
                else
                {
                    pressPosition = GetWorldPoint(eventData);
                    ScrollSelectView.ChangeSelectCellOrAdjust(pressPosition);
                }
                return;
            }

            pressPosition = GetWorldPoint(eventData);
            ScrollSelectView.ChangeSelectCellOrAdjust(pressPosition);
        }

        // RVA: 0x19107F0
        protected Vector3 GetWorldPoint(PointerEventData eventData)
        {
            if (eventData.pointerPress == null) return Vector3.zero;

            var rect = eventData.pointerPress.transform as RectTransform;
            RectTransformUtility.ScreenPointToWorldPointInRectangle(
                rect, eventData.position, eventData.pressEventCamera, out var world);
            return world;
        }

        // RVA: 0x1910A2C
        protected bool IsValidPosition(Vector3 p1, Vector3 p2)
            => (p1 - p2).sqrMagnitude < tolerance * tolerance;

        // RVA: 0x1910C78
        protected override void OnPressReleased()
        {
            base.OnPressReleased();
            ScrollSelectView.ChangeSelectCellOrAdjust(pressPosition);
        }

        // RVA: 0x1910D34
        public ScrollSelectViewInputProxy()
        {
            tolerance = DefaultTolerance;
            pressPosition = Vector3.zero;
        }

        // RVA: 0x1910E7C
        static ScrollSelectViewInputProxy()
        {
            DefaultTolerance = 3f;
        }
    }
}
