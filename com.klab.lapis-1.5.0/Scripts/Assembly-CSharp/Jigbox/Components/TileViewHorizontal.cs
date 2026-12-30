using Jigbox.Collection;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class TileViewHorizontal : TileViewBase
    {
        [UnityEngine.SerializeField] private TileModelHorizontal tile; // 0x98

        // RVA: 0x1922DFC
        protected override ITilingLayout Model => tile;

        // RVA: 0x1922E04
        protected override Vector2 HeaderFooterSize
            => headerFooter == null ? Vector2.zero : new Vector2(headerFooter.Size, 0f);

        // RVA: 0x1922EE8
        protected override Vector2 HeaderSize
            => headerFooter == null ? Vector2.zero : new Vector2(headerFooter.HeaderSize, 0f);

        // RVA: 0x1922FC8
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

        // RVA: 0x19231C8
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

        // RVA: 0x19232E0
        public override float ContentPositionRate
        {
            get
            {
                var content = Content;
                var viewport = Viewport;
                if (content == null || viewport == null) return 0f;
                float x = content.localPosition.x;
                return Mathf.Clamp01((viewport.rect.width * 0.5f - x) / content.rect.width);
            }
        }

        // RVA: 0x192340C / 0x192345C
        public override int VirtualCellCount
        {
            get => base.VirtualCellCount;
            set => base.VirtualCellCount = value;
        }

        // RVA: 0x19234BC
        public override Vector2 ContentFitSizeDelta
            => new Vector2(base.ContentFitSizeDelta.x, 0f);

        // RVA: 0x19234D4
        protected override ScrollRect GetScrollRect()
        {
            var scroll = base.GetScrollRect();
            if (scroll != null) scroll.horizontal = true;
            return scroll;
        }

        // RVA: 0x1923538
        public override float RateByIndex(int index)
        {
            float position = Model.CellPosition(index).x;
            float header = headerFooter == null ? 0f : headerFooter.HeaderSize;
            return Mathf.Clamp01((position + header) / Content.rect.width);
        }

        // RVA: 0x19236DC
        public override void JumpByRate(float rate)
        {
            if (headerFooter != null)
                rate = ((Content.rect.width - headerFooter.Size) * rate + headerFooter.HeaderSize) / Content.rect.width;
            JumpByRate(rate, false);
        }

        // RVA: 0x1923844
        protected override void JumpByRate(float rate, bool withHeaderFooter)
        {
            if (Content.rect.width <= Viewport.rect.width) return;
            ScrollRect.StopMovement();
            Content.localPosition = CalculateJumpPositionByRate(rate, withHeaderFooter);
        }

        // RVA: 0x1923964
        protected virtual Vector3 CalculateJumpPositionByRate(float rate, bool withHeaderFooter)
        {
            float width = Content.rect.width;
            float pivot = Content.pivot.x;
            float viewport = Viewport.rect.width;
            rate = Mathf.Clamp01(rate);
            float max = -(width * pivot - pivot * viewport);
            float footer = -0f;
            if (headerFooter != null && !withHeaderFooter)
            {
                footer = headerFooter.FooterSize;
                max -= headerFooter.HeaderSize;
            }
            float min = footer - (width * (1f - pivot) - (1f - pivot) * viewport);
            float x = Mathf.Clamp(-(width * rate - viewport * 0.5f), min, max);
            return new Vector2(x, ScrollOriginPoint.y);
        }

        // RVA: 0x1923BD4
        protected override void UpdateScrollingEnabled()
        {
            ScrollRect.horizontal = IsValidScroll;
        }

        // RVA: 0x1923C28
        public TileViewHorizontal()
        {
            tile = new TileModelHorizontal();
        }
    }
}
