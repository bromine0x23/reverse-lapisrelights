using System;

namespace Jigbox.Components
{
    public class AccordionListChildAreaCell : AccordionListCellBase
    {
        // RVA: 0x22A742C
        public override AccordionListCellType CellType => AccordionListCellType.ChildArea;
        // RVA: 0x22A7434 / 0x22A749C
        public override Padding Margin { get => Padding.zero; set { } }
        // RVA: 0x22A74A0
        public override void OnUpdateCell(AccordionListBase accordionList, AccordionListNode node) { }

        // RVA: 0x22A74A4，原方法直接构造并抛出此异常。
        public sealed override float OnUpdateCellSize(AccordionListBase accordionList, AccordionListNode node)
        {
            throw new NotImplementedException();
        }

        // RVA: 0x22A7504
        public AccordionListChildAreaCell() { }
    }
}
