using UnityEngine;

namespace Jigbox.Components
{
    public class BalloonLayoutCalculator : MonoBehaviour
    {
        protected IBalloonLayoutProperty property; // 0x18

        // RVA: 0x22AE9C4
        public bool IsSetProperty => property != null;

        // RVA: 0x22AE9D4
        protected virtual bool IsValidAutoLayoutAreaSize()
        {
            if (property == null) return false;
            if (!property.IsAutoLayout) return true;
            Vector2 content = property.ContentSize;
            Vector2 area = property.AutoLayoutAreaSize;
            return content.x <= area.x && content.y <= area.y;
        }

        // RVA: 0x22AEB9C
        protected virtual Vector2 Calculate() => BalloonCalculateLayoutLogic.CalculateLayout(property);

        // RVA: 0x22AEBA4
        protected virtual Vector2 RePositionAutoLayout(Vector2 currentPosition)
        {
            if (property != null && property.IsAutoLayout)
                return BalloonCalculateLayoutLogic.CalculateAutoLayoutOffset(currentPosition, property);
            return Vector2.zero;
        }

        // RVA: 0x22AECB0
        public virtual void SetProperty(IBalloonLayoutProperty property) => this.property = property;

        // RVA: 0x22AECB8
        public virtual BalloonLayoutCalculateResult CalculateLayout()
        {
            var result = new BalloonLayoutCalculateResult();
            if (IsValidAutoLayoutAreaSize())
            {
                Vector2 position = Calculate();
                result.ResultPosition = position + RePositionAutoLayout(position);
                result.IsSuccess = true;
            }
            else
            {
                result.IsSuccess = false;
            }
            return result;
        }

        // RVA: 0x22AEDC8
        public BalloonLayoutCalculator() { }
    }
}
