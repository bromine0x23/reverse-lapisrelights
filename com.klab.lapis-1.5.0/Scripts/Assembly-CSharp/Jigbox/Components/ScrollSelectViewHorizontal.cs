using System;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class ScrollSelectViewHorizontal : ScrollSelectViewBase
    {
        protected static readonly Vector2 CellAnchorMin; // 0x0
        protected static readonly Vector2 CellAnchorMax; // 0x8
        private ScrollSelectModelHorizontal model = new ScrollSelectModelHorizontal(); // 0xC0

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
        // [推断] 以 IDA 调用序列还原，几何项未逐一验证
        public override Vector2 CellPosition(int index)
        {
            Vector2 origin = Model.ScrollOriginPoint;
            float position = Model.CellPosition(index);
            return new Vector2(position - origin.x, origin.y + Padding.Bottom);
        }

        // RVA: 0x1910184
        // [推断] 以 IDA 调用序列还原，尺寸项未逐一验证
        protected override void UpdateCellTransform(IndexedRectTransform cell)
        {
            if (!(cell is ScrollSelectRectTransform selectCell)) return;

            Vector2 position = CellPosition(selectCell.PositionIndex);
            Vector2 size = new Vector2(CellSize, -(Padding.Top + Padding.Bottom));
            cell.SetCellTransform(position, size, CellPivot, CellAnchorMin, CellAnchorMax);
        }

        // RVA: 0x1910314
        protected override void UpdateScrollingEnabled() => ScrollRect.horizontal = true;

        // RVA: 0x1910344
        // [推断] 以 IDA 调用序列还原
        protected override void CorrectScrollPosition()
        {
            if (ScrollOriginPoint.x + ScrollPosition.x > Viewport.rect.width) SlideContent();
        }

        // RVA: 0x1910440
        // [推断] 位移方向按轴与索引偏移还原
        protected override Vector3 CalculateChangeSelectCellDistance(int indexOffset)
            => new Vector3((CellSize + Spacing) * Model.SelectedCellDelta * indexOffset, 0f, 0f);

        // RVA: 0x1910590
        public ScrollSelectViewHorizontal() { }

        // RVA: 0x1910618
        static ScrollSelectViewHorizontal()
        {
            CellAnchorMin = Vector2.zero;
            CellAnchorMax = new Vector2(0f, 1f);
        }
    }
}
