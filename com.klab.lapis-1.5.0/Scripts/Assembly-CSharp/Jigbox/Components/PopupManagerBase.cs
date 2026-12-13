using UnityEngine;

namespace Jigbox.Components
{
    public abstract class PopupManagerBase : IPopupDisposer
    {
        protected IInstanceProvider<PopupView> viewProvider; // 0x10
        protected IInstanceDisposer<GameObject> disposer;    // 0x18

        // RVA: 0x1C18908 / 0x1C18910
        public IInstanceProvider<PopupView> ViewProvider { get => viewProvider; set => viewProvider = value; }
        // RVA: 0x1C18918 / 0x1C18920
        public IInstanceDisposer<GameObject> Disposer { get => disposer; set => disposer = value; }

        // RVA: 0x1C18928
        public virtual void Open(PopupOrder order)
        {
            var view = GetView();
            if (!ReferenceEquals(view, null)) view.Open(order);
        }

        // RVA: 0x1C189EC
        public virtual void OpenQueue(PopupOrder order)
        {
            var view = GetView();
            if (!ReferenceEquals(view, null)) view.OpenQueue(order);
        }

        // RVA: 0x1C17254
        public virtual void Close()
        {
            var view = GetView();
            if (!ReferenceEquals(view, null)) view.Close();
        }

        // RVA: 0x1C17378
        public virtual void CloseAll()
        {
            var view = GetView();
            if (!ReferenceEquals(view, null)) view.CloseAll();
        }

        // RVA: 0x1C1749C
        public virtual void ClearOrder()
        {
            var view = GetView();
            if (!ReferenceEquals(view, null)) view.ClearOrder();
        }

        // RVA: 0x1C18AB4
        public virtual void Dispose(PopupBase popup)
        {
            if (disposer == null) disposer = new DefaultInstanceDisposer();
            if (!ReferenceEquals(popup, null)) disposer.Dispose(popup.gameObject);
        }

        // RVA: 0x1C175C0
        public virtual bool IsOpenPopup()
        {
            var view = GetView();
            return !ReferenceEquals(view, null) && view.IsOpenPopup();
        }

        // RVA: 0x1C176E8
        public virtual bool IsStandbyPopup()
        {
            var view = GetView();
            return !ReferenceEquals(view, null) && view.IsStandbyPopup();
        }

        // RVA: 0x1C16C4C
        protected PopupManagerBase() { }

        protected abstract PopupView GetView();
    }
}
