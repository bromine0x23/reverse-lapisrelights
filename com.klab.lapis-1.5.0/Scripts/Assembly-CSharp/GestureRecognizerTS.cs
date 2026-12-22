// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  手势识别器泛型基类链
//  来源：dump_model.json + IDA ARM64（gesture-recognizer-base.json）
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class GestureRecognizerTS<T> : GestureRecognizer where T : Gesture, new()
{
    public delegate void GestureEventHandler(T gesture);

    private List<T> gestures;          // 0x60
    private static FingerGestures.FingerList tempTouchList;

    protected abstract void OnBegin(T gesture, FingerGestures.IFingerList touches);
    protected abstract GestureRecognitionState OnRecognize(T gesture, FingerGestures.IFingerList touches);

    // RVA: 0x257D24C / 0x257D2F8
    public event GestureEventHandler OnGesture;

    // RVA: 0x257D3A4
    protected override void Start()
    {
        base.Start();
        InitGestures();
    }

    // RVA: 0x257D3E8
    protected override void OnEnable()
    {
        base.OnEnable();
    }

    // RVA: 0x257D400
    private void InitGestures()
    {
        if (gestures == null)
        {
            gestures = new List<T>();
            for (int i = 0; i < MaxSimultaneousGestures; i++) AddGesture();
        }
    }

    // RVA: 0x257D4A8
    protected T AddGesture()
    {
        T gesture = CreateGesture();
        gesture.Recognizer = this;
        gesture.OnStateChanged += OnStateChanged;
        gestures.Add(gesture);
        return gesture;
    }

    // RVA: 0x257D578
    public List<T> Gestures => gestures;

    // RVA: 0x257D580
    protected virtual bool CanBegin(T gesture, FingerGestures.IFingerList touches)
    {
        if (touches.Count != RequiredFingerCount) return false;

        if (IsExclusive && FingerGestures.Touches.Count != RequiredFingerCount) return false;

        if (Delegate != null && Delegate.enabled) return Delegate.CanBegin(gesture, touches);

        return true;
    }

    // RVA: 0x257D798
    protected virtual GameObject GetDefaultSelectionForSendMessage(T gesture)
    {
        return gesture.Selection;
    }

    // RVA: 0x257D7B0
    protected virtual T CreateGesture()
    {
        return Activator.CreateInstance<T>();
    }

    // RVA: 0x257D7C4
    public override Type GetGestureType()
    {
        return typeof(T);
    }

    // RVA: 0x257D838
    protected virtual void OnStateChanged(Gesture gesture) { }

    // RVA: 0x257D83C
    protected virtual T FindGestureByCluster(FingerClusterManager.Cluster cluster)
    {
        return gestures.Find(g => g.ClusterId == cluster.Id);
    }

    // RVA: 0x257D914
    protected virtual T MatchActiveGestureToCluster(FingerClusterManager.Cluster cluster)
    {
        return null;
    }

    // RVA: 0x257D91C
    protected virtual T FindFreeGesture()
    {
        return gestures.Find(g => g.State == GestureRecognitionState.Ready);
    }

    // RVA: 0x257DAF8
    protected virtual void Reset(T gesture)
    {
        ReleaseFingers(gesture);
        gesture.ClusterId = 0;
        gesture.Fingers.Clear();
        gesture.State = GestureRecognitionState.Ready;
    }

    // RVA: 0x257DB54
    public virtual void Update()
    {
        if (IsExclusive) UpdateExclusive();
        else if (RequiredFingerCount == 1) UpdatePerFinger();
        else if (SupportFingerClustering && ClusterManager != null) UpdateUsingClusters();
        else UpdateExclusive();
    }

    // RVA: 0x257DC44
    private void UpdateExclusive()
    {
        T gesture = gestures[0];
        FingerGestures.IFingerList touches = FingerGestures.Touches;

        if (gesture.State == GestureRecognitionState.Ready && CanBegin(gesture, touches))
            Begin(gesture, 0, touches);

        UpdateGesture(gesture, touches);
    }

    // RVA: 0x257DD50
    private void UpdatePerFinger()
    {
        for (int i = 0; i < FingerGestures.Instance.MaxFingers && i < MaxSimultaneousGestures; i++)
        {
            FingerGestures.Finger finger = FingerGestures.GetFinger(i);
            T gesture = gestures[i];

            FingerGestures.FingerList touches = tempTouchList;
            touches.Clear();
            if (finger.IsDown) touches.Add(finger);

            if (gesture.State == GestureRecognitionState.Ready && CanBegin(gesture, touches))
                Begin(gesture, 0, touches);

            UpdateGesture(gesture, touches);
        }
    }

    // RVA: 0x257DFD0
    private void UpdateUsingClusters()
    {
        ClusterManager.Update();

        List<FingerClusterManager.Cluster> clusters = ClusterManager.Clusters;
        for (int i = 0; i < clusters.Count; i++) ProcessCluster(clusters[i]);

        for (int i = 0; i < gestures.Count; i++)
        {
            T gesture = gestures[i];
            FingerClusterManager.Cluster cluster = ClusterManager.FindClusterById(gesture.ClusterId);
            FingerGestures.IFingerList touches = cluster != null
                ? (FingerGestures.IFingerList)cluster.Fingers
                : EmptyFingerList;

            UpdateGesture(gesture, touches);
        }
    }

    // RVA: 0x257E15C
    protected virtual void ProcessCluster(FingerClusterManager.Cluster cluster)
    {
        T gesture = FindGestureByCluster(cluster);

        if (gesture != null) return;

        if (cluster.Fingers.Count != RequiredFingerCount) return;

        gesture = MatchActiveGestureToCluster(cluster);
        if (gesture != null)
        {
            gesture.ClusterId = cluster.Id;
            return;
        }

        gesture = FindFreeGesture();
        if (gesture == null) return;
        if (!CanBegin(gesture, cluster.Fingers)) return;

        Begin(gesture, cluster.Id, cluster.Fingers);
    }

    // RVA: 0x257E264
    private void ReleaseFingers(T gesture)
    {
        for (int i = 0; i < gesture.Fingers.Count; i++)
            Release(gesture.Fingers[i]);
    }

    // RVA: 0x257E2E4
    private void Begin(T gesture, int clusterId, FingerGestures.IFingerList touches)
    {
        gesture.ClusterId = clusterId;
        gesture.StartTime = Time.time;
        for (int i = 0; i < touches.Count; i++)
        {
            FingerGestures.Finger finger = touches[i];
            gesture.Fingers.Add(finger);
            Acquire(finger);
        }

        OnBegin(gesture, touches);
        gesture.PickStartSelection(Raycaster);
        gesture.State = GestureRecognitionState.Started;
    }

    // RVA: 0x257E4AC
    protected virtual FingerGestures.IFingerList GetTouches(T gesture)
    {
        if (!SupportFingerClustering || ClusterManager == null)
            return FingerGestures.Touches;

        FingerClusterManager.Cluster cluster = ClusterManager.FindClusterById(gesture.ClusterId);
        return cluster != null ? (FingerGestures.IFingerList)cluster.Fingers : EmptyFingerList;
    }

    // RVA: 0x257E5CC
    protected virtual void UpdateGesture(T gesture, FingerGestures.IFingerList touches)
    {
        if (gesture.State == GestureRecognitionState.Ready) return;

        if (gesture.State == GestureRecognitionState.Started)
            gesture.State = GestureRecognitionState.InProgress;

        if (gesture.State == GestureRecognitionState.InProgress)
        {
            GestureRecognitionState newState = OnRecognize(gesture, touches);

            if (newState == GestureRecognitionState.FailAndRetry)
            {
                gesture.State = GestureRecognitionState.Failed;
                int clusterId = gesture.ClusterId;
                Reset(gesture);
                if (CanBegin(gesture, touches))
                    Begin(gesture, clusterId, touches);
            }
            else
            {
                if (newState == GestureRecognitionState.InProgress)
                    gesture.PickSelection(Raycaster);
                gesture.State = newState;
            }
            return;
        }

        if (gesture.State == GestureRecognitionState.Failed || gesture.State == GestureRecognitionState.Ended)
        {
            if (gesture.PreviousState != gesture.State) ReleaseFingers(gesture);
            if (ResetMode == GestureResetMode.NextFrame ||
                (ResetMode == GestureResetMode.EndOfTouchSequence && touches.Count == 0))
                Reset(gesture);
            return;
        }

        Debug.LogError(this + " - Unhandled state: " + gesture.State + ". Failing gesture.");
        gesture.State = GestureRecognitionState.Failed;
    }

    // RVA: 0x257E988
    protected void RaiseEvent(T gesture)
    {
        if (OnGesture != null) OnGesture(gesture);
        FingerGestures.FireEvent(gesture);
        if (!UseSendMessage || string.IsNullOrEmpty(EventMessageName)) return;
        if (EventMessageTarget)
            EventMessageTarget.SendMessage(EventMessageName, gesture, SendMessageOptions.DontRequireReceiver);

        GameObject selection;
        switch (SendMessageToSelection)
        {
            case SelectionType.Default: selection = GetDefaultSelectionForSendMessage(gesture); break;
            case SelectionType.StartSelection: selection = gesture.StartSelection; break;
            case SelectionType.CurrentSelection: selection = gesture.Selection; break;
            default: return;
        }
        if (selection && selection != EventMessageTarget)
            selection.SendMessage(EventMessageName, gesture, SendMessageOptions.DontRequireReceiver);
    }

    // RVA: 0x257EB6C
    protected GestureRecognizerTS() : base() { }

    // RVA: 0x257EBDC
    static GestureRecognizerTS()
    {
        tempTouchList = new FingerGestures.FingerList();
    }
}

