using System;

namespace Jigbox.Components
{
    public abstract class ConfirmPopupOrder : PopupOrder
    {

        // RVA: 0x1E13CF8 / 0x1E13D00
        public Action<PopupBase> OnPositive { get; set; }
        // RVA: 0x1E13D08 / 0x1E13D10
        public Action<PopupBase> OnNegative { get; set; }

        // RVA: 0x1E13CF0
        protected ConfirmPopupOrder() { }
    }
}
