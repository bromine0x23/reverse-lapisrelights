using System;
using System.Collections.Generic;
using Jigbox.Collection;
using UnityEngine;

namespace Jigbox.Components
{
    public interface ITilingLayout : IVirtualCollection<Vector2>
    {
        int VisibleRowCount(bool extendable);
        int VisibleColumnCount(bool extendable);
        int RowIndex(int cellIndex);
        int ColumnIndex(int cellIndex);
        int CellIndex(int rowIndex, int columnIndex);
        Vector2 CellPosition(int rowIndex, int columnIndex);
        Vector2 SetMatrix(int rowSize, int columnSize);
    }

    [System.Serializable] public abstract class TileModelBase : ITilingLayout
    {
        public static readonly Padding DefaultPadding;    // 0x0
        public static readonly Vector2 DefaultCellSize;    // 0x10
        public static readonly Vector2 DefaultCellPivot;   // 0x18
        public static readonly Vector2 DefaultSpacing;     // 0x20
        private static readonly Queue<IndexedRectTransform> swapCellQueue; // 0x28
        private static readonly HashSet<int> ignoreIndexes;                // 0x30

        [UnityEngine.SerializeField] private Padding padding;                            // 0x10
        [UnityEngine.SerializeField] private Vector2 cellSize;                           // 0x20
        [UnityEngine.SerializeField] private Vector2 cellPivot;                          // 0x28
        [UnityEngine.SerializeField] private Vector2 spacing;                            // 0x30
        [UnityEngine.SerializeField] private readonly List<IndexedRectTransform> managedCells; // 0x38
        private int bufferSize;                       // 0x40
        [UnityEngine.SerializeField] private Vector2 viewportSize;                       // 0x44

        // RVA: 0x191FF3C / 0x191FF48
        public Padding Padding { get => padding; set => padding = value; }
        // RVA: 0x191FF50 / 0x191FF58
        public Vector2 CellSize { get => cellSize; set => cellSize = value; }
        // RVA: 0x191FF60 / 0x191FF68
        public Vector2 CellPivot { get => cellPivot; set => cellPivot = value; }
        // RVA: 0x191FF70 / 0x191FF78
        public Vector2 Spacing { get => spacing; set => spacing = value; }
        // RVA: 0x191FF80
        public List<IndexedRectTransform> ManagedCells => managedCells;
        // RVA: 0x191FF88 / 0x191FF90
        public int VirtualCellCount { get => bufferSize; set => bufferSize = value; }
        // RVA: 0x191FF98 / 0x191FFA0
        public Vector2 ViewportSize { get => viewportSize; set => viewportSize = value; }

        // RVA: 0x191FFA8
        public virtual bool Contains(IndexedRectTransform cell)
            => cell != null && managedCells.Contains(cell);

        // RVA: 0x1920028
        public virtual bool Contains(RectTransform rectTransform)
        {
            if (rectTransform == null) return false;
            foreach (var cell in managedCells)
            {
                if (cell.RectTransform == rectTransform) return true;
            }
            return false;
        }

        // RVA: 0x19201A0
        public virtual bool Contains(int index)
        {
            foreach (var cell in managedCells)
            {
                if (cell.Index == index) return true;
            }
            return false;
        }

        // RVA: 0x19202B0
        public Vector2 ComputePreferredSize(int row, int column)
        {
            float width = (cellSize.x + spacing.x) * column + Padding.Left + Padding.Right - spacing.x;
            float height = (cellSize.y + spacing.y) * row + Padding.Top + Padding.Bottom - spacing.y;
            return new Vector2(width, height);
        }

        // RVA: 0x1920324
        protected int VisibleUnitCount(float totalSpan, float paddingHead, float paddingTail,
            float cellSpan, float cellMargin, bool extendable)
        {
            float unit = cellSpan + cellMargin;
            if (Mathf.Abs(unit) < float.Epsilon) return -1;

            float span = extendable
                ? totalSpan + cellMargin
                : totalSpan + cellMargin - (paddingHead + paddingTail);
            float value = span / unit;
            return extendable ? Mathf.CeilToInt(value) : Mathf.FloorToInt(value);
        }

        // RVA: 0x1920424
        public virtual int VisibleCellCount(bool extendable)
            => VisibleRowCount(extendable) * VisibleColumnCount(extendable);

        // RVA: 0x1920474
        public virtual int VisibleColumnCount(bool extendable)
            => VisibleUnitCount(ViewportSize.x, Padding.Left, Padding.Right,
                CellSize.x, Spacing.x, extendable);

        // RVA: 0x1920494
        public virtual int VisibleRowCount(bool extendable)
            => VisibleUnitCount(ViewportSize.y, Padding.Top, Padding.Bottom,
                CellSize.y, Spacing.y, extendable);

        // RVA: 0x19204B4
        public virtual int ColumnIndex(Vector2 point)
        {
            float head = Padding.Left + CellSize.x + Spacing.x;
            if (point.x < head) return 0;
            return Mathf.FloorToInt((point.x - Padding.Left) / (CellSize.x + Spacing.x));
        }

        // RVA: 0x1920560
        public virtual int RowIndex(Vector2 point)
        {
            float head = Padding.Top + CellSize.y + Spacing.y;
            if (point.y < head) return 0;
            return Mathf.FloorToInt((point.y - Padding.Top) / (CellSize.y + Spacing.y));
        }

        // RVA: 0x192060C
        public virtual int CellIndex(Vector2 position)
            => CellIndex(RowIndex(position), ColumnIndex(position));

        // RVA: 0x1920680
        public virtual Vector2 CellPosition(int cellIndex)
            => CellPosition(RowIndex(cellIndex), ColumnIndex(cellIndex));

        // RVA: 0x19206EC
        public virtual Vector2 CellPosition(int rowIndex, int columnIndex)
        {
            float x = Padding.Left + (CellSize.x + Spacing.x) * columnIndex + CellSize.x * CellPivot.x;
            float y = Padding.Top + (CellSize.y + Spacing.y) * rowIndex + CellSize.y * (1f - CellPivot.y);
            return new Vector2(x, y);
        }

        // RVA: 0x192076C
        protected virtual int CurrentAddibleCellIndex
        {
            get
            {
                if (managedCells.Count == 0) return 0;

                var used = new HashSet<int>();
                int min = 0;
                int max = 0;
                foreach (var cell in managedCells)
                {
                    used.Add(cell.Index);
                    min = Math.Min(min, cell.Index);
                    max = Math.Max(max, cell.Index);
                }
                for (int i = min; i < max; i++)
                {
                    if (!used.Contains(i)) return i;
                }
                return max + 1;
            }
        }

        // RVA: 0x1920994
        public virtual Vector2 SetMatrix(int rowSize, int columnSize)
        {
            ViewportSize = ComputePreferredSize(rowSize, columnSize);
            return ViewportSize;
        }

        // RVA: 0x19209B8
        public virtual IndexedRectTransform AddCell(RectTransform cellTransform)
        {
            var cell = new IndexedRectTransform(CurrentAddibleCellIndex, cellTransform);
            managedCells.Add(cell);
            return cell;
        }

        // RVA: 0x1920A68
        protected virtual void SyncCellIndexes(int visibleFirstCellIndex,
            Action<IndexedRectTransform, int> callback)
        {
            int last = visibleFirstCellIndex + VisibleCellCount(true) - 1;

            swapCellQueue.Clear();
            ignoreIndexes.Clear();
            foreach (var cell in managedCells)
            {
                if (cell.Index >= visibleFirstCellIndex && cell.Index <= last) ignoreIndexes.Add(cell.Index);
                else swapCellQueue.Enqueue(cell);
            }

            for (int i = visibleFirstCellIndex; i <= last; i++)
            {
                if (swapCellQueue.Count <= 0) break;
                if (ignoreIndexes.Contains(i)) continue;
                var cell = swapCellQueue.Dequeue();
                callback?.Invoke(cell, i);
            }
        }

        // RVA: 0x1920D90
        protected TileModelBase()
        {
            padding = DefaultPadding;
            cellSize = DefaultCellSize;
            cellPivot = DefaultCellPivot;
            spacing = DefaultSpacing;
            managedCells = new List<IndexedRectTransform>();
            bufferSize = -1;
        }

        // RVA: 0x1920E5C
        static TileModelBase()
        {
            DefaultPadding = Padding.zero;
            DefaultCellSize = new Vector2(100f, 100f);
            DefaultCellPivot = new Vector2(0.5f, 0.5f);
            DefaultSpacing = Vector2.zero;
            swapCellQueue = new Queue<IndexedRectTransform>();
            ignoreIndexes = new HashSet<int>();
        }

        public abstract Vector2 ViewPivot { get; set; }
        public abstract Vector2 ContentPreferredSize { get; }
        public abstract int ColumnIndex(int cellIndex);
        public abstract int RowIndex(int cellIndex);
        public abstract int CellIndex(int rowIndex, int columnIndex);
        public abstract void SyncScrollPosition(Vector2 position,
            Action<IndexedRectTransform, int> callback);
    }

