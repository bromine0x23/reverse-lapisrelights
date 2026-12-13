using UnityEngine;

namespace Jigbox.Components
{
    public class GestureInputEmulator : MonoBehaviour
    {
        protected GestureDetector detector; // 0x18
        protected int dummyId;              // 0x20
        protected KeyCode key;              // 0x24

        // RVA: 0x1E1905C
        public GestureInputEmulator() { }
    }
}
