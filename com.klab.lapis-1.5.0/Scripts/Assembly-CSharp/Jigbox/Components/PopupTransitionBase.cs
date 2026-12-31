using System.Collections.Generic;
using UnityEngine;

namespace Jigbox.Components
{
    public abstract class PopupTransitionBase : MonoBehaviour
    {
        protected List<IPopupTransitionHandler> handlers; // 0x18

        // RVA: 0x1C165E8
        public void SetHandler(params IPopupTransitionHandler[] handlers)
        {
            this.handlers.Clear();
            this.handlers.AddRange(handlers);
        }

        // RVA: 0x1C18CC0
        protected void NotifyOnBeginOpen()
        {
            foreach (var handler in handlers) handler.OnBeginOpen();
        }

        // RVA: 0x1C18E20
        protected void NotifyOnCompleteOpen()
        {
            foreach (var handler in handlers) handler.OnCompleteOpen();
        }

        // RVA: 0x1C18F84
        protected void NotifyOnBeginClose()
        {
            foreach (var handler in handlers) handler.OnBeginClose();
        }

        // RVA: 0x1C190E8
        protected void NotifyOnCompleteClose()
        {
            foreach (var handler in handlers) handler.OnCompleteClose();
        }

        // RVA: 0x1C1924C
        protected PopupTransitionBase()
        {
            handlers = new List<IPopupTransitionHandler>();
        }

        public abstract void Open();
        public abstract void Close();
    }
}
