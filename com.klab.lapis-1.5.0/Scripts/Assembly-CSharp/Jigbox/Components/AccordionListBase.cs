using System;
using System.Collections.Generic;
using Jigbox.Delegatable;
using Jigbox.UIControl;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    [DisallowMultipleComponent]
    public abstract class AccordionListBase : MonoBehaviour, IAccordionList
    {
        protected static readonly Vector2 cellPivot; // 0x0
        protected static readonly int interpolation; // 0x8

        private ScrollRect scrollRect;                                   // 0x18
        private RectTransform viewport;                                  // 0x20
        private RectTransform content;                                   // 0x28
        [UnityEngine.SerializeField] private RectTransform childAreaContent;                          // 0x30
        private AccordionListChildAreaTransitionBase childAreaTransitionBase; // 0x38
        private AccordionListTransitionBase transitionBase;              // 0x40
        private AccordionListTransitionHandlerBase transitionHandler;    // 0x48
        [UnityEngine.SerializeField] private RectTransform clippingArea;                              // 0x50
        [UnityEngine.SerializeField] private RectTransform notClippingArea;                           // 0x58
        [UnityEngine.SerializeField] private RaycastValidator raycastValidator;                       // 0x60
        [UnityEngine.SerializeField] private Padding padding;                                         // 0x68
        [UnityEngine.SerializeField] private bool isSingleMode;                                       // 0x78
        [UnityEngine.SerializeField] protected DelegatableList onUpdateCellDelegates;                 // 0x80
        [UnityEngine.SerializeField] protected DelegatableList onUpdateCellSizeDelegates;             // 0x88
        [UnityEngine.SerializeField] private DelegatableList onStartExpandDelegates;                  // 0x90
        [UnityEngine.SerializeField] private DelegatableList onCompleteExpandDelegates;               // 0x98
        [UnityEngine.SerializeField] private DelegatableList onStartCollapseDelegates;                // 0xA0
        [UnityEngine.SerializeField] private DelegatableList onCompleteCollapseDelegates;             // 0xA8
        private bool isTransition;                                       // 0xB0
        private readonly Dictionary<int, AccordionListCellPool> cellPools;       // 0xB8
        private readonly HashSet<AccordionListCellBase> visibleCellHashSet;      // 0xC0
        private readonly List<AccordionListCellBase> removeTargets;              // 0xC8
        private readonly List<AccordionListCellInfo> ancestorsChildAreaCells;    // 0xD0

        // RVA: 0x16CD084
        protected ScrollRect ScrollRect
        {
            get
            {
                if (scrollRect == null) scrollRect = GetComponent<ScrollRect>();
                return scrollRect;
            }
        }

        // RVA: 0x16CD11C
        protected RectTransform Viewport
        {
            get
            {
                if (viewport == null && ScrollRect != null) viewport = ScrollRect.viewport;
                return viewport;
            }
        }

        // RVA: 0x16CD1B4
        protected RectTransform Content
        {
            get
            {
                if (content == null && ScrollRect != null) content = ScrollRect.content;
                return content;
            }
        }

        // RVA: 0x16CD24C
        public virtual RectTransform ChildAreaContent
        {
            get
            {
                if (childAreaContent == null) Debug.LogError("please set childAreaContent in inspector");
                return childAreaContent;
            }
            // RVA: 0x16CD2FC
            set => childAreaContent = value;
        }

        // RVA: 0x16CD304
        protected virtual AccordionListChildAreaTransitionBase ChildAreaTransitionBase
        {
            get
            {
                if (childAreaTransitionBase == null) childAreaTransitionBase = GetComponent<AccordionListChildAreaTransitionBase>();
                return childAreaTransitionBase;
            }
        }

        // RVA: 0x16CD39C
        protected virtual AccordionListTransitionBase TransitionBase
        {
            get
            {
                if (transitionBase == null) transitionBase = GetComponent<AccordionListTransitionBase>();
                if (transitionBase != null) transitionBase.SetHandler(TransitionHandler);
                return transitionBase;
            }
        }

        // RVA: 0x16CD498
        protected virtual AccordionListTransitionHandlerBase TransitionHandler
        {
            get
            {
                if (transitionHandler == null) transitionHandler = GetComponent<AccordionListTransitionHandlerBase>();
                if (transitionHandler != null)
                    transitionHandler.Init(ClippingArea, NotClippingArea, Content,
                        OnCompleteExpand, OnCompleteCollapse);
                return transitionHandler;
            }
        }

        // RVA: 0x16CD62C
        public virtual RectTransform ClippingArea
        {
            get
            {
                if (clippingArea == null) Debug.LogError("please set clippingArea in inspector");
                return clippingArea;
            }
            // RVA: 0x16CD6DC
            set => clippingArea = value;
        }

        // RVA: 0x16CD6E4
        public virtual RectTransform NotClippingArea
        {
            get
            {
                if (notClippingArea == null) Debug.LogError("please set notClippingArea in inspector");
                return notClippingArea;
            }
            // RVA: 0x16CD794
            set => notClippingArea = value;
        }

        // RVA: 0x16CD79C
        public virtual RaycastValidator RaycastValidator
        {
            get
            {
                if (raycastValidator == null) Debug.LogError("please AddComponent RaycastValidator in inspector");
                return raycastValidator;
            }
            // RVA: 0x16CD84C
            set => raycastValidator = value;
        }

        // RVA: 0x16CD854 / 0x16CD860
        public Padding Padding { get => padding; set => padding = value; }

        // RVA: 0x16CD868 / 0x16CD870
        public bool IsSingleMode
        {
            get => isSingleMode;
            set
            {
                isSingleMode = value;
                if (Model != null) Model.SetSingleMode(value);
            }
        }

        // RVA: 0x16CD8BC
        public DelegatableList OnUpdateCellDelegates => onUpdateCellDelegates;
        // RVA: 0x16CD8C4
        public DelegatableList OnUpdateCellSizeDelegates => onUpdateCellSizeDelegates;
        // RVA: 0x16CD8CC
        public DelegatableList OnStartExpandDelegates => onStartExpandDelegates;
        // RVA: 0x16CD8D4
        public DelegatableList OnCompleteExpandDelegates => onCompleteExpandDelegates;
        // RVA: 0x16CD8DC
        public DelegatableList OnStartCollapseDelegates => onStartCollapseDelegates;
        // RVA: 0x16CD8E4
        public DelegatableList OnCompleteCollapseDelegates => onCompleteCollapseDelegates;

        // RVA: 0x16CD8EC / 0x16CD8F4
        public virtual bool IsTransition { get => isTransition; protected set => isTransition = value; }
        // RVA: 0x16CD900
        protected virtual Dictionary<int, AccordionListCellPool> CellPools => cellPools;
        // RVA: 0x16CD908
        public virtual HashSet<AccordionListCellBase> VisibleCellHashSet => visibleCellHashSet;
        // RVA: 0x16CD910
        protected List<AccordionListCellBase> RemoveTargets => removeTargets;
        // RVA: 0x16CDBFC
        protected virtual List<AccordionListCellInfo> AncestorsChildAreaCells => ancestorsChildAreaCells;
        // RVA: 0x16CDC04
        protected virtual float ExpandVisibleSize => ExpandClippingAreaSize;

        // RVA: 0x16CD918
        public virtual Vector2 ScrollPosition
        {
            get
            {
                // 反汇编：x = 宽度差 * pivot 差 - localPosition.x；
                // y = localPosition.y + 高度差 * (1 - pivot) 差（纵向使用反向 pivot）。
                var parent = Content.parent as RectTransform;
                Vector2 localPosition = Content.localPosition;
                Rect contentRect = Content.rect;
                Vector2 contentPivot = Content.pivot;
                Rect parentRect = parent.rect;
                Vector2 parentPivot = parent.pivot;
                float x = contentRect.width * contentPivot.x - parentRect.width * parentPivot.x;
                float y = contentRect.height * (1f - contentPivot.y)
                          - parentRect.height * (1f - parentPivot.y);
                return new Vector2(x - localPosition.x, localPosition.y + y);
            }
        }

        // RVA: 0x16CDB0C
        protected virtual bool IsValidScroll
        {
            get
            {
                var vp = Viewport;
                var ct = Content;
                if (vp == null || ct == null) return false;
                return vp.rect.width < ct.rect.width || vp.rect.height < ct.rect.height;
            }
        }

        protected abstract AccordionListCellInfoModel Model { get; }
        public abstract float ContentPositionRate { get; }
        public abstract float ContentPreferredSize { get; }
        protected abstract Vector2 ContentFitSizeDelta { get; }
        protected abstract float SimplifyViewportSize { get; }
        protected abstract float SimplifyContentSize { get; }
        protected abstract float SimplifyScrollPosition { get; }
        protected abstract float ExpandClippingAreaSize { get; }
        protected abstract float CollapseClippingAreaSize { get; }
        protected abstract float CollapseSize { get; }
        protected abstract float PaddingFront { get; }
        protected abstract Vector2 ScrollOriginPoint { get; }
        protected abstract float SimplifyCellPosition(int index);
        protected abstract void UpdateCellTransformInCalculateSize(AccordionListCellBase instance);
        protected abstract void UpdateContentAnchoredPosition(float scrollPosition);
        protected abstract void UpdateCellTransform(AccordionListCellBase instance, AccordionListCellInfo cellInfo);
        protected abstract void RelegateToOutOfContent(AccordionListCellBase instance, float viewportSize);
        protected abstract Vector3 CalculateJumpPositionByRate(float rate, float offsetSize = 0);
        protected abstract void UpdateScrollingEnabled();
        protected abstract float UpdateScrollPositionByCollapse(Vector2 firstPosition, Vector2 lastPosition, float simplifyScrollPosition);

        // RVA: 0x146C074 (AddNodeList<object>)
        // 反汇编：取 Model（槽 83）后按共享泛型方法描述符转调 Model.AddNodeList<T>，无其它逻辑。
        public virtual void AddNodeList<T>(IEnumerable<T> nodes) where T : AccordionListNode
        {
            Model.AddNodeList(nodes);
        }

        // RVA: 0x16CDC14
        public virtual void Expand(int nodeId, bool useTransition = true)
        {
            var node = Model.FindNodeWithID(nodeId);
            if (node == null)
            {
                Debug.LogWarningFormat("can't find node id {0}", nodeId.ToString());
                return;
            }
            Expand(node, useTransition);
        }

        // RVA: 0x16CDD70
        public virtual void Expand(AccordionListNode node, bool useTransition = true)
        {
            if (IsTransition) return;
            if (isSingleMode)
            {
                Model.CollapseBrotherNode(node);
                if (Model.RemoveCellInfos.Count > 0)
                {
                    CalculateCellPosition();
                    CalculateContentSize();
                    UpdateCollapseCells(false, null);
                    OnCompleteCollapse(null);
                }
            }

            var info = Model.FindCellInfo(node.Id);
            if (info != null)
            {
                if (info.Index < 0 && !info.HasCellReference)
                {
                    JumpByNodeId(node.Id, -1f);
                    SyncScrollPosition(SimplifyScrollPosition);
                }
                if (node.IsExpand) return;
            }
            else
            {
                JumpByNodeId(node.Id, -1f);
                SyncScrollPosition(SimplifyScrollPosition);
            }

            OnNotifyStartExpand(info);
            OnNotifyStartExpand(Model.FindCellInfo(node.Id, AccordionListCellType.Optional));

            bool validTransition = useTransition && TransitionBase != null;
            Model.Expand(node);
            CalculateActuallyCellSize();
            PoolCells();
            CalculateCellPosition();
            CalculateContentSize();
            RepositionIfNeeded();
            UpdateExpandCells(validTransition, info);

            if (Model.RemoveCellInfos.Count > 0)
            {
                var removed = Model.RemoveCellInfos[0];
                if (removed != null && removed.CellReference != null)
                    removed.CellReference.RectTransform.SetAsLastSibling();
            }

            if (validTransition) StartExpandTransition(info);
            else OnCompleteExpand(info);
        }

        // RVA: 0x16CE18C
        public virtual void Collapse(int nodeId, bool useTransition = true)
            => Collapse(Model.FindNodeWithID(nodeId), useTransition);

        // RVA: 0x16CE200
        public virtual void Collapse(AccordionListNode node, bool useTransition = true)
        {
            if (IsTransition || node == null || !node.IsExpand) return;
            var info = Model.FindCellInfo(node.Id);
            if (info.Index < 0 && !info.HasCellReference)
            {
                JumpByNodeId(node.Id, -1f);
                SyncScrollPosition(SimplifyScrollPosition);
            }
            OnNotifyStartCollapse(info);
            var optional = Model.FindCellInfo(node.Id, AccordionListCellType.Optional);
            OnNotifyStartCollapse(optional);

            bool validTransition = useTransition && TransitionBase != null;
            Model.Collapse(node, false);
            PoolCells();
            CalculateCellPosition();
            CalculateContentSize();
            UpdateCollapseCells(validTransition, info);

            if (Model.RemoveCellInfos.Count > 0)
            {
                var removed = Model.RemoveCellInfos[0];
                if (removed != null && removed.CellReference != null)
                    removed.CellReference.RectTransform.SetAsLastSibling();
            }

            if (validTransition) StartCollapseTransition(info);
            else OnCompleteCollapse(info);
        }

        // RVA: 0x16CE51C
        public virtual void ExpandAll()
        {
            if (isSingleMode)
            {
                Debug.LogWarning("can't use in single open mode");
                return;
            }
            Model.CollapseAll();
            RefreshCells(false);
            JumpByIndex(0, 0f);
        }

        // RVA: 0x16CE5FC
        public virtual void CollapseAll()
        {
            Model.ExpandAll();
            RefreshCells(false);
            JumpByIndex(0, 0f);
        }

        // RVA: 0x16CE670
        public virtual void FillCells()
        {
            if (Model.CellInfos.Count >= 1) RefreshCells(false);
            else
            {
                Model.LayoutCellFromRootNode(isSingleMode);
                LayoutCells();
            }
        }

        // RVA: 0x16CE740
        public virtual void RefreshCells(bool destroyCaches = false)
        {
            Model.Clear();
            foreach (var pool in CellPools.Values)
            {
                if (destroyCaches) pool.RemoveAll();
                else pool.Remove();
            }
            VisibleCellHashSet.Clear();
            LayoutCells();
        }

        // RVA: 0x16CE8E4
        public virtual void AddUpdateCellEvent(EventDelegate<AccordionListCellBase, AccordionListNode>.Callback callback)
            => onUpdateCellDelegates.Add(new AccordionListUpdateDelegate(callback));
        // RVA: 0x16CE968
        public virtual void AddUpdateCellSizeEvent(EventDelegate<AccordionListCellBase, AccordionListNode>.Callback callback)
            => onUpdateCellSizeDelegates.Add(new AccordionListUpdateDelegate(callback));
        // RVA: 0x16CE9EC
        public virtual void AddOnStartExpandEvent(EventDelegate<AccordionListCellBase, AccordionListNode>.Callback callback)
            => onStartExpandDelegates.Add(new AccordionListUpdateDelegate(callback));
        // RVA: 0x16CEA70
        public virtual void AddOnCompleteExpandEvent(EventDelegate<AccordionListCellBase, AccordionListNode>.Callback callback)
            => onCompleteExpandDelegates.Add(new AccordionListUpdateDelegate(callback));
        // RVA: 0x16CEAF4
        public virtual void AddOnStartCollapseEvent(EventDelegate<AccordionListCellBase, AccordionListNode>.Callback callback)
            => onStartCollapseDelegates.Add(new AccordionListUpdateDelegate(callback));
        // RVA: 0x16CEB78
        public virtual void AddOnCompleteCollapseEvent(EventDelegate<AccordionListCellBase, AccordionListNode>.Callback callback)
            => onCompleteCollapseDelegates.Add(new AccordionListUpdateDelegate(callback));

        // RVA: 0x16CEBFC
        public virtual void Clear()
        {
            if (Model.CellInfos.Count == 0) return;
            ScrollRect.StopMovement();
            foreach (var pool in CellPools.Values) pool.RemoveAll();
            VisibleCellHashSet.Clear();
            Model.Clear();
            CalculateContentSize();
        }

        // RVA: 0x16CEDC8
        public virtual void JumpByRate(float rate)
        {
            if (Model.CellInfos.Count == 0) return;
            ScrollRect.StopMovement();
            Content.localPosition = CalculateJumpPositionByRate(rate, 0f);
            float scroll = SimplifyScrollPosition;
            int first = FirstIndexAtScrollPosition(scroll);
            int last = LastIndexByFirstIndex(scroll, first, SimplifyViewportSize);
            UpdateCellsBySpan(first, last);
        }

        // RVA: 0x16CEF28
        public virtual void JumpByNodeId(int nodeId, float viewportOffset = 0f)
        {
            if (Model.CellInfos.Count == 0) return;
            var info = Model.FindCellInfo(nodeId);
            if (info == null)
            {
                Debug.LogWarningFormat("can't find node id {0}", nodeId.ToString());
                return;
            }
            ScrollRect.StopMovement();
            if (info.Index < 0) ExpandAncestors(info);
            JumpByIndex(info.Index, viewportOffset);
        }

        // RVA: 0x16CF120
        protected virtual void ExpandAncestors(AccordionListCellInfo cellInfo)
        {
            Model.ExpandAncestors(cellInfo.Node, isSingleMode);
            CalculateActuallyCellSize();
            PoolCells();
            CalculateCellPosition();
            CalculateContentSize();
            if (Model.RemoveCellInfos.Count >= 1)
            {
                UpdateCollapseCells(false, null);
                OnCompleteCollapse(null);
            }
            UpdateExpandCells(false, cellInfo);
            OnCompleteExpand(cellInfo);
            UpdateScrollingEnabled();
            RepositionIfNeeded();
        }

        // RVA: 0x16CF2D4
        protected virtual void OnCompleteExpand(AccordionListCellInfo targetCellInfo)
        {
            if (ChildAreaTransitionBase != null) ChildAreaTransitionBase.ForceComplete();
            foreach (var info in Model.CellInfos)
                if (info.HasCellReference) SetParentToContent(info.CellReference.RectTransform);
            foreach (var info in Model.ChildAreaCellInfos)
                if (info.HasCellReference) SetParentToChildAreaContent(info.CellReference.RectTransform);
            RelegateToOutOfContent();
            UpdateScrollingEnabled();
            if (targetCellInfo != null)
            {
                OnNotifyCompleteExpand(targetCellInfo);
                OnNotifyCompleteExpand(Model.FindCellInfo(targetCellInfo.Node.Id, AccordionListCellType.ChildArea));
            }
            Model.LayoutCellFromRootNode(false);
            Model.RemoveCellInfos.Clear();
        }

        // RVA: 0x16CF6BC
        protected virtual void OnCompleteCollapse(AccordionListCellInfo targetCellInfo)
        {
            if (ChildAreaTransitionBase != null) ChildAreaTransitionBase.ForceComplete();
            foreach (var info in Model.RemoveCellInfos)
            {
                if (info.HasCellReference)
                {
                    if (info.CellType == AccordionListCellType.ChildArea)
                        SetParentToChildAreaContent(info.CellReference.RectTransform);
                    else SetParentToContent(info.CellReference.RectTransform);
                }
                ReleaseCell(info);
                info.Index = int.MinValue;
                info.CellReference = null;
            }
            Model.RemoveCellInfos.Clear();
            foreach (var info in Model.CellInfos)
                if (info.HasCellReference) SetParentToContent(info.CellReference.RectTransform);
            foreach (var info in Model.ChildAreaCellInfos)
                if (info.HasCellReference) SetParentToChildAreaContent(info.CellReference.RectTransform);
            RelegateToOutOfContent();
            UpdateScrollingEnabled();
            RepositionIfNeeded();
            if (targetCellInfo != null)
            {
                OnNotifyCompleteCollapse(targetCellInfo);
                OnNotifyCompleteCollapse(Model.FindCellInfo(targetCellInfo.Node.Id, AccordionListCellType.ChildArea));
            }
            Model.LayoutCellFromRootNode(false);
            Model.RemoveCellInfos.Clear();
        }

        // RVA: 0x16CFCD4
        protected virtual void SetParentToClippingArea(Transform target) => target.SetParent(ClippingArea, true);
        // RVA: 0x16CFD18
        protected virtual void SetParentToNotClippingArea(Transform target) => target.SetParent(NotClippingArea, true);
        // RVA: 0x16CFD5C
        protected virtual void SetParentToContent(Transform target) => target.SetParent(Content, true);
        // RVA: 0x16CFD94
        protected virtual void SetParentToChildAreaContent(Transform target) => target.SetParent(ChildAreaContent, true);

        // RVA: 0x16CFDD8
        // 反汇编要点：首段遍历 Model.ChildAreaCellInfos（槽 5）；第二段只处理非 Normal 的状态，
        // 首个 Insert 项定位裁剪区 anchoredPosition，每个 Insert 项按 CellBackPosition - offset 设定 sizeDelta；
        // 越界且无实例时直接跳到收尾；Status==Update 且允许过渡时把实例移回非裁剪区；
        // 收尾对 Insert 项的 ChildArea 子单元格重新挂到裁剪区，最后把状态复位为 Normal。
        protected virtual void UpdateExpandCells(bool validTransition, AccordionListCellInfo targetCellInfo)
        {
            float visible = ExpandVisibleSize;
            float scroll = ExpandSimplifyScrollPosition(targetCellInfo);
            int first = FirstIndexAtScrollPosition(scroll);
            int last = LastIndexByFirstIndex(scroll, first, visible);
            float screenFront = Mathf.Abs(scroll);
            float screenBack = visible + screenFront;

            foreach (var info in Model.ChildAreaCellInfos)
            {
                if (Model.IsContainScreen(screenFront, screenBack, info)) UpdateCellItem(info);
                if (targetCellInfo.Index > info.Index) continue;
                if (!validTransition || !info.HasCellReference) continue;
                if (Model.IsContainsAncestors(targetCellInfo, info)) continue;
                UpdateCellItem(info);
                SetParentToNotClippingArea(info.CellReference.RectTransform);
            }

            Vector2 offset = Vector2.zero;
            bool placed = false;
            foreach (var info in Model.CellInfos)
            {
                if (info.Status == AccordionListCellInfo.CellInfoStatus.Normal) continue;

                bool inserted = info.Status == AccordionListCellInfo.CellInfoStatus.Insert && validTransition;
                if (inserted && !placed)
                {
                    offset = Model.CellFrontPosition(info, true);
                    ClippingArea.anchoredPosition = offset;
                    placed = true;
                }
                if (inserted)
                {
                    Vector2 back = Model.CellBackPosition(info, true);
                    Vector2 size = back - offset;
                    ClippingArea.sizeDelta = new Vector2(Mathf.Abs(size.x), Mathf.Abs(size.y));
                }

                bool outside = info.Index < first || info.Index > last;
                if (!outside || info.HasCellReference)
                {
                    UpdateCellItem(info);
                    if (inserted && info.HasCellReference)
                        SetParentToClippingArea(info.CellReference.RectTransform);
                    if (info.Status == AccordionListCellInfo.CellInfoStatus.Update &&
                        validTransition && info.HasCellReference)
                        SetParentToNotClippingArea(info.CellReference.RectTransform);
                }

                if (inserted)
                {
                    var node = info.Node;
                    if (node.HasChildAreaCell && node.IsExpand)
                    {
                        var childArea = Model.FindCellInfo(node.Id, AccordionListCellType.ChildArea);
                        if (childArea.HasCellReference)
                            SetParentToClippingArea(childArea.CellReference.RectTransform);
                    }
                }

                info.Status = AccordionListCellInfo.CellInfoStatus.Normal;
            }

            if (!validTransition) UpdateContentAnchoredPosition(scroll);
        }

        // RVA: 0x16D06A8
        // 反汇编要点：有效过渡时先按 RemoveCellInfos（槽 14）重设裁剪区：
        // 子区域项仅在节点 Id 不同时挂到裁剪区；普通项用首个项的 CellFrontPosition 定位 anchoredPosition，
        // 每项按 CellBackPosition - offset 更新 sizeDelta。
        // 之后以 CollapsedSimplifyScrollPosition 计算可见区间，遍历 ChildAreaCellInfos 处理祖先关系，
        // 再遍历 CellInfos 处理越界回收与 Status==Update 的挂载，最后把状态复位为 Normal。
        protected virtual void UpdateCollapseCells(bool validTransition, AccordionListCellInfo targetCellInfo)
        {
            Vector2 offset = Vector2.zero;
            bool placed = false;
            if (validTransition)
            {
                foreach (var info in Model.RemoveCellInfos)
                {
                    if (info.CellType == AccordionListCellType.ChildArea)
                    {
                        if (targetCellInfo.Node.Id == info.Node.Id) continue;
                    }
                    else
                    {
                        if (!placed)
                        {
                            offset = Model.CellFrontPosition(info, true);
                            ClippingArea.anchoredPosition = offset;
                        }
                        Vector2 back = Model.CellBackPosition(info, true);
                        Vector2 size = back - offset;
                        ClippingArea.sizeDelta = new Vector2(Mathf.Abs(size.x), Mathf.Abs(size.y));
                        placed = true;
                    }
                    if (info.HasCellReference)
                        SetParentToClippingArea(info.CellReference.RectTransform);
                }
            }

            float scroll = CollapsedSimplifyScrollPosition(targetCellInfo);
            float visible = SimplifyViewportSize;
            float screenFront = Mathf.Abs(scroll);
            float screenBack = screenFront + visible;

            foreach (var info in Model.ChildAreaCellInfos)
            {
                if (Model.IsContainScreen(screenFront, screenBack, info)) UpdateCellItem(info);
                if (!validTransition || targetCellInfo.Index > info.Index) continue;
                if (!info.HasCellReference) continue;
                if (Model.IsContainsAncestors(targetCellInfo, info)) continue;
                UpdateCellItem(info);
                SetParentToNotClippingArea(info.CellReference.RectTransform);
            }

            int first = FirstIndexAtScrollPosition(scroll);
            int last = LastIndexByFirstIndex(scroll, first, SimplifyViewportSize);
            foreach (var info in Model.CellInfos)
            {
                if (info.Status == AccordionListCellInfo.CellInfoStatus.Normal &&
                    (info.Index < first || info.Index > last))
                    continue;

                bool outside = info.Index < first || info.Index > last;
                if (outside && !info.HasCellReference)
                {
                    info.Status = AccordionListCellInfo.CellInfoStatus.Normal;
                    continue;
                }

                UpdateCellItem(info);
                if (validTransition && info.Status == AccordionListCellInfo.CellInfoStatus.Update &&
                    info.HasCellReference)
                    SetParentToNotClippingArea(info.CellReference.RectTransform);

                info.Status = AccordionListCellInfo.CellInfoStatus.Normal;
            }

            if (!validTransition) UpdateContentAnchoredPosition(scroll);
        }

        // RVA: 0x16D0F8C
        protected virtual void StartExpandTransition(AccordionListCellInfo cellInfo)
        {
            IsTransition = true;
            if (TransitionHandler != null) TransitionHandler.SetCellInfo(cellInfo);
            if (TransitionBase != null) TransitionBase.ExpandTransition(CollapseClippingAreaSize, ExpandClippingAreaSize);
            OnNotifyStartExpand(cellInfo);
        }

        // RVA: 0x16D1144
        protected virtual void StartCollapseTransition(AccordionListCellInfo cellInfo)
        {
            IsTransition = true;
            if (TransitionHandler != null) TransitionHandler.SetCellInfo(cellInfo);
            if (TransitionBase != null) TransitionBase.CollapseTransition(ExpandClippingAreaSize, CollapseClippingAreaSize);
            OnNotifyStartCollapse(cellInfo);
        }

        // RVA: 0x16D12D8
        protected virtual void LayoutCells()
        {
            if (Model.CellInfos.Count == 0) return;
            ScrollRect.StopMovement();
            CalculateActuallyCellSize();
            PoolCells();
            CalculateCellPosition();
            CalculateContentSize();
            RepositionIfNeeded();
            UpdateScrollingEnabled();
            float scroll = SimplifyScrollPosition;
            int first = FirstIndexAtScrollPosition(scroll);
            int last = LastIndexByFirstIndex(scroll, first, SimplifyViewportSize);
            UpdateCellsBySpan(first, last);
            foreach (var info in Model.CellInfos)
                info.Status = AccordionListCellInfo.CellInfoStatus.Normal;
            _ = TransitionBase;
        }

        // RVA: 0x16D1554
        protected virtual void JumpByIndex(int index, float viewportOffset = 0f)
        {
            if (Model.CellInfos.Count == 0) return;
            ScrollRect.StopMovement();
            Content.localPosition = ContentPositionByIndex(index, viewportOffset);
            float scroll = SimplifyScrollPosition;
            int first = FirstIndexAtScrollPosition(scroll);
            int last = LastIndexByFirstIndex(scroll, first, SimplifyViewportSize);
            UpdateCellsBySpan(first, last);
        }

        // RVA: 0x16D1628
        protected virtual float RateByIndex(int index)
        {
            if (Model.CellInfos.Count == 0) return 0f;
            float size = Mathf.Abs(SimplifyCellPosition(index));
            float total = ContentPreferredSize;
            return total <= 0f ? 0f : Mathf.Clamp01(size / total);
        }

        // RVA: 0x16D1750
        // 反汇编：index 先按 CellInfos 数量夹取到 [0, count-1]，rate 取 RateByIndex(clamped)，
        // offsetSize = (SimplifyViewportSize - CellInfos[clamped].Size) * 0.5 * viewportOffset。
        protected virtual Vector3 ContentPositionByIndex(int index, float viewportOffset)
        {
            int clamped = Mathf.Clamp(index, 0, Model.CellInfos.Count - 1);
            float rate = RateByIndex(clamped);
            float viewport = SimplifyViewportSize;
            float size = Model.CellInfos[clamped].Size;
            return CalculateJumpPositionByRate(rate, (viewport - size) * 0.5f * viewportOffset);
        }

        // RVA: 0x16D18D8
        protected virtual void SyncScrollPosition(float scrollPosition)
        {
            float visible = SimplifyViewportSize;
            int first = FirstIndexAtScrollPosition(scrollPosition);
            int last = LastIndexByFirstIndex(scrollPosition, first, visible);
            RemoveTargets.Clear();
            float screenFront = Mathf.Abs(scrollPosition);
            float screenBack = screenFront + visible;
            foreach (var cell in VisibleCellHashSet)
            {
                var info = Model.FindCellInfo(cell.NodeId, cell.CellType);
                if (info == null) continue;
                if (info.CellType == AccordionListCellType.ChildArea)
                {
                    if (!Model.IsContainScreen(screenFront, screenBack, info)) RemoveTargets.Add(cell);
                    continue;
                }
                if (info.Index < first || info.Index > last) RemoveTargets.Add(cell);
            }
            foreach (var cell in RemoveTargets)
                ReleaseCell(Model.FindCellInfo(cell.NodeId, cell.CellType));

            int start = first <= last ? first : first;
            for (int i = start; i <= last; i++)
            {
                if (i < 0 || i >= Model.CellInfos.Count) continue;
                var info = Model.CellInfos[i];
                if (!info.HasCellReference) UpdateCellItem(info);
            }
            for (int i = first; i <= last; i++)
            {
                if (i < 0 || i >= Model.CellInfos.Count) continue;
                var info = Model.CellInfos[i];
                UpdateAncestorsChildAreaCells(info, screenFront, screenBack);
            }
            RelegateToOutOfContent();
        }

        // RVA: 0x16D1E74
        protected virtual void UpdateAncestorsChildAreaCells(AccordionListCellInfo cellInfo, float screenFront, float screenBack)
        {
            if (cellInfo == null || cellInfo.Node.Id == int.MinValue) return;
            if (cellInfo.Node.HasChildAreaCell && cellInfo.Node.HasOptionalCell)
            {
                var main = Model.FindCellInfo(cellInfo.Node.Id, AccordionListCellType.Main);
                if (main != null && !main.HasCellReference &&
                    Model.IsContainScreen(screenFront, screenBack, main))
                    UpdateCellItem(main);
            }
            var area = Model.FindCellInfo(cellInfo.Node.ParentId, AccordionListCellType.ChildArea);
            if (area != null) UpdateAncestorsChildAreaCells(area, screenFront, screenBack);
        }

        // RVA: 0x16D208C
        protected virtual void CalculateActuallyCellSize()
        {
            foreach (var info in Model.CellInfos)
            {
                if (!info.IsVariable || info.Status != AccordionListCellInfo.CellInfoStatus.Normal) continue;
                var cell = TakeCell(info);
                if (cell == null) continue;
                cell.NodeId = info.Node.Id;
                UpdateCellTransformInCalculateSize(cell);
                OnNotifyUpdateCellSize(cell, info.Node);
                info.Size = cell.CellSize;
                CellPools[info.PrefabHash].Release(cell);
            }
            RelegateToOutOfContent();
        }

        // RVA: 0x16D2414
        protected virtual void UpdateCellsBySpan(int firstIndex, int lastIndex)
        {
            if (Model.CellInfos.Count == 0) return;
            for (int i = firstIndex; i <= lastIndex; i++)
            {
                if (i < 0 || i >= Model.CellInfos.Count) continue;
                UpdateCellItem(Model.CellInfos[i]);
            }
        }

        // RVA: 0x16D2508
        protected virtual void UpdateCellItem(AccordionListCellInfo cellInfo)
        {
            if (cellInfo == null) return;
            if (cellInfo.CellPrefab == null) return;
            if (cellInfo.CellType != AccordionListCellType.ChildArea && cellInfo.CellReference == null)
            {
                var cell = TakeCell(cellInfo);
                VisibleCellHashSet.Add(cell);
                var rect = cell.RectTransform;
                if (cellInfo.CellType == AccordionListCellType.ChildArea) SetParentToChildAreaContent(rect);
                rect.SetSiblingIndex(cellInfo.Index + 2);
                cell.SetAccordionList(this);
                cell.NodeId = cellInfo.Node.Id;
                cell.CellSize = cellInfo.Size;
                cell.SpacingFront = cellInfo.CurrentSpacingFront;
                UpdateCellTransform(cell, cellInfo);
                OnNotifyUpdateCell(cell, cellInfo.Node);
            }
        }

        // RVA: 0x16D27CC
        protected virtual void RepositionIfNeeded()
        {
            if (IsValidScroll) return;
            JumpByIndex(0, 0f);
        }

        // RVA: 0x16D2820
        protected virtual float ExpandSimplifyScrollPosition(AccordionListCellInfo targetCellInfo)
            => SimplifyScrollPosition;
        // RVA: 0x16D2830
        protected virtual float CollapsedSimplifyScrollPosition(AccordionListCellInfo targetCellInfo)
        {
            float preferred = ContentPreferredSize;
            float scroll = SimplifyScrollPosition;
            float viewport = SimplifyViewportSize;
            float area = Model.CellInfos.Count > 0
                ? Model.CellFrontPosition(Model.CellInfos[0], true).y
                : 0f;
            float first = Model.CellInfos.Count > 0
                ? Model.CellBackPosition(Model.CellInfos[Model.CellInfos.Count - 1], true).y
                : 0f;
            float collapse = UpdateScrollPositionByCollapse(Vector2.zero, new Vector2(0f, preferred), scroll);
            return scroll + viewport <= preferred ? collapse : Mathf.Max(0f, scroll - viewport);
        }

        // RVA: 0x16D29EC .. 0x16D2B18
        protected virtual void OnNotifyUpdateCell(AccordionListCellBase cell, AccordionListNode node)
        {
            if (cell == null) return;
            cell.OnUpdateCell(this, node);
            if (onUpdateCellDelegates.Count < 1) return;
            onUpdateCellDelegates.Execute(new object[] { cell, node });
        }

        // RVA: 0x16D2B18
        protected virtual void OnNotifyUpdateCellSize(AccordionListCellBase cell, AccordionListNode node)
        {
            if (cell == null) return;
            cell.OnUpdateCellSize(this, node);
            if (onUpdateCellSizeDelegates.Count < 1) return;
            onUpdateCellSizeDelegates.Execute(new object[] { cell, node });
        }

        // RVA: 0x16D2C54
        protected virtual void OnNotifyStartExpand(AccordionListCellInfo cellInfo)
        {
            if (cellInfo?.CellReference == null) return;
            cellInfo.CellReference.OnStartExpand(this, cellInfo.Node);
            if (onStartExpandDelegates.Count < 1) return;
            onStartExpandDelegates.Execute(new object[] { cellInfo.CellReference, cellInfo.Node });
        }

        // RVA: 0x16D2E24
        protected virtual void OnNotifyCompleteExpand(AccordionListCellInfo cellInfo)
        {
            if (cellInfo?.CellReference == null) return;
            cellInfo.CellReference.OnCompleteExpand(this, cellInfo.Node);
            if (onCompleteExpandDelegates.Count < 1) return;
            onCompleteExpandDelegates.Execute(new object[] { cellInfo.CellReference, cellInfo.Node });
        }

        // RVA: 0x16D2FF4
        protected virtual void OnNotifyStartCollapse(AccordionListCellInfo cellInfo)
        {
            if (cellInfo?.CellReference == null) return;
            cellInfo.CellReference.OnStartCollapse(this, cellInfo.Node);
            if (onStartCollapseDelegates.Count < 1) return;
            onStartCollapseDelegates.Execute(new object[] { cellInfo.CellReference, cellInfo.Node });
        }

        // RVA: 0x16D31C4
        protected virtual void OnNotifyCompleteCollapse(AccordionListCellInfo cellInfo)
        {
            if (cellInfo?.CellReference == null) return;
            cellInfo.CellReference.OnCompleteCollapse(this, cellInfo.Node);
            if (onCompleteCollapseDelegates.Count < 1) return;
            onCompleteCollapseDelegates.Execute(new object[] { cellInfo.CellReference, cellInfo.Node });
        }

        // RVA: 0x16D3394
        protected virtual void CalculateContentSize() => Content.sizeDelta = ContentFitSizeDelta;
        // RVA: 0x16D33DC
        protected virtual void CalculateCellPosition() => Model.CalculateCellPosition(padding, cellPivot);

        // RVA: 0x16D3490
        protected virtual void PoolCells()
        {
            foreach (var cellPrefab in Model.CellPrefabs)
            {
                int hash = cellPrefab.GetHashCode();
                if (cellPrefab.CellType == AccordionListCellType.ChildArea)
                {
                    if (!CellPools.ContainsKey(hash)) CellPools.Add(hash, new AccordionListCellPool());
                }
                else
                {
                    if (!CellPools.ContainsKey(hash)) CellPools.Add(hash, new AccordionListCellPool());
                    if (!CellPools.ContainsKey(hash)) continue;
                    var pool = CellPools[hash];
                    int need = MaxVisibleInstanceCount(cellPrefab) - pool.Free.Count;
                    for (int i = 0; i < need; i++) pool.Bring(AddCellItem(cellPrefab));
                }
            }
        }

        // RVA: 0x16D383C
        // 反汇编：spacing 取 SpacingFront，若 SpacingFront > SpacingBack 则改用 SpacingBack；
        // 每轮先算 index = Clamp(i + interpolation, 0, count)，再比较 size * i 与 SimplifyViewportSize。
        protected virtual int MaxVisibleInstanceCount(AccordionListCellBase target)
        {
            int count = Model.CellCountByPrefab(target);
            float size = Model.MinimumCellSizeByPrefab(target);
            float spacing = target.SpacingFront;
            if (target.SpacingFront > target.SpacingBack) spacing = target.SpacingBack;
            size += spacing;
            if (count < 1) return 1;
            for (int i = 1; i <= count; i++)
            {
                int index = Mathf.Clamp(i + interpolation, 0, count);
                if (size * i > SimplifyViewportSize) return index;
            }
            return count;
        }

        // RVA: 0x16D3A10
        protected virtual AccordionListCellBase TakeCell(AccordionListCellInfo cellInfo)
        {
            var pool = CellPools[cellInfo.PrefabHash];
            if (!pool.Used.Contains(cellInfo.CellPrefab))
            {
                var added = AddCellItem(cellInfo.CellPrefab);
                pool.Bring(added);
                return added;
            }
            return pool.Free.Count > 0 ? pool.Take() : null;
        }

        // RVA: 0x16D3B5C
        protected virtual void ReleaseCell(AccordionListCellInfo cellInfo)
        {
            if (cellInfo?.CellReference == null) return;
            var pool = CellPools[cellInfo.PrefabHash];
            pool.Release(cellInfo.CellReference);
            VisibleCellHashSet.Remove(cellInfo.CellReference);
            cellInfo.CellReference = null;
        }

        // RVA: 0x16D3C90
        protected virtual AccordionListCellBase AddCellItem(AccordionListCellBase cellPrefab)
        {
            var content = Content;
            var cell = cellPrefab == null ? null : cellPrefab.Generate(content);
            if (cell == null) Debug.LogError("please check for your prefab have a generator()");
            if (cell != null && cell.RectTransform == null)
                Debug.LogError("please check for your prefab have a RectTransform");
            RelegateToOutOfContent(cell, SimplifyViewportSize);
            return cell;
        }

        // RVA: 0x16D3E1C
        protected virtual void SetCellTransform(RectTransform rectTrans, Vector2 sizeDelta)
        {
            rectTrans.pivot = cellPivot;
            rectTrans.sizeDelta = sizeDelta;
        }

        // RVA: 0x16D3EBC
        protected virtual void SetCellTransform(RectTransform rectTrans, Vector2 pos, Vector2 sizeDelta)
        {
            rectTrans.pivot = cellPivot;
            rectTrans.sizeDelta = sizeDelta;
            rectTrans.anchoredPosition = pos;
        }

        // RVA: 0x16D3F80
        protected virtual int FirstIndexAtScrollPosition(float scrollPosition)
            => Model.FirstIndexAtScrollPosition(scrollPosition);
        // RVA: 0x16D3FC4
        protected virtual int LastIndexByFirstIndex(float scrollPosition, int firstIndex, float visibleSize)
            => Model.LastIndexByFirstIndex(scrollPosition, firstIndex, visibleSize);

        // RVA: 0x16D4020
        // 反汇编：viewport = SimplifyViewportSize（槽 87），遍历 CellPools（槽 18）的每个池，
        // 再遍历池的 Free 栈（槽 4）逐个调用 RelegateToOutOfContent(cell, viewport)（槽 99）。
        protected virtual void RelegateToOutOfContent()
        {
            float viewport = SimplifyViewportSize;
            foreach (var pair in CellPools)
            {
                foreach (var cell in pair.Value.Free)
                    RelegateToOutOfContent(cell, viewport);
            }
        }

        // RVA: 0x16D42C8
        private void LateUpdate()
        {
            if (Model.CellInfos.Count == 0 || IsTransition) return;
            SyncScrollPosition(SimplifyScrollPosition);
        }

        // RVA: 0x16D4384
        public virtual void OnClickCell(int nodeId, AccordionListCellType cellType)
        {
            if (IsTransition) return;
            var info = Model.FindCellInfo(nodeId);
            if (info == null || !info.Node.IsExpand) return;
            if (info.Node.ChildrenNode.Count == 0) Expand(info.Node, true);
            else Collapse(info.Node, true);
        }

        // RVA: 0x16D4450
        protected AccordionListBase()
        {
            onUpdateCellDelegates = new DelegatableList();
            onUpdateCellSizeDelegates = new DelegatableList();
            onStartExpandDelegates = new DelegatableList();
            onCompleteExpandDelegates = new DelegatableList();
            onStartCollapseDelegates = new DelegatableList();
            onCompleteCollapseDelegates = new DelegatableList();
            cellPools = new Dictionary<int, AccordionListCellPool>();
            visibleCellHashSet = new HashSet<AccordionListCellBase>();
            removeTargets = new List<AccordionListCellBase>();
            ancestorsChildAreaCells = new List<AccordionListCellInfo>();
        }

        // RVA: 0x16D45D8
        static AccordionListBase()
        {
            cellPivot = new Vector2(0.5f, 0.5f);
            interpolation = 1;
        }

        public class AccordionListUpdateDelegate : EventDelegate<AccordionListCellBase, AccordionListNode>
        {
            // RVA: 0x22A1248
            public AccordionListUpdateDelegate(EventDelegate<AccordionListCellBase, AccordionListNode>.Callback callback)
                : base(callback) { }
        }
    }
}
