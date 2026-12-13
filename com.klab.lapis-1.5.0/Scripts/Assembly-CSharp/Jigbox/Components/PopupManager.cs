using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jigbox.Components
{
    public class PopupManager : PopupManagerBase
    {
        protected static PopupManager instance;               // 0x0
        protected Dictionary<string, PopupView> views;        // 0x20

        // RVA: 0x1C18520
        public static PopupManager Instance
        {
            get
            {
                if (instance == null) instance = new PopupManager();
                return instance;
            }
        }

        // RVA: 0x1C1860C
        protected override PopupView GetView() => GetView(GetCurrentSceneName());

        // RVA: 0x1C1864C
        protected virtual PopupView GetView(string sceneName)
        {
            if (views.TryGetValue(sceneName, out var view)) return view;
            view = viewProvider?.Generate();
            if (ReferenceEquals(view, null))
            {
                Debug.LogError("Can't create PopupView because not exist provider!");
                return null;
            }
            view.gameObject.SetActive(false);
            views.Add(sceneName, view);
            view.SetDisposer(this);
            view.OnDestoryCallback = OnDestoryPopupView;
            return view;
        }

        // RVA: 0x1C187F8
        protected virtual string GetCurrentSceneName() => SceneManager.GetActiveScene().name;

        // RVA: 0x1C18870
        protected void OnDestoryPopupView(string sceneName)
        {
            if (views.ContainsKey(sceneName)) views.Remove(sceneName);
        }

        // RVA: 0x1C1859C
        public PopupManager()
        {
            views = new Dictionary<string, PopupView>();
        }
    }
}
