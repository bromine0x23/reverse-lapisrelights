using Jigbox.Collection;
using UnityEngine;

namespace Jigbox.Components
{
    public class ListViewHorizontal : ListViewBase
    {
        private static readonly Vector2 cellAnchorMin; // 0x0
        private static readonly Vector2 cellAnchorMax; // 0x8
        private ListModelHorizontal model;             // 0x90

        // RVA: 0x1C0CF74
        protected override IListLayout Model => model;

        // RVA: 0x1C0CF7C
        protected override Vector2 HeaderFooterSize
            => headerFooter == null ? Vector2.zero : new Vector2(headerFooter.Size, 0f);

        // RVA: 0x1C0D060
        protected override Vector2 HeaderSize
            => headerFooter == null ? Vector2.zero : new Vector2(headerFooter.HeaderSize, 0f);

        // RVA: 0x1C0D140
        public override float ScrollRate
        {
            get
            {
                var content = Content;
                if (content == null) return 0f;
                float x = content.localPosition.x;
                float pivotX = content.pivot.x;
                float width = content.rect.width;
                return Mathf.Clamp01(x * (pivotX - 1f) / width);
            }
        }

        // RVA: 0x1C0D258
        public override float ContentPositionRate
        {
            get
            {
                var content = Content;
                var viewport = Viewport;
                if (content == null || viewport == null) return 0f;
                float x = content.localPosition.x;
                float viewportWidth = viewport.rect.width;
                float contentWidth = content.rect.width;
                return Mathf.Clamp01((viewportWidth * 0.5f - x) / contentWidth);
            }
        }

        // RVA: 0x1C0D384
        public override Vector2 ScrollOriginPoint
        {
            get
            {
                var content = Content;
                if (content == null) return Vector2.zero;
                var parent = content.parent as RectTransform;
                if (parent == null) return Vector2.zero;

                return new Vector2(
                    content.rect.width * content.pivot.x - parent.rect.width * parent.pivot.x,
                    content.rect.height * content.pivot.y - parent.rect.height * parent.pivot.y);
            }
        }

        // RVA: 0x1C0D584 / 0x1C0D5D4
        public override int VirtualCellCount
        {
            get => base.VirtualCellCount;
            set => base.VirtualCellCount = value;
        }

        // RVA: 0x1C0D634
        public override Vector2 ContentFitSizeDelta
        {
            get
            {
                if (Viewport == null) return Vector2.zero;
                float viewportWidth = Viewport.rect.width;
                float preferred = Model.ContentPreferredSize;
                if (headerFooter != null) preferred += headerFooter.Size;
                return new Vector2(Mathf.Max(0f, preferred - viewportWidth), 0f);
            }
        }

        // RVA: 0x1C0D7E8
        public override float RateByIndex(int index)
        {
            float position = Model.CellPosition(index);
            float header = headerFooter == null ? 0f : headerFooter.HeaderSize;
            float contentWidth = Content.rect.width;
            return Mathf.Clamp01((position + header) / contentWidth);
        }

        // RVA: 0x1C0D98C
        public override int CellIndex(Vector2 position)
        {
            var content = Content;
            float x = position.x + content.rect.width * content.pivot.x;
            return Model.CellIndex(x);
        }

        // RVA: 0x1C0DADC
        public override Vector2 CellPosition(int index)
        {
            float contentWidth = Content.rect.width;
            float pivotX = Content.pivot.x;
            float position = Model.CellPosition(index);
            if (headerFooter != null) position += headerFooter.HeaderSize;

            return new Vector2(
                position - contentWidth * pivotX,
                (1f - CellPivot.y) * Padding.Bottom - CellPivot.y * index);
        }

        // RVA: 0x1C0DCF4
        protected override void UpdateCellTransform(IndexedRectTransform cell)
        {
            if (cell == null) return;

            Vector2 position = CellPosition(cell.Index);
            var sizeDelta = new Vector2(CellSize, -(Padding.Top + Padding.Bottom));
            cell.SetCellTransform(position, sizeDelta, CellPivot, cellAnchorMin, cellAnchorMax);
        }

        // RVA: 0x1C0DE48
        public override void JumpByRate(float rate)
        {
            float contentWidth = Content.rect.width;
            float header = 0f;
            float size = 0f;
            if (headerFooter != null)
            {
                header = headerFooter.HeaderSize;
                size = headerFooter.Size;
            }
            float position = (contentWidth - size) * rate + header;
            JumpByRate(position / contentWidth, false);
        }

        // RVA: 0x1C0DFB0
        protected override void JumpByRate(float rate, bool withHeaderFooter)
        {
            if (Content.rect.width <= Viewport.rect.width + float.Epsilon) return;
            Content.localPosition = CalculateJumpPositionByRate(rate, withHeaderFooter);
        }

        // RVA: 0x1C0E0D0
        // [推断]
        protected virtual Vector3 CalculateJumpPositionByRate(float rate, bool withHeaderFooter)
        {
            float contentWidth = Content.rect.width;
            float viewportWidth = Viewport.rect.width;
            float header = 0f;
            float footer = 0f;
            if (withHeaderFooter && headerFooter != null)
            {
                header = headerFooter.HeaderSize;
                footer = headerFooter.FooterSize;
            }

            float x = -(rate * (contentWidth - header - footer)) + header;
            float y = Content.localPosition.y;
            return new Vector3(x, y, Content.localPosition.z);
        }

        // RVA: 0x1C0E340
        protected override void UpdateScrollingEnabled()
        {
            ScrollRect.horizontal = IsValidScroll;
        }

        // RVA: 0x1C0E394
        public ListViewHorizontal()
        {
            model = new ListModelHorizontal();
        }

        // RVA: 0x1C0E3F4
        static ListViewHorizontal()
        {
            cellAnchorMin = new Vector2(0f, 0f);
            cellAnchorMax = new Vector2(0f, 1f);
        }
    }
}
