using System;
using UnityEngine;

namespace Jigbox.Components
{
    [DisallowMultipleComponent]
    public abstract class AccordionListTransitionHandlerBase : MonoBehaviour
    {
        private RectTransform clipArea;
        private RectTransform notClipArea;
        private RectTransform content;
        private Action<AccordionListCellInfo> onCompleteExpandCallback;
        private Action<AccordionListCellInfo> onCompleteCollapseCallback;
        private AccordionListCellInfo cellInfo;

        // RVA: 0x22A95B8
        protected virtual RectTransform ClipArea => clipArea;
        // RVA: 0x22A95C0
        protected virtual RectTransform NotClipArea => notClipArea;
        // RVA: 0x22A95C8
        protected virtual RectTransform Content => content;
        // RVA: 0x22A95D0
        protected virtual Action<AccordionListCellInfo> OnCompleteCallback => onCompleteExpandCallback;
        // RVA: 0x22A95D8
        protected virtual Action<AccordionListCellInfo> OnCompleteCollapseCallback => onCompleteCollapseCallback;
        // RVA: 0x22A95E0
        protected virtual AccordionListCellInfo CellInfo => cellInfo;

        // RVA: 0x22A95E8
        public virtual void Init(RectTransform clipArea, RectTransform notClipArea, RectTransform content,
            Action<AccordionListCellInfo> onCompleteExpandCallback, Action<AccordionListCellInfo> onCompleteCollapseCallback)
        {
            this.clipArea = clipArea;
            this.notClipArea = notClipArea;
            this.content = content;
            this.onCompleteExpandCallback = onCompleteExpandCallback;
            this.onCompleteCollapseCallback = onCompleteCollapseCallback;
        }

        // RVA: 0x22A95F8
        public virtual void SetCellInfo(AccordionListCellInfo cellInfo) => this.cellInfo = cellInfo;

        public abstract void OnStartExpand();
        public abstract void OnUpdateExpand(float value, float rate);
        public abstract void OnCompleteExpand(float value);
        public abstract void OnStartCollapse();
        public abstract void OnUpdateCollapse(float value, float rate);
        public abstract void OnCompleteCollapse(float value);

        // RVA: 0x22A8E9C
        protected AccordionListTransitionHandlerBase() { }
    }
}
