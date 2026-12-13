// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  FingerEvent 族与 FingerEventDetector 族（全局命名空间）
//  来源：dump_model.json + IDA ARM64（fingerevent.json / fingerdetector*.json）
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

public class FingerEvent
{
    private FingerEventDetector detector;   // 0x10
    private FingerGestures.Finger finger;   // 0x18
    private string name;                    // 0x20
    private GameObject selection;           // 0x28
    private ScreenRaycastData raycast;      // 0x30

    // RVA: 0x1A2D3EC / 0x1A2D3F4
    public string Name
    {
        get { return name; }
        internal set { name = value; }
    }

    // RVA: 0x1A2D3FC / 0x1A2D404
    public FingerEventDetector Detector
    {
        get { return detector; }
        internal set { detector = value; }
    }

    // RVA: 0x1A2D40C / 0x1A2D414
    public FingerGestures.Finger Finger
    {
        get { return finger; }
        internal set { finger = value; }
    }

    // RVA: 0x1A2D41C / 0x1A2D438
    public virtual Vector2 Position
    {
        get { return finger.Position; }
        internal set
        {
            throw new NotSupportedException("Setting position is not supported on " + GetType());
        }
    }

    // RVA: 0x1A2D4D0 / 0x1A2D4D8
    public GameObject Selection
    {
        get { return selection; }
        internal set { selection = value; }
    }

    // RVA: 0x1A2D4E0 / 0x1A2D4F0
    public ScreenRaycastData Raycast
    {
        get { return raycast; }
        internal set { raycast = value; }
    }

    // RVA: 0x1A2D084
    public FingerEvent()
    {
        name = string.Empty;
    }
}

public class FingerDownEvent : FingerEvent
{
    // RVA: 0x1A2D080
    public FingerDownEvent() : base() { }
}

public class FingerUpEvent : FingerEvent
{
    private float timeHeldDown;   // 0x84

    // RVA: 0x1A35840 / 0x1A35848
    public float TimeHeldDown
    {
        get { return timeHeldDown; }
        internal set { timeHeldDown = value; }
    }

    // RVA: 0x1A35850
    public FingerUpEvent() : base() { }
}

public class FingerHoverEvent : FingerEvent
{
    private FingerHoverPhase phase;          // 0x84
    internal GameObject PreviousSelection;   // 0x88

    // RVA: 0x1A33FAC / 0x1A33FB4
    public FingerHoverPhase Phase
    {
        get { return phase; }
        internal set { phase = value; }
    }

    // RVA: 0x1A33FBC
    public FingerHoverEvent() : base() { }
}

public class FingerMotionEvent : FingerEvent
{
    private FingerMotionPhase phase;   // 0x84
    private Vector2 position;          // 0x88
    internal float StartTime;          // 0x90

    // RVA: 0x1A34B20 / 0x1A34B28
    public override Vector2 Position
    {
        get { return position; }
        internal set { position = value; }
    }

    // RVA: 0x1A34B30 / 0x1A34B38
    public FingerMotionPhase Phase
    {
        get { return phase; }
        internal set { phase = value; }
    }

    // RVA: 0x1A34B40
    public float ElapsedTime => Time.time - StartTime;

    // RVA: 0x1A34BC4
    public FingerMotionEvent() : base() { }
}

public abstract class FingerEventDetector : MonoBehaviour
{
    public delegate void FingerEventHandler<T>(T eventData);

    public int FingerIndexFilter;        // 0x18
    public ScreenRaycaster Raycaster;    // 0x20
    public bool UseSendMessage;          // 0x28
    public bool SendMessageToSelection;  // 0x29
    public GameObject MessageTarget;     // 0x30
    private FingerGestures.Finger activeFinger;   // 0x38
    private ScreenRaycastData lastRaycast;        // 0x40

    protected abstract void ProcessFinger(FingerGestures.Finger finger);
    public abstract Type GetEventType();

    // RVA: 0x1A2D50C
    protected virtual void Awake()
    {
        if (Raycaster == null) Raycaster = GetComponent<ScreenRaycaster>();
        if (MessageTarget == null) MessageTarget = gameObject;
    }

