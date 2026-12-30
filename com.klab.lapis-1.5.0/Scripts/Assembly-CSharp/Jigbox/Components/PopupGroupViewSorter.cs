using UnityEngine;

namespace Jigbox.Components
{
    public class PopupGroupViewSorter : MonoBehaviour, IPopupViewSorter
    {
        [UnityEngine.SerializeField] private Canvas canvas;   // 0x18
        private bool isFront;    // 0x20

        // RVA: 0x1C18464 / 0x1C1846C
        public virtual bool IsFront
        {
            get => isFront;
            protected set => isFront = value;
        }

        // RVA: 0x1C18478
        public virtual void MoveToBack()
        {
            IsFront = false;
            if (canvas != null) canvas.sortingOrder = canvas.sortingOrder - 1;
        }

        // RVA: 0x1C184C8
        public virtual void MoveToFront()
        {
            IsFront = true;
            if (canvas != null) canvas.sortingOrder = canvas.sortingOrder + 1;
        }

        // RVA: 0x1C18518
        public PopupGroupViewSorter() { }
    }
}
