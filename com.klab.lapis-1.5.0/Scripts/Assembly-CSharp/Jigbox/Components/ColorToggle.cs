using UnityEngine;

namespace Jigbox.Components
{
    public class ColorToggle : BasicToggle
    {
        protected BasicButton button; // 0x38

        // RVA: 0x1E136F8
        protected override void OnUpdateIsOn() => UpdateDisplay();

        // RVA: 0x1E13704
        public override void UpdateDisplay()
        {
            button.IsEnableColor = isOn;
        }

        // RVA: 0x1E13728
        protected override void Awake()
        {
            base.Awake();
            button = GetComponent<BasicButton>();
            UpdateDisplay();
        }

        // RVA: 0x1E13798
        public ColorToggle() { }
    }
}
