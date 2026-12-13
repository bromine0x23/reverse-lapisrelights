using System;

namespace Jigbox.Components
{
    public abstract class ConfirmPopupOrder : PopupOrder
    {
        private Action<PopupBase> onPositive; // 0x40
        private Action<PopupBase> onNegative; // 0x48

        // RVA: 0x1E13CF8 / 0x1E13D00
        public Action<PopupBase> OnPositive { get => onPositive; set => onPositive = value; }
        // RVA: 0x1E13D08 / 0x1E13D10
        public Action<PopupBase> OnNegative { get => onNegative; set => onNegative = value; }

        // RVA: 0x1E13CF0
        protected ConfirmPopupOrder() { }
    }
}