    // RVA: 0x1A2D5DC
    protected virtual void Start() { }

    // RVA: 0x1A2D5E0
    protected virtual void Update() { ProcessFingers(); }

    // RVA: 0x1A2D5EC
    protected virtual void ProcessFingers()
    {
        if (FingerIndexFilter >= 0)
        {
            if (FingerIndexFilter < FingerGestures.Instance.MaxFingers)
                ProcessFinger(FingerGestures.GetFinger(FingerIndexFilter));
        }
        else
        {
            int count = FingerGestures.Instance.MaxFingers;
            for (int i = 0; i < count; i++) ProcessFinger(FingerGestures.GetFinger(i));
        }
    }

    // RVA: 0x1A2CEE8
    protected void TrySendMessage(FingerEvent eventData)
    {
        FingerGestures.FireEvent(eventData);

        if (UseSendMessage)
        {
            MessageTarget.SendMessage(eventData.Name, eventData, SendMessageOptions.DontRequireReceiver);

            if (SendMessageToSelection
                && eventData.Selection != null
                && eventData.Selection != MessageTarget)
            {
                eventData.Selection.SendMessage(eventData.Name, eventData,
                    SendMessageOptions.DontRequireReceiver);
            }
        }
    }

    // RVA: 0x1A2D89C
    internal ScreenRaycastData Raycast => lastRaycast;

    // RVA: 0x1A2D8AC
    public GameObject PickObject(Vector2 screenPos)
    {
        if (Raycaster != null && Raycaster.enabled && Raycaster.Raycast(screenPos, out lastRaycast))
            return lastRaycast.GameObject;

        return null;
    }

    // RVA: 0x1A2CE94
    protected void UpdateSelection(FingerEvent e)
    {
        e.Selection = PickObject(e.Position);
        e.Raycast = lastRaycast;
    }

    // RVA: 0x1A2D988
    protected FingerEventDetector() : base() { }
}

public abstract class FingerEventDetector<T> : FingerEventDetector
{
    private List<T> fingerEventsList;   // 0x98

    // RVA: 0x257AC68
    protected virtual T CreateFingerEvent()
    {
        return Activator.CreateInstance<T>();
    }

    // RVA: 0x257AC7C
    public override Type GetEventType()
    {
        return typeof(T);
    }

    // RVA: 0x257ACF0
    protected override void Start()
    {
        base.Start();
        FingerGestures.OnInputProviderChanged += FingerGestures_OnInputProviderChanged;
        Init();
    }

    // RVA: 0x257ADB4
    protected virtual void OnDestroy()
    {
        FingerGestures.OnInputProviderChanged -= FingerGestures_OnInputProviderChanged;
    }

    // RVA: 0x257AE54
    private void FingerGestures_OnInputProviderChanged()
    {
        Init();
    }

    // RVA: 0x257AE70
    protected virtual void Init()
    {
        Init(FingerGestures.Instance.MaxFingers);
    }

    // RVA: 0x257AF48
    protected virtual void Init(int fingersCount)
    {
        fingerEventsList = new List<T>(fingersCount);

        for (int i = 0; i < fingersCount; i++)
        {
            T e = CreateFingerEvent();
            FingerEvent fe = (FingerEvent)(object)e;
            fe.Detector = this;
            fe.Finger = FingerGestures.GetFinger(i);
            fingerEventsList.Add(e);
        }
    }

    // RVA: 0x257B06C
    protected T GetEvent(FingerGestures.Finger finger)
    {
        return GetEvent(finger.Index);
    }

    // RVA: 0x257B098
    protected virtual T GetEvent(int fingerIndex)
    {
        return fingerEventsList[fingerIndex];
    }

    // RVA: 0x257B0C0
    protected FingerEventDetector() : base() { }
}

public class FingerDownDetector : FingerEventDetector<FingerDownEvent>
{
    private FingerEventDetector.FingerEventHandler<FingerDownEvent> onFingerDown;   // 0xA0
    public string MessageName;   // 0xA8