    [System.Serializable] public class TileModelHorizontal : TileModelBase
    {
        public static readonly Vector2 DefaultViewPivot; // 0x0
        [UnityEngine.SerializeField] private Vector2 viewPivot;                       // 0x4C

        // RVA: 0x1920FC8 / 0x1920FD0
        public override Vector2 ViewPivot { get => viewPivot; set => viewPivot = value; }

        // RVA: 0x1920FD8
        public override Vector2 ContentPreferredSize
        {
            get
            {
                int rows = Mathf.Max(VisibleRowCount(false), 1);
                int columns = Mathf.CeilToInt(Mathf.Max(VirtualCellCount, 1) / (float)rows);
                return ComputePreferredSize(rows, columns);
            }
        }

        // RVA: 0x1921098
        public override int VisibleCellCount(bool extendable)
            => VisibleRowCount(false) * (VisibleColumnCount(extendable) + (extendable ? 1 : 0));

        // RVA: 0x19210FC
        public override int ColumnIndex(int cellIndex)
        {
            int rows = VisibleRowCount(false);
            return rows < 1 ? 0 : cellIndex / rows;
        }

        // RVA: 0x1921140
        public override int RowIndex(int cellIndex)
        {
            int rows = VisibleRowCount(false);
            return rows < 1 ? 0 : cellIndex % rows;
        }

        // RVA: 0x1921188
        protected virtual void ValidateRowIndex(int rowIndex)
        {
            if (rowIndex > VisibleRowCount(false))
                throw new ArgumentOutOfRangeException(nameof(rowIndex));
        }

        // RVA: 0x1921290
        public override int CellIndex(int rowIndex, int columnIndex)
        {
            ValidateRowIndex(rowIndex);
            return VisibleRowCount(false) * rowIndex + columnIndex;
        }

        // RVA: 0x19212E8
        public override Vector2 CellPosition(int rowIndex, int columnIndex)
        {
            ValidateRowIndex(rowIndex);
            return base.CellPosition(rowIndex, columnIndex);
        }

        // RVA: 0x1921330
        public override void SyncScrollPosition(Vector2 position,
            Action<IndexedRectTransform, int> callback)
            => SyncCellIndexes(CellIndex(position), callback);

        // RVA: 0x1921394
        public TileModelHorizontal()
        {
            viewPivot = DefaultViewPivot;
        }

        // RVA: 0x1921428
        static TileModelHorizontal()
        {
            DefaultViewPivot = new Vector2(0f, 0.5f);
        }
    }

