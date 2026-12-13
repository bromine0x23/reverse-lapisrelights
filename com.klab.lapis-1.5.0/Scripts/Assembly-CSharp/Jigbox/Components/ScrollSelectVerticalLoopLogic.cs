using UnityEngine;

namespace Jigbox.Components
{
    public class ScrollSelectVerticalLoopLogic : ScrollSelectLoopLogicBase
    {
        // RVA: 0x1C1DD88
        public ScrollSelectVerticalLoopLogic(ScrollSelectLoopTypeLogicProperty property) : base(property) { }

        // RVA: 0x1C1E3E4
        public override Vector2 ScrollOriginPoint
            => new Vector2(0f, (ContentPreferredSize - property.ViewportLength) * 0.5f);
    }
}
