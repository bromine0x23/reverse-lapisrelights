namespace Jigbox.Components
{
    public class AccordionListRootNode : AccordionListNode
    {
        // RVA: 0x22A56F4
        public AccordionListRootNode() : base(null, null, null, false) { }
        // RVA: 0x22A9448
        public override int Id => int.MinValue;
        // RVA: 0x22A9450
        public override int ParentId => int.MinValue + 1;
        // RVA: 0x22A9458
        public override float SpacingBack => 0f;
        // RVA: 0x22A9460
        public override float SpacingFront => 0f;
        // RVA: 0x22A9468
        public override Padding Margin => Padding.zero;
        // RVA: 0x22A94D0
        public override Padding ChildAreaPadding => Padding.zero;
        // RVA: 0x22A9538
        public override Padding OptionalCellMargin => Padding.zero;
        // RVA: 0x22A95A0
        public override bool HasOptionalCell => false;
        // RVA: 0x22A95A8
        public override bool IsExpand => true;

        // RVA: 0x22A4C34
        public AccordionListCellInfo ToCellInfo()
        {
            return new AccordionListCellInfo(this, AccordionListCellType.Main, null, 0f, false,
                0f, 0f, 0f, 0f, Padding.zero, Padding.zero);
        }
    }
}