public abstract class ContinuousGestureRecognizer<T> : GestureRecognizerTS<T> where T : ContinuousGesture, new()
{
    // RVA: 0x28D0A90
    protected override void Reset(T gesture)
    {
        base.Reset(gesture);
    }

    // RVA: 0x28D0AB4
    protected override void OnStateChanged(Gesture sender)
    {
        base.OnStateChanged(sender);
        T gesture = (T)sender;
        if (gesture.State == GestureRecognitionState.Started || gesture.State == GestureRecognitionState.Ended ||
            (gesture.State == GestureRecognitionState.Failed && gesture.PreviousState != GestureRecognitionState.Ready))
            RaiseEvent(gesture);
    }

    // RVA: 0x28D0B84
    protected ContinuousGestureRecognizer() : base() { }
}

public abstract class DiscreteGestureRecognizer<T> : GestureRecognizerTS<T> where T : DiscreteGesture, new()
{
    // RVA: 0x257A548
    protected override void OnStateChanged(Gesture sender)
    {
        base.OnStateChanged(sender);
        T gesture = (T)sender;
        if (gesture.State == GestureRecognitionState.Recognized) RaiseEvent(gesture);
    }

    // RVA: 0x257A600
    protected DiscreteGestureRecognizer() : base() { }
}

public class DragRecognizer : ContinuousGestureRecognizer<DragGesture>
{
    public float MoveTolerance;              // 0x70
    public bool ApplySameDirectionConstraint; // 0x74

