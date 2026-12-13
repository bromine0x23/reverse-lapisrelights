using UnityEngine;

namespace Jigbox.Components
{
    public class ScrollSelectHorizontalLoopLogic : ScrollSelectLoopLogicBase
    {
        // RVA: 0x1C1B3D8
        public ScrollSelectHorizontalLoopLogic(ScrollSelectLoopTypeLogicProperty property) : base(property) { }

        // RVA: 0x1C1B430
        public override Vector2 ScrollOriginPoint
            => new Vector2((property.ViewportLength - ContentPreferredSize) * 0.5f, 0f);
    }
}
