using System;

namespace Jigbox.Components
{
    public class ConfirmPopup : PopupBase
    {
        protected Action<PopupBase> onPositive; // 0x60
        protected Action<PopupBase> onNegative; // 0x68

        // RVA: 0x1E139AC
        public override void Init(PopupView view, PopupOrder order, int priority)
        {
            var confirmOrder = order as ConfirmPopupOrder;
            if (confirmOrder != null)
            {
                onPositive = confirmOrder.OnPositive;
                onNegative = confirmOrder.OnNegative;
            }
            base.Init(view, order, priority);
        }

        // RVA: 0x1E13A64
        public override void OnEscape()
        {
            if (onPositive != null)
            {
                onPositive(this);
                return;
            }
            if (onNegative != null)
            {
                onNegative(this);
                return;
            }
            closer.Close();
        }

        // RVA: 0x1E13B40
        protected virtual void OnClickPositive()
        {
            if (onPositive != null) onPositive(this);
        }

        // RVA: 0x1E13BA4
        protected virtual void OnClickNegative()
        {
            if (onNegative != null)
            {
                onNegative(this);
                return;
            }
            closer.Close();
        }

        // RVA: 0x1E13C78
        public ConfirmPopup() { }
    }
}
