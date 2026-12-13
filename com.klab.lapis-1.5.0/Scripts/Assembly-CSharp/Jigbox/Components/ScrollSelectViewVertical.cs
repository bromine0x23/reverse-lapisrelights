using System;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class ScrollSelectViewVertical : ScrollSelectViewBase
    {
        protected static readonly Vector2 CellAnchorMin; // 0x0
        protected static readonly Vector2 CellAnchorMax; // 0x8
        private ScrollSelectModelVertical model = new ScrollSelectModelVertical(); // 0xC0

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
        // [推断] 以 IDA 调用序列还原，几何项未逐一验证
        public override Vector2 CellPosition(int index)
        {
            Vector2 origin = Model.ScrollOriginPoint;
            float position = Model.CellPosition(index);
            return new Vector2(origin.x + Padding.Left, origin.y - position);
        }

        // RVA: 0x1911EF4
        // [推断] 以 IDA 调用序列还原，尺寸项未逐一验证
        protected override void UpdateCellTransform(IndexedRectTransform cell)
        {
            if (!(cell is ScrollSelectRectTransform selectCell)) return;

            Vector2 position = CellPosition(selectCell.PositionIndex);
            Vector2 size = new Vector2(-(Padding.Left + Padding.Right), CellSize);
            cell.SetCellTransform(position, size, CellPivot, CellAnchorMin, CellAnchorMax);
        }

        // RVA: 0x191207C
        protected override void UpdateScrollingEnabled() => ScrollRect.vertical = true;

        // RVA: 0x19120AC
        // [推断] 以 IDA 调用序列还原
        protected override void CorrectScrollPosition()
        {
            if (ScrollOriginPoint.y - ScrollPosition.y > Viewport.rect.height) SlideContent();
        }

        // RVA: 0x19121A4
        // [推断] 位移方向按轴与索引偏移还原
        protected override Vector3 CalculateChangeSelectCellDistance(int indexOffset)
            => new Vector3(0f, -(CellSize + Spacing) * Model.SelectedCellDelta * indexOffset, 0f);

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
