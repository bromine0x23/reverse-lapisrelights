using UnityEngine;

namespace Jigbox.Components
{
    public abstract class VirtualCollectionHeaderFooterObject : MonoBehaviour
    {
        protected RectTransform rectTrans;     // 0x18
        protected RectTransform parentContent; // 0x20

        protected abstract Vector2 AnchorMin { get; }
        protected abstract Vector2 AnchorMax { get; }

        // RVA: 0x1CA6BFC
        protected RectTransform RectTransform
        {
            get
            {
                if (rectTrans == null) rectTrans = GetComponent<RectTransform>();
                return rectTrans;
            }
        }

        // RVA: 0x1CA7418
        protected virtual void UpdateAnchor()
        {
            RectTransform.anchorMin = AnchorMin;
            RectTransform.anchorMax = AnchorMax;
        }

        // RVA: 0x1CA7488
        public virtual void SetParent(RectTransform parent, Padding padding)
        {
            parentContent = parent;
            RectTransform.SetParent(parent, false);
            UpdateTransform(padding);
        }

        // RVA: 0x1CA74E8
        public virtual void UpdateTransform(Padding padding)
        {
            UpdateAnchor();
            UpdateOffset(padding);
        }

        protected abstract void UpdateOffset(Padding padding);
        public abstract float GetViewSize(Padding padding);

        // RVA: 0x1CA6A94
        protected VirtualCollectionHeaderFooterObject() { }
    }
}
