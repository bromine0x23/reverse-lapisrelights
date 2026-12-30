using System;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class ScrollSelectViewVertical : ScrollSelectViewBase
    {
        protected static readonly Vector2 CellAnchorMin; // 0x0
        protected static readonly Vector2 CellAnchorMax; // 0x8
        [UnityEngine.SerializeField] private ScrollSelectModelVertical model = new ScrollSelectModelVertical(); // 0xC0

        // RVA: 0x1911980
        protected override IScrollSelectLayout Model => model;

        // RVA: 0x1911988
        public override Vector2 ContentFitSizeDelta
            => new Vector2(0f, System.Math.Max(0f, Model.ContentPreferredSize - Viewport.rect.height));

        // RVA: 0x1911AEC
        protected override float Velocity => ScrollRect.velocity.y;

        // RVA: 0x1911B18 / 0x1911B44
        protected override Scrollbar ScrollBar
        {
            get => ScrollRect.verticalScrollbar;
            set => ScrollRect.verticalScrollbar = value;
        }

        // RVA: 0x1911B84
        public override Vector2 CellPosition(int index)
        {
            float pivotOffset = Content.rect.height * (1f - Content.pivot.y);
            float position = Model.CellPosition(index) + Model.GetOffsetScrollPosition()
                + Model.GetOffsetForShiftToCenter() + Model.GetSelectedSpacingOffset(index);
            float x = Padding.Left * (1f - CellPivot.x) - Padding.Right * CellPivot.x;
            return new Vector2(x, pivotOffset - position);
        }

        // RVA: 0x1911EF4
        protected override void UpdateCellTransform(IndexedRectTransform cell)
        {
            var selectCell = cell as ScrollSelectRectTransform;
            Vector2 position = CellPosition(selectCell.PositionIndex);
            Vector2 size = new Vector2(-(Padding.Left + Padding.Right), CellSize);
            cell.SetCellTransform(position, size, CellPivot, CellAnchorMin, CellAnchorMax);
        }

        // RVA: 0x191207C
        protected override void UpdateScrollingEnabled() => ScrollRect.vertical = true;

        // RVA: 0x19120AC
        protected override void CorrectScrollPosition()
        {
            if (Math.Abs(ScrollOriginPoint.y - ScrollPosition.y) > Viewport.rect.size.y) SlideContent();
        }

        // RVA: 0x19121A4
        protected override Vector3 CalculateChangeSelectCellDistance(int indexOffset)
        {
            Vector3 distance = Vector3.zero;
            distance.y = Model.CellInterval * indexOffset + Model.SelectedCellDelta;
            return distance;
        }

        // RVA: 0x191234C
        public ScrollSelectViewVertical() { }

        // RVA: 0x19123D4
        static ScrollSelectViewVertical()
        {
            CellAnchorMin = new Vector2(0f, 1f);
            CellAnchorMax = new Vector2(1f, 1f);
        }
    }
}
