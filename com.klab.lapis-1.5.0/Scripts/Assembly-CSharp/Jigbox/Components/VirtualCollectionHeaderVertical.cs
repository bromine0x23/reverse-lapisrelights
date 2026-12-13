using UnityEngine;

namespace Jigbox.Components
{
    public class VirtualCollectionHeaderVertical : VirtualCollectionHeader
    {
        // RVA: 0x1CA76FC
        protected override Vector2 AnchorMin => new Vector2(0f, 1f);
        // RVA: 0x1CA7730
        protected override Vector2 AnchorMax => new Vector2(1f, 1f);

        // RVA: 0x1CA7764
        protected override void UpdateOffset(Padding padding)
        {
            RectTransform.offsetMin = new Vector2(padding.Left, -(RectTransform.rect.height + padding.Top));
            RectTransform.offsetMax = new Vector2(-padding.Right, -padding.Top);
        }

        // RVA: 0x1CA7850
        public override float GetViewSize(Padding padding)
            => RectTransform.rect.height + padding.Top + padding.Bottom;

        // RVA: 0x1CA78B4
        public VirtualCollectionHeaderVertical() { }
    }
}
