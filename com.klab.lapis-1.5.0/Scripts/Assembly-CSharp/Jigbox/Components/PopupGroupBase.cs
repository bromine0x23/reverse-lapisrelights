namespace Jigbox.Components
{
    public class PopupGroupBase : PopupBase
    {

        // RVA: 0x1C169AC / 0x1C169B4
        public string GroupName { get; protected set; }
        // RVA: 0x1C169BC / 0x1C169C4
        public string SceneName { get; protected set; }

        // RVA: 0x1C169CC
        public override void Init(PopupView view, PopupOrder order, int priority)
        {
            var groupView = view as PopupGroupView;
            if (groupView != null) GroupName = groupView.GroupName;
            SceneName = view.BelongSceneName;
            base.Init(view, order, priority);
        }

        // RVA: 0x1C16A8C
        public PopupGroupBase() { }
    }
}
