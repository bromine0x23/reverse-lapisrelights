using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public class ScrollSelectViewScrollBarInputProxy : ScrollSelectViewInputProxyBase
    {
        // RVA: 0x19110E4
        public override void OnEndDrag(PointerEventData eventData)
        {
            if (eventData == null) return;
            if (eventData.pointerId != PressedPointerId) return;

            base.OnEndDrag(eventData);
            ScrollSelectView.AdjustPosition();
        }

        // RVA: 0x1911140
        protected override void OnPressReleased()
        {
            base.OnPressReleased();
            ScrollSelectView.AdjustPosition();
        }

        // RVA: 0x1911178
        public ScrollSelectViewScrollBarInputProxy() { }
    }
}
