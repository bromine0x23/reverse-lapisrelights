using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class TabbedPane : MonoBehaviour
    {
        [UnityEngine.SerializeField] protected ToggleGroup tabs;              // 0x18
        [UnityEngine.SerializeField] protected MonoBehaviour contents;        // 0x20
        // RVA: 0x1913838 / 0x1913840
        public Action<TabbedPane, BasicToggle, int> TabChangedCallback { get; set; }
        [UnityEngine.SerializeField] protected CanvasGroup lockCanvasGroup;   // 0x30

        // RVA: 0x1913830
        public ToggleGroup Tabs => tabs;


        // RVA: 0x1913848
        public CanvasGroup LockCanvasGroup => lockCanvasGroup;

        // RVA: 0x1913850
        protected void OnTabChanged()
        {
            if (TabChangedCallback == null || tabs == null) return;

            var method = typeof(ToggleGroup).GetMethod("GetFirstActiveToggle");
            var toggle = method == null ? null : method.Invoke(tabs, null) as BasicToggle;
            int index = toggle == null ? -1 : toggle.transform.GetSiblingIndex();
            TabChangedCallback(this, toggle, index);
        }

        // RVA: 0x1913900
        public void LockTab()
        {
            if (lockCanvasGroup != null) lockCanvasGroup.blocksRaycasts = false;
        }

        // RVA: 0x1913998
        public void UnlockTab()
        {
            if (lockCanvasGroup != null) lockCanvasGroup.blocksRaycasts = true;
        }

        // RVA: 0x1913A30
        protected virtual void Awake()
        {
            if (lockCanvasGroup == null && tabs != null)
            {
                lockCanvasGroup = tabs.GetComponent<CanvasGroup>();
                if (lockCanvasGroup == null) lockCanvasGroup = tabs.gameObject.AddComponent<CanvasGroup>();
            }

            if (contents != null)
            {
                var group = contents.GetComponent<ToggleGroup>();
                if (group != null)
                {
                    var property = typeof(ToggleGroup).GetProperty("onValueChanged");
                    var evt = property == null ? null : property.GetValue(group) as UnityEvent<bool>;
                    if (evt != null) evt.AddListener(_ => OnTabChanged());
                }
            }
        }

        // RVA: 0x1913C2C
        public TabbedPane() { }
    }
}
