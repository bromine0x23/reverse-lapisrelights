using UnityEngine;

namespace Jigbox.Components
{
    [System.Serializable] public class BalloonModel : IBalloonLayoutProperty
    {
        [UnityEngine.SerializeField] private BalloonLayout balloonLayout;          // 0x10
        [UnityEngine.SerializeField] private RectTransform balloonContent;         // 0x18
        [UnityEngine.SerializeField] private RectTransform autoLayoutArea;         // 0x20
        [UnityEngine.SerializeField] private float balloonLayoutPositionRate;      // 0x28
        [UnityEngine.SerializeField] private float spacing;                        // 0x2C
        [UnityEngine.SerializeField] private BalloonLayoutCalculator calculator;   // 0x30
        [UnityEngine.SerializeField] private Vector2 basePosition;                 // 0x38
        [UnityEngine.SerializeField] private RectTransform basePositionRectTransform; // 0x40

        // RVA: 0x22AEDD0 / 0x22AEDD8
        public virtual BalloonLayout BalloonLayout { get => balloonLayout; set => balloonLayout = value; }
        // RVA: 0x22AEDE0 / 0x22AEDE8
        public virtual RectTransform BalloonContent { get => balloonContent; set => balloonContent = value; }

        // RVA: 0x22AEDF0
        public virtual Vector2 ContentPosition
            => ReferenceEquals(balloonContent, null) ? Vector2.zero : (Vector2)balloonContent.position;

        // RVA: 0x22AEE90
        public virtual Vector2 ContentSize
            => ReferenceEquals(balloonContent, null) ? Vector2.zero : balloonContent.rect.size;

        // RVA: 0x22AEED4
        public virtual Vector2 ContentPivot
            => ReferenceEquals(balloonContent, null) ? Vector2.zero : balloonContent.pivot;

        // RVA: 0x22AEEF0
        public virtual Vector2 ContentLossyScale
            => ReferenceEquals(balloonContent, null) ? Vector2.zero : (Vector2)balloonContent.lossyScale;

        // RVA: 0x22AEF90 / 0x22AEF98
        public virtual RectTransform AutoLayoutArea { get => autoLayoutArea; set => autoLayoutArea = value; }

        // RVA: 0x22AEFA0
        public virtual bool IsAutoLayout => !ReferenceEquals(autoLayoutArea, null);

        // RVA: 0x22AF010
        public virtual Vector2 AutoLayoutAreaPosition
            => ReferenceEquals(autoLayoutArea, null) ? Vector2.zero : (Vector2)autoLayoutArea.position;

        // RVA: 0x22AF0B0
        public virtual Vector2 AutoLayoutAreaSize
            => ReferenceEquals(autoLayoutArea, null) ? Vector2.zero : autoLayoutArea.rect.size;

        // RVA: 0x22AF0F4
        public virtual Vector2 AutoLayoutAreaPivot
            => ReferenceEquals(autoLayoutArea, null) ? Vector2.zero : autoLayoutArea.pivot;

        // RVA: 0x22AF110
        public virtual Vector2 AutoLayoutAreaLossyScale
            => ReferenceEquals(autoLayoutArea, null) ? Vector2.zero : (Vector2)autoLayoutArea.lossyScale;

        // RVA: 0x22AF1C0 / 0x22AF1C8
        public virtual float BalloonLayoutPositionRate
        {
            get => balloonLayoutPositionRate;
            set => balloonLayoutPositionRate = value;
        }

        // RVA: 0x22AF1D0 / 0x22AF1D8
        public virtual float Spacing { get => spacing; set => spacing = value; }

        // RVA: 0x22AF1E0 / 0x22AF1E8
        public virtual Vector2 BasePosition { get => basePosition; set => basePosition = value; }

        public RectTransform BasePositionRectTransform
        {
            // RVA: 0x22AF1F0
            get => basePositionRectTransform;
            // RVA: 0x22AB5A0
            set
            {
                basePositionRectTransform = value;
                basePosition = BalloonBasePositionUtil.GetBasePositionByLayout(value, balloonLayout);
            }
        }

        // RVA: 0x22AF1F8
        public virtual BalloonLayoutCalculator Calculator
        {
            get
            {
                var value = calculator;
                if (value == null) return null;
                if (!value.IsSetProperty) value.SetProperty(this);
                return value;
            }
            // RVA: 0x22AF23C
            set => calculator = value;
        }

        // RVA: 0x22AF244
        public virtual void UpdateContentPosition()
        {
            var calc = calculator;
            if (ReferenceEquals(calc, null)) return;
            var result = calc.CalculateLayout();
            if (result == null || !result.IsSuccess) return;
            if (ReferenceEquals(balloonContent, null)) return;
            balloonContent.position = result.ResultPosition;
        }

        // RVA: 0x22AC058
        public BalloonModel() { }
    }
}
