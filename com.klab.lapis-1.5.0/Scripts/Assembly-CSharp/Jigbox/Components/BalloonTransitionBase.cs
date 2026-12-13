using Jigbox.Tween;
using UnityEngine;

namespace Jigbox.Components
{
    public abstract class BalloonTransitionBase : MonoBehaviour
    {
        protected IBalloonTransitionHandler Handler; // 0x18

        // RVA: 0x22AF330
        protected virtual void NoticeOnBeginOpen()
        {
            if (Handler != null) Handler.OnBeginOpen();
        }

        // RVA: 0x22AF3E8
        protected virtual void NoticeOnCompleteOpen()
        {
            if (Handler != null) Handler.OnCompleteOpen();
        }

        // RVA: 0x22AF4A4
        protected virtual void NoticeOnBeginClose()
        {
            if (Handler != null) Handler.OnBeginClose();
        }

        // RVA: 0x22AF560
        protected virtual void NoticeOnCompleteClose()
        {
            if (Handler != null) Handler.OnCompleteClose();
        }

        // RVA: 0x22AF61C
        public virtual void SetHandler(IBalloonTransitionHandler handler)
        {
            if (Handler == null) Handler = handler;
        }

        public abstract void OpenTransition();
        public abstract void CloseTransition();

        // RVA: 0x22AF630
        protected BalloonTransitionBase() { }
    }
}
