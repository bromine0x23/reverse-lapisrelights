using UnityEngine;

namespace Jigbox.Components
{
    public class VirtualCollectionFooterHorizontal : VirtualCollectionFooter
    {
        // RVA: 0x1CA6A9C
        protected override Vector2 AnchorMin => new Vector2(1f, 0f);
        // RVA: 0x1CA6AD0
        protected override Vector2 AnchorMax => new Vector2(1f, 1f);

        // RVA: 0x1CA6B04
        protected override void UpdateOffset(Padding padding)
        {
            RectTransform.offsetMin = new Vector2(-(RectTransform.rect.width + padding.Right), padding.Bottom);
            RectTransform.offsetMax = new Vector2(-padding.Right, -padding.Top);
        }

        // RVA: 0x1CA6C94
        public override float GetViewSize(Padding padding)
            => RectTransform.rect.width + padding.Left + padding.Right;

        // RVA: 0x1CA6CF8
        public VirtualCollectionFooterHorizontal() { }
    }
}
