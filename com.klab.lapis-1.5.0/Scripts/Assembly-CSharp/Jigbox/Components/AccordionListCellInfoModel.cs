using System;
using System.Collections.Generic;
using UnityEngine;
using Status = Jigbox.Components.AccordionListCellInfo.CellInfoStatus;

namespace Jigbox.Components
{
    public abstract class AccordionListCellInfoModel
    {
        protected struct CellInfo : IEquatable<CellInfo>
        {
            private readonly int nodeId;
            private readonly AccordionListCellType cellType;

            // RVA: 0x22A1AD4
            public CellInfo(int nodeId, AccordionListCellType cellType)
            {
                this.nodeId = nodeId;
                this.cellType = cellType;
            }

            // RVA: 0x22A5838
            public bool Equals(CellInfo other) => nodeId == other.nodeId && cellType == other.cellType;
            // RVA: 0x22A5860
            public override int GetHashCode() => unchecked(nodeId * 397) ^ (int)cellType;
            // RVA: 0x22A5874
            public override bool Equals(object obj) => obj is CellInfo other && Equals(other);
            // RVA: 0x22A590C
            public static bool operator ==(CellInfo left, CellInfo right) => left.Equals(right);
            // RVA: 0x22A592C
            public static bool operator !=(CellInfo left, CellInfo right) => !left.Equals(right);
        }

        private readonly List<AccordionListCellInfo> cellInfos = new List<AccordionListCellInfo>();
        private readonly List<AccordionListCellInfo> childAreaCellInfos = new List<AccordionListCellInfo>();
        private readonly Dictionary<int, int> cellCounts = new Dictionary<int, int>();
        private readonly HashSet<AccordionListCellBase> cellPrefabs = new HashSet<AccordionListCellBase>();
        private readonly AccordionListRootNode rootNode = new AccordionListRootNode();
        private readonly Dictionary<int, AccordionListNode> nodeCaches = new Dictionary<int, AccordionListNode>();
        private readonly Dictionary<CellInfo, AccordionListCellInfo> allCellInfo = new Dictionary<CellInfo, AccordionListCellInfo>();
        private readonly List<AccordionListNode> nonIdNodeList = new List<AccordionListNode>();
        private readonly List<AccordionListNode> useNodeList = new List<AccordionListNode>();
        private readonly List<AccordionListCellInfo> insertCellInfos = new List<AccordionListCellInfo>();
        private readonly List<AccordionListCellInfo> removeCellInfos = new List<AccordionListCellInfo>();
        private readonly Dictionary<int, float> minimumCellSizes = new Dictionary<int, float>();

        // RVA: 0x22A18A0
        public virtual List<AccordionListCellInfo> CellInfos => cellInfos;
        // RVA: 0x22A18A8
        public virtual List<AccordionListCellInfo> ChildAreaCellInfos => childAreaCellInfos;
        // RVA: 0x22A18B0（元数据为 protected；基类布局逻辑需要读取计数）
        protected virtual Dictionary<int, int> CellCounts => cellCounts;
        // RVA: 0x22A18B8
        public virtual HashSet<AccordionListCellBase> CellPrefabs => cellPrefabs;
        // RVA: 0x22A18C0
        protected virtual AccordionListRootNode RootNode => rootNode;
        // RVA: 0x22A18C8
        protected virtual Dictionary<int, AccordionListNode> NodeCaches => nodeCaches;
        // RVA: 0x22A18D0
        protected virtual Dictionary<CellInfo, AccordionListCellInfo> AllCellInfo => allCellInfo;
        // RVA: 0x22A18D8
        protected virtual List<AccordionListNode> NonIdNodeList => nonIdNodeList;
        // RVA: 0x22A18E0
        protected virtual List<AccordionListNode> UseNodeList => useNodeList;
        // RVA: 0x22A18E8
        protected virtual List<AccordionListCellInfo> InsertCellInfos => insertCellInfos;
        // RVA: 0x22A18F0
        public virtual List<AccordionListCellInfo> RemoveCellInfos => removeCellInfos;
        // RVA: 0x22A18F8
        protected virtual Dictionary<int, float> MinimumCellSizes => minimumCellSizes;

        // RVA: 0x146C0E8 (AddNodeList<object>)
        // 反汇编：取 nodeList 的枚举器，逐项 Current 后调用 UseNodeList（槽 12）.Add，结束时释放枚举器。
        public virtual void AddNodeList<T>(IEnumerable<T> nodeList) where T : AccordionListNode
        {
            foreach (T item in nodeList) UseNodeList.Add(item);
        }

