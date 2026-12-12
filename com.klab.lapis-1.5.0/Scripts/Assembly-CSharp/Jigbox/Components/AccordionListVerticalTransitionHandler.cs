using UnityEngine;

namespace Jigbox.Components
{
    public class AccordionListVerticalTransitionHandler : AccordionListTransitionHandlerBase
    {
        protected float clipAreaSize;
        protected float contentSize;

        // RVA: 0x22AA9D8
        public override void OnStartExpand()
        {
            clipAreaSize = ClipArea.sizeDelta.y;
            contentSize = Content.sizeDelta.y;
        }

        // RVA: 0x22AAA34
        public override void OnUpdateExpand(float value, float rate) => ApplyExpand(value, rate);

        // RVA: 0x22AAA44
        public override void OnCompleteExpand(float value)
        {
            ApplyExpand(value, 1f);
            OnCompleteCallback(CellInfo);
            NotClipArea.anchoredPosition = Vector2.zero;
        }

        // RVA: 0x22AAB3C
        public override void OnStartCollapse()
        {
            clipAreaSize = ClipArea.sizeDelta.y;
            contentSize = Content.sizeDelta.y;
        }

        // RVA: 0x22AAB98
        public override void OnUpdateCollapse(float value, float rate) => ApplyCollapse(value, rate);

        // RVA: 0x22AABA8
        public override void OnCompleteCollapse(float value)
        {
            ApplyCollapse(value, 1f);
            OnCompleteCollapseCallback(CellInfo);
            NotClipArea.anchoredPosition = Vector2.zero;
        }

        // RVA: 0x22AACA0
        protected virtual void ApplyExpand(float value, float rate)
        {
            ClipArea.sizeDelta = new Vector2(ClipArea.sizeDelta.x, value);
            NotClipArea.anchoredPosition = new Vector2(NotClipArea.anchoredPosition.x, clipAreaSize - value);
            Content.sizeDelta = new Vector2(Content.sizeDelta.x, contentSize - clipAreaSize + clipAreaSize * rate);
        }

        // RVA: 0x22AADF8
        protected virtual void ApplyCollapse(float value, float rate)
        {
            ClipArea.sizeDelta = new Vector2(ClipArea.sizeDelta.x, value);
            NotClipArea.anchoredPosition = new Vector2(NotClipArea.anchoredPosition.x, -value);
            Content.sizeDelta = new Vector2(Content.sizeDelta.x, contentSize + clipAreaSize - clipAreaSize * rate);
        }

        // RVA: 0x22AAF4C
        public AccordionListVerticalTransitionHandler() { }
    }
}
