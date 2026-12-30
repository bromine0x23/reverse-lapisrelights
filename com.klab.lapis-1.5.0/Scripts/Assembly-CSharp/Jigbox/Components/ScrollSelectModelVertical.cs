using UnityEngine;

namespace Jigbox.Components
{
    [System.Serializable] public class ScrollSelectModelVertical : ScrollSelectModelBase
    {
        public static readonly Vector2 DefaultViewPivot; // 0x0
        [UnityEngine.SerializeField] private Vector2 viewPivot;                       // 0x7C

        // RVA: 0x1C1DC3C / 0x1C1DC44
        public override Vector2 ViewPivot { get => viewPivot; set => viewPivot = value; }

        // RVA: 0x1C1DC4C
        protected override float CellPositionOffsetRate => 0.5f - CellPivot.y;

        // RVA: 0x1C1DC74
        public override float ViewportLength => ViewportSize.y;

        // RVA: 0x1C1DC7C
        protected override float ScrollValue => ScrollPosition.y;

        // RVA: 0x1C1DCA0 / 0x1C1DCA8
        public override float SelectedCellDelta
        {
            get => selectedCellPositionDelta.y;
            protected set => selectedCellPositionDelta.y = value;
        }

        // RVA: 0x1C1DCB0
        public override Vector2 SelectedCellPositionDeltaForAdjust => selectedCellPositionDelta;

        // RVA: 0x1C1DCB8
        protected override IScrollSelectLoopTypeLogic GetLoopTypeLogic()
        {
            var property = new ScrollSelectLoopTypeLogicProperty(this);
            return LoopType == ScrollSelectViewBase.ScrollSelectLoopType.Loop
                ? (IScrollSelectLoopTypeLogic)new ScrollSelectVerticalLoopLogic(property)
                : new ScrollSelectVerticalNoneLoopLogic(property);
        }

        // RVA: 0x1C1DE30
        public override Vector3 MoveToSelectedCell()
        {
            Vector3 position = LoopTypeLogic.CalculateJumpPositionBySelectedIndex(SelectedCellIndex);
            ScrollPosition = (Vector2)position;
            SelectedCellDelta = 0f;
            return position;
        }

        // RVA: 0x1C1DFA0
        public override void SlideScrollPosition(Vector2 scrollPosition)
            => ScrollPosition = ScrollOriginPoint + ScrollPosition - scrollPosition;

        // RVA: 0x1C1E084
        public override int CellIndex(Vector2 position) => CellIndex(position.y);

        // RVA: 0x1C1E098
        public ScrollSelectModelVertical()
        {
            viewPivot = DefaultViewPivot;
        }

        // RVA: 0x1C1E12C
        static ScrollSelectModelVertical()
        {
            DefaultViewPivot = new Vector2(0.5f, 1f);
        }
    }
}