        // RVA: 0x22A1900
        public virtual void LayoutCellFromRootNode(bool isSingleMode)
        {
            CreateNodeTree();
            SetDefaultExpand(RootNode);
            AddAllCellInfo();
            SetSingleMode(isSingleMode);
            Expand(RootNode);
        }

        // RVA: 0x22A19AC
        public virtual AccordionListNode FindNodeWithID(int id)
        {
            NodeCaches.TryGetValue(id, out var node);
            return node;
        }

        // RVA: 0x22A1A38
        public virtual AccordionListCellInfo FindCellInfo(int nodeId, AccordionListCellType cellType = 0)
        {
            AllCellInfo.TryGetValue(new CellInfo(nodeId, cellType), out var info);
            return info;
        }

        // RVA: 0x22A1ADC
        public virtual void Refresh()
        {
            for (int i = 0; i < CellInfos.Count; i++)
            {
                var info = CellInfos[i];
                info.Index = i;
                info.CellReference = null;
                info.Status = Status.Insert;
            }
            foreach (var info in RemoveCellInfos)
            {
                info.Index = int.MinValue;
                info.CellReference = null;
                info.Status = Status.Normal;
            }
            foreach (var area in ChildAreaCellInfos)
            {
                area.Index = FindCellInfo(area.Node.Id).Index;
                area.CellReference = null;
            }
            RemoveCellInfos.Clear();
        }

        // RVA: 0x22A1E40
        public virtual void ExpandAncestors(AccordionListNode node, bool isSingleMode)
        {
            var parent = FindCellInfo(node.ParentId);
            if (parent == null) return;
            if (parent.Index >= 0)
            {
                if (isSingleMode) CollapseBrotherNode(parent.Node);
                Expand(parent.Node);
                return;
            }
            parent.Node.IsExpand = true;
            if (isSingleMode) CollapseBrotherNode(parent.Node);
            ExpandAncestors(parent.Node, isSingleMode);
        }

        // RVA: 0x22A1FB8
        public virtual void CollapseBrotherNode(AccordionListNode node)
        {
            var parent = FindNodeWithID(node.ParentId);
            for (int i = 0; i < parent.ChildrenNode.Count; i++)
            {
                var sibling = parent.ChildrenNode[i];
                if (sibling.Id != node.Id) Collapse(sibling);
            }
        }

        // RVA: 0x22A2104
        public virtual void Expand(AccordionListNode node)
        {
            ExpandCore(node);
            if (node.Id == int.MinValue) CellInfos.AddRange(InsertCellInfos);
            else
            {
                var main = FindCellInfo(node.Id);
                CellInfos.InsertRange(main.Index + 1, InsertCellInfos);
            }
            InsertCellInfos.Clear();
            for (int i = 0; i < CellInfos.Count; i++)
            {
                var info = CellInfos[i];
                if (info.Status == Status.Insert) info.Index = i;
                else if (info.Index != i)
                {
                    info.Index = i;
                    info.Status = Status.Update;
                }
            }
            foreach (var area in ChildAreaCellInfos)
                area.Index = FindCellInfo(area.Node.Id).Index;
            // RVA: 0x22A5798
            ChildAreaCellInfos.Sort((info, cellInfo) => info.Index - cellInfo.Index);
        }

        // RVA: 0x22A2580
        public virtual void Collapse(AccordionListNode node, bool allDescendant = false)
        {
            CollapseCore(node, allDescendant);
            node.IsExpand = false;
            for (int i = 0; i < CellInfos.Count; i++)
            {
                var info = CellInfos[i];
                if (info.Index == i) continue;
                info.Index = i;
                info.Status = Status.Update;
            }
            foreach (var area in ChildAreaCellInfos)
                area.Index = FindCellInfo(area.Node.Id).Index;
            // RVA: 0x22A57E8
            ChildAreaCellInfos.Sort((info, cellInfo) => info.Index - cellInfo.Index);
        }

        // RVA: 0x22A28D0
        public virtual void ExpandAll()
        {
            foreach (var info in CellInfos)
            {
                info.Index = int.MinValue;
                info.Status = Status.Normal;
                info.CellReference = null;
                RemoveCellInfo(info.CellPrefab);
            }
            CellInfos.Clear();
            ExpandCore(RootNode, true);
            CellInfos.AddRange(InsertCellInfos);
            InsertCellInfos.Clear();
            for (int i = 0; i < CellInfos.Count; i++) CellInfos[i].Index = i;
        }

        // RVA: 0x22A2B94
        public virtual void CollapseAll()
        {
            foreach (var pair in AllCellInfo)
            {
                var info = pair.Value;
                info.Index = int.MinValue;
                info.Status = Status.Normal;
                info.CellReference = null;
                info.Node.IsExpand = false;
            }
            CellInfos.Clear();
            ChildAreaCellInfos.Clear();
            Expand(RootNode);
        }