    // RVA: 0x1745034
    public override string GetDefaultEventMessageName() { return "OnDrag"; }

    // RVA: 0x174507C
    protected override GameObject GetDefaultSelectionForSendMessage(DragGesture gesture)
    {
        return gesture.StartSelection;
    }

    // RVA: 0x1745094
    protected override bool CanBegin(DragGesture gesture, FingerGestures.IFingerList touches)
    {
        if (!base.CanBegin(gesture, touches)) return false;

        if (touches.GetOldest().DistanceFromStart < ToPixels(MoveTolerance)) return false;

        if (!touches.MovingInSameDirection(0.35f)) return false;

        if (RequiredFingerCount >= 2 && ApplySameDirectionConstraint)
        {
            if (!touches.AllMoving()) return false;
        }

        return true;
    }

    // RVA: 0x17452A4
    protected override void OnBegin(DragGesture gesture, FingerGestures.IFingerList touches)
    {
        gesture.StartPosition = touches.GetAverageStartPosition();
        gesture.Position = touches.GetAveragePosition();
        gesture.DeltaMove = gesture.Position - gesture.StartPosition;
        gesture.LastDelta = Vector2.zero;
        gesture.LastPos = gesture.Position;
    }

    // RVA: 0x1745440
    protected override GestureRecognitionState OnRecognize(DragGesture gesture, FingerGestures.IFingerList touches)
    {
        if (touches.Count != RequiredFingerCount)
            return touches.Count < RequiredFingerCount
                ? GestureRecognitionState.Recognized
                : GestureRecognitionState.Failed;

        if (RequiredFingerCount >= 2 && ApplySameDirectionConstraint)
        {
            if (!touches.MovingInSameDirection(0.35f)) return GestureRecognitionState.Failed;
        }

        Vector2 pos = touches.GetAveragePosition();
        gesture.LastDelta = gesture.DeltaMove;
        gesture.Position = pos;
        gesture.DeltaMove = pos - gesture.LastPos;

        if (gesture.DeltaMove.sqrMagnitude > 0f || gesture.LastDelta.sqrMagnitude > 0f)
            gesture.LastPos = gesture.Position;

        RaiseEvent(gesture);
        return GestureRecognitionState.InProgress;
    }