    // RVA: 0x1A2CC80 / 0x1A2CD24
    public event FingerEventDetector.FingerEventHandler<FingerDownEvent> OnFingerDown
    {
        add { onFingerDown += value; }
        remove { onFingerDown -= value; }
    }

    // RVA: 0x1A2CDC8
    protected override void ProcessFinger(FingerGestures.Finger finger)
    {
        if (finger.Phase == FingerGestures.FingerPhase.None
            || finger.PreviousPhase != FingerGestures.FingerPhase.None) return;

        FingerDownEvent e = GetEvent(finger.Index);
        e.Name = MessageName;
        UpdateSelection(e);
        if (onFingerDown != null) onFingerDown(e);
        TrySendMessage(e);
    }

    // RVA: 0x1A2D020
    public FingerDownDetector() : base()
    {
        MessageName = "OnFingerDown";
    }
}

public class FingerUpDetector : FingerEventDetector<FingerUpEvent>
{
    private FingerEventDetector.FingerEventHandler<FingerUpEvent> onFingerUp;   // 0xA0
    public string MessageName;   // 0xA8

    // RVA: 0x1A3557C / 0x1A35620
    public event FingerEventDetector.FingerEventHandler<FingerUpEvent> OnFingerUp
    {
        add { onFingerUp += value; }
        remove { onFingerUp -= value; }
    }

    // RVA: 0x1A356C4
    protected override void ProcessFinger(FingerGestures.Finger finger)
    {
        if (finger.Phase != FingerGestures.FingerPhase.None
            || finger.PreviousPhase == FingerGestures.FingerPhase.None) return;

        FingerUpEvent e = GetEvent(finger);
        e.Name = MessageName;
        e.TimeHeldDown = Mathf.Max(0f, Time.time - finger.StarTime);
        UpdateSelection(e);
        if (onFingerUp != null) onFingerUp(e);
        TrySendMessage(e);
    }

    // RVA: 0x1A357E0
    public FingerUpDetector() : base()
    {
        MessageName = "OnFingerUp";
    }
}

public class FingerHoverDetector : FingerEventDetector<FingerHoverEvent>
{
    private FingerEventDetector.FingerEventHandler<FingerHoverEvent> onFingerHover;   // 0xA0
    public string MessageName;   // 0xA8

    // RVA: 0x1A33B20 / 0x1A33BC4
    public event FingerEventDetector.FingerEventHandler<FingerHoverEvent> OnFingerHover
    {
        add { onFingerHover += value; }
        remove { onFingerHover -= value; }
    }

    // RVA: 0x1A33C68
    protected override void Start()
    {
        base.Start();

        if (Raycaster == null)
            Debug.LogWarning("FingerHoverDetector component on " + name + " has no Raycaster set.");
    }

    // RVA: 0x1A33D60
    private bool FireEvent(FingerHoverEvent e, FingerHoverPhase phase)
    {
        e.Phase = phase;
        e.Name = MessageName;
        if (onFingerHover != null) onFingerHover(e);
        TrySendMessage(e);
        return true;
    }

    // RVA: 0x1A33DF0
    protected override void ProcessFinger(FingerGestures.Finger finger)
    {
        FingerHoverEvent e = GetEvent(finger);
        GameObject prevSelection = e.PreviousSelection;
        GameObject selection = finger.Phase != FingerGestures.FingerPhase.None
            ? PickObject(finger.Position)
            : null;

        if (selection != prevSelection)
        {
            if (prevSelection != null) FireEvent(e, FingerHoverPhase.Exit);

            if (selection != null)
            {
                e.Selection = selection;
                e.Raycast = Raycast;
                FireEvent(e, FingerHoverPhase.Enter);
            }
        }

        e.PreviousSelection = selection;
    }

    // RVA: 0x1A33F4C
    public FingerHoverDetector() : base()
    {
        MessageName = "OnFingerHover";
    }
}

public class FingerMotionDetector : FingerEventDetector<FingerMotionEvent>
{
    public enum EventType
    {
        Move = 0,
        Stationary = 1,
    }

