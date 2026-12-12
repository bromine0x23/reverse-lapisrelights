// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.Marquee（含嵌套 MarqueeDelegate / MarqueeLayoutDelegate）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using Jigbox.Delegatable;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class Marquee : MonoBehaviour, IMarqueeTransitionHandler
    {
        [SerializeField]
        [HideInInspector]
        protected HorizontalOrVerticalLayoutGroup layoutGroup; // 0x18
        [SerializeField]
        [HideInInspector]
        protected MarqueeTransitionBase transition; // 0x20
        [SerializeField]
        [HideInInspector]
        protected MarqueeTransitionProperty transitionProperty; // 0x28
        [SerializeField]
        [HideInInspector]
        protected CanvasGroup canvasGroup; // 0x30
        [SerializeField]
        [HideInInspector]
        protected bool playOnStart; // 0x38
        [SerializeField]
        [HideInInspector]
        protected DelegatableList onUpdateContent; // 0x40
        [SerializeField]
        [HideInInspector]
        protected DelegatableList onStartTransition; // 0x48
        [SerializeField]
        [HideInInspector]
        protected DelegatableList onCompleteStartDelay; // 0x50
        [SerializeField]
        [HideInInspector]
        protected DelegatableList onCompleteDuration; // 0x58
        [SerializeField]
        [HideInInspector]
        protected DelegatableList onCompleteInterval; // 0x60
        [SerializeField]
        [HideInInspector]
        protected DelegatableList onCompleteLoopStartDelay; // 0x68
        [SerializeField]
        [HideInInspector]
        protected DelegatableList onCompleteLayoutContent; // 0x70
        [SerializeField]
        [HideInInspector]
        protected DelegatableList onPause; // 0x78
        [SerializeField]
        [HideInInspector]
        protected DelegatableList onResume; // 0x80
        [SerializeField]
        [HideInInspector]
        protected DelegatableList onKillTransition; // 0x88
        private IMarqueeView cachedMarqueeView; // 0x90

        protected virtual IMarqueeView MarqueeView
        {
            // RVA: 0x1C0F990
            get
            {
                if (layoutGroup == null)
                {
                    return null;
                }

                if (cachedMarqueeView == null)
                {
                    cachedMarqueeView = layoutGroup.GetComponent<IMarqueeView>();
                }

                return cachedMarqueeView;
            }
        }

        public virtual MarqueeScrollType ScrollType
        {
            // RVA: 0x1C0FA38
            get { return transitionProperty.ScrollType; }
            // RVA: 0x1C0FA58
            set { transitionProperty.ScrollType = value; }
        }

        public virtual float Speed
        {
            // RVA: 0x1C0FA78
            get { return transitionProperty.Speed; }
            // RVA: 0x1C0FA98
            set { transitionProperty.Speed = value; }
        }

        public virtual float StartDelay
        {
            // RVA: 0x1C0FAB8
            get { return transitionProperty.StartDelay; }
            // RVA: 0x1C0FAD8
            set { transitionProperty.StartDelay = value; }
        }

        public virtual float Interval
        {
            // RVA: 0x1C0FAF8
            get { return transitionProperty.Interval; }
            // RVA: 0x1C0FB18
            set { transitionProperty.Interval = value; }
        }

        public virtual float LoopStartDelay
        {
            // RVA: 0x1C0FB38
            get { return transitionProperty.LoopStartDelay; }
            // RVA: 0x1C0FB5C
            set { transitionProperty.LoopStartDelay = value; }
        }

        public virtual float StartPositionRate
        {
            // RVA: 0x1C0FB80
            get { return transitionProperty.StartPositionRate; }
            // RVA: 0x1C0FBA4
            set { transitionProperty.StartPositionRate = value; }
        }

        public virtual float EndPositionRate
        {
            // RVA: 0x1C0FBC8
            get { return transitionProperty.EndPositionRate; }
            // RVA: 0x1C0FBEC
            set { transitionProperty.EndPositionRate = value; }
        }

        public virtual bool IsLoop
        {
            // RVA: 0x1C0FC10
            get { return transitionProperty.IsLoop; }
            // RVA: 0x1C0FC34
            set { transitionProperty.IsLoop = value; }
        }

        public virtual bool PlayOnStart
        {
            // RVA: 0x1C0FC5C
            get { return playOnStart; }
            // RVA: 0x1C0FC64
            set { playOnStart = value; }
        }

        public virtual RectTransform ViewPort
        {
            // RVA: 0x1C0FC70
            get { return transitionProperty.Viewport; }
            // RVA: 0x1C0FC94
            set { transitionProperty.Viewport = value; }
        }

        public virtual Vector2 ViewportSize
        {
            // RVA: 0x1C0FCB8
            get { return transitionProperty.ViewportSize; }
        }

        public DelegatableList OnUpdateContentDelegates
        {
            // RVA: 0x1C0FCDC
            get { return onUpdateContent; }
        }

        public DelegatableList OnStartTransitionDelegates
        {
            // RVA: 0x1C0FCE4
            get { return onStartTransition; }
        }

        public DelegatableList OnCompleteStartDelayDelegates
        {
            // RVA: 0x1C0FCEC
            get { return onCompleteStartDelay; }
        }

        public DelegatableList OnCompleteDurationDelegates
        {
            // RVA: 0x1C0FCF4
            get { return onCompleteDuration; }
        }

        public DelegatableList OnCompleteIntervalDelegates
        {
            // RVA: 0x1C0FCFC
            get { return onCompleteInterval; }
        }

        public DelegatableList OnCompleteLoopStartDelayDelegates
        {
            // RVA: 0x1C0FD04
            get { return onCompleteLoopStartDelay; }
        }

        public DelegatableList OnCompleteLayoutContentDelegates
        {
            // RVA: 0x1C0FD0C
            get { return onCompleteLayoutContent; }
        }

        public DelegatableList OnPauseDelegates
        {
            // RVA: 0x1C0FD14
            get { return onPause; }
        }

        public DelegatableList OnResumeDelegates
        {
            // RVA: 0x1C0FD1C
            get { return onResume; }
        }

        public DelegatableList OnKillTransitionDelegates
        {
            // RVA: 0x1C0FD24
            get { return onKillTransition; }
        }

        // RVA: 0x1C0FD2C
        public virtual void OnStartTransition()
        {
            if (onStartTransition.Count >= 1)
            {
                onStartTransition.Execute<Marquee>(this);
            }

            if (onUpdateContent.Count >= 1)
            {
                onUpdateContent.Execute<Marquee>(this);
            }

            if (MarqueeView != null)
            {
                MarqueeView.MarkLayoutForRebuild();
            }

            HideView();
        }

        // RVA: 0x1C0FE88
        public virtual void OnCompleteLayout()
        {
            ShowView();
        }

        // RVA: 0x1C0FE98
        public virtual void OnCompleteStartDelay()
        {
            if (onCompleteStartDelay.Count >= 1)
            {
                onCompleteStartDelay.Execute<Marquee>(this);
            }
        }

        // RVA: 0x1C0FF18
        public virtual void OnCompleteDuration()
        {
            if (onCompleteDuration.Count >= 1)
            {
                onCompleteDuration.Execute<Marquee>(this);
            }
        }

        // RVA: 0x1C0FF98
        public virtual void OnCompleteInterval()
        {
            if (onCompleteInterval.Count >= 1)
            {
                onCompleteInterval.Execute<Marquee>(this);
            }
        }

        // RVA: 0x1C10018
        public virtual void OnCompleteLoopStartDelay()
        {
            if (onCompleteLoopStartDelay.Count >= 1)
            {
                onCompleteLoopStartDelay.Execute<Marquee>(this);
            }
        }

        // RVA: 0x1C10098
        public virtual void OnCompleteLayoutContent(bool isScroll)
        {
            if (onCompleteLayoutContent.Count < 1)
            {
                return;
            }

            object[] args = new object[2];
            args[0] = this;
            args[1] = isScroll;
            onCompleteLayoutContent.Execute(args);
        }

        // RVA: 0x1C101BC
        public virtual void OnPause()
        {
            if (onPause.Count >= 1)
            {
                onPause.Execute<Marquee>(this);
            }
        }

        // RVA: 0x1C1023C
        public virtual void OnResume()
        {
            if (onResume.Count >= 1)
            {
                onResume.Execute<Marquee>(this);
            }
        }

        // RVA: 0x1C102BC
        public virtual void OnKillTransition()
        {
            if (onKillTransition.Count >= 1)
            {
                onKillTransition.Execute<Marquee>(this);
            }
        }

        // RVA: 0x1C1033C
        public virtual void OnLoopStart()
        {
            if (onUpdateContent.Count >= 1)
            {
                onUpdateContent.Execute<Marquee>(this);
            }

            if (MarqueeView != null)
            {
                MarqueeView.MarkLayoutForRebuild();
            }

            HideView();
        }

        // RVA: 0x1C10464
        public virtual void OnCompleteLoopLayout()
        {
            ShowView();
        }

        // RVA: 0x1C10474
        public virtual void AddUpdateContentEvent(EventDelegate.Callback<Marquee> callback)
        {
            onUpdateContent.Add(new MarqueeDelegate(callback));
        }

        // RVA: 0x1C10554
        public virtual void AddStartTransitionEvent(EventDelegate.Callback<Marquee> callback)
        {
            onStartTransition.Add(new MarqueeDelegate(callback));
        }

        // RVA: 0x1C105D4
        public virtual void AddCompleteStartDelayEvent(EventDelegate.Callback<Marquee> callback)
        {
            onCompleteStartDelay.Add(new MarqueeDelegate(callback));
        }

        // RVA: 0x1C10654
        public virtual void AddCompleteDurationEvent(EventDelegate.Callback<Marquee> callback)
        {
            onCompleteDuration.Add(new MarqueeDelegate(callback));
        }

        // RVA: 0x1C106D4
        public virtual void AddCompleteIntervaEvent(EventDelegate.Callback<Marquee> callback)
        {
            onCompleteInterval.Add(new MarqueeDelegate(callback));
        }

        // RVA: 0x1C10754
        public virtual void AddCompleteLoopStartDelayEvent(EventDelegate.Callback<Marquee> callback)
        {
            onCompleteLoopStartDelay.Add(new MarqueeDelegate(callback));
        }

        // RVA: 0x1C107D4
        public virtual void AddCompleteLayoutContent(EventDelegate.Callback<Marquee, bool> callback)
        {
            onCompleteLayoutContent.Add(new MarqueeLayoutDelegate(callback));
        }

        // RVA: 0x1C108B4
        public virtual void AddPauseEvent(EventDelegate.Callback<Marquee> callback)
        {
            onPause.Add(new MarqueeDelegate(callback));
        }

        // RVA: 0x1C10934
        public virtual void AddResumeEvent(EventDelegate.Callback<Marquee> callback)
        {
            onResume.Add(new MarqueeDelegate(callback));
        }

        // RVA: 0x1C109B4
        public virtual void AddKillTransitionEvent(EventDelegate.Callback<Marquee> callback)
        {
            onKillTransition.Add(new MarqueeDelegate(callback));
        }

        // RVA: 0x1C10A34
        public virtual void InitPosition()
        {
            if (transition != null)
            {
                transition.InitPosition();
            }
        }

        // RVA: 0x1C10ACC
        public virtual void StartTransition()
        {
            if (transition != null)
            {
                transition.StartMovement();
            }
        }

        // RVA: 0x1C10B64
        public virtual void KillTransition()
        {
            if (transition != null)
            {
                transition.Kill();
            }
        }

        // RVA: 0x1C10BFC
        public virtual void PauseTransition()
        {
            if (transition != null)
            {
                transition.PauseMovement();
            }
        }

        // RVA: 0x1C10C94
        public virtual void ResumeTransition()
        {
            if (transition != null)
            {
                transition.ResumeMovement();
            }
        }

        // RVA: 0x1C10D2C
        public virtual void AddContent(GameObject content)
        {
            if (MarqueeView == null)
            {
                return;
            }

            MarqueeView.AddContent(content);
        }

        // RVA: 0x1C10E2C
        protected virtual void Init()
        {
            if (Application.isPlaying)
            {
                HideView();
            }

            transitionProperty.SetMarqueeViewProperty(MarqueeView);

            if (transition != null && MarqueeView != null)
            {
                transition.Init(this, transitionProperty);
                MarqueeView.CompleteLayoutCallback += transition.OnCompleteLayout;
            }
        }

        // RVA: 0x1C110A8
        protected virtual void ShowView()
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
            }
        }

        // RVA: 0x1C11140
        protected virtual void HideView()
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
            }
        }

        // RVA: 0x1C111D8
        protected virtual void Awake()
        {
            Init();
        }

        // RVA: 0x1C111E8
        protected virtual void Start()
        {
            if (PlayOnStart)
            {
                StartTransition();
            }
        }

        // RVA: 0x1C11234
        protected virtual void OnEnable()
        {
            if (transition != null)
            {
                transition.EnableTransition();
            }
        }

        // RVA: 0x1C112CC
        protected virtual void OnDisable()
        {
            if (transition != null)
            {
                transition.DisableTransition();
            }
        }

        // RVA: 0x1C11364
        public Marquee()
        {
            onUpdateContent = new DelegatableList();
            onStartTransition = new DelegatableList();
            onCompleteStartDelay = new DelegatableList();
            onCompleteDuration = new DelegatableList();
            onCompleteInterval = new DelegatableList();
            onCompleteLoopStartDelay = new DelegatableList();
            onCompleteLayoutContent = new DelegatableList();
            onPause = new DelegatableList();
            onResume = new DelegatableList();
            onKillTransition = new DelegatableList();
        }

        public class MarqueeDelegate : EventDelegate<Marquee>
        {
            // RVA: 0x1C104F4
            public MarqueeDelegate(EventDelegate.Callback<Marquee> callback)
                : base(callback)
            {
            }
        }

        public class MarqueeLayoutDelegate : EventDelegate<Marquee, bool>
        {
            // RVA: 0x1C10854
            public MarqueeLayoutDelegate(EventDelegate.Callback<Marquee, bool> callback)
                : base(callback)
            {
            }
        }
    }
}
