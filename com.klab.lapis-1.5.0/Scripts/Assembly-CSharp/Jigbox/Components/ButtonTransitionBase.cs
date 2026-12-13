using UnityEngine;

namespace Jigbox.Components
{
    [DisallowMultipleComponent]
    public abstract class ButtonTransitionBase : MonoBehaviour, IButtonExtendComponent
    {
        // RVA: 0x1E0FCA0
        public void NoticeEvent(InputEventType type)
        {
            switch (type)
            {
                case InputEventType.OnPress: OnPress(); break;
                case InputEventType.OnRelease: OnRelease(); break;
                case InputEventType.OnClick: OnClick(); break;
                case InputEventType.OnLongPress: OnLongPress(); break;
                case InputEventType.OnKeyRepeat: OnKeyRepeat(); break;
                case InputEventType.OnInitDrag: OnInitDrag(); break;
                case InputEventType.OnBeginDrag: OnBeginDrag(); break;
                case InputEventType.OnDrag: OnDrag(); break;
                case InputEventType.OnEndDrag: OnEndDrag(); break;
                case InputEventType.OnDrop: OnDrop(); break;
                case InputEventType.OnSelect: OnSelect(); break;
                case InputEventType.OnDeselect: OnDeselect(); break;
                case InputEventType.OnUpdateSelected: OnUpdateSelected(); break;
            }
        }

        // RVA: 0x1E0FD7C
        protected virtual void OnPress() { }
        // RVA: 0x1E0FD80
        protected virtual void OnRelease() { }
        // RVA: 0x1E0FD84
        protected virtual void OnClick() { }
        // RVA: 0x1E0FD88
        protected virtual void OnLongPress() { }
        // RVA: 0x1E0FD8C
        protected virtual void OnKeyRepeat() { }
        // RVA: 0x1E0FD90
        protected virtual void OnInitDrag() { }
        // RVA: 0x1E0FD94
        protected virtual void OnBeginDrag() { }
        // RVA: 0x1E0FD98
        protected virtual void OnDrag() { }
        // RVA: 0x1E0FD9C
        protected virtual void OnEndDrag() { }
        // RVA: 0x1E0FDA0
        protected virtual void OnDrop() { }
        // RVA: 0x1E0FDA4
        protected virtual void OnSelect() { }
        // RVA: 0x1E0FDA8
        protected virtual void OnDeselect() { }
        // RVA: 0x1E0FDAC
        protected virtual void OnUpdateSelected() { }

        // RVA: 0x1E0FDB0
        protected virtual void OnDisable() => StopTransition();

        public abstract void NoticeAutoUnlock();
        protected abstract void StopTransition();

        // RVA: 0x1E0FDBC
        protected ButtonTransitionBase() { }
    }
}