    // RVA: 0x17457D0
    public DragRecognizer() : base()
    {
        MoveTolerance = 0.25f;
    }
}

public class LongPressRecognizer : DiscreteGestureRecognizer<LongPressGesture>
{
    public float Duration;       // 0x70
    public float MoveTolerance;  // 0x74

    // RVA: 0x133D2A8
    public override string GetDefaultEventMessageName() { return "OnLongPress"; }

    // RVA: 0x133D2F0
    protected override void OnBegin(LongPressGesture gesture, FingerGestures.IFingerList touches)
    {
        Vector2 pos = touches.GetAveragePosition();
        gesture.Position = pos;
        gesture.StartPosition = pos;
    }

    // RVA: 0x133D3BC
    protected override GestureRecognitionState OnRecognize(LongPressGesture gesture, FingerGestures.IFingerList touches)
    {
        if (touches.Count != RequiredFingerCount) return GestureRecognitionState.Failed;

        if (gesture.ElapsedTime >= Duration) return GestureRecognitionState.Recognized;

        if (touches.GetOldest().DistanceFromStart > ToPixels(MoveTolerance))
            return GestureRecognitionState.Failed;

        return GestureRecognitionState.InProgress;
    }

    // RVA: 0x133D564
    public LongPressRecognizer() : base()
    {
        Duration = 1f;
        MoveTolerance = 0.5f;
    }
}

public class PinchRecognizer : ContinuousGestureRecognizer<PinchGesture>
{
    public float MinDOT;        // 0x70
    public float MinDistance;   // 0x74

    // RVA: 0x1530FFC
    public override string GetDefaultEventMessageName() { return "OnPinch"; }

    // RVA: 0x1531044 / 0x153104C
    public override int RequiredFingerCount
    {
        get { return 2; }
        set
        {
            if (Application.isPlaying)
                Debug.LogWarning("Pinch only supports 2 fingers");
        }
    }

    // RVA: 0x15310D0
    public override bool SupportFingerClustering => false;

    // RVA: 0x15310D8
    protected override GameObject GetDefaultSelectionForSendMessage(PinchGesture gesture)
    {
        return gesture.StartSelection;
    }

    // RVA: 0x15310F0
    public override GestureResetMode GetDefaultResetMode() { return GestureResetMode.NextFrame; }

