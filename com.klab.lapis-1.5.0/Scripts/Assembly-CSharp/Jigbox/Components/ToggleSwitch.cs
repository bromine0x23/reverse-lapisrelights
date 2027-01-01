using Jigbox.UIControl;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public class ToggleSwitch : BasicToggle
    {
        protected static readonly float FlickPermissionTime; // 0x0

        [SerializeField] protected ToggleSwitchTransitionBase transition; // 0x38
        [SerializeField] protected BasicButton button;                    // 0x40
        protected RectTransform rectTransform;           // 0x48
        protected bool isDragged;                                         // 0x50
        protected bool inputPointStatus;                                  // 0x51
        protected Vector3 beginDragPoint;                                 // 0x54
        protected float beginDragTime;                                    // 0x60

        // RVA: 0x1925A10
        protected virtual bool IsEnable => transition != null;

        // RVA: 0x1925A80
        protected override void OnClick()
        {
            if (!IsEnable) return;
            if (isDragged) return;
            base.OnClick();
        }

        // RVA: 0x1925ACC
        protected override void OnUpdateIsOn()
        {
            if (!IsEnable) return;
            transition.Switch();
        }

        // RVA: 0x1925B1C
        protected virtual void OnBeginDrag(PointerEventData eventData)
        {
            if (!IsEnable) return;
            isDragged = true;
            inputPointStatus = InputPointToToggleStatus(eventData);
            beginDragPoint = eventData.position;
            beginDragTime = Time.realtimeSinceStartup;
        }

        // RVA: 0x1925C00
        protected virtual void OnDrag(PointerEventData eventData)
        {
            if (!IsEnable) return;

            bool status = InputPointToToggleStatus(eventData);
            if (status == inputPointStatus) return;
            inputPointStatus = status;
            IsOn = status;
        }

        // RVA: 0x1925C84
        protected virtual void OnEndDrag(PointerEventData eventData)
        {
            if (!IsEnable) return;

            isDragged = false;
            if (Time.realtimeSinceStartup - beginDragTime > FlickPermissionTime) return;

            Vector3 direction = Vector3.Normalize((Vector3)eventData.position - beginDragPoint);
            Vector3 axis = Vector3.Normalize(transition.PositionOn - transition.PositionOff);
            IsOn = Vector3.Dot(direction, axis) >= 0f;
        }

        // RVA: 0x1925E60
        protected virtual bool InputPointToToggleStatus(PointerEventData eventData)
        {
            Vector3 point = PointerEventDataUtils.GetWorldPoint(eventData);
            float on = Vector3.SqrMagnitude(point - transition.PositionOnWorld);
            float off = Vector3.SqrMagnitude(point - transition.PositionOffWorld);
            return on <= off;
        }

        // RVA: 0x1925F7C
        protected virtual void RegisterEvents()
        {
            button.AddEvent(InputEventType.OnClick, OnClick);
            button.AddEvent(InputEventType.OnBeginDrag, OnBeginDrag);
            button.AddEvent(InputEventType.OnDrag, OnDrag);
            button.AddEvent(InputEventType.OnEndDrag, OnEndDrag);
        }

        // RVA: 0x19260D8
        protected override void Awake()
        {
            base.Awake();
            rectTransform = transform as RectTransform;
            if (transition == null) transition = GetComponent<ToggleSwitchTransitionBase>();
            if (transition == null) return;
            transition.Init(IsOn);
            RegisterEvents();
        }

        // RVA: 0x1926238
        public ToggleSwitch()
        {
            beginDragPoint = Vector3.zero;
        }

        // RVA: 0x19262B0
        static ToggleSwitch()
        {
            FlickPermissionTime = 0.3f;
        }
    }
}
