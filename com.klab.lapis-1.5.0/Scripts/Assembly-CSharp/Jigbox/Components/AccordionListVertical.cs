using UnityEngine;

namespace Jigbox.Components
{
    public class AccordionListVertical : AccordionListBase
    {
        private static readonly Vector2 cellAnchorMin; // 0x0
        private static readonly Vector2 cellAnchorMax; // 0x8
        private readonly AccordionListCellInfoModelVertical model; // 0xD8

        // RVA: 0x22A9600
        protected override AccordionListCellInfoModel Model => model;

        // RVA: 0x22A9608
        public override float ContentPositionRate
        {
            get
            {
                float scroll = SimplifyScrollPosition;
                float viewport = Viewport.rect.height;
                float content = Content.rect.height;
                return Mathf.Clamp01((scroll + viewport * 0.5f) / content);
            }
        }

        // RVA: 0x22A9718
        public override float ContentPreferredSize
        {
            get
            {
                if (Model.CellInfos.Count == 0) return Padding.Top + Padding.Bottom;
                var last = Model.CellInfos[Model.CellInfos.Count - 1];
                return Mathf.Abs(Model.CellBackPosition(last, false).y) + Padding.Bottom;
            }
        }

        // RVA: 0x22A9838
        protected override float SimplifyScrollPosition => ScrollPosition.y;
        // RVA: 0x22A985C
        protected override Vector2 ContentFitSizeDelta => new Vector2(0f, ContentPreferredSize);
        // RVA: 0x22A98A0
        protected override float SimplifyViewportSize => Viewport.rect.height;
        // RVA: 0x22A98E8
        protected override float SimplifyContentSize => Content.rect.height;
        // RVA: 0x22A9930
        protected override float PaddingFront => Padding.Top;

        // RVA: 0x22A993C
        protected override Vector2 ScrollOriginPoint
        {
            get
            {
                var parent = Content.parent as RectTransform;
                Rect contentRect = Content.rect;
                Rect parentRect = parent.rect;
                Vector2 contentPivot = Content.pivot;
                Vector2 parentPivot = parent.pivot;
                return new Vector2(contentRect.width * contentPivot.x - parentRect.width * parentPivot.x,
                    -(contentRect.height * (1f - contentPivot.y) - parentRect.height * (1f - parentPivot.y)));
            }
        }

        // RVA: 0x22A9B28
        protected override float ExpandClippingAreaSize
        {
            get
            {
                Vector2 clipSize = ClippingArea.sizeDelta;
                float viewport = Viewport.rect.height;
                float position = ClippingArea.anchoredPosition.y + Content.anchoredPosition.y;
                return Mathf.Min(clipSize.y, viewport + position);
            }
        }

        // RVA: 0x22A9C4C
        protected override float CollapseClippingAreaSize
        {
            get
            {
                Vector2 clipSize = ClippingArea.sizeDelta;
                float viewport = Viewport.rect.height;
                float position = ClippingArea.anchoredPosition.y + Content.anchoredPosition.y;
                return Mathf.Min(clipSize.y, viewport + position);
            }
        }

        // RVA: 0x22A9D70
        protected override float CollapseSize => ClippingArea.sizeDelta.y;

        // RVA: 0x22A9DA0
        protected override float SimplifyCellPosition(int index)
        {
            var info = Model.CellInfos[index];
            return -info.CellPosition.y;
        }

        // RVA: 0x22A9E54
        protected override void UpdateCellTransformInCalculateSize(AccordionListCellBase instance)
        {
            var rect = instance.RectTransform;
            var info = Model.FindCellInfo(instance.NodeId, instance.CellType);
            Vector2 size = rect.sizeDelta;
            float horizontal = info.SpacingLeft + info.SpacingRight + Padding.Left + Padding.Right;
            SetCellTransform(rect, new Vector2(-horizontal, size.y));
        }

        // RVA: 0x22A9F84
        protected override void UpdateCellTransform(AccordionListCellBase instance, AccordionListCellInfo cellInfo)
        {
            Vector2 position = cellInfo.CellPosition;
            float horizontal = cellInfo.SpacingLeft + cellInfo.SpacingRight + Padding.Left + Padding.Right;
            SetCellTransform(instance.RectTransform, position, new Vector2(-horizontal, cellInfo.Size));
        }

        // RVA: 0x22AA088
        protected override void RelegateToOutOfContent(AccordionListCellBase instance, float viewportSize)
            => SetCellTransform(instance.RectTransform, new Vector2(0f, -viewportSize), Vector2.zero);

        // RVA: 0x22AA10C
        protected override void SetCellTransform(RectTransform rectTrans, Vector2 sizeDelta)
        {
            rectTrans.anchorMin = cellAnchorMin;
            rectTrans.anchorMax = cellAnchorMax;
            base.SetCellTransform(rectTrans, sizeDelta);
        }

        // RVA: 0x22AA1D4
        protected override void SetCellTransform(RectTransform rectTrans, Vector2 pos, Vector2 sizeDelta)
        {
            rectTrans.anchorMin = cellAnchorMin;
            rectTrans.anchorMax = cellAnchorMax;
            base.SetCellTransform(rectTrans, pos, sizeDelta);
        }

        // RVA: 0x22AA2B4
        // 反汇编：value = size * t - viewport * 0.5 - offsetSize，
        // Clamp 边界为 (1-pivot)*(size-viewport) 与 pivot*(size-viewport)（不取负），
        // 结果以 ScrollOriginPoint.x 为 x、夹取值为 y 组成 Vector2 再转 Vector3。
        protected override Vector3 CalculateJumpPositionByRate(float rate, float offsetSize = 0f)
        {
            Vector2 origin = ScrollOriginPoint;
            float pivot = Content.pivot.y;
            float viewport = Viewport.rect.height;
            float content = Content.rect.height;
            float size = Mathf.Max(viewport, content);
            float t = Mathf.Clamp01(rate);
            float value = size * t - viewport * 0.5f - offsetSize;
            float min = (1f - pivot) * size - (1f - pivot) * viewport;
            float max = pivot * size - pivot * viewport;
            return (Vector3)new Vector2(origin.x, Mathf.Clamp(value, min, max));
        }

        // RVA: 0x22AA484
        protected override void UpdateScrollingEnabled()
        {
            var scroll = ScrollRect;
            if (scroll != null) scroll.enabled = IsValidScroll;
        }

        // RVA: 0x22AA4D0
        protected override void UpdateContentAnchoredPosition(float scrollPosition)
            => Content.anchoredPosition = new Vector2(0f, scrollPosition);

        // RVA: 0x22AA538
        protected override float UpdateScrollPositionByCollapse(Vector2 firstPosition, Vector2 lastPosition,
            float simplifyScrollPosition)
        {
            var rect = new Rect(-firstPosition, -(lastPosition - firstPosition));
            return rect.y < simplifyScrollPosition
                ? Mathf.Max(0f, simplifyScrollPosition - rect.height)
                : simplifyScrollPosition;
        }

        // RVA: 0x22AA684
        public AccordionListVertical()
        {
            model = new AccordionListCellInfoModelVertical();
        }

        // RVA: 0x22AA708
        static AccordionListVertical()
        {
            cellAnchorMin = Vector2.zero;
            cellAnchorMax = new Vector2(1f, 0f);
        }
    }
}
