using System;
using System.Collections.Generic;
using UnityEngine;

namespace Jigbox.Collection
{
    public interface IVirtualCollection
    {
        Padding Padding { get; set; }
        Vector2 ViewportSize { get; set; }
        List<IndexedRectTransform> ManagedCells { get; }
        int VirtualCellCount { get; set; }
        int VisibleCellCount(bool extendable);
        bool Contains(IndexedRectTransform cell);
        bool Contains(RectTransform rectTransform);
        bool Contains(int index);
        IndexedRectTransform AddCell(RectTransform cell);
        void SyncScrollPosition(Vector2 position, Action<IndexedRectTransform, int> callback);
    }

    public interface IVirtualCollection<T> : IVirtualCollection
    {
        T CellSize { get; set; }
        Vector2 CellPivot { get; set; }
        T Spacing { get; set; }
        Vector2 ViewPivot { get; }
        T ContentPreferredSize { get; }
        int CellIndex(T position);
        T CellPosition(int index);
    }

    public interface IVirtualCollectionView
    {
        void RelayoutHeaderFooter();
    }
}