    // RVA: 0x15310F8
    protected override bool CanBegin(PinchGesture gesture, FingerGestures.IFingerList touches)
    {
        if (!base.CanBegin(gesture, touches)) return false;

        FingerGestures.Finger f0 = touches[0];
        FingerGestures.Finger f1 = touches[1];

        if (!FingerGestures.AllFingersMoving(f0, f1)) return false;
        if (!FingersMovedInOppositeDirections(f0, f1)) return false;

        float startDistSqr = (f0.StartPosition - f1.StartPosition).sqrMagnitude;
        float curDistSqr = (f0.Position - f1.Position).sqrMagnitude;

        return Mathf.Abs(curDistSqr - startDistSqr) >= ToSqrPixels(MinDistance);
    }

    // RVA: 0x15313E8
    protected override void OnBegin(PinchGesture gesture, FingerGestures.IFingerList touches)
    {
        FingerGestures.Finger f0 = touches[0];
        FingerGestures.Finger f1 = touches[1];

        gesture.StartPosition = (f0.StartPosition + f1.StartPosition) * 0.5f;
        gesture.Position = (f0.Position + f1.Position) * 0.5f;

        float startGap = Vector2.Distance(f0.StartPosition, f1.StartPosition);
        float gap = Vector2.Distance(f0.Position, f1.Position);

        gesture.Delta = gap - startGap;
        gesture.Gap = gap;
    }

    // RVA: 0x15315F0
    protected override GestureRecognitionState OnRecognize(PinchGesture gesture, FingerGestures.IFingerList touches)
    {
        if (touches.Count != RequiredFingerCount)
            return touches.Count < RequiredFingerCount
                ? GestureRecognitionState.Recognized
                : GestureRecognitionState.Failed;

        FingerGestures.Finger f0 = touches[0];
        FingerGestures.Finger f1 = touches[1];

        gesture.Position = (f0.Position + f1.Position) * 0.5f;

        float gap = Vector2.Distance(f0.Position, f1.Position);
        float delta = gap - gesture.Gap;
        gesture.Gap = gap;

        if (Mathf.Abs(delta) > 0.001f && FingersMovedInOppositeDirections(f0, f1))
        {
            gesture.Delta = delta;
            RaiseEvent(gesture);
        }

        return GestureRecognitionState.InProgress;
    }

    // RVA: 0x153135C
    private bool FingersMovedInOppositeDirections(FingerGestures.Finger finger0, FingerGestures.Finger finger1)
    {
        return FingerGestures.FingersMovedInOppositeDirections(finger0, finger1, MinDOT);
    }

    // RVA: 0x1531994
    public PinchRecognizer() : base()
    {
        MinDOT = -0.75f;
        MinDistance = 0.25f;
    }
}

public class SwipeRecognizer : DiscreteGestureRecognizer<SwipeGesture>
{
    private FingerGestures.SwipeDirection ValidDirections;   // 0x70
    public float MinDistance;                                 // 0x74
    public float MaxDistance;                                 // 0x78
    public float MinVelocity;                                 // 0x7C
    public float MaxDeviation;                                // 0x80

    // RVA: 0x1ACC4D0
    public override string GetDefaultEventMessageName() { return "OnSwipe"; }

    // RVA: 0x1ACC518
    protected override bool CanBegin(SwipeGesture gesture, FingerGestures.IFingerList touches)
    {
        if (!base.CanBegin(gesture, touches)) return false;

        if (touches.GetOldest().DistanceFromStart < 0.5f) return false;
        if (!touches.MovingInSameDirection(0.35f)) return false;

        return true;
    }

    // RVA: 0x1ACC6EC
    protected override void OnBegin(SwipeGesture gesture, FingerGestures.IFingerList touches)
    {
        gesture.StartPosition = touches.GetAverageStartPosition();
        gesture.Position = touches.GetAveragePosition();
        gesture.Move = Vector2.zero;
        gesture.Direction = FingerGestures.SwipeDirection.None;
        gesture.MoveCounter = 0;
        gesture.Deviation = 0f;
    }

