namespace Jigbox.Components
{
    public abstract class ConfirmPopupGroupOrder : ConfirmPopupOrder, IPopupGroupOrder
    {
        // RVA: 0x1E13C80
        public virtual string GroupName => PopupGroupManager.DefaultGroupName;

        // RVA: 0x1E13CE8
        protected ConfirmPopupGroupOrder() { }
    }
}
