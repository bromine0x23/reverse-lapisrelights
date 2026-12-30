using System;
using System.Collections.Generic;
using Jigbox.Collection;
using UnityEngine;

namespace Jigbox.Components
{
    public interface IListLayout : IVirtualCollection<float>
    {
    }

    [System.Serializable] public abstract class ListModelBase : IListLayout
    {
        public static readonly Padding DefaultPadding;     // 0x0
        public static readonly float DefaultCellSize;      // 0x10
        public static readonly Vector2 DefaultCellPivot;   // 0x14
        public static readonly float DefaultSpacing;       // 0x1C
        private static readonly Queue<IndexedRectTransform> swap; // 0x20
        private static readonly HashSet<int> ignore;       // 0x28

        [UnityEngine.SerializeField] private Padding padding;                           // 0x10
        [UnityEngine.SerializeField] private float cellSize;                            // 0x20
        [UnityEngine.SerializeField] private Vector2 cellPivot;                         // 0x24
        [UnityEngine.SerializeField] private float spacing;                             // 0x2C
        private int virtualCellCount;                      // 0x30
        [UnityEngine.SerializeField] private readonly List<IndexedRectTransform> managedCells; // 0x38
        [UnityEngine.SerializeField] private Vector2 viewportSize;                      // 0x40

        // RVA: 0x1C0AF60 / 0x1C0AF6C
        public virtual Padding Padding { get => padding; set => padding = value; }
        // RVA: 0x1C0AF74 / 0x1C0AF7C
        public virtual float CellSize { get => cellSize; set => cellSize = value; }
        // RVA: 0x1C0AF84 / 0x1C0AF8C
        public virtual Vector2 CellPivot { get => cellPivot; set => cellPivot = value; }
        // RVA: 0x1C0AF94 / 0x1C0AF9C
        public virtual float Spacing { get => spacing; set => spacing = value; }
        // RVA: 0x1C0AFA4 / 0x1C0AFAC
        public virtual int VirtualCellCount { get => virtualCellCount; set => virtualCellCount = value; }
        // RVA: 0x1C0AFB4
        public virtual List<IndexedRectTransform> ManagedCells => managedCells;
        // RVA: 0x1C0AFBC / 0x1C0AFC4
        public Vector2 ViewportSize { get => viewportSize; set => viewportSize = value; }

        // RVA: 0x1C0AFCC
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

        // RVA: 0x1C0B214
        public virtual bool Contains(IndexedRectTransform cell)
            => cell != null && managedCells.Contains(cell);

        // RVA: 0x1C0B2A4
        public virtual bool Contains(RectTransform rectTransform)
        {
            if (rectTransform == null) return false;
            foreach (var cell in managedCells)
            {
                if (cell.RectTransform == rectTransform) return true;
            }
            return false;
        }

        // RVA: 0x1C0B42C
        public virtual bool Contains(int index)
        {
            foreach (var cell in managedCells)
            {
                if (cell.Index == index) return true;
            }
            return false;
        }

        // RVA: 0x1C0B54C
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

        // RVA: 0x1C0B64C
        public virtual IndexedRectTransform AddCell(RectTransform cellTransform)
        {
            var cell = new IndexedRectTransform(CurrentAddibleCellIndex, cellTransform);
            managedCells.Add(cell);
            return cell;
        }

        // RVA: 0x1C0B70C
        public virtual void SyncScrollPosition(Vector2 position, Action<IndexedRectTransform, int> callback)
        {
            int first = CellIndex(position);
            int last = first + VisibleCellCount(true) - 1;

            swap.Clear();
            ignore.Clear();
            foreach (var cell in managedCells)
            {
                if (cell.Index >= first && cell.Index <= last) ignore.Add(cell.Index);
                else swap.Enqueue(cell);
            }

            for (int i = first; i <= last; i++)
            {
                if (swap.Count <= 0) break;
                if (ignore.Contains(i)) continue;
                var cell = swap.Dequeue();
                callback?.Invoke(cell, i);
            }
        }

        // RVA: 0x1C0BA70
        protected ListModelBase()
        {
            padding = DefaultPadding;
            cellSize = DefaultCellSize;
            cellPivot = DefaultCellPivot;
            spacing = DefaultSpacing;
            virtualCellCount = -1;
            managedCells = new List<IndexedRectTransform>();
        }

        // RVA: 0x1C0BB38
        static ListModelBase()
        {
            DefaultPadding = Padding.zero;
            DefaultCellSize = 100f;
            DefaultCellPivot = new Vector2(0.5f, 0.5f);
            DefaultSpacing = 0f;
            swap = new Queue<IndexedRectTransform>();
            ignore = new HashSet<int>();
        }

        public abstract Vector2 ViewPivot { get; set; }
        public abstract float ContentPreferredSize { get; }
        public abstract int VisibleCellCount(bool extendable);
        public abstract int CellIndex(float span);
        public abstract int CellIndex(Vector2 position);
        public abstract float CellPosition(int index);
    }

