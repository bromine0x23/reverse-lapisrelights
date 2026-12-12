using UnityEngine;

namespace Jigbox
{
    public class PaddingCustomAttribute : PropertyAttribute
    {
        public enum ScrollOrientation
        {
            Vertical = 0,
            Horizontal = 1
        }

        private readonly ScrollOrientation orientation; // 0x14

        // RVA: 0x1CAF29C
        public virtual ScrollOrientation Orientation => orientation;

        // RVA: 0x1CAF2A4
        public PaddingCustomAttribute(ScrollOrientation orientation)
        {
            this.orientation = orientation;
        }
    }
}
