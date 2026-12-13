namespace Jigbox.Components
{
    public class ScrollSelectLoopTypeLogicProperty
    {
        private IScrollSelectLayout model; // 0x10

        // RVA: 0x1C1B930
        public int VirtualCellCount => model.VirtualCellCount;

        // RVA: 0x1C1B4A4
        public float ViewportLength => model.ViewportLength;

        // RVA: 0x1C1B67C
        public float CellSize => model.CellSize;

        // RVA: 0x1C1B72C
        public float Spacing => model.Spacing;

        // RVA: 0x1C1B9E4
        public ScrollSelectLoopTypeLogicProperty(IScrollSelectLayout model)
        {
            this.model = model;
        }
    }
}
