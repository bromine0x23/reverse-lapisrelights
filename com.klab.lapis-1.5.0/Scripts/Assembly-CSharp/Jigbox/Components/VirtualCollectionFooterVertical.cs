using UnityEngine;

namespace Jigbox.Components
{
    public class VirtualCollectionFooterVertical : VirtualCollectionFooter
    {
        // RVA: 0x1CA6D50
        protected override Vector2 AnchorMin => Vector2.zero;
        // RVA: 0x1CA6D84
        protected override Vector2 AnchorMax => new Vector2(1f, 0f);

        // RVA: 0x1CA6DB8
        protected override void UpdateOffset(Padding padding)
        {
            RectTransform.offsetMin = new Vector2(padding.Left, padding.Bottom);
            RectTransform.offsetMax = new Vector2(-padding.Right, RectTransform.rect.height + padding.Bottom);
        }

        // RVA: 0x1CA6EA4
        public override float GetViewSize(Padding padding)
            => RectTransform.rect.height + padding.Top + padding.Bottom;

        // RVA: 0x1CA6F08
        public VirtualCollectionFooterVertical() { }
    }
}
