using UnityEngine;

namespace Jigbox.Components
{
    public interface IScrollSelectLoopTypeLogic
    {
        Vector2 ScrollOriginPoint { get; }
        float ContentPreferredSize { get; }
        int GetCellIndexByOffset(int index, int offset);
        int GetValidCellIndex(int index);
        Vector3 CalculateJumpPositionBySelectedIndex(int index);
    }
}
