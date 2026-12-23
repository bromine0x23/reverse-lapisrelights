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
            public VirtualPadDelegate(EventDelegate<VirtualPadData>.Callback eventDelegate)
                : base(eventDelegate) { }
        }

        protected static readonly float DefaultDeadZone; // 0x0

        [HideInInspector, SerializeField] protected VirtualPadView view; // 0x38
        [HideInInspector, SerializeField] protected float deadZone;     // 0x40
        [HideInInspector, SerializeField] protected bool freezeHorizontal; // 0x44
        [HideInInspector, SerializeField] protected bool freezeVertical; // 0x45
        [HideInInspector, SerializeField] protected List<VirtualPadUpdateReceiver> receivers; // 0x48
        [SerializeField]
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
        public override void OnPress(PointerEventData pressedPointer,
            HashSet<PointerEventData> pressedPointers)
        {
            if (!ValidatePositionOnView(pressedPointer)) return;
            if (!ValidatePress(pressedPointer)) return;

            data.EventCamera = pressedPointer.pressEventCamera;
            data.EventTarget = transform as RectTransform;
            data.Axis = Vector2.zero;
            data.AxisDelta = Vector2.zero;
            data.AngleDelta = 0f;

            if (virtualPadActivateExtension != null)
            {
                virtualPadActivateExtension.Activate(pressedPointer);
                return;
            }

            data.BeginPosition = GetPosition(pressedPointer);
            data.Position = data.BeginPosition;
            data.IsEnabled = true;
            view.Activate(GetViewPosition(pressedPointer));
            Dispatch(VirtualPadEventType.OnActivate);
        }

        // RVA: 0x1CA7F14
        public override void OnRelease(PointerEventData releasedPointer,
            HashSet<PointerEventData> pressedPointers)
        {
            if (!ValidateRelease(releasedPointer)) return;

            ResetPerformData();
            view.Diactivate();
            Dispatch(VirtualPadEventType.OnDeactivate);
        }

        // RVA: 0x1CA7FCC
        public override void OnUpdate(HashSet<PointerEventData> pressedPointers)
        {
            var pointer = GetCurrentPointer(pressedPointers);
            if (pointer == null) return;

            if (virtualPadActivateExtension != null && !data.IsEnabled)
                virtualPadActivateExtension.OnUpdate();
            if (!data.IsEnabled) return;

            Vector2 previousPosition = data.Position;
            Vector2 previousDirection = data.Direction;
            Vector2 position = GetPosition(pointer);
            data.Position = position;
            Vector2 direction = data.Direction;
            if (position.x != previousPosition.x || position.y != previousPosition.y)
            {
                float distance = (position - data.BeginPosition).magnitude;
                float range = view.RangeOfMotion;
                float ratio = distance / range;
                float strength = Mathf.Clamp(ratio - deadZone, 0f, 1f);
                float angle = data.Angle;
                float travel = Mathf.Clamp(ratio, 0f, 1f);
                Vector2 handle = Vector2.zero;
                Vector2 previousAxis = data.Axis;
                Vector2 axis = Vector2.zero;
                if (!freezeHorizontal)
                {
                    handle.x = -(range * Mathf.Sin(angle)) * travel;
                    axis.x = direction.x * strength;
                }
                if (!freezeVertical)
                {
                    handle.y = range * Mathf.Cos(angle) * travel;
                    axis.y = direction.y * strength;
                }

                data.Axis = axis;
                data.AxisDelta = axis - previousAxis;
                data.AngleDelta = VectorAngleUtils.GetAngle(previousDirection, direction);
                view.UpdateHandle(handle);
                if (data.AxisDelta.x != 0f || data.AxisDelta.y != 0f)
                    Dispatch(VirtualPadEventType.OnAxisChanged);
            }
            Dispatch(VirtualPadEventType.OnUpdate);
        }

        // RVA: 0x1CA8404
        public override void OnAutoUnlock()
        {
            if (currentPointerId != DisablePointeId)
            {
                ResetPerformData();
                Dispatch(VirtualPadEventType.OnDeactivate);
                view.Diactivate();
            }
            base.OnAutoUnlock();
        }

        // RVA: 0x1CA84D8
        public override bool AddEvent(VirtualPadEventType type,
            EventDelegate<VirtualPadData>.Callback callback)
        {
            var delegatable = new DelegatableObject();
            delegatable.SetEvent(new VirtualPadDelegate(callback));
            AddEvent(type, delegatable);
            return true;
        }

        // RVA: 0x1CA7C7C
        protected bool ValidatePositionOnView(PointerEventData eventData)
        {
            if (eventData.pressEventCamera != null)
                return RectTransformUtility.RectangleContainsScreenPoint(
                    view.ValidRect, eventData.position, eventData.pressEventCamera);

            Bounds bounds = RectTransformUtils.GetBounds(view.ValidRect);
            Vector2 point = eventData.position;
            return point.x >= bounds.min.x && point.x <= bounds.max.x &&
                   point.y >= bounds.min.y && point.y <= bounds.max.y;
        }

        // RVA: 0x1CA7E24
        protected Vector2 GetViewPosition(PointerEventData eventData)
        {
            var parent = view.RectTransform.parent as RectTransform;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parent, eventData.position, data.EventCamera, out var localPoint);
            return localPoint;
        }

        // RVA: 0x1CA8940
        protected override VirtualPadEventHandler CreateHandler(VirtualPadEventType type)
            => new VirtualPadEventHandler(type);

        // RVA: 0x1CA89A4
        protected virtual void ResetPerformData()
        {
            if (virtualPadActivateExtension != null)
                virtualPadActivateExtension.Deactivate();
            else
                data.IsEnabled = false;
        }

        // RVA: 0x1CA8A48
        protected virtual void SetPressRequestCache()
        {
            if (pressRequestCache != null) return;
            // RVA: 0x1CA8F48 (<SetPressRequestCache>b__35_0)
            pressRequestCache = pointerEventData =>
            {
                data.BeginPosition = GetPosition(pointerEventData);
                data.Position = data.BeginPosition;
                view.Activate(GetViewPosition(pointerEventData));
                Dispatch(VirtualPadEventType.OnActivate);
            };
        }

        // RVA: 0x1CA8AC8
        protected virtual void InitializeActivateExtension()
        {
            if (virtualPadActivateExtension == null) return;
            SetPressRequestCache();
            virtualPadActivateExtension.Initialize(data, pressRequestCache);
        }

        // RVA: 0x1CA8B7C
        protected virtual void Awake()
        {
            if (view == null) isEnable = false;
            useScreenPosition = false;
            data = new VirtualPadData();
            InitializeActivateExtension();

            foreach (var receiver in receivers)
            {
                if (receiver != null)
                {
                    AddEvent(VirtualPadEventType.OnActivate, receiver.OnActivate);
                    AddEvent(VirtualPadEventType.OnAxisChanged, receiver.OnAxisChanged);
                    AddEvent(VirtualPadEventType.OnUpdate, receiver.OnUpdate);
                    AddEvent(VirtualPadEventType.OnDeactivate, receiver.OnDeactivate);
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

    }
}
