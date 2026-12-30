using System;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class ScrollSelectViewHorizontal : ScrollSelectViewBase
    {
        protected static readonly Vector2 CellAnchorMin; // 0x0
        protected static readonly Vector2 CellAnchorMax; // 0x8
        [UnityEngine.SerializeField] private ScrollSelectModelHorizontal model = new ScrollSelectModelHorizontal(); // 0xC0

        // RVA: 0x190FC14
        protected override IScrollSelectLayout Model => model;

        // RVA: 0x190FC1C
        public override Vector2 ContentFitSizeDelta
            => new Vector2(System.Math.Max(0f, Model.ContentPreferredSize - Viewport.rect.width), 0f);

        // RVA: 0x190FD7C
        protected override float Velocity => ScrollRect.velocity.x;

        // RVA: 0x190FDA8 / 0x190FDD4
        protected override Scrollbar ScrollBar
        {
            get => ScrollRect.horizontalScrollbar;
            set => ScrollRect.horizontalScrollbar = value;
        }

        // RVA: 0x190FE14
        public override Vector2 CellPosition(int index)
        {
            float pivotOffset = Content.rect.width * Content.pivot.x;
            float position = Model.CellPosition(index) + Model.GetOffsetScrollPosition()
                + Model.GetOffsetForShiftToCenter() + Model.GetSelectedSpacingOffset(index);
            float y = Padding.Bottom * (1f - CellPivot.y) - Padding.Top * CellPivot.y;
            return new Vector2(position - pivotOffset, y);
        }

        // RVA: 0x1910184
        protected override void UpdateCellTransform(IndexedRectTransform cell)
        {
            var selectCell = cell as ScrollSelectRectTransform;
            Vector2 position = CellPosition(selectCell.PositionIndex);
            Vector2 size = new Vector2(CellSize, -(Padding.Top + Padding.Bottom));
            cell.SetCellTransform(position, size, CellPivot, CellAnchorMin, CellAnchorMax);
        }

        // RVA: 0x1910314
        protected override void UpdateScrollingEnabled() => ScrollRect.horizontal = true;

        // RVA: 0x1910344
        protected override void CorrectScrollPosition()
        {
            if (Math.Abs(ScrollOriginPoint.x + ScrollPosition.x) > Viewport.rect.size.x) SlideContent();
        }

        // RVA: 0x1910440
        protected override Vector3 CalculateChangeSelectCellDistance(int indexOffset)
        {
            Vector3 distance = Vector3.zero;
            distance.x = -((CellSize + Spacing) * indexOffset + Model.SelectedCellDelta);
            return distance;
        }

        // RVA: 0x1910590
        public ScrollSelectViewHorizontal() { }

        // RVA: 0x1910618
        static ScrollSelectViewHorizontal()
        {
            CellAnchorMin = new Vector2(0f, 0f);
            CellAnchorMax = new Vector2(0f, 1f);
        }
    }
}
