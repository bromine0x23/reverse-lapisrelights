using Jigbox.UIControl;
using UnityEngine;

namespace Jigbox.Gesture
{
    public enum DragGestureType
    {
        Drag = 0,
        DragLeft = 1,
        DragRight = 2,
        DragUp = 3,
        DragDown = 4,
        BeginDrag = 5,
        EndDrag = 6,
    }

    public enum FlickGestureType
    {
        Flick = 0,
        FlickLeft = 1,
        FlickRight = 2,
        FlickUp = 3,
        FlickDown = 4,
    }

    public enum PinchGestureType
    {
        Pinch = 0,
        PinchIn = 1,
        PinchOut = 2,
    }

    public enum PointingGestureType
    {
        Press = 0,
        Release = 1,
        LongPress = 2,
        Click = 3,
        DoubleClick = 4,
    }

    public enum RotateGestureType
    {
        Rotate = 0,
        RotateCounterclockwise = 1,
        RotateClockwise = 2,
    }

    public enum SwipeGestureType
    {
        SwipeLeft = 0,
        SwipeRight = 1,
        SwipeUp = 2,
        SwipeDown = 3,
    }

    public class DragGestureEventData : IGestureEventData
    {
        // RVA: 0x1CAE108 / 0x1CAE110
        public Camera EventCamera { get; set; }
        // RVA: 0x1CAE118 / 0x1CAE120
        public RectTransform EventTarget { get; set; }
        // RVA: 0x1CAE128 / 0x1CAE130
        public Vector2 BeginPosition { get; set; }
        // RVA: 0x1CAE138 / 0x1CAE140
        public Vector2 Position { get; set; }
        // RVA: 0x1CAE148 / 0x1CAE150
        public Vector2 Movement { get; set; }

        // RVA: 0x1CAE158
        public Vector2 MovementFromBegin => Position - BeginPosition;

        // RVA: 0x1CAE1E4
        public float Angle => VectorAngleUtils.GetAngle(MovementFromBegin.normalized);

        // RVA: 0x1CAE2C4
        public float EulerAngle => VectorAngleUtils.ToEuler(Angle);

        // RVA: 0x1CAE340
        public DragGestureEventData() { }
    }

    public class FlickGestureEventData : IGestureEventData
    {
        // RVA: 0x1CAE3A8 / 0x1CAE3B0
        public Camera EventCamera { get; set; }
        // RVA: 0x1CAE3B8 / 0x1CAE3C0
        public RectTransform EventTarget { get; set; }
        // RVA: 0x1CAE3C8 / 0x1CAE3D0
        public Vector2 BeginPosition { get; set; }
        // RVA: 0x1CAE3D8 / 0x1CAE3E0
        public Vector2 Position { get; set; }
        // RVA: 0x1CAE3E8 / 0x1CAE3F0
        public Vector2 Acceleration { get; set; }

        // RVA: 0x1CAE3F8
        public float Angle => VectorAngleUtils.GetAngle(Acceleration.normalized);

        // RVA: 0x1CAE4D4
        public float EulerAngle => VectorAngleUtils.ToEuler(Angle);

        // RVA: 0x1CAE550
        public FlickGestureEventData() { }
    }

    public class PinchGestureEventData : IGestureEventData
    {
        // RVA: 0x1CAE5B8 / 0x1CAE5C0
        public Camera EventCamera { get; set; }
        // RVA: 0x1CAE5C8 / 0x1CAE5D0
        public RectTransform EventTarget { get; set; }
        // RVA: 0x1CAE5D8 / 0x1CAE5E0
        public Vector2 PrimaryPosition { get; set; }
        // RVA: 0x1CAE5E8 / 0x1CAE5F0
        public Vector2 SecondaryPosition { get; set; }

        // RVA: 0x1CAE5F8
        public Vector2 Distance => PrimaryPosition - SecondaryPosition;

        // RVA: 0x1CAE684 / 0x1CAE68C
        public Vector2 DistanceDelta { get; set; }

        // RVA: 0x1CAE694
        public float DistanceSqrMagnitude => Distance.sqrMagnitude;

