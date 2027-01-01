using UnityEngine;

namespace Jigbox.Components
{
    public static class BalloonCalculateLayoutLogic
    {
        // RVA: 0x22AC594
        private static Vector2 CalculateLeftTopPositionWithPivot(Vector2 position, Vector2 size,
            Vector2 lossyScale, Vector2 pivot)
        {
            float width = size.x * lossyScale.x;
            float height = size.y * lossyScale.y;
            return new Vector2(position.x - width * pivot.x, position.y + height * (1f - pivot.y));
        }

        // RVA: 0x22AC5E0
        private static Vector2 CalculateRightBottomPositionWithPivot(Vector2 position, Vector2 size,
            Vector2 lossyScale, Vector2 pivot)
        {
            float width = size.x * lossyScale.x;
            float height = size.y * lossyScale.y;
            return new Vector2(position.x + width * (1f - pivot.x), position.y - height * pivot.y);
        }

        // RVA: 0x22AC62C
        public static bool IsValidAutoLayoutAreaSize(Vector2 necessarySize, Vector2 autoLayoutAreaSize)
            => necessarySize.x <= autoLayoutAreaSize.x && necessarySize.y <= autoLayoutAreaSize.y;

        // RVA: 0x22AC644
        public static Vector2 CalculateAutoLayoutOffset(Vector2 currentPosition, IBalloonLayoutProperty property)
        {
            Vector2 contentLeftTop = CalculateLeftTopPositionWithPivot(currentPosition,
                property.ContentSize, property.ContentLossyScale, property.ContentPivot);
            Vector2 contentRightBottom = CalculateRightBottomPositionWithPivot(currentPosition,
                property.ContentSize, property.ContentLossyScale, property.ContentPivot);
            Vector2 areaLeftTop = CalculateLeftTopPositionWithPivot(property.AutoLayoutAreaPosition,
                property.AutoLayoutAreaSize, property.AutoLayoutAreaLossyScale, property.AutoLayoutAreaPivot);
            Vector2 areaRightBottom = CalculateRightBottomPositionWithPivot(property.AutoLayoutAreaPosition,
                property.AutoLayoutAreaSize, property.AutoLayoutAreaLossyScale, property.AutoLayoutAreaPivot);

            float x = 0f;
            float y = 0f;
            if (contentLeftTop.x < areaLeftTop.x) x = areaLeftTop.x - contentLeftTop.x;
            if (contentRightBottom.x > areaRightBottom.x) x = areaRightBottom.x - contentRightBottom.x;
            if (contentLeftTop.y > areaLeftTop.y) y = areaLeftTop.y - contentLeftTop.y;
            if (contentRightBottom.y < areaRightBottom.y) y = areaRightBottom.y - contentRightBottom.y;
            return new Vector2(x, y);
        }

        // RVA: 0x22ACD98
        public static Vector2 CalculateLayout(IBalloonLayoutProperty property)
        {
            Vector2 result;
            switch (property.BalloonLayout)
            {
                case BalloonLayout.Top:
                    result = CalculateLayoutTop(property);
                    break;
                case BalloonLayout.Bottom:
                    result = CalculateLayoutBottom(property);
                    break;
                case BalloonLayout.Right:
                    result = CalculateLayoutRight(property);
                    break;
                case BalloonLayout.Left:
                    result = CalculateLayoutLeft(property);
                    break;
                case BalloonLayout.Overlay:
                    result = CalculateLayoutOverlay(property);
                    break;
                default:
                    result = Vector2.zero;
                    break;
            }
            return property.BasePosition + result;
        }

        // RVA: 0x22ACF88
        public static Vector2 CalculateLayoutTop(IBalloonLayoutProperty property)
        {
            Vector2 size = Vector2.Scale(property.ContentSize, property.ContentLossyScale);
            float x = size.x * (property.ContentPivot.x - 0.5f + property.BalloonLayoutPositionRate);
            float y = size.y * property.ContentPivot.y + property.Spacing * property.ContentLossyScale.y;
            return new Vector2(x, y);
        }

        // RVA: 0x22AD324
        public static Vector2 CalculateLayoutBottom(IBalloonLayoutProperty property)
        {
            Vector2 size = Vector2.Scale(property.ContentSize, property.ContentLossyScale);
            float x = size.x * (property.ContentPivot.x - 0.5f + property.BalloonLayoutPositionRate);
            float y = -(size.y * (1f - property.ContentPivot.y) + property.Spacing * property.ContentLossyScale.y);
            return new Vector2(x, y);
        }

        // RVA: 0x22AD6C8
        public static Vector2 CalculateLayoutRight(IBalloonLayoutProperty property)
        {
            Vector2 size = Vector2.Scale(property.ContentSize, property.ContentLossyScale);
            float x = size.x * property.ContentPivot.x + property.Spacing * property.ContentLossyScale.x;
            float y = size.y * (property.ContentPivot.y - 0.5f + property.BalloonLayoutPositionRate);
            return new Vector2(x, y);
        }

        // RVA: 0x22ADA60
        public static Vector2 CalculateLayoutLeft(IBalloonLayoutProperty property)
        {
            Vector2 size = Vector2.Scale(property.ContentSize, property.ContentLossyScale);
            float x = -(size.x * (1f - property.ContentPivot.x) + property.Spacing * property.ContentLossyScale.x);
            float y = size.y * (property.ContentPivot.y - 0.5f + property.BalloonLayoutPositionRate);
            return new Vector2(x, y);
        }

        // RVA: 0x22ADE00
        public static Vector2 CalculateLayoutOverlay(IBalloonLayoutProperty property)
        {
            Vector2 size = Vector2.Scale(property.ContentSize, property.ContentLossyScale);
            return new Vector2(size.x * (property.ContentPivot.x - 0.5f),
                size.y * (property.ContentPivot.y - 0.5f));
        }
    }
}
