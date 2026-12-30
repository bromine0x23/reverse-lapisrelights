using Jigbox.Delegatable;
using UnityEngine;

namespace Jigbox.Components
{
    [DisallowMultipleComponent]
    public class Balloon : MonoBehaviour, IBalloonTransitionHandler, IBalloonLayerHandler
    {
        [UnityEngine.SerializeField] private BalloonModel balloonModel;                  // 0x18
        [UnityEngine.SerializeField] private BalloonTransitionBase balloonTransition;    // 0x20
        [UnityEngine.SerializeField] private BalloonLayerExtension balloonLayerExtension; // 0x28
        [UnityEngine.SerializeField] private bool openOnStart;                           // 0x30
        [UnityEngine.SerializeField] private bool destroyOnClose;                        // 0x31
        [UnityEngine.SerializeField] protected DelegatableList onBeginOpen;              // 0x38
        [UnityEngine.SerializeField] protected DelegatableList onCompleteOpen;           // 0x40
        [UnityEngine.SerializeField] protected DelegatableList onBeginClose;             // 0x48
        [UnityEngine.SerializeField] protected DelegatableList onCompleteClose;          // 0x50
        protected bool IsWorkingOpen;                       // 0x58
        protected bool IsWorkingClose;                      // 0x59

        // RVA: 0x22AAF54
        protected virtual BalloonModel BalloonModel => balloonModel;

        // RVA: 0x22AAF5C
        protected virtual BalloonTransitionBase BalloonTransition
        {
            get
            {
                if (balloonTransition == null)
                {
                    balloonTransition = GetComponent<BalloonTransitionBase>();
                    if (balloonTransition != null) balloonTransition.SetHandler(this);
                }
                return balloonTransition;
            }
        }

        // RVA: 0x22AB04C
        protected virtual BalloonLayerExtension BalloonLayerExtension
        {
            get
            {
                if (balloonLayerExtension == null)
                {
                    balloonLayerExtension = GetComponent<BalloonLayerExtension>();
                    if (balloonLayerExtension != null) balloonLayerExtension.SetHandler(this);
                }
                return balloonLayerExtension;
            }
        }

        // RVA: 0x22AB140 / 0x22AB170
        public virtual BalloonLayoutCalculator BalloonLayoutCalculator
        {
            get => balloonModel.Calculator;
            set => balloonModel.Calculator = value;
        }

        // RVA: 0x22AB1B4 / 0x22AB1E0
        public virtual BalloonLayer BalloonLayer
        {
            get => balloonLayerExtension.BalloonLayer;
            set => balloonLayerExtension.BalloonLayer = value;
        }

        // RVA: 0x22AB220 / 0x22AB24C
        public virtual bool UseInputBlocker
        {
            get => balloonLayerExtension.UseInputBlocker;
            set => balloonLayerExtension.UseInputBlocker = value;
        }

        // RVA: 0x22AB28C / 0x22AB2BC
        public virtual bool CloseOnClickInputBlocker
        {
            get => balloonLayerExtension.CloseOnClickInputBlocker;
            set => balloonLayerExtension.CloseOnClickInputBlocker = value;
        }

        // RVA: 0x22AB300 / 0x22AB330
        public virtual RectTransform AutoLayoutArea
        {
            get => balloonModel.AutoLayoutArea;
            set => balloonModel.AutoLayoutArea = value;
        }

        // RVA: 0x22AB374 / 0x22AB3A4
        public virtual BalloonLayout BalloonLayout
        {
            get => balloonModel.BalloonLayout;
            set => balloonModel.BalloonLayout = value;
        }

        // RVA: 0x22AB3E8 / 0x22AB418
        public virtual float BalloonLayoutPositionRate
        {
            get => balloonModel.BalloonLayoutPositionRate;
            set => balloonModel.BalloonLayoutPositionRate = value;
        }

        // RVA: 0x22AB458 / 0x22AB488
        public virtual float Spacing
        {
            get => balloonModel.Spacing;
            set => balloonModel.Spacing = value;
        }

        // RVA: 0x22AB4C8 / 0x22AB4F8
        public virtual Vector2 BasePosition
        {
            get => balloonModel.BasePosition;
            set => balloonModel.BasePosition = value;
        }

        // RVA: 0x22AB540 / 0x22AB568
        public virtual RectTransform BasePositionRectTransform
        {
            get => balloonModel.BasePositionRectTransform;
            set => balloonModel.BasePositionRectTransform = value;
        }

