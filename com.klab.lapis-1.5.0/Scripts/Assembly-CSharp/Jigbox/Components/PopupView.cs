using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jigbox.Components
{
    public class PopupView : MonoBehaviour, IPopupTransitionHandler, IPopupCloser
    {
        public static readonly int BackKeyNoticePriorityDefault; // 0x0

        [SerializeField] protected GameObject popupContainer;   // 0x18
        [SerializeField] protected InputBlocker inputBlocker;   // 0x20
        [SerializeField] protected int backKeyNoticePriorityBase; // 0x28
        private string belongSceneName;                          // 0x30
        protected Action<string> onDestory;                      // 0x38
        protected Queue<PopupOrder> orders;                      // 0x40
        protected PopupStack popups;                             // 0x48
        protected Queue<PopupOrder> standbyOrders;               // 0x50
        protected IPopupDisposer disposer;                       // 0x58
        protected bool shouldCloseAll;                           // 0x60

        // RVA: 0x1C192BC / 0x1C192C4
        public string BelongSceneName { get => belongSceneName; protected set => belongSceneName = value; }
        // RVA: 0x1C192CC / 0x1C192D4
        public Action<string> OnDestoryCallback { get => onDestory; set => onDestory = value; }

        // RVA: 0x1C18050
        protected virtual int backKeyNoticePriority => backKeyNoticePriorityBase + PopupCount;

        // RVA: 0x1C192DC
        public virtual int PopupCount => popups.Count;

        // RVA: 0x1C19344
        public virtual void Open(PopupOrder order)
        {
            if (inputBlocker.Transition.activeSelf)
            {
                standbyOrders.Enqueue(order);
                return;
            }
            OpenPopup(order);
        }

        // RVA: 0x1C193EC
        public virtual void OpenQueue(PopupOrder order)
        {
            if (orders.Count > 0 || popups.Count > 0)
            {
                standbyOrders.Enqueue(order);
                return;
            }
            OpenPopup(order);
        }

        // RVA: 0x1C19498
        public virtual void Close()
        {
            if (standbyOrders.Count > 0) return;
            if (popups.Count < 1) return;
            popups.Peek().Close();
        }

        // RVA: 0x1C195B0
        public virtual void CloseAll()
        {
            if (standbyOrders.Count > 0) return;
            if (popups.Count < 1) return;
            shouldCloseAll = true;
            popups.Peek().Close();
        }

        // RVA: 0x1C19668
        public virtual void ClearOrder() => orders.Clear();

        // RVA: 0x1C196C0
        public void SetDisposer(IPopupDisposer disposer) => this.disposer = disposer;

        // RVA: 0x1C196C8
        public virtual void OnBeginOpen()
        {
            inputBlocker.Transition.SetActive(true);
        }

        // RVA: 0x1C196F4
        public virtual void OnCompleteOpen()
        {
            inputBlocker.Transition.SetActive(false);
            if (standbyOrders.Count >= 1) OpenPopup(standbyOrders.Dequeue());
        }

        // RVA: 0x1C19798
        public virtual void OnBeginClose()
        {
            inputBlocker.Transition.SetActive(true);
            var popup = popups.Get(1);
            int index = popup != null ? popup.transform.GetSiblingIndex() : 0;
            inputBlocker.Back.transform.SetSiblingIndex(index);
        }

        // RVA: 0x1C19914
        public virtual void OnCompleteClose()
        {
            var popup = popups.Pop();
            if (disposer != null) disposer.Dispose(popup);
            if (shouldCloseAll)
            {
                if (popups.Count >= 1)
                {
                    popups.Peek().Close();
                    return;
                }
            }
            inputBlocker.Transition.SetActive(false);
            shouldCloseAll = false;
            if (standbyOrders.Count >= 1)
            {
                OpenPopup(standbyOrders.Dequeue());
                return;
            }
            if (popups.Count != 0) return;
            if (orders.Count >= 1)
            {
                OpenPopup(orders.Dequeue());
                return;
            }
            OnCloseAllPopup();
        }

        // RVA: 0x1C19B48
        public virtual bool IsStandbyPopup() => orders.Count > 0 || standbyOrders.Count > 0;

        // RVA: 0x1C19BBC
        public virtual bool IsOpenPopup() => popups.Count > 0;

        // RVA: 0x1C19BE4
        protected virtual void OpenPopup(PopupOrder order)
        {
            gameObject.SetActive(true);
            var popup = order.Generate();
            popups.Push(popup);
            popup.transform.SetParent(popupContainer.transform, false);
            popup.transform.SetAsLastSibling();
            int index = Mathf.Max(0, popup.transform.GetSiblingIndex() - 1);
            inputBlocker.Back.transform.SetSiblingIndex(index);
            popup.Init(this, order, backKeyNoticePriority);
            popup.Open();
        }

        // RVA: 0x1C19E24
        protected virtual void OnCloseAllPopup() => gameObject.SetActive(false);

        // RVA: 0x1C19E4C
        protected virtual void Awake()
        {
            BelongSceneName = SceneManager.GetActiveScene().name;
            inputBlocker.Transition.SetActive(false);
        }

        // RVA: 0x1C19EF4
        protected virtual void OnDestroy() => onDestory?.Invoke(belongSceneName);

        // RVA: 0x1C18388
        public PopupView()
        {
            backKeyNoticePriorityBase = BackKeyNoticePriorityDefault;
            orders = new Queue<PopupOrder>();
            popups = new PopupStack();
            standbyOrders = new Queue<PopupOrder>();
        }

        // RVA: 0x1C19FC8
        static PopupView()
        {
            BackKeyNoticePriorityDefault = 100;
        }

        protected class PopupStack
        {
            protected List<PopupBase> list; // 0x10

            // RVA: 0x1C192F4
            public int Count => list.Count;
            // RVA: 0x1C19DB8
            public void Push(PopupBase popup) => list.Insert(0, popup);

            // RVA: 0x1C19ACC
            public PopupBase Pop()
            {
                if (list.Count < 1) return null;
                var popup = list[0];
                list.RemoveAt(0);
                return popup;
            }

            // RVA: 0x1C19548
            public PopupBase Peek() => list.Count >= 1 ? list[0] : null;

            // RVA: 0x1C1A034
            public void Clear() => list.Clear();

            // RVA: 0x1C19890
            public PopupBase Get(int index)
            {
                if (index < 0 || index >= list.Count) return null;
                return list[index];
            }

            // RVA: 0x1C19F58
            public PopupStack()
            {
                list = new List<PopupBase>();
            }
        }

        [System.Serializable] public class InputBlocker
        {
            [UnityEngine.SerializeField] protected GameObject back;       // 0x10
            [UnityEngine.SerializeField] protected GameObject transition; // 0x18

            // RVA: 0x1C1A01C
            public GameObject Back => back;
            // RVA: 0x1C1A024
            public GameObject Transition => transition;
            // RVA: 0x1C1A02C
            public InputBlocker() { }
        }
    }
}
