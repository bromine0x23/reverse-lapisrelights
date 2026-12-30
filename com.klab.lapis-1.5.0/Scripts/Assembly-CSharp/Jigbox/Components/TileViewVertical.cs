using Jigbox.Collection;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class TileViewVertical : TileViewBase
    {
        [UnityEngine.SerializeField] private TileModelVertical tile; // 0x98

        // RVA: 0x1923C88
        protected override ITilingLayout Model => tile;

        // RVA: 0x1923C90
        protected override Vector2 HeaderFooterSize
            => headerFooter == null ? Vector2.zero : new Vector2(0f, headerFooter.Size);

        // RVA: 0x1923D78
        protected override Vector2 HeaderSize
            => headerFooter == null ? Vector2.zero : new Vector2(0f, headerFooter.HeaderSize);

        // RVA: 0x1923E5C
        public override float ScrollRate
        {
            get
            {
                var content = Content;
                if (content == null) return 0f;
                return Mathf.Clamp01(content.localPosition.y * content.pivot.y / content.rect.height);
            }
        }

        // RVA: 0x1923F6C
        public override float ContentPositionRate
        {
            get
            {
                var content = Content;
                var viewport = Viewport;
                if (content == null || viewport == null) return 0f;
                return Mathf.Clamp01((content.localPosition.y + viewport.rect.height * 0.5f)
                                     / content.rect.height);
            }
        }

        // RVA: 0x1924098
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
                    -(content.rect.height * (1f - content.pivot.y)
                      - parent.rect.height * (1f - parent.pivot.y)));
            }
        }

        // RVA: 0x19242A8 / 0x19242F8
        public override int VirtualCellCount
        {
            get => base.VirtualCellCount;
            set => base.VirtualCellCount = value;
        }

        // RVA: 0x1924358
        public override Vector2 ContentFitSizeDelta
            => new Vector2(0f, base.ContentFitSizeDelta.y);

        // RVA: 0x1924370
        public override float RateByIndex(int index)
        {
            float position = Model.CellPosition(index).y;
            float header = headerFooter == null ? 0f : headerFooter.HeaderSize;
            return (position + header) / Content.rect.height;
        }

        // RVA: 0x19244E8
        protected override ScrollRect GetScrollRect()
        {
            var scroll = base.GetScrollRect();
            if (scroll != null) scroll.vertical = true;
            return scroll;
        }

        // RVA: 0x192454C
        public override void JumpByRate(float rate)
        {
            if (headerFooter != null)
                rate = ((Content.rect.height - headerFooter.Size) * rate + headerFooter.HeaderSize) / Content.rect.height;
            JumpByRate(rate, false);
        }

        // RVA: 0x19246B4
        protected override void JumpByRate(float rate, bool withHeaderFooter)
        {
            if (Content.rect.height <= Viewport.rect.height) return;
            ScrollRect.StopMovement();
            Content.localPosition = CalculateJumpPositionByRate(rate, withHeaderFooter);
        }

        // RVA: 0x19247D4
        protected virtual Vector3 CalculateJumpPositionByRate(float rate, bool withHeaderFooter)
        {
            float height = Content.rect.height;
            float pivot = Content.pivot.y;
            float viewport = Viewport.rect.height;
            rate = Mathf.Clamp01(rate);
            float min = height * (1f - pivot) - (1f - pivot) * viewport;
            float max = height * pivot - pivot * viewport;
            if (headerFooter != null && !withHeaderFooter)
            {
                min += headerFooter.HeaderSize;
                max -= headerFooter.FooterSize;
            }
            return new Vector2(ScrollOriginPoint.x, Mathf.Clamp(height * rate - viewport * 0.5f, min, max));
        }

        // RVA: 0x1924A3C
        protected override void UpdateScrollingEnabled()
        {
            ScrollRect.vertical = IsValidScroll;
        }

        // RVA: 0x1924A90
        public TileViewVertical()
        {
            tile = new TileModelVertical();
        }
    }
}
