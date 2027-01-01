using UnityEngine;

namespace Jigbox.Components
{
    public static class BalloonBasePositionUtil
    {
        // RVA: 0x22AC060
        public static Vector2 GetBasePositionByLayout(RectTransform baseRectTransform, BalloonLayout balloonLayout)
        {
            Vector2 position = baseRectTransform.position;
            Vector3 scale = baseRectTransform.lossyScale;
            Vector2 pivot = baseRectTransform.pivot;
            Vector2 lossyScaleSize = Vector2.Scale(baseRectTransform.rect.size, scale);
            Vector2 offset;
            switch (balloonLayout)
            {
                case BalloonLayout.Top:
                    offset = GetOffsetTopLayout(pivot, lossyScaleSize);
                    break;
                case BalloonLayout.Bottom:
                    offset = GetOffsetBottomLayout(pivot, lossyScaleSize);
                    break;
                case BalloonLayout.Right:
                    offset = GetOffsetRightLayout(pivot, lossyScaleSize);
                    break;
                case BalloonLayout.Left:
                    offset = GetOffsetLeftLayout(pivot, lossyScaleSize);
                    break;
                case BalloonLayout.Overlay:
                    offset = GetOffsetOverlayLayout(pivot, lossyScaleSize);
                    break;
                default:
                    offset = Vector2.zero;
                    break;
            }
            return position + offset;
        }

        // RVA: 0x22AC294
        public static Vector2 GetOffsetTopLayout(Vector2 pivot, Vector2 lossyScaleSize)
            => new Vector2((0.5f - pivot.x) * lossyScaleSize.x, (1f - pivot.y) * lossyScaleSize.y);

        // RVA: 0x22AC338
        public static Vector2 GetOffsetBottomLayout(Vector2 pivot, Vector2 lossyScaleSize)
            => new Vector2((0.5f - pivot.x) * lossyScaleSize.x, -pivot.y * lossyScaleSize.y);

        // RVA: 0x22AC3CC
        public static Vector2 GetOffsetRightLayout(Vector2 pivot, Vector2 lossyScaleSize)
            => new Vector2((1f - pivot.x) * lossyScaleSize.x, (0.5f - pivot.y) * lossyScaleSize.y);

        // RVA: 0x22AC468
        public static Vector2 GetOffsetLeftLayout(Vector2 pivot, Vector2 lossyScaleSize)
            => new Vector2(-pivot.x * lossyScaleSize.x, (0.5f - pivot.y) * lossyScaleSize.y);

        // RVA: 0x22AC4FC
        public static Vector2 GetOffsetOverlayLayout(Vector2 pivot, Vector2 lossyScaleSize)
            => new Vector2((0.5f - pivot.x) * lossyScaleSize.x, (0.5f - pivot.y) * lossyScaleSize.y);
    }
}
