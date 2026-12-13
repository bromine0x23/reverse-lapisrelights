using Jigbox.Tween;
using Jigbox.UIControl;
using UnityEngine;

namespace Jigbox.Components
{
    public class BasicAccordionListHorizontalChildAreaTransition : BasicAccordionListChildAreaTransitionBase
    {
        // RVA: 0x22AFE58
        protected override Vector2 TransitionPivot => new Vector2(0f, 0.5f);

        // RVA: 0x22AFE8C
        protected override void OnUpdateExpandTransition(ITween<float> tween)
        {
            foreach (var info in childAreaCells)
            {
                var rect = info.CellReference.RectTransform;
                float height = rect.sizeDelta.y;
                rect.sizeDelta = new Vector2(info.Size - changeSize + tween.Value, height);
            }
        }

        // RVA: 0x22B00D8
        protected override void OnUpdateCollapseTransition(ITween<float> tween)
        {
            foreach (var info in childAreaCells)
            {
                var rect = info.CellReference.RectTransform;
                float height = rect.sizeDelta.y;
                rect.sizeDelta = new Vector2(info.Size + changeSize - tween.Value, height);
            }
        }

        // RVA: 0x22B0324
        protected override void OnCompleteTransition(ITween tween)
        {
            foreach (var info in childAreaCells)
            {
                var rect = info.CellReference.RectTransform;
                float height = rect.sizeDelta.y;
                rect.sizeDelta = new Vector2(info.Size, height);
                RectTransformUtils.SetPivot(rect, new Vector2(0.5f, 0.5f), true);
            }
        }

        // RVA: 0x22B0540
        public BasicAccordionListHorizontalChildAreaTransition() { }
    }
}
