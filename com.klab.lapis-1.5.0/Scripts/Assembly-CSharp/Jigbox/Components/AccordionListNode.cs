using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Jigbox.Components
{
    public abstract class AccordionListNode
    {
        private List<AccordionListNode> childrenNode;
        private ReadOnlyCollection<AccordionListNode> readOnlyChildrenNode;
        private int id = int.MinValue;
        private int parentId = int.MinValue;
        private readonly AccordionListMainCell mainCellPrefab;
        private readonly AccordionListChildAreaCell childAreaCellPrefab;
        private readonly AccordionListOptionalCell optionalCellPrefab;
        private bool isExpand;

        // RVA: 0x22A8F08
        public virtual ReadOnlyCollection<AccordionListNode> ChildrenNode
        {
            get
            {
                if (childrenNode == null) childrenNode = new List<AccordionListNode>();
                if (readOnlyChildrenNode == null) readOnlyChildrenNode = childrenNode.AsReadOnly();
                return readOnlyChildrenNode;
            }
        }

        // RVA: 0x22A8FA0
        public virtual int Id => id;
        // RVA: 0x22A8FA8
        public virtual int ParentId => parentId;
        // RVA: 0x22A8FB0
        public virtual AccordionListCellBase MainCellPrefab => mainCellPrefab;
        // RVA: 0x22A8FB8
        public virtual float SpacingFront => mainCellPrefab.SpacingFront;
        // RVA: 0x22A8FD8
        public virtual float SpacingBack => mainCellPrefab.SpacingBack;
        // RVA: 0x22A8FF8
        public virtual Padding Margin => mainCellPrefab.Margin;
        // RVA: 0x22A901C
        public virtual Padding ChildAreaPadding => mainCellPrefab.ChildAreaPadding;
        // RVA: 0x22A9040
        public virtual AccordionListChildAreaCell ChildAreaCellPrefab => childAreaCellPrefab;
        // RVA: 0x22A9048
        public virtual AccordionListCellBase OptionalCellPrefab => optionalCellPrefab;
        // RVA: 0x22A9050
        public virtual Padding OptionalCellMargin => optionalCellPrefab.Margin;
        // RVA: 0x22A9074
        public virtual bool HasChildAreaCell => ChildAreaCellPrefab != null;
        // RVA: 0x22A90F8
        public virtual bool HasOptionalCell => OptionalCellPrefab != null;
        // RVA: 0x22A9180
        public virtual int ChildCount => childrenNode == null ? 0 : childrenNode.Count;

        public virtual bool IsExpand
        {
            // RVA: 0x22A91D4
            get => ChildCount != 0 && isExpand;
            // RVA: 0x22A9210
            set => isExpand = value;
        }

        // RVA: 0x22A921C
        public AccordionListNode(AccordionListMainCell mainCellPrefab, AccordionListChildAreaCell childAreaCellPrefab = null,
            AccordionListOptionalCell optionalCellPrefab = null, bool isDefaultExpand = false)
        {
            this.mainCellPrefab = mainCellPrefab;
            this.childAreaCellPrefab = childAreaCellPrefab;
            this.optionalCellPrefab = optionalCellPrefab;
            isExpand = isDefaultExpand;
        }

        // RVA: 0x22A9278
        public virtual void AddChild(AccordionListNode child)
        {
            if (childrenNode == null) childrenNode = new List<AccordionListNode>();
            childrenNode.Add(child);
        }

        // RVA: 0x22A9310
        public virtual void AddChildren(IEnumerable<AccordionListNode> children)
        {
            if (childrenNode == null) childrenNode = new List<AccordionListNode>();
            childrenNode.AddRange(children);
        }

        // RVA: 0x22A93A8
        public virtual void ClearChildren() => childrenNode?.Clear();
        // RVA: 0x22A9408
        public virtual void SetID(int id) => this.id = id;
        // RVA: 0x22A9410
        public virtual void SetParentId(int parentId) => this.parentId = parentId;
    }
}
