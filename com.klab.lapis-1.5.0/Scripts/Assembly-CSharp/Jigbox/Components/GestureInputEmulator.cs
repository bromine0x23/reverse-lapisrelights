using UnityEngine;

namespace Jigbox.Components
{
    public class GestureInputEmulator : MonoBehaviour
    {
        [UnityEngine.SerializeField] protected GestureDetector detector; // 0x18
        [UnityEngine.SerializeField] protected int dummyId;              // 0x20
        [UnityEngine.SerializeField] protected KeyCode key;              // 0x24

        // RVA: 0x1E1905C
        public GestureInputEmulator()
        {
            dummyId = 1;
            key = KeyCode.LeftControl;
        }
    }
}
