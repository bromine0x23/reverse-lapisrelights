using UnityEngine;

namespace Jigbox.Components
{
    public class BalloonLayer : MonoBehaviour
    {
        [UnityEngine.SerializeField] private bool destroyOnClose;                              // 0x18
        [UnityEngine.SerializeField] private GameObject inputBlocker;                          // 0x20
        private IBalloonLayerProperty balloonLayerProperty;       // 0x28

        // RVA: 0x22AE058 / 0x22AE060
        public virtual bool DestroyOnClose { get => destroyOnClose; set => destroyOnClose = value; }
        // RVA: 0x22AE06C
        protected virtual GameObject InputBlocker => inputBlocker;
        // RVA: 0x22AE074
        protected virtual IBalloonLayerProperty BalloonLayerProperty => balloonLayerProperty;

        // RVA: 0x22AE07C
        protected virtual void SetActiveInputBlocker()
        {
            if (balloonLayerProperty.UseInputBlocker && InputBlocker != null)
                InputBlocker.SetActive(true);
            else if (InputBlocker != null)
                InputBlocker.SetActive(false);
        }

        // RVA: 0x22AE214
        protected virtual void SetSibling()
        {
            BalloonLayerProperty.BalloonRectTransform.SetParent(transform, true);
            BalloonLayerProperty.BalloonRectTransform.SetAsLastSibling();
        }

        // RVA: 0x22AE388
        public virtual void SetProperty(IBalloonLayerProperty balloonLayerProperty)
            => this.balloonLayerProperty = balloonLayerProperty;

        // RVA: 0x22AE390
        public virtual void OpenLayer()
        {
            gameObject.SetActive(true);
            SetActiveInputBlocker();
            SetSibling();
        }

        // RVA: 0x22AE3E4
        public virtual void CloseLayer()
        {
            gameObject.SetActive(false);
            if (DestroyOnClose)
            {
                Destroy(gameObject);
                return;
            }
            balloonLayerProperty = null;
            InputBlocker.SetActive(false);
        }

        // RVA: 0x22AE4C0
        protected virtual void OnClickBlocker()
        {
            if (balloonLayerProperty.CloseOnClickInputBlocker)
                balloonLayerProperty.NoticeOnClose();
        }

        // RVA: 0x22AE5FC
        protected virtual void Awake()
        {
            if (InputBlocker != null) InputBlocker.SetActive(false);
        }

        // RVA: 0x22AE6B4
        public BalloonLayer() { }
    }
}
