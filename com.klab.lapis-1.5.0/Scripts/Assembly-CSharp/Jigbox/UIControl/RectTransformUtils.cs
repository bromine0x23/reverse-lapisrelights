// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.UIControl.RectTransformUtils
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;

namespace Jigbox.UIControl
{
    public static class RectTransformUtils
    {
        public enum AnchorPoint
        {
            TopLeft = 0,
            TopCenter = 1,
            TopRight = 2,
            CenterLeft = 3,
            Center = 4,
            CenterRight = 5,
            BottomLeft = 6,
            BottomCenter = 7,
            BottomRight = 8,
            Top = 9,
            VerticalCenter = 10,
            HorizontalCenter = 11,
            Bottom = 12,
            Left = 13,
            Right = 14,
            StretchVertical = 15,
            StretchHorizontal = 16,
            StretchFull = 17,
        }

        // RVA: 0x1ED21B0
        public static void SetPosition(RectTransform transform, Vector2 position, bool adjustPosition = true)
        {
            if (adjustPosition)
            {
                Vector2 pivot = transform.pivot;
                Rect rect = transform.rect;
                Vector3 scale = transform.localScale;
                position.x += (pivot.x - 0.5f) * rect.width * scale.x;

                pivot = transform.pivot;
                rect = transform.rect;
                scale = transform.localScale;
                position.y += (pivot.y - 0.5f) * rect.height * scale.y;
            }

            transform.localPosition = position;
        }

        // RVA: 0x1ED2318
        public static void SetSize(RectTransform transform, Vector2 size, bool adjustPosition = true)
        {
            size.x = Mathf.Max(size.x, 0f);
            size.y = Mathf.Max(size.y, 0f);

            Rect rect = transform.rect;
            Vector2 sizeDelta = transform.sizeDelta;
            Vector2 newSizeDelta = new Vector2(
                size.x - (rect.width - sizeDelta.x),
                size.y - (rect.height - sizeDelta.y));

            if (transform.sizeDelta == newSizeDelta)
            {
                return;
            }

            Vector2 oldSizeDelta = transform.sizeDelta;
            transform.sizeDelta = newSizeDelta;

            if (!adjustPosition)
            {
                return;
            }

            Vector3 localPosition = transform.localPosition;
            Vector2 delta = oldSizeDelta - newSizeDelta;

            Vector2 pivot = transform.pivot;
            localPosition.x -= delta.x * (pivot.x - 0.5f);

            pivot = transform.pivot;
            localPosition.y -= delta.y * (pivot.y - 0.5f);

            transform.localPosition = localPosition;
        }

        // RVA: 0x1ED2544
        public static void SetAnchor(RectTransform transform, Vector2 anchorMin, Vector2 anchorMax)
        {
            float minX = Mathf.Clamp(anchorMin.x, 0f, anchorMax.x);
            float minY = Mathf.Clamp(anchorMin.y, 0f, anchorMax.y);
            float maxX = Mathf.Clamp(anchorMax.x, minX, 1f);
            float maxY = Mathf.Clamp(anchorMax.y, minY, 1f);

            if (transform.anchorMin == new Vector2(minX, minY) &&
                transform.anchorMax == new Vector2(maxX, maxY))
            {
                return;
            }

            Vector2 oldAnchorMin = transform.anchorMin;
            Vector2 oldAnchorMax = transform.anchorMax;
            Vector2 oldSizeDelta = transform.sizeDelta;

            transform.anchorMin = new Vector2(minX, minY);
            transform.anchorMax = new Vector2(maxX, maxY);

            RectTransform parent = transform.parent as RectTransform;
            if (parent == null)
            {
                return;
            }

            Rect parentRect = parent.rect;
            float deltaMinX = (oldAnchorMin.x - minX) * parentRect.width;
            float deltaMaxX = (oldAnchorMax.x - maxX) * parentRect.width;
            float deltaMinY = (oldAnchorMin.y - minY) * parentRect.height;
            float deltaMaxY = (oldAnchorMax.y - maxY) * parentRect.height;

            Vector3 localPosition = transform.localPosition;
            float positionX = localPosition.x + (deltaMinX + deltaMaxX) * 0.5f;
            float positionY = localPosition.y + (deltaMinY + deltaMaxY) * 0.5f;

            Vector2 newSizeDelta = new Vector2(
                oldSizeDelta.x + (deltaMaxX - deltaMinX),
                oldSizeDelta.y + (deltaMaxY - deltaMinY));
            transform.sizeDelta = newSizeDelta;

            Vector2 sizeDeltaDiff = oldSizeDelta - newSizeDelta;
            Vector2 pivot = transform.pivot;
            transform.localPosition = new Vector3(
                positionX - sizeDeltaDiff.x * (pivot.x - 0.5f),
                positionY - sizeDeltaDiff.y * (pivot.y - 0.5f),
                localPosition.z);
        }

