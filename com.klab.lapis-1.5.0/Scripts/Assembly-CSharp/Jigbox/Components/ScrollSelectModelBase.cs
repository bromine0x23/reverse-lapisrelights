using System;
using System.Collections.Generic;
using Jigbox.Collection;
using UnityEngine;

namespace Jigbox.Components
{
    [System.Serializable] public abstract class ScrollSelectModelBase : IScrollSelectLayout
    {
        public static readonly Padding DefaultPadding;    // 0x0
        public static readonly float DefaultCellSize;     // 0x10
        public static readonly Vector2 DefaultCellPivot;  // 0x14
        public static readonly float DefaultSpacing;      // 0x1C

        [UnityEngine.SerializeField] protected ScrollSelectViewBase.ScrollSelectLoopType loopType; // 0x10
        protected IScrollSelectLoopTypeLogic loopTypeLogic;           // 0x18
        [UnityEngine.SerializeField] protected Padding padding;                                    // 0x20
        [UnityEngine.SerializeField] protected float cellSize;                                     // 0x30
        [UnityEngine.SerializeField] protected float spacing;                                      // 0x34
        protected int virtualCellCount;                               // 0x38
        private readonly List<IndexedRectTransform> managedCells;     // 0x40
        [UnityEngine.SerializeField] protected Vector2 viewportSize;                               // 0x48
        [UnityEngine.SerializeField] protected float selectedCellHeadSpacing;                      // 0x50
        [UnityEngine.SerializeField] protected float selectedCellTailSpacing;                      // 0x54
        [UnityEngine.SerializeField] protected float selectedCellPositionRate;                     // 0x58
        // RVA: 0x1C1BC38
        public int SelectedCellIndex
        {
            get;
            // RVA: 0x1C1BC40
            protected set;
        }
        protected ScrollSelectRectTransform cachedScrollSelectCell;   // 0x60
        // RVA: 0x1C1BD94
        public int MoveToCellIndex
        {
            get;
            // RVA: 0x1C1BD9C
            protected set;
        }
        // RVA: 0x1C1BE74
        public virtual Vector2 ScrollPosition
        {
            get;
            // RVA: 0x1C1BE7C
            protected set;
        }
        protected Vector2 selectedCellPositionDelta;                  // 0x74

        // RVA: 0x1C1BA10
        public virtual ScrollSelectViewBase.ScrollSelectLoopType LoopType
        {
            get => loopType;
            // RVA: 0x1C1BA18
            set
            {
                loopType = value;
                loopTypeLogic = null;
            }
        }

        // RVA: 0x1C1BA30
        protected IScrollSelectLoopTypeLogic LoopTypeLogic
        {
            get
            {
                if (loopTypeLogic == null) loopTypeLogic = GetLoopTypeLogic();
                return loopTypeLogic;
            }
        }

        // RVA: 0x1C1BA6C / 0x1C1BA78
        public virtual Padding Padding { get => padding; set => padding = value; }
        // RVA: 0x1C1BA80 / 0x1C1BA88
        public virtual float CellSize { get => cellSize; set => cellSize = value; }
        // RVA: 0x1C1BA90
        public virtual Vector2 CellPivot
        {
            get => DefaultCellPivot;
            // RVA: 0x1C1BAF8（空实现）
            set { }
        }
        // RVA: 0x1C1BAFC / 0x1C1BB04
        public virtual float Spacing { get => spacing; set => spacing = value; }
        // RVA: 0x1C1BB0C / 0x1C1BB14
        public virtual int VirtualCellCount { get => virtualCellCount; set => virtualCellCount = value; }
        // RVA: 0x1C1BB1C
        public virtual List<IndexedRectTransform> ManagedCells => managedCells;

        // RVA: 0x1C1BB24 / 0x1C1BB2C
        public Vector2 ViewportSize { get => viewportSize; set => viewportSize = value; }

        // RVA: 0x1C1BB34
        public virtual float ContentPreferredSize => LoopTypeLogic.ContentPreferredSize;

        // RVA: 0x1C1BC08 / 0x1C1BC10
        public float SelectedCellHeadSpacing { get => selectedCellHeadSpacing; set => selectedCellHeadSpacing = value; }
        // RVA: 0x1C1BC18 / 0x1C1BC20
        public float SelectedCellTailSpacing { get => selectedCellTailSpacing; set => selectedCellTailSpacing = value; }
        // RVA: 0x1C1BC28 / 0x1C1BC30
        public float SelectedCellPositionRate { get => selectedCellPositionRate; set => selectedCellPositionRate = value; }


        // RVA: 0x1C1BC48
        public ScrollSelectRectTransform SelectedCell
        {
            get
            {
                if (cachedScrollSelectCell != null) return cachedScrollSelectCell;
                foreach (var indexed in ManagedCells)
                {
                    var cell = indexed as ScrollSelectRectTransform;
                    if (!cell.IsSelected) continue;
                    cachedScrollSelectCell = cell;
                    return cell;
                }
                return null;
            }
        }


        // RVA: 0x1C1BDA4
        public Vector2 ScrollOriginPoint => LoopTypeLogic.ScrollOriginPoint;


        // RVA: 0x1C1BE84
        public float CellInterval => CellSize + spacing;

        // RVA: 0x1C1BEB8
        protected virtual float CellSpaceCenterPosition
            => CellInterval * NecessaryCellCount * 0.5f;

        // RVA: 0x1C1BF18
        protected virtual int NecessaryCellCount
        {
            get
            {
                return Mathf.CeilToInt((ViewportLength + CellInterval) / CellInterval) + 2;
            }
        }

        // RVA: 0x1C1BFEC
        protected virtual float SelectedCellOffsetFromCenter
        {
            get
            {
                if (ViewportLength < CellSize) return 0f;
                return (ViewportLength - CellSize) * (selectedCellPositionRate - 0.5f);
            }
        }

        // RVA: 0x1C1C084
        public virtual bool HasManagedCells => ManagedCells != null && ManagedCells.Count != 0;

        // RVA: 0x1C1C0EC
        public bool Contains(IndexedRectTransform cell)
        {
            if (cell == null) return false;
            return ManagedCells != null && ManagedCells.Contains(cell);
        }

        // RVA: 0x1C1C17C
        public bool Contains(RectTransform rectTransform)
        {
            if (rectTransform == null) return false;
            foreach (var cell in ManagedCells)
            {
                if (cell.RectTransform == rectTransform) return true;
            }
            return false;
        }

        // RVA: 0x1C1C304
        public bool Contains(int index)
        {
            foreach (var cell in ManagedCells)
            {
                if (cell.Index == index) return true;
            }
            return false;
        }

        // RVA: 0x1C1C424
        public virtual float CellPosition(int index) => CellInterval * index;

        // RVA: 0x1C1C468
        public virtual int VisibleCellCount(bool extendable) => NecessaryCellCount;

        // RVA: 0x1C1C478
        public virtual int CellIndex(float span)
        {
            if (CellInterval > span) return 0;
            return Mathf.FloorToInt(span / CellInterval);
        }

        // RVA: 0x1C1C534
        protected int GetIndexOffsetByDelta()
        {
            int count = Mathf.FloorToInt(Mathf.Abs(SelectedCellDelta) / CellInterval + 0.5f);
            return SelectedCellDelta < 0f ? -count : count;
        }

        // RVA: 0x1C1C608
        protected virtual int GetSelectedCellPositionIndex()
            => CellIndex(CellSpaceCenterPosition + SelectedCellOffsetFromCenter);

        // RVA: 0x1C1C668
        public virtual float GetOffsetScrollPosition() => ScrollValue + SelectedCellDelta;

        // RVA: 0x1C1C6B8
        public virtual float GetOffsetForShiftToCenter()
        {
            float center = CellSpaceCenterPosition;
            float halfViewport = ViewportLength * 0.5f;
            float selected = CellPosition(GetSelectedCellPositionIndex());
            return (halfViewport - center) + (CellSpaceCenterPosition - selected)
                + SelectedCellOffsetFromCenter + CellSize * CellPositionOffsetRate;
        }

        // RVA: 0x1C1C7CC
        public virtual float GetSelectedSpacingOffset(int index)
        {
            int selectedIndex = GetSelectedCellPositionIndex();
            float rate = SelectedCellDelta / CellInterval;
            int offset = index - selectedIndex;

            if (offset == -1)
                return -Mathf.Lerp(0f, selectedCellHeadSpacing, 1f - rate);
            if (offset == 1)
                return Mathf.Lerp(0f, selectedCellTailSpacing, 1f + rate);
            if (offset != 0)
                return selectedIndex >= index ? -selectedCellHeadSpacing : selectedCellTailSpacing;

            return Mathf.Lerp(0f, selectedCellTailSpacing, rate)
                   - Mathf.Lerp(0f, selectedCellHeadSpacing, -rate);
        }

        // RVA: 0x1C1C984
        public virtual int GetValidCellIndex(int index) => LoopTypeLogic.GetValidCellIndex(index);

        // RVA: 0x1C1CA68
        public virtual int GetNearIndexOffset(int toIndex)
        {
            int selected = SelectedCellIndex;
            int count = VirtualCellCount;
            if (count < 1) return 0;
            int offset = toIndex - selected;
            if (LoopType != ScrollSelectViewBase.ScrollSelectLoopType.Loop) return offset;
            if (count * 0.5f >= Math.Abs(offset)) return offset;
            return offset < 0 ? offset + count : offset - count;
        }

        // RVA: 0x1C1CB58
        public virtual int GetMoveIndexCount(int index)
            => Mathf.Abs(GetNearIndexOffset(GetValidCellIndex(index)));

        // RVA: 0x1C1CC04
        public virtual int GetValidCellOffset(int offsetIndex)
        {
            if (LoopType == ScrollSelectViewBase.ScrollSelectLoopType.Loop) return offsetIndex;
            return GetValidCellIndex(SelectedCellIndex + offsetIndex) - SelectedCellIndex;
        }

        // RVA: 0x1C1CC68
        public virtual int GetMoveOffsetCount(int offsetIndex) => Mathf.Abs(GetValidCellOffset(offsetIndex));

        // RVA: 0x1C1CCFC
        public IndexedRectTransform AddCell(RectTransform cellTransform)
        {
            int index = ManagedCells.Count;
            var cell = new ScrollSelectRectTransform(index, cellTransform);
            ManagedCells.Add(cell);
            return cell;
        }

        // RVA: 0x1C1CDBC
        public IndexedRectTransform SetSelectedCellIndex(int index)
        {
            if (SelectedCell != null) SelectedCell.IsSelected = false;
            IndexedRectTransform result = SelectedCell;
            SelectedCellIndex = GetValidCellIndex(index);
            cachedScrollSelectCell = null;
            return result;
        }

        // RVA: 0x1C1CE38
        public virtual IndexedRectTransform UpdateSelectedCellIndex()
        {
            int offset = GetIndexOffsetByDelta();
            if (offset == 0) return null;

            IndexedRectTransform cell = SetSelectedCellIndex(SelectedCellIndex - offset);
            SelectedCellDelta = SelectedCellDelta - CellInterval * offset;
            return cell;
        }

        // RVA: 0x1C1CEE4
        public virtual bool SyncScrollPosition(Vector2 position)
        {
            if (!HasManagedCells) return false;
            if (VirtualCellCount < 1) return false;
            if (ScrollPosition.x == position.x && ScrollPosition.y == position.y) return false;

            selectedCellPositionDelta += ScrollPosition - position;
            ScrollPosition = position;
            SwapPositionIndex();
            return true;
        }

        // RVA: 0x1C1D060
        public virtual void SyncScrollPosition(Vector2 position, Action<IndexedRectTransform, int> callback)
        {
            throw new NotImplementedException();
        }

        // RVA: 0x1C1D0C0
        public virtual void SwapPositionIndex()
        {
            int offset = GetIndexOffsetByDelta();
            if (offset == 0) return;

            foreach (var indexed in ManagedCells)
            {
                var cell = indexed as ScrollSelectRectTransform;
                int positionIndex = cell.PositionIndex + offset;
                int remainder = positionIndex % ManagedCells.Count;
                if (remainder < 0) remainder += ManagedCells.Count;
                cell.PositionIndex = remainder;
            }
        }

        // RVA: 0x1C1D28C
        public virtual void UpdateCellIndex(Action<IndexedRectTransform, int> onUpdateCellIndex, bool forceUpdate)
        {
            int selectedPositionIndex = GetSelectedCellPositionIndex();
            foreach (var indexed in ManagedCells)
            {
                var cell = indexed as ScrollSelectRectTransform;
                int offset = cell.PositionIndex - selectedPositionIndex;
                int index = LoopTypeLogic.GetCellIndexByOffset(SelectedCellIndex, offset);
                if (cell.Index != index || forceUpdate) onUpdateCellIndex(cell, index);
                if (cell.PositionIndex == selectedPositionIndex) cell.IsSelected = true;
            }
        }

        // RVA: 0x1C1D528
        public virtual void UpdateCellIndex(Action<IndexedRectTransform, int> onUpdateCellIndex)
            => UpdateCellIndex(onUpdateCellIndex, false);

        // RVA: 0x1C1D53C
        public virtual int SetMoveToCellIndex(int index) => MoveToCellIndex = GetValidCellIndex(index);

        // RVA: 0x1C1D56C
        protected ScrollSelectModelBase()
        {
            padding = DefaultPadding;
            cellSize = DefaultCellSize;
            spacing = DefaultSpacing;
            virtualCellCount = -1;
            managedCells = new List<IndexedRectTransform>();
            selectedCellHeadSpacing = DefaultSpacing;
            selectedCellTailSpacing = DefaultSpacing;
            selectedCellPositionRate = 0.5f;
            selectedCellPositionDelta = Vector2.zero;
        }

        // RVA: 0x1C1D67C
        static ScrollSelectModelBase()
        {
            DefaultPadding = Padding.zero;
            DefaultCellSize = 100f;
            DefaultCellPivot = new Vector2(0.5f, 0.5f);
        }

        public abstract Vector2 ViewPivot { get; set; }
        public abstract int CellIndex(Vector2 position);
        protected abstract float CellPositionOffsetRate { get; }
        public abstract float ViewportLength { get; }
        protected abstract float ScrollValue { get; }
        public abstract float SelectedCellDelta { get; protected set; }
        public abstract Vector2 SelectedCellPositionDeltaForAdjust { get; }
        protected abstract IScrollSelectLoopTypeLogic GetLoopTypeLogic();
        public abstract Vector3 MoveToSelectedCell();
        public abstract void SlideScrollPosition(Vector2 scrollPosition);
    }
}