        // RVA: 0x1CAE6C0 / 0x1CAE6C8
        public float DistanceSqrMagnitudeDelta { get; set; }

        // RVA: 0x1CAE6D0
        public float Scalar => Distance.magnitude;

        // RVA: 0x1CAE6FC
        public PinchGestureEventData() { }
    }

    public class PointingGestureEventData : IGestureEventData
    {
        // RVA: 0x1CAE764 / 0x1CAE76C
        public Camera EventCamera { get; set; }
        // RVA: 0x1CAE774 / 0x1CAE77C
        public RectTransform EventTarget { get; set; }
        // RVA: 0x1CAE784 / 0x1CAE78C
        public Vector2 Position { get; set; }

        // RVA: 0x1CAE794
        public PointingGestureEventData() { }
    }

    public class RotateGestureEventData : IGestureEventData
    {
        // RVA: 0x1CAE7FC / 0x1CAE804
        public Camera EventCamera { get; set; }
        // RVA: 0x1CAE80C / 0x1CAE814
        public RectTransform EventTarget { get; set; }
        // RVA: 0x1CAE81C / 0x1CAE824
        public Vector2 PrimaryPosition { get; set; }
        // RVA: 0x1CAE82C / 0x1CAE834
        public Vector2 SecondaryPosition { get; set; }
        // RVA: 0x1CAE9B4 / 0x1CAE9BC
        public float AngleDelta { get; set; }

        // RVA: 0x1CAE83C
        public Vector2 Direction => (PrimaryPosition - SecondaryPosition).normalized;

        // RVA: 0x1CAE8E8
        public float Angle => VectorAngleUtils.GetAngle(Direction);

        // RVA: 0x1CAE9C4
        public float EulerAngle => VectorAngleUtils.ToEuler(Angle);

        // RVA: 0x1CAEA40
        public float EulerAngleDelta => VectorAngleUtils.ToEuler(AngleDelta);

        // RVA: 0x1CAEAB4
        public RotateGestureEventData() { }
    }

    public class SwipeGestureEventData : IGestureEventData
    {
        // RVA: 0x1CAEB1C / 0x1CAEB24
        public Camera EventCamera { get; set; }
        // RVA: 0x1CAEB2C / 0x1CAEB34
        public RectTransform EventTarget { get; set; }
        // RVA: 0x1CAEB3C / 0x1CAEB44
        public Vector2 BeginPosition { get; set; }
        // RVA: 0x1CAEB4C / 0x1CAEB54
        public Vector2 Position { get; set; }

        // RVA: 0x1CAEB5C
        public Vector2 MovementFromBegin => Position - BeginPosition;

        // RVA: 0x1CAEBE8
        public SwipeGestureEventData() { }
    }

    [System.Serializable] public class DragGestureEventHandler : GestureEventHandler<DragGestureType>
    {
        // RVA: 0x1CAE348
        public DragGestureEventHandler(DragGestureType type) : base(type) { }
    }

    [System.Serializable] public class FlickGestureEventHandler : GestureEventHandler<FlickGestureType>
    {
        // RVA: 0x1CAE558
        public FlickGestureEventHandler(FlickGestureType type) : base(type) { }
    }

    [System.Serializable] public class PinchGestureEventHandler : GestureEventHandler<PinchGestureType>
    {
        // RVA: 0x1CAE704
        public PinchGestureEventHandler(PinchGestureType type) : base(type) { }
    }

    [System.Serializable] public class PointingGestureEventHandler : GestureEventHandler<PointingGestureType>
    {
        // RVA: 0x1CAE79C
        public PointingGestureEventHandler(PointingGestureType type) : base(type) { }
    }

    [System.Serializable] public class RotateGestureEventHandler : GestureEventHandler<RotateGestureType>
    {
        // RVA: 0x1CAEABC
        public RotateGestureEventHandler(RotateGestureType type) : base(type) { }
    }

    [System.Serializable] public class SwipeGestureEventHandler : GestureEventHandler<SwipeGestureType>
    {
        // RVA: 0x1CAEBF0
        public SwipeGestureEventHandler(SwipeGestureType type) : base(type) { }
    }
}