    private FingerEventDetector.FingerEventHandler<FingerMotionEvent> onFingerMove;         // 0xA0
    private FingerEventDetector.FingerEventHandler<FingerMotionEvent> onFingerStationary;   // 0xA8
    public string MoveMessageName;        // 0xB0
    public string StationaryMessageName;  // 0xB8
    public bool TrackMove;                // 0xC0
    public bool TrackStationary;          // 0xC1

    // RVA: 0x1A344C8 / 0x1A3456C
    public event FingerEventDetector.FingerEventHandler<FingerMotionEvent> OnFingerMove
    {
        add { onFingerMove += value; }
        remove { onFingerMove -= value; }
    }

    // RVA: 0x1A34610 / 0x1A346B4
    public event FingerEventDetector.FingerEventHandler<FingerMotionEvent> OnFingerStationary
    {
        add { onFingerStationary += value; }
        remove { onFingerStationary -= value; }
    }

    // RVA: 0x1A34758
    private bool FireEvent(FingerMotionEvent e, EventType eventType, FingerMotionPhase phase,
        Vector2 position, bool updateSelection)
    {
        if (eventType == EventType.Move && !TrackMove) return false;
        if (eventType == EventType.Stationary && !TrackStationary) return false;

        e.Phase = phase;
        e.Position = position;
        if (e.Phase == FingerMotionPhase.Started) e.StartTime = Time.time;

        if (updateSelection) UpdateSelection(e);

        switch (eventType)
        {
            case EventType.Move:
                e.Name = MoveMessageName;
                if (onFingerMove != null) onFingerMove(e);
                TrySendMessage(e);
                return true;

            case EventType.Stationary:
                e.Name = StationaryMessageName;
                if (onFingerStationary != null) onFingerStationary(e);
                TrySendMessage(e);
                return true;

            default:
                Debug.LogWarning("Unhandled FingerMotionDetector event type: " + eventType);
                return false;
        }
    }

    // RVA: 0x1A348FC
    protected override void ProcessFinger(FingerGestures.Finger finger)
    {
        FingerMotionEvent e = GetEvent(finger);

        FingerGestures.FingerPhase phase = finger.Phase;
        FingerGestures.FingerPhase prevPhase = finger.PreviousPhase;

        if (phase == prevPhase)
        {
            if (phase == FingerGestures.FingerPhase.Stationary)
            {
                FireEvent(e, EventType.Stationary, FingerMotionPhase.Updated, finger.Position, true);
                return;
            }
            if (phase == FingerGestures.FingerPhase.Moving)
            {
                FireEvent(e, EventType.Move, FingerMotionPhase.Updated, finger.Position, true);
                return;
            }
            return;
        }

        if (prevPhase == FingerGestures.FingerPhase.Stationary)
        {
            FireEvent(e, EventType.Stationary, FingerMotionPhase.Ended, finger.PreviousPosition, true);
            return;
        }
        if (prevPhase == FingerGestures.FingerPhase.Moving)
        {
            FireEvent(e, EventType.Move, FingerMotionPhase.Ended, finger.Position, true);
            return;
        }

        bool done = false;
        if (phase == FingerGestures.FingerPhase.Stationary)
        {
            done = FireEvent(e, EventType.Stationary, FingerMotionPhase.Started, finger.Position, true);
            FireEvent(e, EventType.Stationary, FingerMotionPhase.Updated, finger.Position, !done);
        }
        else if (phase == FingerGestures.FingerPhase.Moving)
        {
            done = FireEvent(e, EventType.Move, FingerMotionPhase.Started, finger.PreviousPosition, true);
            FireEvent(e, EventType.Move, FingerMotionPhase.Updated, finger.Position, !done);
        }
    }

    // RVA: 0x1A34AA8
    public FingerMotionDetector() : base()
    {
        MoveMessageName = "OnFingerMove";
        StationaryMessageName = "OnFingerStationary";
        TrackMove = true;
        TrackStationary = true;
    }
}
