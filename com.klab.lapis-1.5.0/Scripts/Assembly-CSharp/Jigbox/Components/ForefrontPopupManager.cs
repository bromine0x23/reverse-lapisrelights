using UnityEngine;

namespace Jigbox.Components
{
    public class ForefrontPopupManager : PopupManagerBase
    {
        protected static ForefrontPopupManager instance; // 0x0
        protected PopupView view;                        // 0x20

        // RVA: 0x1E17144
        public static ForefrontPopupManager Instance
        {
            get
            {
                if (instance == null) instance = new ForefrontPopupManager();
                return instance;
            }
        }

        // RVA: 0x1E171CC
        protected override PopupView GetView()
        {
            if (ReferenceEquals(view, null))
            {
                view = viewProvider?.Generate();
                if (ReferenceEquals(view, null))
                {
                    Debug.LogError("Can't create PopupView because not exist provider!");
                    return null;
                }
                Object.DontDestroyOnLoad(view.gameObject);
                view.gameObject.SetActive(true);
                view.SetDisposer(this);
            }
            return view;
        }

        // RVA: 0x1E171C4
        public ForefrontPopupManager() { }
    }
}