        // RVA: 0x1ED2930
        public static void SetAnchor(RectTransform transform, AnchorPoint anchorPoint)
        {
            Vector2 anchorMin = new Vector2(0.5f, 0.5f);
            Vector2 anchorMax = new Vector2(0.5f, 0.5f);

            switch (anchorPoint)
            {
                case AnchorPoint.TopLeft:          anchorMin = new Vector2(0f, 1f);   anchorMax = new Vector2(0f, 1f);   break;
                case AnchorPoint.TopCenter:        anchorMin = new Vector2(0.5f, 1f); anchorMax = new Vector2(0.5f, 1f); break;
                case AnchorPoint.TopRight:         anchorMin = new Vector2(1f, 1f);   anchorMax = new Vector2(1f, 1f);   break;
                case AnchorPoint.CenterLeft:       anchorMin = new Vector2(0f, 0.5f); anchorMax = new Vector2(0f, 0.5f); break;
                case AnchorPoint.Center:           anchorMin = new Vector2(0.5f, 0.5f); anchorMax = new Vector2(0.5f, 0.5f); break;
                case AnchorPoint.CenterRight:      anchorMin = new Vector2(1f, 0.5f); anchorMax = new Vector2(1f, 0.5f); break;
                case AnchorPoint.BottomLeft:       anchorMin = new Vector2(0f, 0f);   anchorMax = new Vector2(0f, 0f);   break;
                case AnchorPoint.BottomCenter:     anchorMin = new Vector2(0.5f, 0f); anchorMax = new Vector2(0.5f, 0f); break;
                case AnchorPoint.BottomRight:      anchorMin = new Vector2(1f, 0f);   anchorMax = new Vector2(1f, 0f);   break;
                case AnchorPoint.Top:              anchorMin = new Vector2(transform.anchorMin.x, 1f); anchorMax = new Vector2(transform.anchorMax.x, 1f); break;
                case AnchorPoint.VerticalCenter:   anchorMin = new Vector2(transform.anchorMin.x, 0.5f); anchorMax = new Vector2(transform.anchorMax.x, 0.5f); break;
                case AnchorPoint.HorizontalCenter: anchorMin = new Vector2(0.5f, transform.anchorMin.y); anchorMax = new Vector2(0.5f, transform.anchorMax.y); break;
                case AnchorPoint.Bottom:           anchorMin = new Vector2(transform.anchorMin.x, 0f); anchorMax = new Vector2(transform.anchorMax.x, 0f); break;
                case AnchorPoint.Left:             anchorMin = new Vector2(0f, transform.anchorMin.y); anchorMax = new Vector2(0f, transform.anchorMax.y); break;
                case AnchorPoint.Right:            anchorMin = new Vector2(1f, transform.anchorMin.y); anchorMax = new Vector2(1f, transform.anchorMax.y); break;
                case AnchorPoint.StretchVertical:  anchorMin = new Vector2(transform.anchorMin.x, 0f); anchorMax = new Vector2(transform.anchorMax.x, 1f); break;
                case AnchorPoint.StretchHorizontal: anchorMin = new Vector2(0f, transform.anchorMin.y); anchorMax = new Vector2(1f, transform.anchorMax.y); break;
                case AnchorPoint.StretchFull:      anchorMin = new Vector2(0f, 0f);   anchorMax = new Vector2(1f, 1f);   break;
            }

            SetAnchor(transform, anchorMin, anchorMax);
        }

        // RVA: 0x1ED2C4C
        public static void SetPivot(RectTransform transform, Vector2 pivot, bool adjustPosition = true)
        {
            if (transform.pivot == pivot)
            {
                return;
            }

            Vector2 oldPivot = transform.pivot;
            transform.pivot = pivot;

            Vector3 localPosition = transform.localPosition;

            if (adjustPosition)
            {
                Rect rect = transform.rect;
                Vector3 scale = transform.localScale;
                localPosition.x += (pivot.x - oldPivot.x) * rect.width * scale.x;

                rect = transform.rect;
                scale = transform.localScale;
                localPosition.y += (pivot.y - oldPivot.y) * rect.height * scale.y;

                transform.localPosition = localPosition;
            }

            Vector2 newPivot = transform.pivot;
            Vector2 pivotDiff = oldPivot - newPivot;

            Rect currentRect = transform.rect;
            Vector2 sizeDelta = transform.sizeDelta;
            localPosition.x += pivotDiff.x * (currentRect.width - sizeDelta.x);

            currentRect = transform.rect;
            sizeDelta = transform.sizeDelta;
            localPosition.y += pivotDiff.y * (currentRect.height - sizeDelta.y);

            transform.localPosition = localPosition;
        }

        // RVA: 0x1ED2ED8
        public static Bounds GetBounds(RectTransform transform)
        {
            Rect rect = transform.rect;
            Vector2 size = rect.size;

            Vector3 lossyScale = transform.lossyScale;
            float width = size.x * lossyScale.x;
            float height = size.y * lossyScale.y;

            Vector3 position = transform.position;
            Vector2 pivot = transform.pivot;

            Vector3 min = new Vector3(
                position.x - width * pivot.x,
                position.y - height * pivot.y,
                position.z);

            Vector2 pivotMax = transform.pivot;
            Vector3 max = new Vector3(
                position.x + width * (1f - pivotMax.x),
                position.y + height * (1f - pivotMax.y),
                position.z);

            Bounds bounds = new Bounds();
            bounds.min = min;
            bounds.max = max;
            return bounds;
        }
    }
}
