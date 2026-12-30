using UnityEngine;

namespace Jigbox.Components
{
    public class BalloonLayerExtension : MonoBehaviour, IBalloonLayerProperty
    {
        [UnityEngine.SerializeField] private BalloonLayer balloonLayer;                  // 0x18
        [UnityEngine.SerializeField] private bool useInputBlocker;                       // 0x20
        [UnityEngine.SerializeField] private bool closeOnClickInputBlocker;              // 0x21
        protected IBalloonLayerHandler Handler;             // 0x28

        // RVA: 0x22AE6BC
        public virtual RectTransform BalloonRectTransform => transform as RectTransform;

        // RVA: 0x22AE724 / 0x22AE72C
        public virtual BalloonLayer BalloonLayer { get => balloonLayer; set => balloonLayer = value; }
        // RVA: 0x22AE734 / 0x22AE73C
        public virtual bool UseInputBlocker { get => useInputBlocker; set => useInputBlocker = value; }
        // RVA: 0x22AE748 / 0x22AE750
        public virtual bool CloseOnClickInputBlocker
        {
            get => closeOnClickInputBlocker;
            set => closeOnClickInputBlocker = value;
        }

        // RVA: 0x22AE75C
        public virtual void SetHandler(IBalloonLayerHandler handler)
        {
            if (Handler == null) Handler = handler;
        }

        // RVA: 0x22AE770
        public virtual void OpenBalloonLayer()
        {
            if (ReferenceEquals(balloonLayer, null)) return;
            balloonLayer.SetProperty(this);
            balloonLayer.OpenLayer();
        }

        // RVA: 0x22AE84C
        public virtual void CloseBalloonLayer()
        {
            if (ReferenceEquals(balloonLayer, null)) return;
            balloonLayer.CloseLayer();
        }

        // RVA: 0x22AE904
        public virtual void NoticeOnClose()
        {
            if (Handler != null) Handler.Close();
        }

        // RVA: 0x22AE9B4
        public BalloonLayerExtension() { }
    }
}
