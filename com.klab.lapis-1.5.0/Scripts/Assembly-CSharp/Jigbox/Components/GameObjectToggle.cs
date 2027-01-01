using UnityEngine;

namespace Jigbox.Components
{
    public class GameObjectToggle : BasicToggle
    {
        [SerializeField] protected GameObject onStateGameObject;  // 0x38
        [SerializeField] protected GameObject offStateGameObject; // 0x40

        // RVA: 0x1E17368 / 0x1E17370
        public virtual GameObject OnStateGameObject
        {
            get => onStateGameObject;
            set
            {
                if (onStateGameObject != value) onStateGameObject = value;
            }
        }

        // RVA: 0x1E173F8 / 0x1E17400
        public virtual GameObject OffStateGameObject
        {
            get => offStateGameObject;
            set
            {
                if (offStateGameObject != value) offStateGameObject = value;
            }
        }

        // RVA: 0x1E17488
        protected override void OnUpdateIsOn() => UpdateDisplay();

        // RVA: 0x1E17494
        public override void UpdateDisplay()
        {
            if (OnStateGameObject) OnStateGameObject.SetActive(isOn);
            if (OffStateGameObject) OffStateGameObject.SetActive(!isOn);
        }

        // RVA: 0x1E175CC
        protected override void Awake()
        {
            base.Awake();
            UpdateDisplay();
        }

        // RVA: 0x1E175FC
        public GameObjectToggle() { }
    }
}
