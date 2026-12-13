using UnityEngine;

namespace Jigbox.Components
{
    public class VariableListVertical : VariableListBase
    {
        private static readonly Vector2 cellAnchorMin; // 0x0
        private static readonly Vector2 cellAnchorMax; // 0x8

        // RVA: 0x1CA5808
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

        // RVA: 0x1CA5910
        public override float ContentPreferredSize => Model.TotalSize() + Padding.Top + Padding.Bottom;

        // RVA: 0x1CA5964
        protected override float SimplifyScrollPosition => ScrollPosition.y;

        // RVA: 0x1CA5984
        protected override Vector2 ContentFitSizeDelta
        {
            get
            {
                float value = ContentPreferredSize - SimplifyViewportSize;
                return new Vector2(0f, Mathf.Clamp(value, 0f, value));
            }
        }

        // RVA: 0x1CA5A70
        protected override float SimplifyViewportSize => Viewport.rect.height;

        // RVA: 0x1CA5AB4
        protected override float SimplifyContentSize => Content.rect.height;

        // RVA: 0x1CA5AF8
        protected override float PaddingFront => Padding.Top;

        // RVA: 0x1CA5B04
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

        // RVA: 0x1CA5CD8
        protected override float SimplifyCellPosition(int index) => -CellPosition(index).y;

        // RVA: 0x1CA5CFC
        protected override void InitializeCellTransform(VariableListCell instance)
        {
            RectTransform rect = instance.RectTransform;
            Vector2 sizeDelta = rect.sizeDelta;
            InitializeCellTransform(rect, new Vector2(-(Padding.Left + Padding.Right), sizeDelta.y));
        }

        // RVA: 0x1CA5D84
        protected override void UpdateCellTransform(VariableListCell instance)
        {
            int index = instance.Index;
            Vector2 position = CellPosition(index);
            RectTransform rect = instance.RectTransform;
            VariableListCellInfo cell = Model.Get(index);
            SetCellTransform(rect, position,
                new Vector2(-(Padding.Left + Padding.Right), cell.Size));
        }

        // RVA: 0x1CA5E58
        protected override void RelegateToOutOfContent()
        {
            foreach (var pool in CellPools.Values)
            {
                foreach (var cell in pool.Free)
                {
                    SetCellTransform(cell.RectTransform, new Vector2(0f, SimplifyViewportSize), Vector2.zero);
                }
            }
        }

        // RVA: 0x1CA6144
        protected override void InitializeCellTransform(RectTransform rectTrans, Vector2 sizeDelta)
        {
            rectTrans.anchorMin = cellAnchorMin;
            rectTrans.anchorMax = cellAnchorMax;
            base.InitializeCellTransform(rectTrans, sizeDelta);
        }

        // RVA: 0x1CA61F8
        protected override Vector3 CalculateJumpPositionByRate(float rate, float offsetSize = 0f)
        {
            float content = Content.rect.height;
            float pivot = Content.pivot.y;
            float viewport = Viewport.rect.height;
            float t = Mathf.Clamp01(rate);
            float size = content - viewport;
            float value = content * t - viewport * 0.5f - offsetSize;
            float min = (1f - pivot) * size;
            float max = pivot * size;
            Vector2 origin = ScrollOriginPoint;
            return (Vector3)new Vector2(origin.x, Mathf.Clamp(value, min, max));
        }

        // RVA: 0x1CA63A8
        protected override void UpdateScrollingEnabled()
        {
            var scroll = ScrollRect;
            if (scroll != null) scroll.enabled = IsValidScroll;
        }

        // RVA: 0x1CA63EC
        public override Vector2 CellPosition(int index)
        {
            if (Model.Count() == 0) return Vector2.zero;

            VariableListCellInfo first = Model.Get(0);
            float position = first.Size * (1f - cellPivot.y) + Padding.Top;

            if (index >= 1)
            {
                int i = 1;
                float spacing = first.SpacingBack;
                while (true)
                {
                    VariableListCellInfo cell = Model.Get(i);
                    spacing = Mathf.Max(spacing, cell.SpacingFront);
                    VariableListCellInfo previous = Model.Get(i - 1);
                    position += spacing
                                + previous.Size * (1f - cellPivot.y)
                                + cell.Size * cellPivot.y;
                    i++;
                    if (i > index) break;
                }
            }

            float x = (1f - cellPivot.x) * Padding.Left - cellPivot.x * Padding.Right;
            return new Vector2(x, -position);
        }

        // RVA: 0x1CA6678
        public VariableListVertical() { }

        // RVA: 0x1CA66DC
        static VariableListVertical()
        {
            cellAnchorMin = new Vector2(0f, 1f);
            cellAnchorMax = new Vector2(1f, 1f);
        }
    }
}
