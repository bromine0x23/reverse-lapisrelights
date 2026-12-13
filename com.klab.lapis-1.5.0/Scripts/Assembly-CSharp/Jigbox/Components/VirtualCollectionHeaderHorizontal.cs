using UnityEngine;

namespace Jigbox.Components
{
    public class VirtualCollectionHeaderHorizontal : VirtualCollectionHeader
    {
        // RVA: 0x1CA7538
        protected override Vector2 AnchorMin => Vector2.zero;
        // RVA: 0x1CA756C
        protected override Vector2 AnchorMax => new Vector2(0f, 1f);

        // RVA: 0x1CA75A0
        protected override void UpdateOffset(Padding padding)
        {
            RectTransform.offsetMin = new Vector2(padding.Left, padding.Bottom);
            RectTransform.offsetMax = new Vector2(RectTransform.rect.width + padding.Left, -padding.Top);
        }

        // RVA: 0x1CA7690
        public override float GetViewSize(Padding padding)
            => RectTransform.rect.width + padding.Left + padding.Right;

        // RVA: 0x1CA76F4
        public VirtualCollectionHeaderHorizontal() { }
    }
}
