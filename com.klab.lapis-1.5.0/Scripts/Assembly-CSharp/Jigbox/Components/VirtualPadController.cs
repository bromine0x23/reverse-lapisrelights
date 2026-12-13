using System;
using System.Collections.Generic;
using Jigbox.Delegatable;
using Jigbox.Gesture;
using Jigbox.UIControl;
using Jigbox.VirtualPad;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public class VirtualPadController : SinglePointerGestureUmpire<VirtualPadEventType, VirtualPadData, VirtualPadEventHandler>
    {
        public class VirtualPadDelegate : EventDelegate<VirtualPadData>
        {
            // RVA: 0x1CA85A4
            public VirtualPadDelegate(EventDelegate.Callback<VirtualPadData> eventDelegate)
                : base(eventDelegate) { }
        }

        protected static readonly float DefaultDeadZone; // 0x0

        protected VirtualPadView view;                                 // 0x38
        protected float deadZone;                                      // 0x40
        protected bool freezeHorizontal;                               // 0x44
        protected bool freezeVertical;                                 // 0x45
        protected List<VirtualPadUpdateReceiver> receivers;            // 0x48
        private VirtualPadActivateExtensionBase virtualPadActivateExtension; // 0x50
        protected Action<PointerEventData> pressRequestCache;          // 0x58

        // RVA: 0x1CA7980 / 0x1CA7988
        public override bool UseScreenPosition { get => false; set { } }

        // RVA: 0x1CA798C / 0x1CA7994
        public float DeadZone
        {
            get => deadZone;
            set => deadZone = Mathf.Clamp01(value);
        }

        // RVA: 0x1CA7A10 / 0x1CA7A18
        public bool FreezeHorizontal { get => freezeHorizontal; set => freezeHorizontal = value; }
        // RVA: 0x1CA7A24 / 0x1CA7A2C
        public bool FreezeVertical { get => freezeVertical; set => freezeVertical = value; }

        // RVA: 0x1CA7A38
        public Vector2 Axis => data.Axis;

        // RVA: 0x1CA7A54 / 0x1CA7A5C
        public VirtualPadActivateExtensionBase VirtualPadActivateExtension
        {
            get => virtualPadActivateExtension;
            set
            {
                virtualPadActivateExtension = value;
                InitializeActivateExtension();
            }
        }

        // RVA: 0x1CA7A70
        // [推断] 激活流程按 IDA 调用序列还原
        public override void OnPress(PointerEventData pressedPointer,
            HashSet<PointerEventData> pressedPointers)
        {
            if (pressedPointer == null) return;
            if (!ValidatePositionOnView(pressedPointer)) return;
            if (!ValidatePress(pressedPointer)) return;

            data.EventCamera = pressedPointer.pressEventCamera;
            var rect = transform as RectTransform;
            data.EventTarget = rect;
            data.Axis = Vector2.zero;
            data.AxisDelta = Vector2.zero;
            data.AngleDelta = 0f;

            virtualPadActivateExtension?.Activate(pressedPointer);

            Vector2 position = GetViewPosition(pressedPointer);
            data.BeginPosition = position;
            data.Position = position;
            data.IsEnabled = true;
            view?.Activate(position);
            Dispatch(VirtualPadEventType.OnActivate);
        }

        // RVA: 0x1CA7F14
        public override void OnRelease(PointerEventData releasedPointer,
            HashSet<PointerEventData> pressedPointers)
        {
            if (!ValidateRelease(releasedPointer)) return;

            Dispatch(VirtualPadEventType.OnDeactivate);
            virtualPadActivateExtension?.Deactivate();
        }

        // RVA: 0x1CA7FCC
        // [推断] 轴值、死区、冻结与角度计算按调用序列还原
        public override void OnUpdate(HashSet<PointerEventData> pressedPointers)
        {
            var pointer = GetCurrentPointer(pressedPointers);
            if (pointer == null) return;

            virtualPadActivateExtension?.OnUpdate();
            if (!data.IsEnabled) return;

            Vector2 position = GetViewPosition(pointer);
            data.AxisDelta = position - data.Position;
            data.Position = position;

            float range = Mathf.Max(view != null ? view.RangeOfMotion : 0f, 1f);
            Vector2 axis = data.AxisDelta / range;
            axis.x = freezeHorizontal ? 0f : Mathf.Clamp(axis.x, -1f, 1f);
            axis.y = freezeVertical ? 0f : Mathf.Clamp(axis.y, -1f, 1f);
            if (axis.magnitude < deadZone) axis = Vector2.zero;
            data.Axis = axis;
            data.AngleDelta = VectorAngleUtils.GetAngle(data.AxisDelta, Vector2.zero);

            if (axis != Vector2.zero) Dispatch(VirtualPadEventType.OnAxisChanged);
            Dispatch(VirtualPadEventType.OnUpdate);
        }

        // RVA: 0x1CA8404
        public override void OnAutoUnlock()
        {
            if (currentPointerId != DisablePointeId)
            {
                Dispatch(VirtualPadEventType.OnDeactivate);
                virtualPadActivateExtension?.Deactivate();
            }
            base.OnAutoUnlock();
        }

        // RVA: 0x1CA84D8
        public override bool AddEvent(VirtualPadEventType type,
            EventDelegate.Callback<VirtualPadData> callback)
        {
            var delegatable = new DelegatableObject();
            delegatable.SetEvent(new VirtualPadDelegate(callback));
            AddEvent(type, delegatable);
            return true;
        }

        // RVA: 0x1CA7C7C
        // [推断] 视口命中检测按 IDA 调用序列还原
        protected bool ValidatePositionOnView(PointerEventData eventData)
        {
            if (eventData == null) return false;
            if (view == null) return false;

            var viewRect = view.RectTransform;
            if (viewRect == null) return false;

            if (eventData.pressEventCamera != null &&
                !RectTransformUtility.RectangleContainsScreenPoint(
                    viewRect, eventData.position, eventData.pressEventCamera))
            {
                return false;
            }

            Bounds bounds = RectTransformUtils.GetBounds(viewRect);
            Vector3 point = eventData.position;
            return point.x >= bounds.min.x && point.x <= bounds.max.x &&
                   point.y >= bounds.min.y && point.y <= bounds.max.y;
        }

        // RVA: 0x1CA7E24
        // [推断] 将屏幕点转换到视图父级局部坐标
        protected Vector2 GetViewPosition(PointerEventData eventData)
        {
            if (view == null || eventData == null) return Vector2.zero;

            var viewRect = view.RectTransform;
            var parent = viewRect.parent as RectTransform;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parent, eventData.position, eventData.pressEventCamera, out var localPoint);
            return localPoint;
        }

        // RVA: 0x1CA8940
        protected override VirtualPadEventHandler CreateHandler(VirtualPadEventType type)
            => new VirtualPadEventHandler(type);

        // RVA: 0x1CA89A4
        protected virtual void ResetPerformData() => virtualPadActivateExtension?.Deactivate();

        // RVA: 0x1CA8A48
        protected virtual void SetPressRequestCache()
        {
            if (pressRequestCache != null) return;
            pressRequestCache = OnPressRequest;
        }

        // RVA: 0x1CA8AC8
        protected virtual void InitializeActivateExtension()
        {
            if (virtualPadActivateExtension != null)
                virtualPadActivateExtension.Initialize(data, pressRequestCache);
        }

        // RVA: 0x1CA8B7C
        // [推断] 监听器注册按 IDA 调用序列还原
        protected virtual void Awake()
        {
            data = new VirtualPadData();
            view = GetComponent<VirtualPadView>();

            if (receivers != null)
            {
                foreach (var receiver in receivers)
                {
                    if (receiver == null) continue;
                    AddEvent(VirtualPadEventType.OnActivate,
                        data2 => receiver.OnActivate(data2));
                    AddEvent(VirtualPadEventType.OnAxisChanged,
                        data2 => receiver.OnAxisChanged(data2));
                    AddEvent(VirtualPadEventType.OnUpdate,
                        data2 => receiver.OnUpdate(data2));
                    AddEvent(VirtualPadEventType.OnDeactivate,
                        data2 => receiver.OnDeactivate(data2));
                }
            }
        }

        // RVA: 0x1CA8E48
        public VirtualPadController()
        {
            deadZone = DefaultDeadZone;
            receivers = new List<VirtualPadUpdateReceiver>();
        }

        // RVA: 0x1CA8EF0
        static VirtualPadController()
        {
            DefaultDeadZone = 0.1f;
        }

        // RVA: 0x1CA8F48
        private void OnPressRequest(PointerEventData pointerEventData)
        {
            if (data == null) return;
            data.BeginPosition = pointerEventData.position;
            data.Position = pointerEventData.position;
            view?.Activate(GetViewPosition(pointerEventData));
            Dispatch(VirtualPadEventType.OnActivate);
        }
    }
}
