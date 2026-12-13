using System;
using Jigbox.SceneTransition;
using UnityEngine;

namespace Jigbox.Components
{
    public abstract class PopupBase : MonoBehaviour, IBackKeyNoticeTarget, IPopupTransitionHandler
    {
        [HideInInspector, SerializeField] protected PopupTransitionBase transition; // 0x18
        protected Action<PopupBase> onBeginOpen;    // 0x20
        protected Action<PopupBase> onCompleteOpen; // 0x28
        protected Action<PopupBase> onBeginClose;   // 0x30
        protected Action<PopupBase> onCompleteClose; // 0x38
        protected Action<PopupBase> onEscape;       // 0x40
        private int priority;                       // 0x48
        protected IPopupCloser closer;              // 0x50
        protected bool isTransitioning;             // 0x58

        // RVA: 0x1C16470 / 0x1C16478
        public virtual int Priority { get => priority; protected set => priority = value; }

        // RVA: 0x1C16480
        public virtual bool Enable => true;

        // RVA: 0x1C16488
        public virtual void Init(PopupView view, PopupOrder order, int priority)
        {
            closer = view;
            transition.SetHandler(new IPopupTransitionHandler[] { this, view });
            onBeginOpen = order.OnBeginOpen;
            onCompleteOpen = order.OnCompleteOpen;
            onBeginClose = order.OnBeginClose;
            onCompleteClose = order.OnCompleteClose;
            onEscape = order.OnEscape;
            Priority = priority;
            order.OnInit?.Invoke(this);
        }

        // RVA: 0x1C16668
        public virtual void Open()
        {
            if (isTransitioning) return;
            if (transition != null) transition.Open();
        }

        // RVA: 0x1C16694
        public virtual void Close()
        {
            if (isTransitioning) return;
            if (transition != null) transition.Close();
        }

        // RVA: 0x1C166C0
        public virtual void OnEscape()
        {
            if (onEscape != null)
            {
                onEscape(this);
                return;
            }
            closer?.Close();
        }

        // RVA: 0x1C16794
        public virtual void OnBeginOpen()
        {
            isTransitioning = true;
            onBeginOpen?.Invoke(this);
        }

        // RVA: 0x1C16800
        public virtual void OnCompleteOpen()
        {
            isTransitioning = false;
            onCompleteOpen?.Invoke(this);
        }

        // RVA: 0x1C16868
        public virtual void OnBeginClose()
        {
            isTransitioning = true;
            onBeginClose?.Invoke(this);
        }

        // RVA: 0x1C168D4
        public virtual void OnCompleteClose()
        {
            isTransitioning = false;
            onCompleteClose?.Invoke(this);
        }

        // RVA: 0x1C1693C
        protected virtual void OnEnable()
        {
            BackKeyManager.Instance?.RegisterNoticeTarget(this);
        }

        // RVA: 0x1C16970
        protected virtual void OnDisable()
        {
            BackKeyManager.Instance?.UnregisterNoticeTarget(this);
        }

        // RVA: 0x1C169A4
        protected PopupBase() { }
    }
}
