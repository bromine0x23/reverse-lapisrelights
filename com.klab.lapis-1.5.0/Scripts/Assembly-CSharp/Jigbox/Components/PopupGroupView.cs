using System;
using UnityEngine;

namespace Jigbox.Components
{
    public class PopupGroupView : PopupView
    {
        [UnityEngine.SerializeField] private IPopupViewSorter sorter; // 0x68
        private int backViewPopupCount;  // 0x70
        private string groupName;        // 0x78

        // RVA: 0x1C17E94
        protected IPopupViewSorter Sorter
        {
            get
            {
                if (sorter == null) sorter = GetComponent<PopupGroupViewSorter>();
                if (sorter == null) Debug.LogError("IPopupViewSorter not found.");
                return sorter;
            }
        }

        // RVA: 0x1C17F30
        public virtual bool IsFront => Sorter.IsFront;

        // RVA: 0x1C17FE8 / 0x1C17FF0
        public virtual int BackViewPopupCount
        {
            get => backViewPopupCount;
            set => backViewPopupCount = value;
        }

        // RVA: 0x1C17FF8 / 0x1C18000
        public virtual string GroupName { get => groupName; set => groupName = value; }

        // RVA: 0x1C18008
        protected override int backKeyNoticePriority
            => backKeyNoticePriorityBase + PopupCount + BackViewPopupCount;

        // RVA: 0x1C1807C
        public virtual void MoveToBack()
        {
            inputBlocker.Back.SetActive(false);
            Sorter.MoveToBack();
        }

        // RVA: 0x1C18154
        public virtual void MoveToFront()
        {
            inputBlocker.Back.SetActive(true);
            Sorter.MoveToFront();
        }

        // RVA: 0x1C1822C
        protected override void OnCloseAllPopup() => Destroy(gameObject);

        // RVA: 0x1C182A8
        protected override void OnDestroy()
        {
            if (onDestory != null) onDestory(GroupName);
        }

        // RVA: 0x1C18324
        public PopupGroupView() { }
    }
}