    // RVA: 0x1ACC8A0
    protected override GestureRecognitionState OnRecognize(SwipeGesture gesture, FingerGestures.IFingerList touches)
    {
        float minDist = ToPixels(MinDistance);

        if (touches.Count != RequiredFingerCount)
        {
            if (touches.Count > RequiredFingerCount) return GestureRecognitionState.Failed;

            if (gesture.Move.magnitude < Mathf.Max(1f, minDist))
                return GestureRecognitionState.Failed;

            gesture.Direction = FingerGestures.GetSwipeDirection(gesture.Move);
            return GestureRecognitionState.Recognized;
        }

        gesture.Position = touches.GetAveragePosition();

        Vector2 prevMove = gesture.Move;
        Vector2 move = gesture.Position - gesture.StartPosition;
        gesture.Move = move;

        if (move.magnitude > ToPixels(MaxDistance)) return GestureRecognitionState.Failed;

        float speed = gesture.ElapsedTime > 0f ? move.magnitude / gesture.ElapsedTime : 0f;
        gesture.Velocity = speed;

        if (gesture.MoveCounter >= 3 && speed < ToPixels(MinVelocity))
            return GestureRecognitionState.Failed;

        if (move.sqrMagnitude > 0f && gesture.MoveCounter >= 3)
        {
            gesture.Deviation += FingerGestures.SignedAngle(prevMove, move) * 57.29578f;
            if (Mathf.Abs(gesture.Deviation) > MaxDeviation)
                return GestureRecognitionState.Failed;
        }

        gesture.MoveCounter++;
        return GestureRecognitionState.InProgress;
    }

    // RVA: 0x1ACCCD0
    public bool IsValidDirection(FingerGestures.SwipeDirection dir)
    {
        if (dir == FingerGestures.SwipeDirection.None) return false;
        return (dir & ValidDirections) == dir;
    }

    // RVA: 0x1ACCCEC
    public SwipeRecognizer() : base()
    {
        ValidDirections = FingerGestures.SwipeDirection.All;
        MinDistance = 0.5f;
        MinVelocity = 5f;
        MaxDeviation = 25f;
    }
}

public class TapRecognizer : DiscreteGestureRecognizer<TapGesture>
{
    public int RequiredTaps;          // 0x70
    public float MoveTolerance;       // 0x74
    public float MaxDuration;         // 0x78
    public float MaxDelayBetweenTaps; // 0x7C

    // RVA: 0x1444C08
    private bool IsMultiTap => RequiredTaps > 1;

    // RVA: 0x1444C18
    private bool HasTimedOut(TapGesture gesture)
    {
        if (MaxDuration > 0f && gesture.ElapsedTime > MaxDuration) return true;

        if (RequiredTaps >= 2 && MaxDelayBetweenTaps > 0f
            && Time.time - gesture.LastTapTime > MaxDelayBetweenTaps)
            return true;

        return false;
    }

    // RVA: 0x1444CA8
    protected override void Reset(TapGesture gesture)
    {
        gesture.Taps = 0;
        gesture.Down = false;
        gesture.WasDown = false;
        base.Reset(gesture);
    }

    // RVA: 0x1444D18
    public override bool SupportFingerClustering
    {
        get
        {
            if (RequiredTaps > 1) return false;
            return base.SupportFingerClustering;
        }
    }

    // RVA: 0x1444D34
    private GestureRecognitionState RecognizeSingleTap(TapGesture gesture, FingerGestures.IFingerList touches)
    {
        if (touches.Count != RequiredFingerCount)
        {
            if (HasTimedOut(gesture)) return GestureRecognitionState.Failed;
            return touches.Count == 0
                ? GestureRecognitionState.Recognized
                : GestureRecognitionState.Failed;
        }

        if (HasTimedOut(gesture)) return GestureRecognitionState.Failed;

        Vector2 move = touches.GetAveragePosition() - gesture.StartPosition;
        return move.sqrMagnitude >= ToSqrPixels(MoveTolerance)
            ? GestureRecognitionState.Failed
            : GestureRecognitionState.InProgress;
    }

