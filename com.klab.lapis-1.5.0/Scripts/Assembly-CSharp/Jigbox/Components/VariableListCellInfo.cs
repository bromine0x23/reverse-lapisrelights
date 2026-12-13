namespace Jigbox.Components
{
    public class VariableListCellInfo
    {
        protected int index;                 // 0x10
        protected bool isVariable;           // 0x14
        protected float size;                // 0x18
        protected VariableListCell cellPrefab; // 0x20
        protected float spacingFront;        // 0x28
        protected float spacingBack;         // 0x2C

        // RVA: 0x1CA3ACC / 0x1CA3AD4
        public int Index { get => index; set => index = value; }

        // RVA: 0x1CA3ADC
        public bool IsVariable => isVariable;

        // RVA: 0x1CA3AE4 / 0x1CA3AEC
        public float Size { get => size; set => size = value; }

        // RVA: 0x1CA0EF4
        public int PrefabHash => cellPrefab.GetHashCode();

        // RVA: 0x1CA3AF4 / 0x1CA3AFC
        public VariableListCell CellPrefab { get => cellPrefab; set => cellPrefab = value; }

        // RVA: 0x1CA3B04 / 0x1CA3B0C
        public float SpacingFront { get => spacingFront; set => spacingFront = value; }
        // RVA: 0x1CA3B14 / 0x1CA3B1C
        public float SpacingBack { get => spacingBack; set => spacingBack = value; }

        // RVA: 0x1CA3B24
        public VariableListCellInfo(int index, VariableListCell cellPrefab)
        {
            this.index = index;
            this.cellPrefab = cellPrefab;
            size = cellPrefab.CellSize;
            isVariable = cellPrefab.IsVariable;
            spacingFront = cellPrefab.SpacingFront;
            spacingBack = cellPrefab.SpacingBack;
        }
    }
}
