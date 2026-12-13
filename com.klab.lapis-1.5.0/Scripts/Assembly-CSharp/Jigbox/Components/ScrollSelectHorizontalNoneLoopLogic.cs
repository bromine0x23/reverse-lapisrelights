using UnityEngine;

namespace Jigbox.Components
{
    public class ScrollSelectHorizontalNoneLoopLogic : ScrollSelectNoneLoopLogicBase
    {
        // RVA: 0x1C1B558
        public ScrollSelectHorizontalNoneLoopLogic(ScrollSelectLoopTypeLogicProperty property) : base(property) { }

        // RVA: 0x1C1B600
        public override Vector3 CalculateJumpPositionBySelectedIndex(int index)
            => new Vector3(-(property.CellSize + property.Spacing) * index, 0f, 0f);
    }
}
