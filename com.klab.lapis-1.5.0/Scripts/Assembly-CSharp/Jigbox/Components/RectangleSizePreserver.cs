using UnityEngine;

namespace Jigbox.Components
{
    public class RectangleSizePreserver : MonoBehaviour
    {
        public enum FixedType
        {
            None = 0,
            FixMin = 1,
            FixMax = 2,
        }

        [UnityEngine.SerializeField] private bool isUpdate;              // 0x18
        [UnityEngine.SerializeField] protected FixedType fixWidth;       // 0x1C
        [UnityEngine.SerializeField] protected FixedType fixHeight;      // 0x20
        [UnityEngine.SerializeField] protected Vector2 fixedSize;        // 0x24
        [UnityEngine.SerializeField] protected Vector2 baseSizeDelta;    // 0x2C
        protected RectTransform rectTransform; // 0x38

        // RVA: 0x1C1A5D8
        public RectTransform RectTransform
        {
            get
            {
                if (rectTransform == null) rectTransform = transform as RectTransform;
                return rectTransform;
            }
        }

        // RVA: 0x1C1A684
        public Vector2 Size
        {
            get
            {
                var rect = RectTransform;
                return rect == null ? Vector2.zero : rect.rect.size;
            }
            // RVA: 0x1C1A6C8
            set
            {
                var rect = RectTransform;
                if (rect == null) return;

                Vector2 current = rect.rect.size;
                if (current == value) return;

                Vector2 delta = value - current;
                Vector2 sizeDelta = rect.sizeDelta;
                rect.sizeDelta = sizeDelta + delta;

                Vector2 pivot = rect.pivot;
                Vector3 position = rect.localPosition;
                rect.localPosition = new Vector3(
                    position.x + delta.x * (pivot.x - 0.5f),
                    position.y + delta.y * (pivot.y - 0.5f),
                    position.z);
            }
        }

        // RVA: 0x1C1A960
        protected bool IsFixWidth => fixWidth != FixedType.None;

        // RVA: 0x1C1A970
        protected bool IsFixHeight => fixHeight != FixedType.None;

        // RVA: 0x1C1A980
        public void UpdateSize()
        {
            Vector2 size = Size;

            if (fixWidth == FixedType.None)
            {
                var rect = RectTransform;
                if (rect == null) return;
                size.x = baseSizeDelta.x + rect.rect.width - rect.sizeDelta.x;
            }
            else if (fixWidth == FixedType.FixMin)
            {
                if (Size.x < fixedSize.x) size.x = fixedSize.x;
            }
            else
            {
                if (Size.x > fixedSize.x) size.x = fixedSize.x;
            }

            if (fixHeight == FixedType.None)
            {
                var rect = RectTransform;
                if (rect == null) return;
                size.y = baseSizeDelta.y + rect.rect.height - rect.sizeDelta.y;
            }
            else if (fixHeight == FixedType.FixMin)
            {
                if (Size.y < fixedSize.y) size.y = fixedSize.y;
            }
            else
            {
                if (Size.y > fixedSize.y) size.y = fixedSize.y;
            }

            Size = size;
        }

        // RVA: 0x1C1AAE8
        protected virtual void OnEnable()
        {
            if (fixedSize.x == 0f && fixedSize.y == 0f) fixedSize = Size;

            var rect = RectTransform;
            if (rect != null)
            {
                if (fixWidth == FixedType.None && baseSizeDelta.x != rect.sizeDelta.x)
                    baseSizeDelta.x = rect.sizeDelta.x;
                if (fixHeight == FixedType.None && baseSizeDelta.y != rect.sizeDelta.y)
                    baseSizeDelta.y = rect.sizeDelta.y;
            }

            UpdateSize();
        }

        // RVA: 0x1C1ABB8
        protected virtual void Update()
        {
            if (isUpdate) UpdateSize();
        }

        // RVA: 0x1C1ABC8
        public RectangleSizePreserver()
        {
            isUpdate = true;
        }
    }
}