        // RVA: 0x22A2D94
        public virtual int CellCountByPrefab(AccordionListCellBase cellPrefab)
        {
            int key = cellPrefab.GetHashCode();
            if (CellCounts.ContainsKey(key)) return CellCounts[key];
            Debug.LogError("invalid args");
            return 0;
        }

        // RVA: 0x22A2E94
        public virtual int FirstIndexAtScrollPosition(float scrollPosition)
        {
            int low = 0, high = CellInfos.Count - 1;
            while (low <= high)
            {
                int mid = low + (high - low) / 2;
                float front = Mathf.Abs(SimplifyCellFrontPosition(CellInfos[mid], true));
                float back = Mathf.Abs(SimplifyCellBackPosition(CellInfos[mid], true));
                if (front <= scrollPosition && back >= scrollPosition) return mid;
                if (back < scrollPosition) low = mid + 1;
                else high = mid - 1;
            }
            return 0;
        }

        // RVA: 0x22A3038
        public virtual int LastIndexByFirstIndex(float scrollPosition, int firstIndex, float simplifyViewportSize)
        {
            int last = cellInfos.Count - 1;
            for (int i = firstIndex; i <= last; i++)
                if (i == last || scrollPosition + simplifyViewportSize < Mathf.Abs(SimplifyCellBackPosition(CellInfos[i], true)))
                    return i;
            return 0;
        }

        // RVA: 0x22A3160
        public virtual void Clear()
        {
            CellInfos.Clear();
            CellCounts.Clear();
            CellPrefabs.Clear();
            InsertCellInfos.Clear();
            RemoveCellInfos.Clear();
            ChildAreaCellInfos.Clear();
            NodeCaches.Clear();
            AllCellInfo.Clear();
            NonIdNodeList.Clear();
            UseNodeList.Clear();
            RootNode.ClearChildren();
            MinimumCellSizes.Clear();
        }

        // RVA: 0x22A333C
        public virtual void SetSingleMode(bool isSingleMode)
        {
            if (isSingleMode) SetSingleModeCore(RootNode);
        }

        // RVA: 0x22A3380
        public virtual float MinimumCellSizeByPrefab(AccordionListCellBase cellPrefab)
        {
            int hash = cellPrefab.GetHashCode();
            if (MinimumCellSizes.TryGetValue(hash, out float size)) return size;
            size = float.MaxValue;
            foreach (var cell in CellInfos)
                if (cell.PrefabHash == hash && size > cell.Size) size = cell.Size;
            MinimumCellSizes.Add(hash, size);
            return size;
        }

        // RVA: 0x22A3578
        public virtual void AncestorsChildAreaCell(AccordionListCellInfo origin, List<AccordionListCellInfo> result)
        {
            var node = origin.Node;
            if (node.HasChildAreaCell) result.Add(FindCellInfo(node.Id, AccordionListCellType.ChildArea));
            var parent = FindCellInfo(node.ParentId);
            if (parent != null) AncestorsChildAreaCell(parent, result);
        }

        // RVA: 0x22A36A0
        public virtual bool IsContainsAncestors(AccordionListCellInfo origin, AccordionListCellInfo target)
            => IsContainsAncestorsCore(origin.Node, target);

        // RVA: 0x22A36F8
        public virtual float ChildAreaSize(AccordionListCellInfo cellInfo)
        {
            float start = SimplifyCellBackPosition(cellInfo, false);
            var optional = FindCellInfo(cellInfo.Node.Id, AccordionListCellType.Optional);
            return Mathf.Abs(SimplifyCellFrontPosition(optional, false) - start);
        }

        // RVA: 0x22A37F8
        public virtual bool IsContainScreen(float screenFront, float screenBack, AccordionListCellInfo cellInfo)
        {
            float front = Mathf.Abs(SimplifyCellFrontPosition(cellInfo, false));
            float back = Mathf.Abs(SimplifyCellBackPosition(cellInfo, false));
            return back >= screenFront && front <= screenBack;
        }

        // RVA: 0x22A38D4
        protected virtual void ExpandCore(AccordionListNode node, bool allDescendant = false)
        {
            if (node.ChildCount == 0) return;
            if (node.HasChildAreaCell) AddCellInfo(FindCellInfo(node.Id, AccordionListCellType.ChildArea));
            for (int i = 0; i < node.ChildrenNode.Count; i++)
            {
                var child = node.ChildrenNode[i];
                var main = FindCellInfo(child.Id);
                int index = main.Index;
                if (index < 0) AddCellInfo(main);
                if (child.IsExpand || allDescendant) ExpandCore(child, allDescendant);
                if (index < 0) AddCellInfo(FindCellInfo(child.Id, AccordionListCellType.Optional));
            }
            node.IsExpand = true;
        }

