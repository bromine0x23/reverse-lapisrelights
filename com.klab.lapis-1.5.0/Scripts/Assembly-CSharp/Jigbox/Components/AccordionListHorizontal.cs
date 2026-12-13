using UnityEngine;

namespace Jigbox.Components
{
    public class AccordionListHorizontal : AccordionListBase
    {
        private static readonly Vector2 cellAnchorMin; // 0x0
        private static readonly Vector2 cellAnchorMax; // 0x8
        private readonly AccordionListCellInfoModelHorizontal model; // 0xD8

        // RVA: 0x22A751C
        protected override AccordionListCellInfoModel Model => model;

        // RVA: 0x22A7524
        public override float ContentPositionRate
        {
            get
            {
                float scroll = SimplifyScrollPosition;
                float viewport = Viewport.rect.width;
                float content = Content.rect.width;
                return Mathf.Clamp01((scroll + viewport * 0.5f) / content);
            }
        }

        // RVA: 0x22A7634
        public override float ContentPreferredSize
        {
            get
            {
                if (Model.CellInfos.Count == 0) return Padding.Left + Padding.Right;
                var last = Model.CellInfos[Model.CellInfos.Count - 1];
                return Mathf.Abs(Model.CellBackPosition(last, false).x) + Padding.Right;
            }
        }

        // RVA: 0x22A7754
        protected override float SimplifyScrollPosition => ScrollPosition.x;
        // RVA: 0x22A7764
        protected override Vector2 ContentFitSizeDelta => new Vector2(ContentPreferredSize, 0f);
        // RVA: 0x22A77A4
        protected override float SimplifyViewportSize => Viewport.rect.width;
        // RVA: 0x22A77EC
        protected override float SimplifyContentSize => Content.rect.width;
        // RVA: 0x22A7834
        protected override float PaddingFront => Padding.Left;

        // RVA: 0x22A7840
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
                    contentRect.height * contentPivot.y - parentRect.height * parentPivot.y);
            }
        }

        // RVA: 0x22A7A1C
        protected override float ExpandClippingAreaSize
        {
            get
            {
                Vector2 clipSize = ClippingArea.sizeDelta;
                float viewport = Viewport.rect.width;
                float position = ClippingArea.anchoredPosition.x + Content.anchoredPosition.x;
                return Mathf.Min(clipSize.x, viewport - position);
            }
        }

        // RVA: 0x22A7B3C
        protected override float CollapseClippingAreaSize
        {
            get
            {
                Vector2 clipSize = ClippingArea.sizeDelta;
                float viewport = Viewport.rect.width;
                float position = ClippingArea.anchoredPosition.x + Content.anchoredPosition.x;
                return Mathf.Min(clipSize.x, viewport - position);
            }
        }

        // RVA: 0x22A7C5C
        protected override float CollapseSize => ClippingArea.sizeDelta.x;

        // RVA: 0x22A7C84
        protected override float SimplifyCellPosition(int index)
        {
            var info = Model.CellInfos[index];
            return info.CellPosition.x;
        }

        // RVA: 0x22A7D30
        protected override void UpdateCellTransformInCalculateSize(AccordionListCellBase instance)
        {
            var rect = instance.RectTransform;
            var info = Model.FindCellInfo(instance.NodeId, instance.CellType);
            Vector2 size = rect.sizeDelta;
            float vertical = info.SpacingTop + info.SpacingBottom + Padding.Top + Padding.Bottom;
            SetCellTransform(rect, new Vector2(size.x, -vertical));
        }

        // RVA: 0x22A7E6C
        protected override void UpdateCellTransform(AccordionListCellBase instance, AccordionListCellInfo cellInfo)
        {
            Vector2 position = cellInfo.CellPosition;
            float vertical = cellInfo.SpacingTop + cellInfo.SpacingBottom + Padding.Top + Padding.Bottom;
            SetCellTransform(instance.RectTransform, position, new Vector2(cellInfo.Size, -vertical));
        }

        // RVA: 0x22A7F70
        protected override void RelegateToOutOfContent(AccordionListCellBase instance, float viewportSize)
            => SetCellTransform(instance.RectTransform, new Vector2(-viewportSize, 0f), Vector2.zero);

        // RVA: 0x22A7FF4
        protected override void SetCellTransform(RectTransform rectTrans, Vector2 sizeDelta)
        {
            rectTrans.anchorMin = cellAnchorMin;
            rectTrans.anchorMax = cellAnchorMax;
            base.SetCellTransform(rectTrans, sizeDelta);
        }

        // RVA: 0x22A80BC
        protected override void SetCellTransform(RectTransform rectTrans, Vector2 pos, Vector2 sizeDelta)
        {
            rectTrans.anchorMin = cellAnchorMin;
            rectTrans.anchorMax = cellAnchorMax;
            base.SetCellTransform(rectTrans, pos, sizeDelta);
        }

        // RVA: 0x22A819C
        // 反汇编：value = offsetSize - (size * t - viewport * 0.5)，Clamp 边界取负，
        // 结果以夹取值为 x、ScrollOriginPoint.y 为 y 组成 Vector2 再转 Vector3。
        protected override Vector3 CalculateJumpPositionByRate(float rate, float offsetSize = 0f)
        {
            Vector2 origin = ScrollOriginPoint;
            float pivot = Content.pivot.x;
            float viewport = Viewport.rect.width;
            float content = Content.rect.width;
            float size = Mathf.Max(viewport, content);
            float t = Mathf.Clamp01(rate);
            float value = offsetSize - (size * t - viewport * 0.5f);
            float min = -((1f - pivot) * size - (1f - pivot) * viewport);
            float max = -(pivot * size - pivot * viewport);
            return (Vector3)new Vector2(Mathf.Clamp(value, min, max), origin.y);
        }

        // RVA: 0x22A8364
        protected override void UpdateScrollingEnabled()
        {
            var scroll = ScrollRect;
            if (scroll != null) scroll.enabled = IsValidScroll;
        }

        // RVA: 0x22A83B0
        protected override void UpdateContentAnchoredPosition(float scrollPosition)
            => Content.anchoredPosition = new Vector2(-scrollPosition, 0f);

        // RVA: 0x22A8418
        protected override float UpdateScrollPositionByCollapse(Vector2 firstPosition, Vector2 lastPosition,
            float simplifyScrollPosition)
        {
            var rect = new Rect(firstPosition, lastPosition - firstPosition);
            return rect.x < simplifyScrollPosition
                ? Mathf.Max(0f, simplifyScrollPosition - rect.width)
                : simplifyScrollPosition;
        }

        // RVA: 0x22A853C
        public AccordionListHorizontal()
        {
            model = new AccordionListCellInfoModelHorizontal();
        }

        // RVA: 0x22A85C0
        static AccordionListHorizontal()
        {
            cellAnchorMin = Vector2.zero;
            cellAnchorMax = new Vector2(0f, 1f);
        }
    }
}