        // RVA: 0x22AB5F0 / 0x22AB5F8
        public virtual bool DestroyOnClose { get => destroyOnClose; set => destroyOnClose = value; }

        // RVA: 0x22AB604
        public DelegatableList OnBeginOpenDelegates => onBeginOpen;
        // RVA: 0x22AB60C
        public DelegatableList OnCompleteOpenDelegates => onCompleteOpen;
        // RVA: 0x22AB614
        public DelegatableList OnBeginCloseDelegates => onBeginClose;
        // RVA: 0x22AB61C
        public DelegatableList OnCompleteCloseDelegates => onCompleteClose;

        // RVA: 0x22AB624
        protected virtual void OpenTransition()
        {
            if (balloonTransition != null) balloonTransition.OpenTransition();
        }

        // RVA: 0x22AB6F4
        protected virtual void CloseTransition()
        {
            if (balloonTransition != null) balloonTransition.CloseTransition();
        }

        // RVA: 0x22AB7C4
        protected virtual void OpenLayer()
        {
            if (balloonLayerExtension != null) balloonLayerExtension.OpenBalloonLayer();
        }

        // RVA: 0x22AB880
        protected virtual void CloseLayer()
        {
            if (balloonLayerExtension != null) balloonLayerExtension.CloseBalloonLayer();
        }

        // RVA: 0x22AB93C
        public virtual void SetBalloonContent(RectTransform balloonContent, bool isRelayout = true)
        {
            balloonModel.BalloonContent = balloonContent;
            if (isRelayout) UpdateLayout();
        }

        // RVA: 0x22AB9B8
        public virtual void UpdateLayout() => balloonModel.UpdateContentPosition();

        // RVA: 0x22AB9E8
        public virtual void Open()
        {
            if (IsWorkingOpen) return;
            IsWorkingOpen = true;
            OpenLayer();
            UpdateLayout();
            OpenTransition();
        }

        // RVA: 0x22ABA4C
        public virtual void Close()
        {
            if (IsWorkingClose) return;
            IsWorkingClose = true;
            CloseTransition();
        }

        // RVA: 0x22ABA70
        public virtual void OnBeginOpen()
        {
            if (!IsWorkingOpen) return;
            if (onBeginOpen.Count < 1) return;
            onBeginOpen.Execute(this);
        }

        // RVA: 0x22ABAF8
        public virtual void OnCompleteOpen()
        {
            if (!IsWorkingOpen) return;
            IsWorkingOpen = false;
            if (onCompleteOpen.Count < 1) return;
            onCompleteOpen.Execute(this);
        }

        // RVA: 0x22ABB84
        public virtual void OnBeginClose()
        {
            if (!IsWorkingClose) return;
            if (onBeginClose.Count < 1) return;
            onBeginClose.Execute(this);
        }

        // RVA: 0x22ABC0C
        public virtual void OnCompleteClose()
        {
            if (!IsWorkingClose) return;
            IsWorkingClose = false;
            if (onCompleteClose.Count >= 1) onCompleteClose.Execute(this);
            if (destroyOnClose) Destroy(gameObject);
        }

        // RVA: 0x22ABD04
        public virtual void AddBeginOpenEvent(EventDelegate<Balloon>.Callback callback)
            => onBeginOpen.Add(new BalloonDelegate(callback));

        // RVA: 0x22ABDE4
        public virtual void AddCompleteOpenEvent(EventDelegate<Balloon>.Callback callback)
            => onCompleteOpen.Add(new BalloonDelegate(callback));

        // RVA: 0x22ABE64
        public virtual void AddBeginCloseEvent(EventDelegate<Balloon>.Callback callback)
            => onBeginClose.Add(new BalloonDelegate(callback));

        // RVA: 0x22ABEE4
        public virtual void AddCompleteCloseEvent(EventDelegate<Balloon>.Callback callback)
            => onCompleteClose.Add(new BalloonDelegate(callback));

        // RVA: 0x22ABF64
        protected virtual void Start()
        {
            if (openOnStart) Open();
        }

        // RVA: 0x22ABF80
        public Balloon()
        {
            balloonModel = new BalloonModel();
            onBeginOpen = new DelegatableList();
            onCompleteOpen = new DelegatableList();
            onBeginClose = new DelegatableList();
            onCompleteClose = new DelegatableList();
        }

        public class BalloonDelegate : EventDelegate<Balloon>
        {
            // RVA: 0x22ABD84
            public BalloonDelegate(EventDelegate<Balloon>.Callback callback) : base(callback) { }
        }
    }
}
