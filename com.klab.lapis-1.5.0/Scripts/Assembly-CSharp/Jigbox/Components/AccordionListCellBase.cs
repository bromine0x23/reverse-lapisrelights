using UnityEngine;

namespace Jigbox.Components
{
    [DisallowMultipleComponent]
    public abstract class AccordionListCellBase : MonoBehaviour
    {
        private int nodeId = int.MinValue; // 0x18
        private RectTransform rectTransform; // 0x20

        // RVA: 0x22A12A8 / 0x22A12B0
        public virtual int NodeId { get => nodeId; set => nodeId = value; }
        // RVA: 0x22A12B8
        public RectTransform RectTransform
        {
            get
            {
                if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
                return rectTransform;
            }
        }

        // RVA: 0x22A1350
        public virtual bool IsVariable => false;
        // RVA: 0x22A1358 / 0x22A1360
        public virtual float CellSize { get; set; }
        // RVA: 0x22A1368 / 0x22A1370
        public virtual float SpacingFront { get; set; }
        // RVA: 0x22A1378 / 0x22A1380
        public virtual float SpacingBack { get; set; }
        public abstract AccordionListCellType CellType { get; }
        // RVA: 0x22A1388 / 0x22A1390
        protected virtual IAccordionList AccordionList { get; private set; }

        // RVA: 0x22A1398
        public void SetAccordionList(IAccordionList accordionList) => AccordionList = accordionList;

        // RVA: 0x22A13A0
        public virtual AccordionListCellBase Generate(Transform parent)
        {
            return Object.Instantiate(this, parent, false);
        }

        public abstract void OnUpdateCell(AccordionListBase accordionList, AccordionListNode node);
        public abstract float OnUpdateCellSize(AccordionListBase accordionList, AccordionListNode node);
        // RVA: 0x22A1424
        public virtual void OnStartExpand(AccordionListBase accordionList, AccordionListNode node) { }
        // RVA: 0x22A1428
        public virtual void OnCompleteExpand(AccordionListBase accordionList, AccordionListNode node) { }
        // RVA: 0x22A142C
        public virtual void OnStartCollapse(AccordionListBase accordionList, AccordionListNode node) { }
        // RVA: 0x22A1430
        public virtual void OnCompleteCollapse(AccordionListBase accordionList, AccordionListNode node) { }
        public abstract Padding Margin { get; set; }

        // RVA: 0x22A1434
        protected AccordionListCellBase() { }
    }
}
