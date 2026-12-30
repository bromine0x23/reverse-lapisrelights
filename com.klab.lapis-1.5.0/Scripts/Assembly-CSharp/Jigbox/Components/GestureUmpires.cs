using System.Collections.Generic;
using Jigbox.Delegatable;
using Jigbox.Gesture;
using Jigbox.UIControl;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public class DragGestureUmpire : SinglePointerGestureUmpire<DragGestureType, DragGestureEventData, DragGestureEventHandler>
    {
        public class DragGestureDelegate : EventDelegate<DragGestureEventData>
        {
            // RVA: 0x1E14530
            public DragGestureDelegate(EventDelegate<DragGestureEventData>.Callback callback)
                : base(callback) { }
        }

        protected bool isMoved; // 0x34

        // RVA: 0x1E14010
        public override void OnPress(PointerEventData pressedPointer, HashSet<PointerEventData> pressedPointers)
        {
            if (!ValidatePress(pressedPointer)) return;

            data.EventCamera = pressedPointer.pressEventCamera;
            data.EventTarget = transform as RectTransform;
            Vector2 position = GetPosition(pressedPointer);
            data.BeginPosition = position;
            data.Position = position;
            data.Movement = Vector2.zero;
            isMoved = false;
        }

        // RVA: 0x1E1413C
        public override void OnRelease(PointerEventData releasedPointer, HashSet<PointerEventData> pressedPointers)
        {
            if (!ValidateRelease(releasedPointer)) return;
            Dispatch(DragGestureType.EndDrag);
        }

        // RVA: 0x1E141C8
        public override void OnUpdate(HashSet<PointerEventData> pressedPointers)
        {
            var pointer = GetCurrentPointer(pressedPointers);
            if (pointer == null) return;

            Vector2 position = GetPosition(pointer);
            Vector2 movement = position - data.Position;
            if (movement == Vector2.zero) return;

            data.Position = position;
            data.Movement = movement;

            VectorDirectionUtils.Direction direction = VectorDirectionUtils.GetDirection(movement);
            if (!isMoved)
            {
                isMoved = true;
                Dispatch(DragGestureType.BeginDrag);
            }
            Dispatch(DragGestureType.Drag);
            Dispatch((DragGestureType)((int)direction + 1));
        }

        // RVA: 0x1E143B0
        public override void OnAutoUnlock()
        {
            if (currentPointerId != DisablePointeId)
            {
                Dispatch(DragGestureType.EndDrag);
                base.OnAutoUnlock();
            }
        }

        // RVA: 0x1E14468
        public override bool AddEvent(DragGestureType type, EventDelegate<DragGestureEventData>.Callback callback)
        {
            var delegatable = new DelegatableObject();
            delegatable.SetEvent(new DragGestureDelegate(callback));
            AddEvent(type, delegatable);
            return true;
        }

        // RVA: 0x1E14590
        protected override DragGestureEventHandler CreateHandler(DragGestureType type)
            => new DragGestureEventHandler(type);

        // RVA: 0x1E145F4
        protected virtual void Awake()
        {
            data = new DragGestureEventData();
        }

        // RVA: 0x1E14654
        public DragGestureUmpire() { }
    }

    public class FlickGestureUmpire : SinglePointerGestureUmpire<FlickGestureType, FlickGestureEventData, FlickGestureEventHandler>
    {
        public class FlickGestureDelegate : EventDelegate<FlickGestureEventData>
        {
            // RVA: 0x1E16F04
            public FlickGestureDelegate(EventDelegate<FlickGestureEventData>.Callback callback)
                : base(callback) { }
        }

        protected static readonly float DefaultInvalidMovement;     // 0x0
        protected static readonly float DefaultInvalidAcceleration; // 0x4
        protected static readonly float DefaultFlickPermissiveTime; // 0x8
        protected static int VirtualFrameRate;                      // 0xC

        [UnityEngine.SerializeField] protected float invalidMovement;     // 0x34
        [UnityEngine.SerializeField] protected float invalidAcceleration; // 0x38
        [UnityEngine.SerializeField] protected float flickPermissiveTime; // 0x3C
        protected float moveBeginTime;       // 0x40

        // RVA: 0x1E169A8 / 0x1E169B0
        public float InvalidMovement { get => invalidMovement; set => invalidMovement = value; }
        // RVA: 0x1E169B8 / 0x1E169C0
        public float InvalidAcceleration { get => invalidAcceleration; set => invalidAcceleration = value; }
        // RVA: 0x1E169C8 / 0x1E169D0
        public float FlickPermissiveTime { get => flickPermissiveTime; set => flickPermissiveTime = value; }

        // RVA: 0x1E169D8
        public override void OnPress(PointerEventData pressedPointer, HashSet<PointerEventData> pressedPointers)
        {
            if (!ValidatePress(pressedPointer)) return;

            moveBeginTime = 0f;
            data.EventCamera = pressedPointer.pressEventCamera;
            data.EventTarget = transform as RectTransform;
            Vector2 position = GetPosition(pressedPointer);
            data.BeginPosition = position;
            data.Position = position;
            data.Acceleration = Vector2.zero;
        }

        // RVA: 0x1E16B04
        public override void OnRelease(PointerEventData releasedPointer, HashSet<PointerEventData> pressedPointers)
        {
            if (!ValidateRelease(releasedPointer)) return;

            float elapsed = Time.realtimeSinceStartup - moveBeginTime;
            if (moveBeginTime == 0f || elapsed > flickPermissiveTime) return;

            data.Position = GetPosition(releasedPointer);
            Vector2 acceleration = (data.Position - data.BeginPosition) / (elapsed * VirtualFrameRate);
            data.Acceleration = acceleration;
            if (acceleration.sqrMagnitude < invalidAcceleration * invalidAcceleration) return;

            Dispatch(FlickGestureType.Flick);
            VectorDirectionUtils.Direction direction = VectorDirectionUtils.GetDirection(acceleration);
            Dispatch((FlickGestureType)((int)direction + 1));
        }

        // RVA: 0x1E16D24
        public override void OnUpdate(HashSet<PointerEventData> pressedPointers)
        {
            if (moveBeginTime > 0f) return;

            var pointer = GetCurrentPointer(pressedPointers);
            if (pointer == null) return;

            Vector2 position = GetPosition(pointer);
            Vector2 movement = position - data.Position;
            if (movement.sqrMagnitude < invalidMovement * invalidMovement) return;

            data.Position = position;
            moveBeginTime = Time.realtimeSinceStartup;
        }

        // RVA: 0x1E16E3C
        public override bool AddEvent(FlickGestureType type, EventDelegate<FlickGestureEventData>.Callback callback)
        {
            var delegatable = new DelegatableObject();
            delegatable.SetEvent(new FlickGestureDelegate(callback));
            AddEvent(type, delegatable);
            return true;
        }

        // RVA: 0x1E16F64
        protected override FlickGestureEventHandler CreateHandler(FlickGestureType type)
            => new FlickGestureEventHandler(type);

        // RVA: 0x1E16FC8
        protected virtual void Awake()
        {
            data = new FlickGestureEventData();
        }

        // RVA: 0x1E17028
        public FlickGestureUmpire()
        {
            invalidMovement = DefaultInvalidMovement;
            invalidAcceleration = DefaultInvalidAcceleration;
            flickPermissiveTime = DefaultFlickPermissiveTime;
        }

        // RVA: 0x1E170C0
        static FlickGestureUmpire()
        {
            DefaultInvalidMovement = 1f;
            DefaultInvalidAcceleration = 0.5f;
            DefaultFlickPermissiveTime = 0.3f;
            VirtualFrameRate = 60;
        }
    }

    public class PinchGestureUmpire : DualPointerGestureUmpire<PinchGestureType, PinchGestureEventData, PinchGestureEventHandler>
    {
        public class PinchGestureDelegate : EventDelegate<PinchGestureEventData>
        {
            // RVA: 0x1C15900
            public PinchGestureDelegate(EventDelegate<PinchGestureEventData>.Callback callback)
                : base(callback) { }
        }

        // RVA: 0x1C15480
        public override void OnPress(PointerEventData pressedPointer, HashSet<PointerEventData> pressedPointers)
        {
            if (!ValidatePress(pressedPointer)) return;
            var primary = GetPrimaryPointer(pressedPointers);
            var secondary = GetSecondaryPointer(pressedPointers);
            if (primary != null)
            {
                data.EventCamera = primary.pressEventCamera;
                data.EventTarget = transform as RectTransform;
                data.PrimaryPosition = GetPosition(primary);
            }
            if (secondary != null) data.SecondaryPosition = GetPosition(secondary);
            data.DistanceDelta = Vector2.zero;
        }

        // RVA: 0x1C155F8
        public override void OnRelease(PointerEventData releasedPointer, HashSet<PointerEventData> pressedPointers)
        {
            ValidateRelease(releasedPointer);
        }

        // RVA: 0x1C15658
        public override void OnUpdate(HashSet<PointerEventData> pressedPointers)
        {
            var primary = GetPrimaryPointer(pressedPointers);
            var secondary = GetSecondaryPointer(pressedPointers);
            if (primary == null || secondary == null) return;

            Vector2 before = data.Distance;
            float beforeSqr = before.sqrMagnitude;

            data.PrimaryPosition = GetPosition(primary);
            data.SecondaryPosition = GetPosition(secondary);
            Vector2 after = data.Distance;
            if (after == before) return;

            data.DistanceDelta = after - before;
            data.DistanceSqrMagnitudeDelta = after.sqrMagnitude - beforeSqr;

            Dispatch(PinchGestureType.Pinch);
            Dispatch(after.sqrMagnitude > beforeSqr
                ? PinchGestureType.PinchOut
                : PinchGestureType.PinchIn);
        }

        // RVA: 0x1C15838
        public override bool AddEvent(PinchGestureType type, EventDelegate<PinchGestureEventData>.Callback callback)
        {
            var delegatable = new DelegatableObject();
            delegatable.SetEvent(new PinchGestureDelegate(callback));
            AddEvent(type, delegatable);
            return true;
        }

        // RVA: 0x1C15960
        protected override PinchGestureEventHandler CreateHandler(PinchGestureType type)
            => new PinchGestureEventHandler(type);

        // RVA: 0x1C159C4
        protected virtual void Awake()
        {
            data = new PinchGestureEventData();
        }

        // RVA: 0x1C15A24
        public PinchGestureUmpire() { }
    }

    public class PointingGestureUmpire : SinglePointerGestureUmpire<PointingGestureType, PointingGestureEventData, PointingGestureEventHandler>
    {
        public class PointingGestureDelegate : EventDelegate<PointingGestureEventData>
        {
            // RVA: 0x1C161D0
            public PointingGestureDelegate(EventDelegate<PointingGestureEventData>.Callback callback)
                : base(callback) { }
        }

        protected static readonly float DefaultLongPressTime;            // 0x0
        protected static readonly float DefaultDoubleClickPermissiveTime; // 0x4
        protected static readonly float DefaultTolerance;                // 0x8
        protected static readonly float DefaultDoubleClickTolerance;     // 0xC

        [UnityEngine.SerializeField] protected float longPressTime;            // 0x34
        [UnityEngine.SerializeField] protected float doubleClickPermissiveTime; // 0x38
        [UnityEngine.SerializeField] protected float tolerance;                // 0x3C
        [UnityEngine.SerializeField] protected float doubleClickTolerance;     // 0x40
        protected float pressBeginTime;           // 0x44
        protected List<float> doubleClickBeginTimes;      // 0x48
        protected List<Vector2> doubleClickBeginPositions; // 0x50
        protected bool elapsedLongPressTime;      // 0x58
        protected bool movedOutOfTolerance;       // 0x59

        // RVA: 0x1C15A74 / 0x1C15A7C
        public float LongPressTime { get => longPressTime; set => longPressTime = value; }
        // RVA: 0x1C15A84 / 0x1C15A8C
        public float DounbleClickPermissiveTime
        {
            get => doubleClickPermissiveTime;
            set => doubleClickPermissiveTime = value;
        }
        // RVA: 0x1C15A94 / 0x1C15A9C
        public float Tolerance { get => tolerance; set => tolerance = value; }
        // RVA: 0x1C15AA4 / 0x1C15AAC
        public float DoubleClickTolerance { get => doubleClickTolerance; set => doubleClickTolerance = value; }

        // RVA: 0x1C15AB4
        public override void OnPress(PointerEventData pressedPointer, HashSet<PointerEventData> pressedPointers)
        {
            if (!ValidatePress(pressedPointer)) return;

            pressBeginTime = Time.realtimeSinceStartup;
            doubleClickBeginTimes.Insert(0, pressBeginTime);
            elapsedLongPressTime = false;
            movedOutOfTolerance = false;

            data.EventCamera = pressedPointer.pressEventCamera;
            data.EventTarget = transform as RectTransform;
            data.Position = GetPosition(pressedPointer);
            doubleClickBeginPositions.Insert(0, data.Position);

            Dispatch(PointingGestureType.Press);
        }

        // RVA: 0x1C15C10
        public override void OnRelease(PointerEventData releasedPointer, HashSet<PointerEventData> pressedPointers)
        {
            if (!ValidateRelease(releasedPointer)) return;

            Vector2 begin = data.Position;
            data.Position = GetPosition(releasedPointer);
            Dispatch(PointingGestureType.Release);

            if (!movedOutOfTolerance && IsValidPosition(begin, data.Position, tolerance))
            {
                Dispatch(PointingGestureType.Click);
                if (doubleClickBeginTimes.Count >= 2 &&
                    Time.realtimeSinceStartup - doubleClickBeginTimes[1] <= doubleClickPermissiveTime &&
                    IsValidPosition(doubleClickBeginPositions[1], data.Position, doubleClickTolerance))
                {
                    Dispatch(PointingGestureType.DoubleClick);
                    doubleClickBeginTimes.Clear();
                    doubleClickBeginPositions.Clear();
                }
            }
            else
            {
                doubleClickBeginTimes.Clear();
                doubleClickBeginPositions.Clear();
            }

            if (doubleClickBeginTimes.Count >= 2)
                doubleClickBeginTimes.RemoveAt(doubleClickBeginTimes.Count - 1);
            if (doubleClickBeginPositions.Count >= 2)
                doubleClickBeginPositions.RemoveAt(doubleClickBeginPositions.Count - 1);
        }

        // RVA: 0x1C15F04
        public override void OnUpdate(HashSet<PointerEventData> pressedPointers)
        {
            if (elapsedLongPressTime && movedOutOfTolerance) return;

            var pointer = GetCurrentPointer(pressedPointers);
            if (pointer == null) return;

            Vector2 position = GetPosition(pointer);
            bool valid = IsValidPosition(data.Position, position, tolerance);
            if (!valid) movedOutOfTolerance = true;
            if (!elapsedLongPressTime && Time.realtimeSinceStartup - pressBeginTime >= longPressTime)
            {
                if (!movedOutOfTolerance && valid) Dispatch(PointingGestureType.LongPress);
                elapsedLongPressTime = true;
            }
        }

        // RVA: 0x1C16020
        public override void OnAutoUnlock()
        {
            if (currentPointerId != DisablePointeId)
                Dispatch(PointingGestureType.Release);
            base.OnAutoUnlock();
            pressBeginTime = 0f;
            doubleClickBeginTimes.Clear();
            doubleClickBeginPositions.Clear();
            elapsedLongPressTime = false;
        }

        // RVA: 0x1C16108
        public override bool AddEvent(PointingGestureType type, EventDelegate<PointingGestureEventData>.Callback callback)
        {
            var delegatable = new DelegatableObject();
            delegatable.SetEvent(new PointingGestureDelegate(callback));
            AddEvent(type, delegatable);
            return true;
        }

        // RVA: 0x1C15E3C
        protected bool IsValidPosition(Vector2 p1, Vector2 p2, float tolerance)
            => (p1 - p2).sqrMagnitude <= tolerance * tolerance;

        // RVA: 0x1C16230
        protected override PointingGestureEventHandler CreateHandler(PointingGestureType type)
            => new PointingGestureEventHandler(type);

        // RVA: 0x1C16294
        protected virtual void Awake()
        {
            data = new PointingGestureEventData();
        }

        // RVA: 0x1C162F4
        public PointingGestureUmpire()
        {
            longPressTime = DefaultLongPressTime;
            doubleClickPermissiveTime = DefaultDoubleClickPermissiveTime;
            tolerance = DefaultTolerance;
            doubleClickTolerance = DefaultDoubleClickTolerance;
            doubleClickBeginTimes = new List<float>();
            doubleClickBeginPositions = new List<Vector2>();
        }

        // RVA: 0x1C163E8
        static PointingGestureUmpire()
        {
            DefaultLongPressTime = 0.35f;
            DefaultDoubleClickPermissiveTime = 0.8f;
            DefaultTolerance = 1f;
            DefaultDoubleClickTolerance = 20f;
        }
    }

    public class RotateGestureUmpire : DualPointerGestureUmpire<RotateGestureType, RotateGestureEventData, RotateGestureEventHandler>
    {
        public class RotateGestureDelegate : EventDelegate<RotateGestureEventData>
        {
            // RVA: 0x1C1B068
            public RotateGestureDelegate(EventDelegate<RotateGestureEventData>.Callback callback)
                : base(callback) { }
        }

        // RVA: 0x1C1ABD8
        public override void OnPress(PointerEventData pressedPointer, HashSet<PointerEventData> pressedPointers)
        {
            if (!ValidatePress(pressedPointer)) return;
            var primary = GetPrimaryPointer(pressedPointers);
            var secondary = GetSecondaryPointer(pressedPointers);
            if (primary != null)
            {
                data.EventCamera = primary.pressEventCamera;
                data.EventTarget = transform as RectTransform;
                data.PrimaryPosition = GetPosition(primary);
            }
            if (secondary != null) data.SecondaryPosition = GetPosition(secondary);
            data.AngleDelta = 0f;
        }

        // RVA: 0x1C1AD28
        public override void OnRelease(PointerEventData releasedPointer, HashSet<PointerEventData> pressedPointers)
        {
            ValidateRelease(releasedPointer);
        }

        // RVA: 0x1C1AD88
        public override void OnUpdate(HashSet<PointerEventData> pressedPointers)
        {
            var primary = GetPrimaryPointer(pressedPointers);
            var secondary = GetSecondaryPointer(pressedPointers);
            if (primary == null || secondary == null) return;

            Vector2 before = data.Direction;
            data.PrimaryPosition = GetPosition(primary);
            data.SecondaryPosition = GetPosition(secondary);
            Vector2 after = data.Direction;
            if (after == before) return;

            float angle = VectorAngleUtils.GetAngle(before, after);
            data.AngleDelta = angle;

            Dispatch(RotateGestureType.Rotate);
            Dispatch(angle > 0f
                ? RotateGestureType.RotateCounterclockwise
                : RotateGestureType.RotateClockwise);
        }

        // RVA: 0x1C1AFA0
        public override bool AddEvent(RotateGestureType type, EventDelegate<RotateGestureEventData>.Callback callback)
        {
            var delegatable = new DelegatableObject();
            delegatable.SetEvent(new RotateGestureDelegate(callback));
            AddEvent(type, delegatable);
            return true;
        }

        // RVA: 0x1C1B0C8
        protected override RotateGestureEventHandler CreateHandler(RotateGestureType type)
            => new RotateGestureEventHandler(type);

        // RVA: 0x1C1B12C
        protected virtual void Awake()
        {
            data = new RotateGestureEventData();
        }

        // RVA: 0x1C1B18C
        public RotateGestureUmpire() { }
    }

    public class SwipeGestureUmpire : SinglePointerGestureUmpire<SwipeGestureType, SwipeGestureEventData, SwipeGestureEventHandler>
    {
        public class SwipeGestureDelegate : EventDelegate<SwipeGestureEventData>
        {
            // RVA: 0x19136BC
            public SwipeGestureDelegate(EventDelegate<SwipeGestureEventData>.Callback callback)
                : base(callback) { }
        }

        [UnityEngine.SerializeField] protected float invalidMovement; // 0x34

        // RVA: 0x1913384 / 0x191338C
        public float InvalidMovement { get => invalidMovement; set => invalidMovement = value; }

        // RVA: 0x1913394
        public override void OnPress(PointerEventData pressedPointer, HashSet<PointerEventData> pressedPointers)
        {
            if (!ValidatePress(pressedPointer)) return;

            data.EventCamera = pressedPointer.pressEventCamera;
            data.EventTarget = transform as RectTransform;
            Vector2 position = GetPosition(pressedPointer);
            data.BeginPosition = position;
            data.Position = position;
        }

        // RVA: 0x1913488
        public override void OnRelease(PointerEventData releasedPointer, HashSet<PointerEventData> pressedPointers)
        {
            if (!ValidateRelease(releasedPointer)) return;

            data.Position = GetPosition(releasedPointer);
            Vector2 movement = data.MovementFromBegin;
            if (movement.sqrMagnitude <= invalidMovement * invalidMovement) return;

            VectorDirectionUtils.Direction direction = VectorDirectionUtils.GetDirection(movement);
            Dispatch((SwipeGestureType)(int)direction);
        }

        // RVA: 0x19135F4
        public override bool AddEvent(SwipeGestureType type, EventDelegate<SwipeGestureEventData>.Callback callback)
        {
            var delegatable = new DelegatableObject();
            delegatable.SetEvent(new SwipeGestureDelegate(callback));
            AddEvent(type, delegatable);
            return true;
        }

        // RVA: 0x191371C
        protected override SwipeGestureEventHandler CreateHandler(SwipeGestureType type)
            => new SwipeGestureEventHandler(type);

        // RVA: 0x1913780
        protected virtual void Awake()
        {
            data = new SwipeGestureEventData();
        }

        // RVA: 0x19137E0
        public SwipeGestureUmpire()
        {
            invalidMovement = 100f;
        }
    }
}
