using UnityEngine;

namespace Jigbox.Components
{
    public class ScrollSelectVerticalNoneLoopLogic : ScrollSelectNoneLoopLogicBase
    {
        // RVA: 0x1C1DDB4
        public ScrollSelectVerticalNoneLoopLogic(ScrollSelectLoopTypeLogicProperty property) : base(property) { }

        // RVA: 0x1C1E458
        public override Vector3 CalculateJumpPositionBySelectedIndex(int index)
            => new Vector3(0f, (property.CellSize + property.Spacing) * index, 0f);
    }
}