    [System.Serializable] public class TileModelVertical : TileModelBase
    {
        public static readonly Vector2 DefaultViewPivot; // 0x0
        [UnityEngine.SerializeField] private Vector2 viewPivot;                       // 0x4C

        // RVA: 0x1921494 / 0x192149C
        public override Vector2 ViewPivot { get => viewPivot; set => viewPivot = value; }

        // RVA: 0x19214A4
        public override Vector2 ContentPreferredSize
        {
            get
            {
                int columns = Mathf.Max(VisibleColumnCount(false), 1);
                int rows = Mathf.CeilToInt(Mathf.Max(VirtualCellCount, 1) / (float)columns);
                return ComputePreferredSize(rows, columns);
            }
        }

        // RVA: 0x1921564
        public override int VisibleCellCount(bool extendable)
            => (VisibleRowCount(extendable) + (extendable ? 1 : 0)) * VisibleColumnCount(false);

        // RVA: 0x19215C4
        public override int ColumnIndex(int cellIndex)
        {
            int columns = VisibleColumnCount(false);
            return columns < 1 ? 0 : cellIndex % columns;
        }

        // RVA: 0x192160C
        public override int RowIndex(int cellIndex)
        {
            int columns = VisibleColumnCount(false);
            return columns < 1 ? 0 : cellIndex / columns;
        }

        // RVA: 0x1921650
        protected virtual void ValidateColumnIndex(int columnIndex)
        {
            if (columnIndex > VisibleColumnCount(false))
                throw new ArgumentOutOfRangeException(nameof(columnIndex));
        }

        // RVA: 0x1921758
        public override int CellIndex(int rowIndex, int columnIndex)
        {
            ValidateColumnIndex(columnIndex);
            return VisibleColumnCount(false) * columnIndex + rowIndex;
        }

        // RVA: 0x19217B4
        public override Vector2 CellPosition(int rowIndex, int columnIndex)
        {
            ValidateColumnIndex(columnIndex);
            return base.CellPosition(rowIndex, columnIndex);
        }

        // RVA: 0x1921800
        public override void SyncScrollPosition(Vector2 position,
            Action<IndexedRectTransform, int> callback)
            => SyncCellIndexes(CellIndex(position), callback);

        // RVA: 0x1921864
        public TileModelVertical()
        {
            viewPivot = DefaultViewPivot;
        }

        // RVA: 0x19218F8
        static TileModelVertical()
        {
            DefaultViewPivot = new Vector2(0.5f, 1f);
        }
    }
}
