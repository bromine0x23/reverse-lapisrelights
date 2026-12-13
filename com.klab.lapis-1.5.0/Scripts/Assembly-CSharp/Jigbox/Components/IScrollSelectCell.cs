using UnityEngine;

namespace Jigbox.Components
{
    public interface IScrollSelectCell
    {
        bool IsSelected { get; set; }
        int CellIndex { get; set; }
    }
}