    [System.Serializable] public class ListModelHorizontal : ListModelBase
    {
        public static readonly Vector2 DefaultViewPivot; // 0x0
        [UnityEngine.SerializeField] private Vector2 viewPivot;                       // 0x48

        // RVA: 0x1C0BD84 / 0x1C0BD8C
        public override Vector2 ViewPivot { get => viewPivot; set => viewPivot = value; }

        // RVA: 0x1C0BC54
        public override float ContentPreferredSize
        {
            get
            {
                int count = Math.Max(1, VirtualCellCount);
                return count * (CellSize + Spacing) + Padding.Left + Padding.Right - Spacing;
            }
        }

        // RVA: 0x1C0BD94
        public override int VisibleCellCount(bool extendable)
            => VisibleUnitCount(ViewportSize.x, Padding.Left, Padding.Right, CellSize, Spacing, extendable)
               + (extendable ? 1 : 0);

        // RVA: 0x1C0BE48
        public override int CellIndex(float span)
        {
            float unit = CellSize + Spacing;
            if (span < Padding.Left + unit) return 0;
            return Mathf.FloorToInt((span - Padding.Left) / unit);
        }

        // RVA: 0x1C0BF78
        public override int CellIndex(Vector2 position) => CellIndex(position.x);

        // RVA: 0x1C0BF88
        public override float CellPosition(int index)
            => Padding.Left + CellSize * CellPivot.x + index * (CellSize + Spacing);

        // RVA: 0x1C0C0F0
        public ListModelHorizontal()
        {
            viewPivot = DefaultViewPivot;
        }

        // RVA: 0x1C0C184
        static ListModelHorizontal()
        {
            DefaultViewPivot = new Vector2(0f, 0.5f);
        }
    }

    [System.Serializable] public class ListModelVertical : ListModelBase
    {
        public static readonly Vector2 DefaultViewPivot; // 0x0
        [UnityEngine.SerializeField] private Vector2 viewPivot;                       // 0x48

        // RVA: 0x1C0C328 / 0x1C0C330
        public override Vector2 ViewPivot { get => viewPivot; set => viewPivot = value; }

        // RVA: 0x1C0C1F0
        public override float ContentPreferredSize
        {
            get
            {
                int count = Math.Max(1, VirtualCellCount);
                return count * (CellSize + Spacing) + Padding.Top + Padding.Bottom - Spacing;
            }
        }

        // RVA: 0x1C0C338
        public override int VisibleCellCount(bool extendable)
            => VisibleUnitCount(ViewportSize.y, Padding.Top, Padding.Bottom, CellSize, Spacing, extendable)
               + (extendable ? 1 : 0);

        // RVA: 0x1C0C3F4
        public override int CellIndex(float span)
        {
            float unit = CellSize + Spacing;
            if (span < Padding.Top + unit) return 0;
            return Mathf.FloorToInt((span - Padding.Top) / unit);
        }

        // RVA: 0x1C0C52C
        public override int CellIndex(Vector2 position) => CellIndex(position.y);

        // RVA: 0x1C0C540
        public override float CellPosition(int index)
            => Padding.Top + CellSize * (1f - CellPivot.y) + index * (CellSize + Spacing);

        // RVA: 0x1C0C6B4
        public ListModelVertical()
        {
            viewPivot = DefaultViewPivot;
        }

        // RVA: 0x1C0C748
        static ListModelVertical()
        {
            DefaultViewPivot = new Vector2(0.5f, 1f);
        }
    }
}
