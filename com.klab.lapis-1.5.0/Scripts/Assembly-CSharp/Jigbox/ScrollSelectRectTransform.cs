using Jigbox.Components;
using UnityEngine;

namespace Jigbox
{
    public class ScrollSelectRectTransform : IndexedRectTransform
    {
        protected static readonly int InvalidIndex = -999; // 0x0

        // RVA: 0x180EFC4 / 0x180EFCC
        public int PositionIndex { get; set; }                // 0x20
        protected bool isSelected;                           // 0x24
        protected IScrollSelectCell scrollSelectCell;        // 0x28

        // RVA: 0x180F0B4
        public ScrollSelectRectTransform(int i, RectTransform t) : base(i, t)
        {
            PositionIndex = i;
            if (RectTransform != null)
            {
                scrollSelectCell = RectTransform.GetComponent<IScrollSelectCell>();
            }
        }

        // RVA: 0x180EFD4 / 0x180EFDC
        public bool IsSelected
        {
            get => isSelected;
            set
            {
                isSelected = value;
                if (scrollSelectCell != null) scrollSelectCell.IsSelected = value;
            }
        }

        // RVA: 0x180F19C
        public void UpdateScrollSelectCellIndex()
        {
            if (scrollSelectCell != null) scrollSelectCell.CellIndex = Index;
        }

        // RVA: 0x180F260
        static ScrollSelectRectTransform() { }
    }
}