    // RVA: 0x1444FD4
    private GestureRecognitionState RecognizeMultiTap(TapGesture gesture, FingerGestures.IFingerList touches)
    {
        gesture.WasDown = gesture.Down;
        gesture.Down = false;

        if (touches.Count == RequiredFingerCount)
        {
            gesture.Down = true;
            gesture.LastDownTime = Time.time;
        }
        else if (touches.Count == 0)
        {
            gesture.Down = false;
        }
        else if (touches.Count < RequiredFingerCount)
        {
            if (Time.time - gesture.LastDownTime > 0.25f)
                return GestureRecognitionState.Failed;
        }
        else
        {
            if (!Young(touches)) return GestureRecognitionState.Failed;
        }

        if (HasTimedOut(gesture)) return GestureRecognitionState.Failed;

        if (gesture.Down)
        {
            Vector2 move = touches.GetAveragePosition() - gesture.StartPosition;
            if (move.sqrMagnitude >= ToSqrPixels(MoveTolerance))
                return GestureRecognitionState.FailAndRetry;

            return GestureRecognitionState.InProgress;
        }

        if (!gesture.WasDown) return GestureRecognitionState.InProgress;

        gesture.Taps++;
        gesture.LastTapTime = Time.time;

        return gesture.Taps >= RequiredTaps
            ? GestureRecognitionState.Recognized
            : GestureRecognitionState.InProgress;
    }

    // RVA: 0x1445394
    public override string GetDefaultEventMessageName() { return "OnTap"; }

    // RVA: 0x14453DC
    protected override void OnBegin(TapGesture gesture, FingerGestures.IFingerList touches)
    {
        Vector2 pos = touches.GetAveragePosition();
        gesture.Position = pos;
        gesture.StartPosition = pos;
        gesture.LastTapTime = Time.time;
    }

    // RVA: 0x14454B4
    protected override GestureRecognitionState OnRecognize(TapGesture gesture, FingerGestures.IFingerList touches)
    {
        return IsMultiTap
            ? RecognizeMultiTap(gesture, touches)
            : RecognizeSingleTap(gesture, touches);
    }

    // RVA: 0x14454C8
    public TapRecognizer() : base()
    {
        RequiredTaps = 1;
        MoveTolerance = 0.5f;
        MaxDelayBetweenTaps = 0.5f;
    }
}

public class TwistRecognizer : ContinuousGestureRecognizer<TwistGesture>
{
    public TwistMethod Method;        // 0x70
    public float MinDOT;              // 0x74
    public float MinRotation;         // 0x78
    public float PivotMoveTolerance;  // 0x7C

    // RVA: 0x1456D08
    public override string GetDefaultEventMessageName() { return "OnTwist"; }

    // RVA: 0x1456D50 / 0x1456D58
    public override int RequiredFingerCount
    {
        get { return 2; }
        set
        {
            if (Application.isPlaying)
                Debug.LogWarning("Twist only supports 2 fingers");
        }
    }

    // RVA: 0x1456DDC
    public override bool SupportFingerClustering => false;

    // RVA: 0x1456DE4
    public override GestureResetMode GetDefaultResetMode() { return GestureResetMode.NextFrame; }

    // RVA: 0x1456DEC
    protected override GameObject GetDefaultSelectionForSendMessage(TwistGesture gesture)
    {
        return gesture.StartSelection;
    }

    // RVA: 0x1456E04
    protected override void Reset(TwistGesture gesture)
    {
        base.Reset(gesture);
        gesture.Pivot = null;
    }

    // RVA: 0x1456E74
    private FingerGestures.Finger GetTwistPivot(FingerGestures.Finger finger0, FingerGestures.Finger finger1)
    {
        bool m0 = finger0.IsMoving;
        bool m1 = finger1.IsMoving;

        if (m0 == m1) return null;

        FingerGestures.Finger pivot = m0 ? finger1 : finger0;
        return pivot.DistanceFromStart <= ToPixels(PivotMoveTolerance) ? pivot : null;
    }

