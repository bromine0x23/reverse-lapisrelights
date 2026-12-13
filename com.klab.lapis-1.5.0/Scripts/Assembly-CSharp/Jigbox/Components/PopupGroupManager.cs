using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jigbox.Components
{
    public class PopupGroupManager : PopupManagerBase
    {
        public static readonly string DefaultGroupName;      // 0x0
        protected static PopupGroupManager instance;         // 0x8
        private LinkedList<PopupGroupView> alignViews = new LinkedList<PopupGroupView>();       // 0x20
        private Dictionary<string, PopupGroupView> views = new Dictionary<string, PopupGroupView>(); // 0x28

        // RVA: 0x1C16A94
        public static PopupGroupManager Instance
        {
            get
            {
                if (instance == null) instance = new PopupGroupManager();
                return instance;
            }
        }

        // RVA: 0x1C16B50
        protected PopupGroupManager()
        {
            SceneManager.activeSceneChanged += OnActiveSceneChanged;
        }

        // RVA: 0x1C16C54
        public override void OpenQueue(PopupOrder order)
        {
            var groupOrder = order as IPopupGroupOrder;
            string groupName = groupOrder != null ? groupOrder.GroupName : DefaultGroupName;
            var view = GetView(groupName);
            // PopupGroupView 是 Unity 对象；探针环境下的运算符桩不可靠，用 ReferenceEquals 判定。
            if (!ReferenceEquals(view, null)) view.OpenQueue(order);
        }

        // RVA: 0x1C16DCC
        public override void Open(PopupOrder order)
        {
            var groupOrder = order as IPopupGroupOrder;
            string groupName = groupOrder != null ? groupOrder.GroupName : DefaultGroupName;
            var view = GetView(groupName);
            if (!ReferenceEquals(view, null)) view.Open(order);
        }

        // RVA: 0x1C16F40
        public virtual void Close(string groupName)
        {
            var view = GetView(groupName);
            if (!ReferenceEquals(view, null)) view.Close();
        }

        // RVA: 0x1C17008
        public virtual void CloseAll(string groupName)
        {
            var view = GetView(groupName);
            if (!ReferenceEquals(view, null)) view.CloseAll();
        }

        // RVA: 0x1C170D0
        public virtual void ClearAllViewOrder()
        {
            foreach (var view in views.Values) view.ClearOrder();
        }

        // RVA: 0x1C171E4
        public override void Close()
        {
            if (views.Count > 0) base.Close();
        }

        // RVA: 0x1C17308
        public override void CloseAll()
        {
            if (views.Count > 0) base.CloseAll();
        }

        // RVA: 0x1C1742C
        public override void ClearOrder()
        {
            if (views.Count > 0) base.ClearOrder();
        }

        // RVA: 0x1C17550
        public override bool IsOpenPopup() => views.Count > 0 && base.IsOpenPopup();

        // RVA: 0x1C17678
        public override bool IsStandbyPopup() => views.Count > 0 && base.IsStandbyPopup();

        // RVA: 0x1C177A0
        protected override PopupView GetView()
        {
            if (views.Count > 0) return alignViews.Last.Value;
            return GetView(DefaultGroupName);
        }

        // RVA: 0x1C17868
        protected virtual PopupGroupView GetView(string groupName)
        {
            if (views.TryGetValue(groupName, out var cached)) return cached;

            var view = viewProvider?.Generate() as PopupGroupView;
            if (ReferenceEquals(view, null)) return null;

            view.gameObject.SetActive(false);
            view.SetDisposer(this);
            view.OnDestoryCallback = OnDestroyPopupView;
            view.GroupName = groupName;
            view.MoveToFront();

            if (views.Count >= 1)
            {
                var last = alignViews.Last.Value;
                last.MoveToBack();
                view.BackViewPopupCount = last.PopupCount + last.BackViewPopupCount;
            }

            views.Add(groupName, view);
            alignViews.AddLast(view);
            return view;
        }

        // RVA: 0x1C17B58
        protected virtual void OnDestroyPopupView(string key)
        {
            if (!views.ContainsKey(key)) return;
            var view = views[key];
            views.Remove(key);
            alignViews.Remove(view);
            if (!view.IsFront) return;
            if (alignViews.Count == 0) return;
            alignViews.Last.Value.MoveToFront();
        }

        // RVA: 0x1C17C88
        protected virtual void OnActiveSceneChanged(Scene beforeScene, Scene nextScene)
        {
            foreach (var view in views.Values)
            {
                if (view.BelongSceneName == nextScene.name)
                    view.gameObject.SetActive(true);
                else if (view.isActiveAndEnabled)
                    view.gameObject.SetActive(false);
            }
        }

        // RVA: 0x1C17E38
        static PopupGroupManager()
        {
            DefaultGroupName = "PopupGroup";
        }
    }
}
