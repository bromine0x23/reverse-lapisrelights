using UnityEngine;

namespace Jigbox.Components
{
    public class VariableListHorizontal : VariableListBase
    {
        private static readonly Vector2 cellAnchorMin; // 0x0
        private static readonly Vector2 cellAnchorMax; // 0x8

        // RVA: 0x1CA4930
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

        // RVA: 0x1CA4A38
        public override float ContentPreferredSize => Model.TotalSize() + Padding.Left + Padding.Right;

        // RVA: 0x1CA4A8C
        protected override float SimplifyScrollPosition => ScrollPosition.x;

        // RVA: 0x1CA4A98
        protected override Vector2 ContentFitSizeDelta
            => new Vector2(System.Math.Max(0f, ContentPreferredSize - SimplifyViewportSize), 0f);

        // RVA: 0x1CA4B7C
        protected override float SimplifyViewportSize => Viewport.rect.width;

        // RVA: 0x1CA4BC0
        protected override float SimplifyContentSize => Content.rect.width;

        // RVA: 0x1CA4C04
        protected override float PaddingFront => Padding.Left;

        // RVA: 0x1CA4C10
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

        // RVA: 0x1CA4DD4
        protected override float SimplifyCellPosition(int index) => CellPosition(index).x;

        // RVA: 0x1CA4DE4
        protected override void InitializeCellTransform(VariableListCell instance)
        {
            RectTransform rect = instance.RectTransform;
            Vector2 sizeDelta = rect.sizeDelta;
            InitializeCellTransform(rect, new Vector2(sizeDelta.x, -(Padding.Top + Padding.Bottom)));
        }

        // RVA: 0x1CA4E60
        protected override void UpdateCellTransform(VariableListCell instance)
        {
            int index = instance.Index;
            Vector2 position = CellPosition(index);
            RectTransform rect = instance.RectTransform;
            VariableListCellInfo cell = Model.Get(index);
            SetCellTransform(rect, position,
                new Vector2(cell.Size, -(Padding.Top + Padding.Bottom)));
        }

        // RVA: 0x1CA4F2C
        protected override void RelegateToOutOfContent()
        {
            foreach (var pool in CellPools.Values)
            {
                foreach (var cell in pool.Free)
                {
                    SetCellTransform(cell.RectTransform, new Vector2(-SimplifyViewportSize, 0f), Vector2.zero);
                }
            }
        }

        // RVA: 0x1CA5218
        protected override void InitializeCellTransform(RectTransform rectTrans, Vector2 sizeDelta)
        {
            rectTrans.anchorMin = cellAnchorMin;
            rectTrans.anchorMax = cellAnchorMax;
            base.InitializeCellTransform(rectTrans, sizeDelta);
        }

        // RVA: 0x1CA52CC
        protected override Vector3 CalculateJumpPositionByRate(float rate, float offsetSize = 0f)
        {
            float content = Content.rect.width;
            float pivot = Content.pivot.x;
            float viewport = Viewport.rect.width;
            float t = Mathf.Clamp01(rate);
            float size = content - viewport;
            float value = offsetSize - (content * t - viewport * 0.5f);
            float min = -((1f - pivot) * size);
            float max = -(pivot * size);
            Vector2 origin = ScrollOriginPoint;
            return (Vector3)new Vector2(Mathf.Clamp(value, min, max), origin.y);
        }

        // RVA: 0x1CA5474
        protected override void UpdateScrollingEnabled()
        {
            var scroll = ScrollRect;
            if (scroll != null) scroll.enabled = IsValidScroll;
        }

        // RVA: 0x1CA54B8
        public override Vector2 CellPosition(int index)
        {
            if (Model.Count() == 0) return Vector2.zero;

            VariableListCellInfo first = Model.Get(0);
            float position = first.Size * cellPivot.x + Padding.Left;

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
                                + previous.Size * (1f - cellPivot.x)
                                + cell.Size * cellPivot.x;
                    i++;
                    if (i > index) break;
                }
            }

            float y = (1f - cellPivot.y) * Padding.Bottom - cellPivot.y * Padding.Top;
            return new Vector2(position, y);
        }

        // RVA: 0x1CA570C
        public VariableListHorizontal() { }

        // RVA: 0x1CA5770
        static VariableListHorizontal()
        {
            cellAnchorMin = Vector2.zero;
            cellAnchorMax = new Vector2(0f, 1f);
        }
    }
}
