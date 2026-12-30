using System;
using System.Collections.Generic;
using Jigbox.Delegatable;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public abstract class VariableListBase : MonoBehaviour
    {
        public class VariableListUpdateDelegate : EventDelegate<VariableListCell>
        {
            // RVA: 0x1CA341C
            public VariableListUpdateDelegate(EventDelegate<VariableListCell>.Callback callback) : base(callback) { }
        }

        protected static readonly Vector2 cellPivot;  // 0x0
        protected static readonly int interpolation;  // 0x8

        [UnityEngine.SerializeField] private ScrollRect scrollRect;                                                    // 0x18
        private RectTransform viewport;                                                   // 0x20
        private RectTransform content;                                                    // 0x28
        [SerializeField] private Padding padding;                                         // 0x30
        [UnityEngine.SerializeField] protected DelegatableList onUpdateCellDelegates = new DelegatableList();          // 0x40
        [UnityEngine.SerializeField] protected DelegatableList onUpdateCellSizeDelegates = new DelegatableList();      // 0x48
        private VariableListCellInfoModel model = new VariableListCellInfoModel();        // 0x50
        private Dictionary<int, VariableListCellPool> cellPools = new Dictionary<int, VariableListCellPool>(); // 0x58
        private HashSet<VariableListCell> visibleCellHashSet = new HashSet<VariableListCell>(); // 0x60
        private List<VariableListCell> removeTargets = new List<VariableListCell>();      // 0x68

        // RVA: 0x1CA0658 / 0x1CA06F0
        protected ScrollRect ScrollRect
        {
            get
            {
                if (scrollRect == null) scrollRect = GetComponent<ScrollRect>();
                return scrollRect;
            }
            set => scrollRect = value;
        }

        // RVA: 0x1CA06F8
        protected RectTransform Viewport
        {
            get
            {
                if (viewport == null) viewport = ScrollRect.viewport;
                return viewport;
            }
        }

        // RVA: 0x1CA0790
        protected RectTransform Content
        {
            get
            {
                if (content == null) content = ScrollRect.content;
                return content;
            }
        }

        // RVA: 0x1CA0828 / 0x1CA0834
        public Padding Padding { get => padding; set => padding = value; }

        // RVA: 0x1CA083C
        public DelegatableList OnUpdateCellDelegates => onUpdateCellDelegates;

        // RVA: 0x1CA0844
        public DelegatableList OnUpdateCellSizeDelegates => onUpdateCellSizeDelegates;

        // RVA: 0x1CA084C
        protected virtual VariableListCellInfoModel Model => model;

        // RVA: 0x1CA0854
        protected virtual Dictionary<int, VariableListCellPool> CellPools => cellPools;

        // RVA: 0x1CA085C
        public virtual HashSet<VariableListCell> VisibleCellHashSet => visibleCellHashSet;

        // RVA: 0x1CA0864
        protected List<VariableListCell> RemoveTargets => removeTargets;

        // RVA: 0x1CA086C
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

        // RVA: 0x1CA0A60
        protected virtual bool IsValidScroll
        {
            get
            {
                if (Viewport.rect.width < Content.rect.width) return true;
                return Viewport.rect.height < Content.rect.height;
            }
        }

        // RVA: 0x1CA0B50
        protected virtual int MaxVisibleInstanceCount(VariableListCell target)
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

        // RVA: 0x1CA0D1C
        protected virtual void UpdateCellsBySpan(int firstIndex, int lastIndex)
        {
            if (Model.Count() == 0) return;
            for (int i = firstIndex; i <= lastIndex; i++)
            {
                UpdateCellItem(Model.Get(i));
            }
            RelegateToOutOfContent();
        }

        // RVA: 0x1CA0DD8
        protected virtual void UpdateCellItem(VariableListCellInfo cell)
        {
            VariableListCell instance = CellPools[cell.CellPrefab.GetHashCode()].Take();
            instance.Index = cell.Index;
            instance.CellSize = cell.Size;
            VisibleCellHashSet.Add(instance);
            UpdateCellTransform(instance);
            ExecuteUpdateCellEvent(instance);
        }

        // RVA: 0x1CA0F14
        protected virtual void InitializeCellTransform(RectTransform rectTrans, Vector2 sizeDelta)
        {
            rectTrans.pivot = cellPivot;
            rectTrans.sizeDelta = sizeDelta;
        }

        // RVA: 0x1CA0FB4
        protected virtual void SetCellTransform(RectTransform rectTrans, Vector2 pos, Vector2 sizeDelta)
        {
            rectTrans.anchoredPosition = pos;
            rectTrans.sizeDelta = sizeDelta;
        }

        // RVA: 0x1CA1004
        protected virtual VariableListCell AddCellItem(Func<Transform, VariableListCell> generator)
        {
            VariableListCell cell = generator(Content);
            if (cell == null) Debug.LogError("please check for your prefab have a generator()");
            RectTransform rect = cell.GetComponent<RectTransform>();
            if (rect == null) Debug.LogError("please check for your prefab have a RectTransform");
            InitializeCellTransform(cell);
            return cell;
        }

        // RVA: 0x1CA1184
        protected virtual void SyncScrollPosition(float scrollPosition)
        {
            int first = FirstIndexAtScrollPosition(scrollPosition);
            int last = LastIndexByFirstIndex(first);
            RemoveTargets.Clear();

            foreach (var cell in VisibleCellHashSet)
            {
                if (cell.Index < first || cell.Index > last) RemoveTargets.Add(cell);
            }

            foreach (var cell in RemoveTargets)
            {
                var cellInfo = Model.Get(cell.Index);
                CellPools[cellInfo.CellPrefab.GetHashCode()].Release(cell);
                VisibleCellHashSet.Remove(cell);
            }

            if (first <= last)
            {
                for (int i = first; i <= last; i++)
                {
                    bool exists = false;
                    foreach (var cell in VisibleCellHashSet)
                        exists |= cell.Index == i;
                    if (!exists) UpdateCellItem(Model.Get(i));
                }
            }

            RelegateToOutOfContent();
        }

        // RVA: 0x1CA1644
        protected virtual void CalculateActuallyCellSize()
        {
            foreach (var cellInfo in Model.GetCellInfos())
            {
                if (!cellInfo.IsVariable) continue;

                int hash = cellInfo.CellPrefab.GetHashCode();
                if (!CellPools.ContainsKey(hash)) CellPools.Add(hash, new VariableListCellPool());
                var pool = CellPools[hash];

                if (!pool.IsAvailableTake)
                {
                    VariableListCell added = AddCellItem(cellInfo.CellPrefab.Generator);
                    pool.Bring(added);
                }

                VariableListCell instance = pool.Take();
                instance.Index = cellInfo.Index;
                ExecuteUpdateCellSizeEvent(instance);
                cellInfo.Size = instance.CellSize;
                pool.Release(instance);
            }
        }

        // RVA: 0x1CA1BB4
        protected virtual void CalculateContentSize()
        {
            Content.sizeDelta = ContentFitSizeDelta;
        }

        // RVA: 0x1CA1BFC
        protected virtual void PoolCells()
        {
            foreach (var prefab in Model.GetCellPrefabs())
            {
                int hash = prefab.GetHashCode();
                if (!CellPools.ContainsKey(hash)) CellPools.Add(hash, new VariableListCellPool());
                var pool = CellPools[hash];

                int need = MaxVisibleInstanceCount(prefab) - pool.PoolCount;
                for (int i = 0; i < need; i++)
                {
                    VariableListCell cell = AddCellItem(prefab.Generator);
                    pool.Bring(cell);
                }
            }
        }

        // RVA: 0x1CA204C
        protected virtual int FirstIndexAtScrollPosition(float scrollPosition)
        {
            var firstCell = Model.Get(0);
            float position = PaddingFront + firstCell.Size;
            if (position > scrollPosition) return 0;

            float spacing = firstCell.SpacingBack;
            for (int i = 1; i < Model.Count(); i++)
            {
                var cell = Model.Get(i);
                position += cell.Size + Mathf.Max(spacing, cell.SpacingFront);
                if (position > scrollPosition) return i;
                spacing = cell.SpacingBack;
            }
            return 0;
        }

        // RVA: 0x1CA2168
        protected virtual int LastIndexByFirstIndex(int firstIndex)
        {
            int count = Model.Count();
            int last = count - 1;
            if (last == firstIndex) return firstIndex;
            if (firstIndex + 1 > last) return 0;

            float size = -Model.Get(firstIndex + 1).SpacingFront;
            float spacing = 0f;
            if (count - 2 == firstIndex) return last;

            int index = firstIndex;
            while (true)
            {
                var cell = Model.Get(index + 1);
                spacing = Mathf.Max(spacing, cell.SpacingFront);
                size += cell.Size + spacing;
                if (size > SimplifyViewportSize) return index + 1;
                spacing = cell.SpacingBack;

                int next = index + 2;
                index = index + 1;
                if (next > last) break;
            }
            return 0;
        }

        // RVA: 0x1CA22AC
        protected virtual void RepositionIfNeeded()
        {
            if (IsValidScroll) return;
            JumpByIndex(0, 0f);
        }

        // RVA: 0x1CA22FC
        protected virtual void ExecuteUpdateCellEvent(VariableListCell cell)
        {
            if (onUpdateCellDelegates.Count >= 1) onUpdateCellDelegates.Execute(cell);
        }

        // RVA: 0x1CA23D8
        protected virtual void ExecuteUpdateCellSizeEvent(VariableListCell cell)
        {
            if (onUpdateCellSizeDelegates.Count >= 1) onUpdateCellSizeDelegates.Execute(cell);
        }

        // RVA: 0x1CA2464
        public virtual void AddCell(VariableListCell cellPrefab) => Model.Add(cellPrefab);

        // RVA: 0x1CA24A4
        public virtual void AddCells(IEnumerable<VariableListCell> cellPrefabs)
        {
            foreach (var cellPrefab in cellPrefabs) AddCell(cellPrefab);
        }

        // RVA: 0x1CA2708
        public virtual void InsertCell(int index, VariableListCell cellPrefab) => Model.Insert(index, cellPrefab);

        // RVA: 0x1CA2750
        public virtual void InsertCells(int index, IEnumerable<VariableListCell> cellPrefabs)
        {
            foreach (var cellPrefab in cellPrefabs) InsertCell(index++, cellPrefab);
        }

        // RVA: 0x1CA29C8
        public virtual void RemoveCell(int index) => Model.Remove(index);

        // RVA: 0x1CA2A08
        public virtual void RemoveCells(int index, int count)
        {
            for (int i = 0; i < count; i++) RemoveCell(index);
        }

        // RVA: 0x1CA2A5C
        public virtual void RefreshCells(bool destroyCaches = false)
        {
            foreach (var pool in CellPools.Values)
            {
                if (destroyCaches) pool.RemoveAll();
                else pool.ReleaseAll();
            }
            VisibleCellHashSet.Clear();
            FillCells();
        }

        // RVA: 0x1CA2D4C
        public virtual void FillCells()
        {
            if (Model.Count() == 0) return;
            ScrollRect.StopMovement();
            CalculateActuallyCellSize();
            PoolCells();
            CalculateContentSize();
            RepositionIfNeeded();
            UpdateScrollingEnabled();

            float scroll = SimplifyScrollPosition;
            int first = FirstIndexAtScrollPosition(scroll);
            int last = LastIndexByFirstIndex(first);
            UpdateCellsBySpan(first, last);
        }

        // RVA: 0x1CA2E70
        public virtual void ClearAllCells()
        {
            if (Model.Count() == 0) return;
            ScrollRect.StopMovement();
            foreach (var pool in CellPools.Values) pool.RemoveAll();
            VisibleCellHashSet.Clear();
            Model.Clear();
            CalculateContentSize();
        }

        // RVA: 0x1CA301C
        public virtual void JumpByIndex(int index, float offset = 0f)
        {
            if (Model.Count() == 0) return;
            int clamped = Mathf.Clamp(index, 0, Model.Count() - 1);
            float rate = RateByIndex(clamped);
            float viewport = SimplifyViewportSize;
            float size = Model.Get(clamped).Size;
            ScrollRect.StopMovement();
            Content.localPosition = CalculateJumpPositionByRate(rate, (viewport - size) * 0.5f * offset);
        }

        // RVA: 0x1CA31E0
        public virtual float RateByIndex(int index)
        {
            if (Model.Count() == 0) return 0f;
            int clamped = Mathf.Clamp(index, 0, Model.Count() - 1);
            return SimplifyCellPosition(clamped) / SimplifyContentSize;
        }

        // RVA: 0x1CA32F4
        public virtual void JumpByRate(float rate)
        {
            if (Model.Count() == 0) return;
            ScrollRect.StopMovement();
            Content.localPosition = CalculateJumpPositionByRate(rate, 0f);
        }

        // RVA: 0x1CA33A0
        public virtual void AddUpdateCellEvent(EventDelegate<VariableListCell>.Callback callback)
        {
            onUpdateCellDelegates.Add(new VariableListUpdateDelegate(callback));
        }

        // RVA: 0x1CA352C
        public virtual void AddUpdateCellSizeEvent(EventDelegate<VariableListCell>.Callback callback)
        {
            onUpdateCellSizeDelegates.Add(new VariableListUpdateDelegate(callback));
        }

        // RVA: 0x1CA35A8
        private void LateUpdate()
        {
            if (Model.Count() == 0) return;
            SyncScrollPosition(SimplifyScrollPosition);
        }

        // RVA: 0x1CA3618
        protected VariableListBase() { }

        // RVA: 0x1CA385C
        static VariableListBase()
        {
            cellPivot = new Vector2(0.5f, 0.5f);
            interpolation = 1;
        }

        public abstract float ContentPositionRate { get; }
        public abstract float ContentPreferredSize { get; }
        protected abstract Vector2 ContentFitSizeDelta { get; }
        protected abstract float SimplifyViewportSize { get; }
        protected abstract float SimplifyContentSize { get; }
        protected abstract float SimplifyScrollPosition { get; }
        protected abstract float PaddingFront { get; }
        protected abstract Vector2 ScrollOriginPoint { get; }
        public abstract Vector2 CellPosition(int index);
        protected abstract float SimplifyCellPosition(int index);
        protected abstract void InitializeCellTransform(VariableListCell instance);
        protected abstract void UpdateCellTransform(VariableListCell instance);
        protected abstract void RelegateToOutOfContent();
        protected abstract Vector3 CalculateJumpPositionByRate(float rate, float offsetSize = 0);
        protected abstract void UpdateScrollingEnabled();
    }
}
