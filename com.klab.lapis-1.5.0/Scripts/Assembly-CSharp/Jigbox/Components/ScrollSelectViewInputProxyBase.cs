using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public class ScrollSelectViewInputProxyBase : MonoBehaviour, IInitializePotentialDragHandler,
        IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        protected static readonly int InvalidPointerId = -999; // 0x0

        protected ScrollSelectViewBase ScrollSelectView;       // 0x18
        protected int PressedPointerId;                        // 0x20
        protected int PrevPressedPointerId;                    // 0x24
        // RVA: 0x1910ED0 / 0x1910ED8
        public bool IsDragging { get; protected set; }          // 0x28

        // RVA: 0x19106F8
        protected bool IsValidPointerId => PressedPointerId == InvalidPointerId;

        // RVA: 0x1910EE4
        public virtual void Init(ScrollSelectViewBase scrollSelectView)
        {
            ScrollSelectView = scrollSelectView;
        }

        // RVA: 0x1910770
        public virtual void OnInitializePotentialDrag(PointerEventData eventData)
        {
            if (IsValidPointerId) return;
            ScrollSelectView.StopAdjustTransition();
            ScrollSelectView.SlideContent();
            SetNewPointerId(eventData.pointerId);
        }

        // RVA: 0x1910EEC
        public virtual void OnBeginDrag(PointerEventData eventData)
        {
            if (eventData == null) return;
            if (eventData.pointerId != PressedPointerId) return;
            SetNewPointerId(eventData.pointerId);
        }

        // RVA: 0x19109E4
        public virtual void OnDrag(PointerEventData eventData)
        {
            if (IsDragging) return;
            if (eventData == null || eventData.pointerId != PrevPressedPointerId) return;
            IsDragging = true;
            SetNewPointerId(eventData.pointerId);
        }

        // RVA: 0x1910BAC
        public virtual void OnEndDrag(PointerEventData eventData)
        {
            if (eventData == null) return;
            if (eventData.pointerId != PressedPointerId) return;

            ScrollSelectView.SlideContent();
            SetNewPointerId(InvalidPointerId);
        }

        // RVA: 0x1910F18
        public virtual void Refresh() => SetNewPointerId(InvalidPointerId);

        // RVA: 0x1910F98
        protected virtual void SetNewPointerId(int newId)
        {
            PrevPressedPointerId = PressedPointerId;
            PressedPointerId = newId;
        }

        // RVA: 0x1910CB8
        protected virtual void OnPressReleased() => ScrollSelectView.AdjustPositionIfNeeded();

        // RVA: 0x1910FA4
        protected virtual void LateUpdate()
        {
            if (IsValidPointerId) return;

            var touches = Input.touches;
            for (int i = 0; i < touches.Length; i++)
            {
                if (touches[i].fingerId == PressedPointerId) return;
            }
            OnPressReleased();
        }

        // RVA: 0x1910DF8
        public ScrollSelectViewInputProxyBase()
        {
            PressedPointerId = InvalidPointerId;
            PrevPressedPointerId = InvalidPointerId;
        }

        // RVA: 0x1911090
        static ScrollSelectViewInputProxyBase() { }
    }
}