        // RVA: 0x22A3B44
        protected virtual void CollapseCore(AccordionListNode node, bool allDescendant)
        {
            if (!node.IsExpand && !allDescendant) return;
            if (node.HasChildAreaCell)
            {
                var area = FindCellInfo(node.Id, AccordionListCellType.ChildArea);
                if (area.Index >= 0) RemoveCellInfo(area);
            }
            for (int i = 0; i < node.ChildrenNode.Count; i++)
            {
                var child = node.ChildrenNode[i];
                var main = FindCellInfo(child.Id);
                int index = main.Index;
                if (index >= 0) RemoveCellInfo(main);
                CollapseCore(child, allDescendant);
                if (index >= 0) RemoveCellInfo(FindCellInfo(child.Id, AccordionListCellType.Optional));
                if (allDescendant) child.IsExpand = false;
            }
        }

        // RVA: 0x22A3D98
        protected virtual void SetSingleModeCore(AccordionListNode node)
        {
            if (!node.IsExpand) return;
            bool found = false;
            for (int i = 0; i < node.ChildrenNode.Count; i++)
            {
                var child = node.ChildrenNode[i];
                if (!child.IsExpand || found) Collapse(child, true);
                else
                {
                    SetSingleModeCore(child);
                    found = true;
                }
            }
        }

        // RVA: 0x22A3EE0
        protected virtual void UpdateCellInfo(AccordionListCellBase cellPrefab, int prefabHash)
        {
            if (prefabHash == 0) return;
            if (CellPrefabs.Contains(cellPrefab)) CellCounts[prefabHash]++;
            else
            {
                CellPrefabs.Add(cellPrefab);
                CellCounts.Add(prefabHash, 1);
            }
        }

        // RVA: 0x22A4014
        protected virtual void RemoveCellInfo(AccordionListCellBase cellPrefab)
        {
            if (cellPrefab == null) return;
            int key = cellPrefab.GetHashCode();
            CellCounts[key]--;
            if (CellCounts[key] != 0) return;
            CellPrefabs.Remove(cellPrefab);
            CellCounts.Remove(key);
        }

        // RVA: 0x22A4184
        protected virtual void CreateNodeTree()
        {
            AddToNodeIdTable(RootNode);
            foreach (var node in UseNodeList) SearchForNonIdNodes(node);
            SetIdToNonIdNodes();
            foreach (var node in UseNodeList) AddToNodeIdTable(node);
            foreach (var node in UseNodeList) CreateParentChildRelationship(node);
            RefreshParentIds(RootNode);
            UseNodeList.Clear();
        }

        // RVA: 0x22A4470
        protected virtual void RefreshParentIds(AccordionListNode node)
        {
            if (node.ChildCount == 0) return;
            for (int i = 0; i < node.ChildrenNode.Count; i++)
            {
                var child = node.ChildrenNode[i];
                child.SetParentId(node.Id);
                RefreshParentIds(child);
            }
        }

        // RVA: 0x22A459C
        protected virtual void SearchForNonIdNodes(AccordionListNode node)
        {
            if (node.Id == int.MinValue) nonIdNodeList.Add(node);
            if (node.ChildCount == 0) return;
            for (int i = 0; i < node.ChildrenNode.Count; i++) SearchForNonIdNodes(node.ChildrenNode[i]);
        }

        // RVA: 0x22A46D0
        protected virtual void SetDefaultExpand(AccordionListNode node)
        {
            if (node.ChildCount == 0) return;
            for (int i = 0; i < node.ChildrenNode.Count; i++)
            {
                var child = node.ChildrenNode[i];
                if (child.IsExpand) SetExpandAncestorsNode(child);
                SetDefaultExpand(child);
            }
        }

        // RVA: 0x22A4800
        protected virtual void SetExpandAncestorsNode(AccordionListNode node)
        {
            var parent = FindNodeWithID(node.ParentId);
            if (parent == null || parent.IsExpand) return;
            parent.IsExpand = true;
            SetExpandAncestorsNode(parent);
        }

        // RVA: 0x22A48A4
        protected virtual void AddToNodeIdTable(AccordionListNode node)
        {
            NodeCaches.Add(node.Id, node);
            if (node.ChildCount == 0) return;
            for (int i = 0; i < node.ChildrenNode.Count; i++) AddToNodeIdTable(node.ChildrenNode[i]);
        }

