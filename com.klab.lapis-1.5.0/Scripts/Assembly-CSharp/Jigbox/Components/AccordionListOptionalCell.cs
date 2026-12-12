using UnityEngine;

namespace Jigbox.Components
{
    public abstract class AccordionListOptionalCell : AccordionListCellBase
    {
        [SerializeField] private bool isVariable = true;
        [SerializeField] private float cellSize;

        // RVA: 0x22A9418
        public override bool IsVariable => isVariable;
        // RVA: 0x22A9420 / 0x22A9428
        public override float CellSize { get => cellSize; set => cellSize = value; }
        // RVA: 0x22A9430
        public override AccordionListCellType CellType => AccordionListCellType.Optional;
        // RVA: 0x22A9438
        public override void OnUpdateCell(AccordionListBase accordionList, AccordionListNode node) { }
        // RVA: 0x22A943C
        public override float OnUpdateCellSize(AccordionListBase accordionList, AccordionListNode node) => CellSize;
        // RVA: 0x22A8908
        protected AccordionListOptionalCell() { }
    }
}
