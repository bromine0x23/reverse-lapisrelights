using UnityEngine;

namespace Jigbox.Components
{
    public abstract class BulletBase : MonoBehaviour
    {
        protected bool isSelected; // 0x18

        public abstract void Initialize();
        public abstract void OnSelect();
        public abstract void OnDeselect();

        public virtual bool IsSelected
        {
            // RVA: 0x22B5CE4
            get => isSelected;
            // RVA: 0x22B5CEC
            set
            {
                if (isSelected == value) return;
                isSelected = value;
                if (value) OnSelect();
                else OnDeselect();
            }
        }

        // RVA: 0x22B5D24
        protected BulletBase() { }
    }
}
