using UnityEngine;

namespace Jigbox.Components
{
    public abstract class AccordionListMainCell : AccordionListCellBase
    {
        [SerializeField] private bool isVariable = true;
        [SerializeField] private float cellSize;
        [SerializeField] private float spacingFront;
        [SerializeField] private float spacingBack;
        [SerializeField] private Padding childAreaPadding = Padding.zero;

        // RVA: 0x22A8EA4
        public override bool IsVariable => isVariable;
        // RVA: 0x22A8EAC / 0x22A8EB4
        public override float CellSize { get => cellSize; set => cellSize = value; }
        // RVA: 0x22A8EBC / 0x22A8EC4
        public override float SpacingFront { get => spacingFront; set => spacingFront = value; }
        // RVA: 0x22A8ECC / 0x22A8ED4
        public override float SpacingBack { get => spacingBack; set => spacingBack = value; }
        // RVA: 0x22A8EDC / 0x22A8EE8
        public virtual Padding ChildAreaPadding { get => childAreaPadding; set => childAreaPadding = value; }
        // RVA: 0x22A8EF0
        public override AccordionListCellType CellType => AccordionListCellType.Main;
        // RVA: 0x22A8EF8
        public override void OnUpdateCell(AccordionListBase accordionList, AccordionListNode node) { }
        // RVA: 0x22A8EFC
        public override float OnUpdateCellSize(AccordionListBase accordionList, AccordionListNode node) => CellSize;
        // RVA: 0x22A87E4
        protected AccordionListMainCell() { }
    }
}
