using Jigbox.Collection;
using UnityEngine;

namespace Jigbox.Components
{
    public class ListViewVertical : ListViewBase
    {
        private static readonly Vector2 cellAnchorMin; // 0x0
        private static readonly Vector2 cellAnchorMax; // 0x8
        private ListModelVertical model;               // 0x90

        // RVA: 0x1C0E48C
        protected override IListLayout Model => model;

        // RVA: 0x1C0E494
        protected override Vector2 HeaderFooterSize
            => headerFooter == null ? Vector2.zero : new Vector2(0f, headerFooter.Size);

        // RVA: 0x1C0E57C
        protected override Vector2 HeaderSize
            => headerFooter == null ? Vector2.zero : new Vector2(0f, headerFooter.HeaderSize);

        // RVA: 0x1C0E660
        public override float ScrollRate
        {
            get
            {
                var content = Content;
                if (content == null) return 0f;
                float y = content.localPosition.y;
                float pivotY = content.pivot.y;
                float height = content.rect.height;
                return Mathf.Clamp01(y * pivotY / height);
            }
        }

        // RVA: 0x1C0E770
        public override float ContentPositionRate
        {
            get
            {
                var content = Content;
                var viewport = Viewport;
                if (content == null || viewport == null) return 0f;
                float y = content.localPosition.y;
                float viewportHeight = viewport.rect.height;
                float contentHeight = content.rect.height;
                return Mathf.Clamp01((y + viewportHeight * 0.5f) / contentHeight);
            }
        }

        // RVA: 0x1C0E89C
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
                    content.rect.height * (1f - content.pivot.y)
                    - parent.rect.height * (1f - parent.pivot.y));
            }
        }

        // RVA: 0x1C0EAAC / 0x1C0EAFC
        public override int VirtualCellCount
        {
            get => base.VirtualCellCount;
            set => base.VirtualCellCount = value;
        }

        // RVA: 0x1C0EB5C
        public override Vector2 ContentFitSizeDelta
        {
            get
            {
                if (Viewport == null) return Vector2.zero;
                float viewportHeight = Viewport.rect.height;
                float preferred = Model.ContentPreferredSize;
                if (headerFooter != null) preferred += headerFooter.Size;
                return new Vector2(0f, Mathf.Max(0f, preferred - viewportHeight));
            }
        }

        // RVA: 0x1C0ED14
        public override float RateByIndex(int index)
        {
            float position = Model.CellPosition(index);
            float header = headerFooter == null ? 0f : headerFooter.HeaderSize;
            return (position + header) / Content.rect.height;
        }

        // RVA: 0x1C0EE8C
        public override int CellIndex(Vector2 position)
        {
            var content = Content;
            float y = content.rect.height * content.pivot.y - position.y;
            return Model.CellIndex(y);
        }

        // RVA: 0x1C0EFDC
        public override Vector2 CellPosition(int index)
        {
            float contentHeight = Content.rect.height;
            float pivotY = Content.pivot.y;
            float position = Model.CellPosition(index);
            if (headerFooter != null) position += headerFooter.HeaderSize;

            return new Vector2(
                (1f - CellPivot.x) * Padding.Left - CellPivot.x * Padding.Right,
                contentHeight * (1f - pivotY) - position);
        }

        // RVA: 0x1C0F1F8
        protected override void UpdateCellTransform(IndexedRectTransform cell)
        {
            if (cell == null) return;

            Vector2 position = CellPosition(cell.Index);
            var sizeDelta = new Vector2(-(Padding.Left + Padding.Right), CellSize);
            cell.SetCellTransform(position, sizeDelta, CellPivot, cellAnchorMin, cellAnchorMax);
        }

        // RVA: 0x1C0F344
        public override void JumpByRate(float rate)
        {
            float contentHeight = Content.rect.height;
            float header = 0f;
            float size = 0f;
            if (headerFooter != null)
            {
                header = headerFooter.HeaderSize;
                size = headerFooter.Size;
            }
            float position = (contentHeight - size) * rate + header;
            JumpByRate(position / contentHeight, false);
        }

        // RVA: 0x1C0F4AC
        protected override void JumpByRate(float rate, bool withHeaderFooter)
        {
            if (Content.rect.height <= Viewport.rect.height + float.Epsilon) return;
            Content.localPosition = CalculateJumpPositionByRate(rate, withHeaderFooter);
        }

        // RVA: 0x1C0F5CC
        // [推断]
        protected virtual Vector3 CalculateJumpPositionByRate(float rate, bool withHeaderFooter)
        {
            float contentHeight = Content.rect.height;
            float header = 0f;
            float footer = 0f;
            if (withHeaderFooter && headerFooter != null)
            {
                header = headerFooter.HeaderSize;
                footer = headerFooter.FooterSize;
            }

            float y = rate * (contentHeight - header - footer) - header;
            float x = Content.localPosition.x;
            return new Vector3(x, y, Content.localPosition.z);
        }

        // RVA: 0x1C0F834
        protected override void UpdateScrollingEnabled()
        {
            ScrollRect.vertical = IsValidScroll;
        }

        // RVA: 0x1C0F888
        public ListViewVertical()
        {
            model = new ListModelVertical();
        }

        // RVA: 0x1C0F8E8
        static ListViewVertical()
        {
            cellAnchorMin = new Vector2(0f, 1f);
            cellAnchorMax = new Vector2(1f, 1f);
        }
    }
}
