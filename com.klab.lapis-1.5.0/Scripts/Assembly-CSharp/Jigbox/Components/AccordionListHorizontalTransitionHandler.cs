using UnityEngine;

namespace Jigbox.Components
{
    public class AccordionListHorizontalTransitionHandler : AccordionListTransitionHandlerBase
    {
        protected float clipAreaSize;
        protected float contentSize;

        // RVA: 0x22A8920
        public override void OnStartExpand()
        {
            clipAreaSize = ClipArea.sizeDelta.x;
            contentSize = Content.sizeDelta.x;
        }

        // RVA: 0x22A897C
        public override void OnUpdateExpand(float value, float rate) => ApplyExpand(value, rate);

        // RVA: 0x22A898C
        public override void OnCompleteExpand(float value)
        {
            ApplyExpand(value, 1f);
            OnCompleteCallback(CellInfo);
            NotClipArea.anchoredPosition = Vector2.zero;
        }

        // RVA: 0x22A8A84
        public override void OnStartCollapse()
        {
            clipAreaSize = ClipArea.sizeDelta.x;
            contentSize = Content.sizeDelta.x;
        }

        // RVA: 0x22A8AE0
        public override void OnUpdateCollapse(float value, float rate) => ApplyCollapse(value, rate);

        // RVA: 0x22A8AF0
        public override void OnCompleteCollapse(float value)
        {
            ApplyCollapse(value, 1f);
            OnCompleteCollapseCallback(CellInfo);
            NotClipArea.anchoredPosition = Vector2.zero;
        }

        // RVA: 0x22A8BE8
        protected virtual void ApplyExpand(float value, float rate)
        {
            ClipArea.sizeDelta = new Vector2(value, ClipArea.sizeDelta.y);
            NotClipArea.anchoredPosition = new Vector2(value - clipAreaSize, NotClipArea.anchoredPosition.y);
            Content.sizeDelta = new Vector2(contentSize - clipAreaSize + clipAreaSize * rate, Content.sizeDelta.y);
        }

        // RVA: 0x22A8D40
        protected virtual void ApplyCollapse(float value, float rate)
        {
            ClipArea.sizeDelta = new Vector2(value, ClipArea.sizeDelta.y);
            NotClipArea.anchoredPosition = new Vector2(value, NotClipArea.anchoredPosition.y);
            Content.sizeDelta = new Vector2(contentSize + clipAreaSize - clipAreaSize * rate, Content.sizeDelta.y);
        }

        // RVA: 0x22A8E94
        public AccordionListHorizontalTransitionHandler() { }
    }
}