        // RVA: 0x22A49E4
        protected virtual void CreateParentChildRelationship(AccordionListNode node)
        {
            if (NodeCaches.TryGetValue(node.ParentId, out var parent)) parent.AddChild(node);
            else Debug.LogErrorFormat("can't find parent node id {0}", node.ParentId.ToString());
        }

        // RVA: 0x22A4B64
        protected virtual void AddAllCellInfo()
        {
            var root = RootNode.ToCellInfo();
            AllCellInfo.Add(new CellInfo(RootNode.Id, AccordionListCellType.Main), root);
            AddChildrenCellInfo(root);
        }

        // RVA: 0x22A4CFC
        protected virtual void AddChildrenCellInfo(AccordionListCellInfo cellInfo)
        {
            var node = cellInfo.Node;
            if (node.ChildCount == 0) return;
            var padding = CreateChildrenPadding(cellInfo);
            for (int i = 0; i < node.ChildCount; i++)
            {
                var child = node.ChildrenNode[i];
                bool last = i == node.ChildCount - 1;
                var main = CreateMainCellInfo(child, padding, i == 0, last);
                AllCellInfo.Add(new CellInfo(child.Id, AccordionListCellType.Main), main);
                if (child.HasChildAreaCell)
                {
                    var area = CreateChildAreaCellInfo(child, padding);
                    AllCellInfo.Add(new CellInfo(child.Id, AccordionListCellType.ChildArea), area);
                }
                var optional = CreateOptionalCellInfo(child, padding, i == 0, last);
                AllCellInfo.Add(new CellInfo(child.Id, AccordionListCellType.Optional), optional);
                AddChildrenCellInfo(main);
            }
        }

        // RVA: 0x22A4FD8
        protected virtual void SetIdToNonIdNodes()
        {
            int id = -1;
            foreach (var node in NonIdNodeList)
            {
                while (NodeCaches.ContainsKey(id)) id--;
                node.SetID(id--);
            }
            NonIdNodeList.Clear();
        }

        // RVA: 0x22A516C
        protected virtual void AddCellInfo(AccordionListCellInfo cellInfo)
        {
            if (cellInfo.CellType == AccordionListCellType.ChildArea) ChildAreaCellInfos.Add(cellInfo);
            else
            {
                cellInfo.Status = Status.Insert;
                InsertCellInfos.Add(cellInfo);
            }
            UpdateCellInfo(cellInfo.CellPrefab, cellInfo.PrefabHash);
        }

        // RVA: 0x22A5268
        protected virtual void RemoveCellInfo(AccordionListCellInfo cellInfo)
        {
            if (cellInfo.CellType == AccordionListCellType.ChildArea)
            {
                RemoveCellInfos.Add(cellInfo);
                ChildAreaCellInfos.Remove(cellInfo);
                RemoveCellInfo(cellInfo.CellPrefab);
                cellInfo.Size = 0f;
                return;
            }
            cellInfo.Status = Status.Remove;
            RemoveCellInfos.Add(cellInfo);
            CellInfos.Remove(cellInfo);
            RemoveCellInfo(cellInfo.CellPrefab);
        }

        // RVA: 0x22A5408
        protected virtual bool IsContainsAncestorsCore(AccordionListNode origin, AccordionListCellInfo target)
        {
            if (origin.Id == target.Node.Id) return true;
            var parent = FindCellInfo(origin.ParentId);
            return parent != null && IsContainsAncestorsCore(parent.Node, target);
        }

        protected abstract AccordionListCellInfo CreateMainCellInfo(AccordionListNode node, Padding padding, bool isFirstNode, bool isLastNode);
        protected abstract AccordionListCellInfo CreateOptionalCellInfo(AccordionListNode node, Padding padding, bool isFirstNode, bool isLastNode);
        protected abstract AccordionListCellInfo CreateChildAreaCellInfo(AccordionListNode node, Padding padding);
        public abstract void CalculateCellPosition(Padding padding, Vector2 cellPivot);
        protected abstract Padding CreateChildrenPadding(AccordionListCellInfo cellInfo);
        public abstract Vector2 CellFrontPosition(AccordionListCellInfo cellInfo, bool withSpacing);
        public abstract Vector2 CellBackPosition(AccordionListCellInfo cellInfo, bool withSpacing);
        public abstract float SimplifyCellFrontPosition(AccordionListCellInfo cellInfo, bool withSpacing);
        public abstract float SimplifyCellBackPosition(AccordionListCellInfo cellInfo, bool withSpacing);

        // RVA: 0x22A54F0
        protected AccordionListCellInfoModel() { }
    }
}
