using UnityEngine;

namespace Jigbox.Components
{
    [System.Serializable] public class ScrollSelectModelHorizontal : ScrollSelectModelBase
    {
        public static readonly Vector2 DefaultViewPivot; // 0x0
        [UnityEngine.SerializeField] private Vector2 viewPivot;                       // 0x7C

        // RVA: 0x1C1D730 / 0x1C1D738
        public override Vector2 ViewPivot { get => viewPivot; set => viewPivot = value; }

        // RVA: 0x1C1D740
        protected override float CellPositionOffsetRate => CellPivot.x - 0.5f;

        // RVA: 0x1C1D768
        public override float ViewportLength => ViewportSize.x;

        // RVA: 0x1C1D770
        protected override float ScrollValue => ScrollPosition.x;

        // RVA: 0x1C1D780 / 0x1C1D788
        public override float SelectedCellDelta
        {
            get => selectedCellPositionDelta.x;
            protected set => selectedCellPositionDelta.x = value;
        }

        // RVA: 0x1C1D790
        public override Vector2 SelectedCellPositionDeltaForAdjust => -selectedCellPositionDelta;

        // RVA: 0x1C1D808
        protected override IScrollSelectLoopTypeLogic GetLoopTypeLogic()
        {
            var property = new ScrollSelectLoopTypeLogicProperty(this);
            return LoopType == ScrollSelectViewBase.ScrollSelectLoopType.Loop
                ? (IScrollSelectLoopTypeLogic)new ScrollSelectHorizontalLoopLogic(property)
                : new ScrollSelectHorizontalNoneLoopLogic(property);
        }

        // RVA: 0x1C1D8D8
        public override Vector3 MoveToSelectedCell()
        {
            Vector3 position = LoopTypeLogic.CalculateJumpPositionBySelectedIndex(SelectedCellIndex);
            ScrollPosition = new Vector2(-position.x, 0f);
            SelectedCellDelta = 0f;
            return position;
        }

        // RVA: 0x1C1DA38
        public override void SlideScrollPosition(Vector2 scrollPosition)
        {
            Vector2 origin = ScrollOriginPoint;
            ScrollPosition = new Vector2(-origin.x, 0f) + ScrollPosition - scrollPosition;
        }

        // RVA: 0x1C1DB2C
        public override int CellIndex(Vector2 position) => CellIndex(position.x);

        // RVA: 0x1C1DB3C
        public ScrollSelectModelHorizontal()
        {
            viewPivot = DefaultViewPivot;
        }

        // RVA: 0x1C1DBD0
        static ScrollSelectModelHorizontal()
        {
            DefaultViewPivot = new Vector2(0f, 0.5f);
        }
    }
}
