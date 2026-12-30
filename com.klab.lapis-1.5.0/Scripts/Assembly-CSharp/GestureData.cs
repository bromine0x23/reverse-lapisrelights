// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Gesture 数据层：Continuous/Discrete 基类与各手势类型
//  来源：dump_model.json + IDA ARM64（gesture-data.json / continuous-listener.json）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public abstract class ContinuousGesture : Gesture
{
    // RVA: 0x21E3F14
    public ContinuousGesturePhase Phase
    {
        get
        {
            switch (State)
            {
                case GestureRecognitionState.Started: return ContinuousGesturePhase.Started;
                case GestureRecognitionState.InProgress: return ContinuousGesturePhase.Updated;
                case GestureRecognitionState.Failed:
                case GestureRecognitionState.Ended: return ContinuousGesturePhase.Ended;
                default: return ContinuousGesturePhase.None;
            }
        }
    }

    // RVA: 0x21E3F3C
    protected ContinuousGesture() : base() { }
}

public class DiscreteGesture : Gesture
{
    // RVA: 0x1743FC4
    public DiscreteGesture() : base() { }
}

public class DragGesture : ContinuousGesture
{
    private Vector2 deltaMove;          // 0xB4
    internal Vector2 LastPos;           // 0xBC
    internal Vector2 LastDelta;         // 0xC4

    // RVA: 0x1744834 / 0x174483C
    public Vector2 DeltaMove
    {
        get { return deltaMove; }
        internal set { deltaMove = value; }
    }

    // RVA: 0x1744844
    public Vector2 TotalMove => Position - StartPosition;

    // RVA: 0x17448D0
    public DragGesture() : base()
    {
        deltaMove = Vector2.zero;
        LastPos = Vector2.zero;
        LastDelta = Vector2.zero;
    }
}

[System.Serializable] public class LongPressGesture : DiscreteGesture
{
    // RVA: 0x133D2A0
    public LongPressGesture() : base() { }
}

public class PinchGesture : ContinuousGesture
{
    private float delta;   // 0xB4
    private float gap;     // 0xB8

    // RVA: 0x1530FD4 / 0x1530FDC
    public float Delta
    {
        get { return delta; }
        internal set { delta = value; }
    }

    // RVA: 0x1530FE4 / 0x1530FEC
    public float Gap
    {
        get { return gap; }
        internal set { gap = value; }
    }

    // RVA: 0x1530FF4
    public PinchGesture() : base() { }
}

[System.Serializable] public class SwipeGesture : DiscreteGesture
{
    private Vector2 move;                     // 0xB4
    private float velocity;                   // 0xBC
    private FingerGestures.SwipeDirection direction;   // 0xC0
    internal int MoveCounter;                 // 0xC4
    internal float Deviation;                 // 0xC8

    // RVA: 0x1ACC42C / 0x1ACC434
    public Vector2 Move
    {
        get { return move; }
        internal set { move = value; }
    }

    // RVA: 0x1ACC43C / 0x1ACC444
    public float Velocity
    {
        get { return velocity; }
        internal set { velocity = value; }
    }

    // RVA: 0x1ACC44C / 0x1ACC454
    public FingerGestures.SwipeDirection Direction
    {
        get { return direction; }
        internal set { direction = value; }
    }

    // RVA: 0x1ACC45C
    public SwipeGesture() : base()
    {
        move = Vector2.zero;
    }
}

[System.Serializable] public class TapGesture : DiscreteGesture
{
    private int taps;              // 0xB4
    internal bool Down;            // 0xB8
    internal bool WasDown;         // 0xB9
    internal float LastDownTime;   // 0xBC
    internal float LastTapTime;    // 0xC0

    // RVA: 0x14446DC / 0x14446E4
    public int Taps
    {
        get { return taps; }
        internal set { taps = value; }
    }

    // RVA: 0x14446EC
    public TapGesture() : base() { }
}

public class TwistGesture : ContinuousGesture
{
    private float deltaRotation;                       // 0xB4
    private float totalRotation;                       // 0xB8
    private FingerGestures.Finger pivot;               // 0xC0

    // RVA: 0x1456CD0 / 0x1456CD8
    public float DeltaRotation
    {
        get { return deltaRotation; }
        internal set { deltaRotation = value; }
    }

    // RVA: 0x1456CE0 / 0x1456CE8
    public float TotalRotation
    {
        get { return totalRotation; }
        internal set { totalRotation = value; }
    }

    // RVA: 0x1456CF0 / 0x1456CF8
    public FingerGestures.Finger Pivot
    {
        get { return pivot; }
        internal set { pivot = value; }
    }

    // RVA: 0x1456D00
    public TwistGesture() : base() { }
}

public static class FingerGesturesExtensions
{
    // RVA: 0x1A32A4C
    public static string Abreviation(DistanceUnit unit)
    {
        switch (unit)
        {
            case DistanceUnit.Pixels: return "px";
            case DistanceUnit.Inches: return "in";
            case DistanceUnit.Centimeters: return "cm";
            default: return unit.ToString();
        }
    }

    // RVA: 0x1A32B18
    public static float Convert(float value, DistanceUnit fromUnit, DistanceUnit toUnit)
    {
        return FingerGestures.Convert(value, fromUnit, toUnit);
    }

    // RVA: 0x1A32B9C
    public static float In(float valueInPixels, DistanceUnit toUnit)
    {
        return FingerGestures.Convert(valueInPixels, DistanceUnit.Pixels, toUnit);
    }

    // RVA: 0x1A32BA8
    public static float Centimeters(float valueInPixels)
    {
        return In(valueInPixels, DistanceUnit.Centimeters);
    }

    // RVA: 0x1A32BB4
    public static float Inches(float valueInPixels)
    {
        return In(valueInPixels, DistanceUnit.Inches);
    }

    // RVA: 0x1A32BC0
    public static Vector2 Convert(Vector2 v, DistanceUnit fromUnit, DistanceUnit toUnit)
    {
        return FingerGestures.Convert(v, fromUnit, toUnit);
    }

    // RVA: 0x1A32C4C
    public static Vector2 In(Vector2 vecInPixels, DistanceUnit toUnit)
    {
        return FingerGestures.Convert(vecInPixels, DistanceUnit.Pixels, toUnit);
    }

    // RVA: 0x1A32C58
    public static Vector2 Centimeters(Vector2 vecInPixels)
    {
        return In(vecInPixels, DistanceUnit.Centimeters);
    }

    // RVA: 0x1A32C64
    public static Vector2 Inches(Vector2 vecInPixels)
    {
        return In(vecInPixels, DistanceUnit.Inches);
    }
}