    // RVA: 0x1456F10
    protected override bool CanBegin(TwistGesture gesture, FingerGestures.IFingerList touches)
    {
        if (!base.CanBegin(gesture, touches)) return false;

        FingerGestures.Finger f0 = touches[0];
        FingerGestures.Finger f1 = touches[1];

        if (Method == TwistMethod.Pivot)
        {
            FingerGestures.Finger pivot = GetTwistPivot(f0, f1);
            if (pivot == null) return false;

            float gap = SignedAngularGap(f0, f1, f0.StartPosition, f1.StartPosition);
            return Mathf.Abs(gap) >= MinRotation;
        }

        if (!FingerGestures.AllFingersMoving(f0, f1)) return false;
        if (!FingersMovedInOppositeDirections(f0, f1)) return false;

        float angleGap = SignedAngularGap(f0, f1, f0.StartPosition, f1.StartPosition);
        return Mathf.Abs(angleGap) >= MinRotation;
    }

    // RVA: 0x1457314
    protected override void OnBegin(TwistGesture gesture, FingerGestures.IFingerList touches)
    {
        FingerGestures.Finger f0 = touches[0];
        FingerGestures.Finger f1 = touches[1];

        if (Method == TwistMethod.Pivot)
        {
            FingerGestures.Finger pivot = GetTwistPivot(f0, f1);
            gesture.Pivot = pivot;
            if (pivot != null) gesture.StartPosition = pivot.StartPosition;
            gesture.Position = gesture.StartPosition;
        }
        else
        {
            gesture.Pivot = null;
            Vector2 mid = (f0.Position + f1.Position) * 0.5f;
            gesture.StartPosition = mid;
            gesture.Position = mid;
        }

        gesture.DeltaRotation = 0f;
        gesture.TotalRotation = 0f;
    }

    // RVA: 0x1457504
    protected override GestureRecognitionState OnRecognize(TwistGesture gesture, FingerGestures.IFingerList touches)
    {
        if (touches.Count != RequiredFingerCount)
        {
            gesture.DeltaRotation = 0f;
            return touches.Count < RequiredFingerCount
                ? GestureRecognitionState.Recognized
                : GestureRecognitionState.Failed;
        }

        FingerGestures.Finger f0 = touches[0];
        FingerGestures.Finger f1 = touches[1];

        if (Method == TwistMethod.Pivot)
        {
            FingerGestures.Finger pivot = gesture.Pivot;

            if (pivot == null)
            {
                Debug.LogWarning("Twist - pivot finger is null!", this);
                return GestureRecognitionState.Failed;
            }

            if (pivot != f0 && pivot != f1)
            {
                Debug.LogWarning("Twist - lost track of pivot finger!", this);
                return GestureRecognitionState.Failed;
            }

            gesture.Position = pivot.Position;
        }
        else
        {
            gesture.Position = (f0.Position + f1.Position) * 0.5f;
        }

        gesture.DeltaRotation = SignedAngularGap(f0, f1, f0.StartPosition, f1.StartPosition);

        if (Mathf.Abs(gesture.DeltaRotation) > Mathf.Epsilon)
        {
            gesture.TotalRotation += gesture.DeltaRotation;
            RaiseEvent(gesture);
        }

        return GestureRecognitionState.InProgress;
    }

    // RVA: 0x1457130
    private bool FingersMovedInOppositeDirections(FingerGestures.Finger finger0, FingerGestures.Finger finger1)
    {
        return FingerGestures.FingersMovedInOppositeDirections(finger0, finger1, MinDOT);
    }

    // RVA: 0x14571BC
    private static float SignedAngularGap(FingerGestures.Finger finger0, FingerGestures.Finger finger1,
        Vector2 refPos0, Vector2 refPos1)
    {
        Vector2 dir0 = (finger0.Position - finger1.Position).normalized;
        Vector2 dir1 = (refPos0 - refPos1).normalized;

        return FingerGestures.SignedAngle(dir1, dir0) * 57.29578f;
    }

    // RVA: 0x14578EC
    public TwistRecognizer() : base()
    {
        MinDOT = -0.75f;
        MinRotation = 1f;
        PivotMoveTolerance = 0.5f;
    }
}
