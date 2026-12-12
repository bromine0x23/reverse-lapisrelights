using UnityEngine;

namespace Jigbox.Components
{
    public class AccordionListCellInfo
    {
        public enum CellInfoStatus
        {
            Normal = 0,
            Insert = 1,
            Remove = 2,
            Update = 3
        }

        private int index;
        private readonly bool isVariable;
        private readonly AccordionListCellType cellType;
        private CellInfoStatus status;

        // RVA: 0x22A1444 / 0x22A144C
        public virtual int Index { get => index; set => index = value; }
        // RVA: 0x22A1454
        public virtual bool IsVariable => isVariable;
        // RVA: 0x22A145C
        public virtual AccordionListCellType CellType => cellType;
        // RVA: 0x22A1464 / 0x22A146C
        public virtual CellInfoStatus Status { get => status; set => status = value; }
        // RVA: 0x22A1474 / 0x22A147C
        public virtual AccordionListCellBase CellReference { get; set; }
        // RVA: 0x22A1484
        public virtual bool HasCellReference => CellReference != null;
        // RVA: 0x22A1508 / 0x22A1510
        public virtual Vector2 CellPosition { get; set; }

        private float size;
        private readonly int prefabHash;
        private readonly AccordionListCellBase cellPrefab;
        private readonly AccordionListNode node;
        private readonly float expandSpacingFront;
        private readonly float expandSpacingBack;
        private readonly float collapseSpacingFront;
        private readonly float collapseSpacingBack;
        private readonly Padding padding;
        private readonly Padding margin;

        // RVA: 0x22A1518 / 0x22A1520
        public virtual float Size { get => size; set => size = value; }
        // RVA: 0x22A1528
        public virtual int PrefabHash => prefabHash;
        // RVA: 0x22A1530
        public virtual AccordionListCellBase CellPrefab => cellPrefab;
        // RVA: 0x22A1538
        public virtual AccordionListNode Node => node;
        // RVA: 0x22A1540
        protected virtual float ExpandSpacingFront => expandSpacingFront;
        // RVA: 0x22A1548
        protected virtual float ExpandSpacingBack => expandSpacingBack;
        // RVA: 0x22A1550
        protected virtual float CollapseSpacingFront => collapseSpacingFront;
        // RVA: 0x22A1558
        protected virtual float CollapseSpacingBack => collapseSpacingBack;
        // RVA: 0x22A1560
        public virtual float CurrentSpacingFront => node.IsExpand ? ExpandSpacingFront : CollapseSpacingFront;
        // RVA: 0x22A15B8
        public virtual float CurrentSpacingBack => node.IsExpand ? ExpandSpacingBack : CollapseSpacingBack;
        // RVA: 0x22A1610
        public virtual Padding Padding => padding;
        // RVA: 0x22A161C
        protected virtual Padding Margin => margin;
        // RVA: 0x22A1628
        public virtual float SpacingLeft => Padding.Left + Margin.Left;
        // RVA: 0x22A1674
        public virtual float SpacingRight => Padding.Right + Margin.Right;
        // RVA: 0x22A16C4
        public virtual float SpacingTop => Padding.Top + Margin.Top;
        // RVA: 0x22A1714
        public virtual float SpacingBottom => Padding.Bottom + Margin.Bottom;

        // RVA: 0x22A1768
        public AccordionListCellInfo(AccordionListNode node, AccordionListCellType cellType,
            AccordionListCellBase cellPrefab, float size, bool isVariable, float expandSpacingFront,
            float expandSpacingBack, float collapseSpacingFront, float collapseSpacingBack,
            Padding padding, Padding margin)
        {
            this.node = node;
            this.cellType = cellType;
            this.cellPrefab = cellPrefab;
            this.size = size;
            this.isVariable = isVariable;
            this.expandSpacingFront = expandSpacingFront;
            this.expandSpacingBack = expandSpacingBack;
            this.collapseSpacingFront = collapseSpacingFront;
            this.collapseSpacingBack = collapseSpacingBack;
            this.padding = padding;
            this.margin = margin;
            index = int.MinValue;
            prefabHash = cellPrefab != null ? cellPrefab.GetHashCode() : 0;
        }
    }
}
