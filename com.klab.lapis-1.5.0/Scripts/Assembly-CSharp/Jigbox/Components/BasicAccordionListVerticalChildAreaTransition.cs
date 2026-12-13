using Jigbox.Tween;
using Jigbox.UIControl;
using UnityEngine;

namespace Jigbox.Components
{
    public class BasicAccordionListVerticalChildAreaTransition : BasicAccordionListChildAreaTransitionBase
    {
        // RVA: 0x22B120C
        protected override Vector2 TransitionPivot => new Vector2(0.5f, 1f);

        // RVA: 0x22B1240
        protected override void OnUpdateExpandTransition(ITween<float> tween)
        {
            foreach (var info in childAreaCells)
            {
                var rect = info.CellReference.RectTransform;
                float width = rect.sizeDelta.x;
                rect.sizeDelta = new Vector2(width, info.Size - changeSize + tween.Value);
            }
        }

        // RVA: 0x22B148C
        protected override void OnUpdateCollapseTransition(ITween<float> tween)
        {
            foreach (var info in childAreaCells)
            {
                var rect = info.CellReference.RectTransform;
                float width = rect.sizeDelta.x;
                rect.sizeDelta = new Vector2(width, info.Size + changeSize - tween.Value);
            }
        }

        // RVA: 0x22B16D8
        protected override void OnCompleteTransition(ITween tween)
        {
            foreach (var info in childAreaCells)
            {
                var rect = info.CellReference.RectTransform;
                float width = rect.sizeDelta.x;
                rect.sizeDelta = new Vector2(width, info.Size);
                RectTransformUtils.SetPivot(rect, new Vector2(0.5f, 0.5f), true);
            }
        }

        // RVA: 0x22B18F4
        public BasicAccordionListVerticalChildAreaTransition() { }
    }
}
