using System;
using System.Collections.Generic;
using System.Linq;
using Jigbox.Collection;
using Jigbox.Delegatable;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public abstract class VirtualCollectionView<T> : MonoBehaviour, IVirtualCollectionView where T : IVirtualCollection
    {
        public class VirtualCollectionUpdateDelegate : EventDelegate<GameObject, int>
        {
            // RVA: 0x221EC7C
            public VirtualCollectionUpdateDelegate(EventDelegate<GameObject, int>.Callback callback) : base(callback) { }
        }

        [UnityEngine.SerializeField] protected Padding padding;                                     // 0x18
        [UnityEngine.SerializeField] protected DelegatableList onUpdateCellDelegates;               // 0x28
        [UnityEngine.SerializeField] protected VirtualCollectionHeaderFooter headerFooter;          // 0x30
        protected ScrollRect scrollRect;                               // 0x38
        protected RectTransform content;                               // 0x40
        protected RectTransform viewport;                              // 0x48
        protected IInstanceProvider<GameObject> cellProvider;          // 0x50
        protected IInstanceDisposer<GameObject> cellDisposer;          // 0x58
        protected bool isInitialized;                                  // 0x60
        protected Action requestHandler;                               // 0x68
        protected Action<IndexedRectTransform, int> cachedUpdateCell;  // 0x70
        protected Dictionary<int, GameObject> visibleCellCache;        // 0x78

        // RVA: 0x221ECE4
        public Padding Padding
        {
            get
            {
                var model = Model;
                return model == null ? padding : model.Padding;
            }
            // RVA: 0x221EDA8
            set
            {
                padding = value;
                if (Model != null) Model.Padding = value;
            }
        }

        // RVA: 0x221EE8C
        public DelegatableList OnUpdateCellDelegates => onUpdateCellDelegates;

        // RVA: 0x221EE94
        public virtual Vector2 ScrollPosition
        {
            get
            {
                var parent = Content.parent as RectTransform;
                Vector2 localPosition = Content.localPosition;
                float x = Content.rect.width * Content.pivot.x - parent.rect.width * parent.pivot.x;
                float y = Content.rect.height * (1f - Content.pivot.y)
                          - parent.rect.height * (1f - parent.pivot.y);
                return new Vector2(x - localPosition.x, localPosition.y + y);
            }
        }

        // RVA: 0x221F0C4
        public virtual bool IsValidScroll
        {
            get
            {
                if (Viewport.rect.width < Content.rect.width) return true;
                return Viewport.rect.height < Content.rect.height;
            }
        }

        // RVA: 0x221F1E8
        public virtual int VirtualCellCount
        {
            get => Model.VirtualCellCount;
            // RVA: 0x221F2B0
            set
            {
                if (Model.VirtualCellCount == value) return;
                Model.VirtualCellCount = value;
                Content.sizeDelta = ContentFitSizeDelta;
            }
        }

        // RVA: 0x221F454 / 0x221F4C8
        public virtual IInstanceProvider<GameObject> CellProvider
        {
            get
            {
                if (cellProvider == null) cellProvider = new InstanceProvider<GameObject>();
                return cellProvider;
            }
            set => cellProvider = value;
        }

        // RVA: 0x221F4D0 / 0x221F4D8
        public virtual IInstanceDisposer<GameObject> CellDisposer
        {
            get => cellDisposer;
            set => cellDisposer = value;
        }

        // RVA: 0x221F4E0
        public VirtualCollectionHeaderFooter HeaderFooter => headerFooter;

        // RVA: 0x221F4E8
        protected virtual ScrollRect ScrollRect
        {
            get
            {
                if (scrollRect == null) scrollRect = GetScrollRect();
                return scrollRect;
            }
        }

        // RVA: 0x221F580
        protected virtual RectTransform Content
        {
            get
            {
                if (content == null) content = ScrollRect.content;
                return content;
            }
        }

        // RVA: 0x221F624
        protected virtual RectTransform Viewport
        {
            get
            {
                if (viewport == null) viewport = ScrollRect.viewport;
                return viewport;
            }
        }

        // RVA: 0x221F6C8
        public virtual void Refresh()
        {
            BatchSerializeField();
            UpdateScrollingEnabled();
            CatchUpExistCells(null);
            RelayoutAllCells();
            if (headerFooter != null) headerFooter.Relayout();
        }

        // RVA: 0x221F7BC
        public virtual int VisibleCellCount(bool extendable) => Model.VisibleCellCount(extendable);

        // RVA: 0x221F894
        public virtual void RelayoutAllCells()
        {
            Vector2 viewportSize = Model.ViewportSize;
            if (viewportSize.x < 0f || viewportSize.y < 0f) return;

            foreach (var cell in Model.ManagedCells) UpdateCellTransform(cell);
            UpdateScrollingEnabled();
        }

        // RVA: 0x221FBB0
        public virtual void RelayoutHeaderFooter()
        {
            Content.sizeDelta = ContentFitSizeDelta;
            MoveToOriginPoint();
            if (headerFooter != null) headerFooter.Relayout();
        }

        // RVA: 0x221FCB0
        public virtual void FillCells(Func<GameObject> generator)
        {
            if (generator == null) throw new ArgumentNullException("generator");

            BatchSerializeField();
            UpdateScrollingEnabled();
            int managedCount = Model.ManagedCells.Count;
            int visibleCount = Model.VisibleCellCount(true);
            for (int i = managedCount; i < visibleCount; i++) AddCellItem(generator());
        }

        // RVA: 0x221FEC0
        public virtual void FillCells(GameObject cellPrefab)
        {
            if (cellPrefab == null) throw new ArgumentNullException("cellPrefab");
            FillCells(() => Instantiate(cellPrefab, Content, false));
        }

        // RVA: 0x2220014
        public virtual void FillCells()
        {
            if (cellProvider == null) return;
            FillCells(() => cellProvider.Generate());
        }

        // RVA: 0x222011C
        public virtual void ClearAllCells()
        {
            if (Model.ManagedCells.Count == 0) return;

            foreach (var cell in Model.ManagedCells.ToArray())
            {
                DestroyCellObject(cell.RectTransform.gameObject);
            }
            Model.ManagedCells.Clear();
        }

        // RVA: 0x2220398
        public virtual Dictionary<int, GameObject> GetVisibleCells()
        {
            visibleCellCache.Clear();
            foreach (var cell in Model.ManagedCells)
            {
                visibleCellCache.Add(cell.Index, cell.RectTransform.gameObject);
            }
            return visibleCellCache;
        }

        // RVA: 0x222060C
        public virtual void MoveToOriginPoint()
        {
            Content.localPosition = (Vector3)ScrollOriginPoint;
        }

        // RVA: 0x22206C8
        public virtual void RefreshAllCells(Func<GameObject> cellProvider, bool hasPrefabChanged = false)
        {
            if (hasPrefabChanged) ClearAllCells();
            MoveToOriginPoint();
            FillCells(cellProvider);
            RemoveRedundantCells();
            RelayoutAllCells();

            foreach (var cell in Model.ManagedCells) UpdateCell(cell, cell.Index);
            if (headerFooter != null) headerFooter.Relayout();
        }

        // RVA: 0x22209A8
        public virtual void RefreshAllCells(GameObject cellPrefab, bool hasPrefabChanged = false)
        {
            if (cellPrefab == null) throw new ArgumentNullException("cellPrefab");
            RefreshAllCells(() => Instantiate(cellPrefab, Content, false), hasPrefabChanged);
        }

        // RVA: 0x2220B0C
        public virtual void RefreshAllCells(bool hasPrefabChanged = false)
        {
            if (cellProvider == null) return;
            RefreshAllCells(() => cellProvider.Generate(), hasPrefabChanged);
        }

        // RVA: 0x2220C1C
        public virtual void ReserveRefreshAllCells(Action onComplete, Func<GameObject> cellProvider,
            bool hasPrefabChanged = false)
        {
            requestHandler = () =>
            {
                RefreshAllCells(cellProvider, hasPrefabChanged);
                onComplete?.Invoke();
            };
        }

        // RVA: 0x2220D00
        public virtual void ReserveRefreshAllCells(Action onComplete, GameObject cellPrefab,
            bool hasPrefabChanged = false)
        {
            requestHandler = () =>
            {
                RefreshAllCells(cellPrefab, hasPrefabChanged);
                onComplete?.Invoke();
            };
        }

        // RVA: 0x2220DE4
        public virtual void ReserveRefreshAllCells(Action onComplete, bool hasPrefabChanged = false)
        {
            requestHandler = () =>
            {
                RefreshAllCells(hasPrefabChanged);
                onComplete?.Invoke();
            };
        }

        // RVA: 0x2220EC4
        public virtual bool CatchUpExistCells(Action<GameObject> errorCallback = null)
        {
            if (Content.childCount == 0) return false;
            if (OnUpdateCellDelegates.Count == 0) return false;

            bool found = false;
            for (int i = 0; i < Content.childCount; i++)
            {
                var rect = Content.GetChild(i) as RectTransform;
                if (rect == null)
                {
                    errorCallback?.Invoke(Content.GetChild(i).gameObject);
                    continue;
                }

                if (headerFooter != null &&
                    rect.GetComponent<VirtualCollectionHeaderFooterObject>() != null) continue;
                if (Model.Contains(rect)) continue;

                if (OnUpdateCellDelegates.Count >= 1)
                {
                    OnUpdateCellDelegates.Execute(new object[] { rect.gameObject, i });
                }
                found = true;

                IndexedRectTransform cell = Model.AddCell(rect);
                UpdateCell(cell, cell.Index);
            }
            return found;
        }

        // RVA: 0x2221490
        public virtual void BatchSerializeField()
        {
            Model.Padding = Padding;
            Model.ViewportSize = Viewport.rect.size;
            Content.sizeDelta = ContentFitSizeDelta;
            MoveToOriginPoint();
        }

        // RVA: 0x2221698
        public void AddUpdateEvent(EventDelegate<GameObject, int>.Callback callback)
        {
            OnUpdateCellDelegates.Add(new VirtualCollectionUpdateDelegate(callback));
        }

        // RVA: 0x2221718
        protected virtual ScrollRect GetScrollRect()
        {
            var scroll = GetComponent<ScrollRect>();
            if (scroll != null)
            {
                scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
                scroll.horizontalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            }
            return scroll;
        }

        // RVA: 0x22217A0
        protected virtual void UpdateCell(IndexedRectTransform cell, int index)
        {
            int count = VirtualCellCount;
            cell.Index = index;
            UpdateCellTransform(cell);

            GameObject go = cell.RectTransform.gameObject;
            go.SetActive(count > index);
            if (count <= index) return;

            if (OnUpdateCellDelegates.Count >= 1)
            {
                OnUpdateCellDelegates.Execute(new object[] { go, index });
            }
        }

        // RVA: 0x2221960
        protected virtual void AddCellItem(GameObject go)
        {
            if (go == null) throw new ArgumentNullException("go");
            var rect = go.transform as RectTransform;
            if (rect == null)
            {
                throw new InvalidOperationException(string.Format(
                    "[{0}] Not acceptable GameObject. {1} has not RectTransform component",
                    GetType(), go.name));
            }

            rect.SetParent(Content, false);
            IndexedRectTransform cell = Model.AddCell(rect);
            UpdateCell(cell, cell.Index);
        }

        // RVA: 0x2221BD0
        protected virtual void DestroyCellObject(GameObject cellObject)
        {
            if (cellDisposer != null) cellDisposer.Dispose(cellObject);
            else Destroy(cellObject);
        }

        // RVA: 0x2221C90
        protected virtual void RemoveRedundantCells()
        {
            int count = Model.ManagedCells.Count;
            int visibleCount = Model.VisibleCellCount(true);
            if (count <= visibleCount) return;

            var queue = new Queue<GameObject>();
            for (int i = visibleCount; i < count; i++)
            {
                queue.Enqueue(Model.ManagedCells[i].RectTransform.gameObject);
            }
            Model.ManagedCells.RemoveRange(visibleCount, queue.Count);
            while (queue.Count > 0) DestroyCellObject(queue.Dequeue());
        }

        // RVA: 0x2221F30
        protected virtual bool CatchUpExistHeaderFooter()
        {
            if (headerFooter == null) return false;

            bool found = false;
            for (int i = 0; i < Content.childCount; i++)
            {
                var child = Content.GetChild(i);
                var header = child.GetComponent<VirtualCollectionHeader>();
                if (header != null)
                {
                    headerFooter.SetHeader(header.gameObject);
                    found = true;
                }

                var footer = child.GetComponent<VirtualCollectionFooter>();
                if (footer != null)
                {
                    headerFooter.SetFooter(footer.gameObject);
                    found = true;
                }
            }
            return found;
        }

        // RVA: 0x222218C
        protected virtual void OnEnable()
        {
            if (isInitialized) return;

            CatchUpExistHeaderFooter();
            Refresh();
            isInitialized = true;
            cachedUpdateCell = UpdateCell;
        }

        // RVA: 0x2222238
        protected virtual void OnDisable() { }

        // RVA: 0x222223C
        protected virtual void LateUpdate()
        {
            if (requestHandler != null)
            {
                requestHandler();
                requestHandler = null;
            }

            Model.SyncScrollPosition(ScrollPosition - HeaderSize, cachedUpdateCell);
        }

        // RVA: 0x22223A8
        protected VirtualCollectionView()
        {
            padding = Padding.zero;
            onUpdateCellDelegates = new DelegatableList();
            cellDisposer = new DefaultInstanceDisposer();
            visibleCellCache = new Dictionary<int, GameObject>();
        }

        public abstract Vector2 ScrollOriginPoint { get; }
        public abstract Vector2 ContentFitSizeDelta { get; }
        public abstract int CellIndex(Vector2 position);
        public abstract Vector2 CellPosition(int index);
        protected abstract T Model { get; }
        protected abstract void UpdateCellTransform(IndexedRectTransform cell);
        protected abstract Vector2 HeaderFooterSize { get; }
        protected abstract Vector2 HeaderSize { get; }
        protected abstract void UpdateScrollingEnabled();
    }
}
