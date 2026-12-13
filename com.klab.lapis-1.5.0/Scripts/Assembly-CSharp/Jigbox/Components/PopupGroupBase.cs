namespace Jigbox.Components
{
    public class PopupGroupBase : PopupBase
    {
        private string groupName; // 0x60
        private string sceneName; // 0x68

        // RVA: 0x1C169AC / 0x1C169B4
        public string GroupName { get => groupName; protected set => groupName = value; }
        // RVA: 0x1C169BC / 0x1C169C4
        public string SceneName { get => sceneName; protected set => sceneName = value; }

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
