using System;
using Jigbox.Collection;
using UnityEngine;

namespace Jigbox.Components
{
    public interface IScrollSelectLayout : IVirtualCollection<float>
    {
        ScrollSelectViewBase.ScrollSelectLoopType LoopType { get; set; }
        float ViewportLength { get; }
        float SelectedCellHeadSpacing { get; set; }
        float SelectedCellTailSpacing { get; set; }
        float SelectedCellPositionRate { get; set; }
        int SelectedCellIndex { get; }
        ScrollSelectRectTransform SelectedCell { get; }
        int MoveToCellIndex { get; }
        Vector2 ScrollOriginPoint { get; }
        float SelectedCellDelta { get; }
        float CellInterval { get; }
        Vector2 SelectedCellPositionDeltaForAdjust { get; }
        bool HasManagedCells { get; }
        IndexedRectTransform SetSelectedCellIndex(int index);
        IndexedRectTransform UpdateSelectedCellIndex();
        bool SyncScrollPosition(Vector2 position);
        Vector3 MoveToSelectedCell();
        void SlideScrollPosition(Vector2 scrollPosition);
        float GetOffsetScrollPosition();
        float GetOffsetForShiftToCenter();
        float GetSelectedSpacingOffset(int index);
        void UpdateCellIndex(Action<IndexedRectTransform, int> onUpdateCellIndex, bool forceUpdate);
        void UpdateCellIndex(Action<IndexedRectTransform, int> onUpdateCellIndex);
        int GetValidCellIndex(int index);
        int GetNearIndexOffset(int toIndex);
        int GetMoveIndexCount(int index);
        int GetValidCellOffset(int offsetIndex);
        int GetMoveOffsetCount(int offsetIndex);
        int SetMoveToCellIndex(int index);
    }
}
