// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Gesture / GestureRecognizer / GestureRecognizerDelegate /
//  FingerClusterManager / FGInputProvider
//  来源：dump_model.json + IDA ARM64（gesture.json / finger-core.json）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public abstract class Gesture
{
    public delegate void EventHandler(Gesture gesture);

    // RVA: 0x192E3F4 / 0x192E498
    public event EventHandler OnStateChanged;

    internal int ClusterId;
    private GestureRecognizer recognizer;
    private float startTime;
    private Vector2 startPosition;
    private Vector2 position;
    private GestureRecognitionState state;
    private GestureRecognitionState prevState;
    private FingerGestures.FingerList fingers;
    private GameObject startSelection;
    private GameObject selection;
    private ScreenRaycastData lastRaycast;

    // RVA: 0x192E53C
    public static implicit operator bool(Gesture gesture) => gesture != null;

    // RVA: 0x192E548 / 0x192E550
    public FingerGestures.FingerList Fingers
    {
        get => fingers;
        internal set => fingers = value;
    }

    // RVA: 0x192E558 / 0x192E560
    public GestureRecognizer Recognizer
    {
        get => recognizer;
        internal set => recognizer = value;
    }

    // RVA: 0x192E568 / 0x192E570
    public float StartTime
    {
        get => startTime;
        internal set => startTime = value;
    }

    // RVA: 0x192E578 / 0x192E580
    public Vector2 StartPosition
    {
        get => startPosition;
        internal set => startPosition = value;
    }

    // RVA: 0x192E588 / 0x192E590
    public Vector2 Position
    {
        get => position;
        internal set => position = value;
    }

    // RVA: 0x192E598 / 0x192E5A0
    public GestureRecognitionState State
    {
        get => state;
        set
        {
            if (state == value) return;
            prevState = state;
            state = value;
            if (OnStateChanged != null) OnStateChanged(this);
        }
    }

    // RVA: 0x192E95C
    public GestureRecognitionState PreviousState => prevState;

    // RVA: 0x192E964
    public float ElapsedTime => Time.time - startTime;

    // RVA: 0x192E990 / 0x192E998
    public GameObject StartSelection
    {
        get => startSelection;
        internal set => startSelection = value;
    }

    // RVA: 0x192E9A0 / 0x192E9A8
    public GameObject Selection
    {
        get => selection;
        internal set => selection = value;
    }

    // RVA: 0x192E9B0 / 0x192E9C0
    public ScreenRaycastData Raycast
    {
        get => lastRaycast;
        internal set => lastRaycast = value;
    }

    // RVA: 0x192E9DC
    internal GameObject PickObject(ScreenRaycaster raycaster, Vector2 screenPos)
    {
        if (raycaster != null && raycaster.enabled && raycaster.Raycast(screenPos, out lastRaycast))
            return lastRaycast.GameObject;
        return null;
    }

    // RVA: 0x192EAC0
    internal void PickStartSelection(ScreenRaycaster raycaster)
    {
        startSelection = selection = PickObject(raycaster, startPosition);
    }

    // RVA: 0x192EAE8
    internal void PickSelection(ScreenRaycaster raycaster)
    {
        selection = PickObject(raycaster, position);
    }

    // RVA: 0x192EB10
    protected Gesture() : base()
    {
        startPosition = Vector2.zero;
        position = Vector2.zero;
        fingers = new FingerGestures.FingerList();
    }
}

public abstract class GestureRecognizerDelegate : MonoBehaviour
{
    public abstract bool CanBegin(Gesture gesture, FingerGestures.IFingerList touches);

    // RVA: 0x192F430
    protected GestureRecognizerDelegate() { }
}

public abstract class GestureRecognizer : MonoBehaviour
{
    public enum SelectionType
    {
        Default = 0,
        StartSelection = 1,
        CurrentSelection = 2,
        None = 3,
    }

    protected static readonly FingerGestures.IFingerList EmptyFingerList;
    [SerializeField] private int requiredFingerCount;
    public DistanceUnit DistanceUnit;
    public int MaxSimultaneousGestures;
    public GestureResetMode ResetMode;
    public ScreenRaycaster Raycaster;
    public FingerClusterManager ClusterManager;
    public GestureRecognizerDelegate Delegate;
    public bool UseSendMessage;
    public string EventMessageName;
    public GameObject EventMessageTarget;
    public SelectionType SendMessageToSelection;
    public bool IsExclusive;

    // RVA: 0x192EBF0 / 0x192EBF8
    public virtual int RequiredFingerCount
    {
        get => requiredFingerCount;
        set => requiredFingerCount = value;
    }

    // RVA: 0x192EC00
    public virtual bool SupportFingerClustering => true;

    // RVA: 0x192EC08
    public virtual GestureResetMode GetDefaultResetMode() => GestureResetMode.EndOfTouchSequence;

    public abstract string GetDefaultEventMessageName();
    public abstract System.Type GetGestureType();

    // RVA: 0x192EC10
    protected virtual void Awake()
    {
        if (string.IsNullOrEmpty(EventMessageName)) EventMessageName = GetDefaultEventMessageName();
        if (ResetMode == GestureResetMode.Default) ResetMode = GetDefaultResetMode();
        if (!EventMessageTarget) EventMessageTarget = gameObject;
        if (!Raycaster) Raycaster = GetComponent<ScreenRaycaster>();
    }

    // RVA: 0x192ED20
    protected virtual void OnEnable()
    {
        if (FingerGestures.Instance) FingerGestures.Register(this);
        else Debug.LogError("Failed to register gesture recognizer " + this + " - FingerGestures instance is not available.");
    }

    // RVA: 0x192EE88
    protected virtual void OnDisable()
    {
        if (FingerGestures.Instance) FingerGestures.Unregister(this);
    }

    // RVA: 0x192EF9C
    protected void Acquire(FingerGestures.Finger finger)
    {
        if (!finger.GestureRecognizers.Contains(this)) finger.GestureRecognizers.Add(this);
    }

    // RVA: 0x192F038
    protected bool Release(FingerGestures.Finger finger)
    {
        return finger.GestureRecognizers.Remove(this);
    }

    // RVA: 0x192F0A4
    protected virtual void Start()
    {
        if (!FingerGestures.Instance)
        {
            Debug.LogWarning("FingerGestures instance not found in current scene. Disabling recognizer: " + this);
            enabled = false;
            return;
        }
        if (!ClusterManager && SupportFingerClustering)
        {
            ClusterManager = GetComponent<FingerClusterManager>();
            if (!ClusterManager) ClusterManager = FingerGestures.DefaultClusterManager;
        }
    }

    // RVA: 0x192F298
    protected bool Young(FingerGestures.IFingerList touches)
    {
        FingerGestures.Finger oldest = touches.GetOldest();
        return oldest != null && Time.time - oldest.StarTime < 0.25f;
    }

    // RVA: 0x192F370
    public float ToPixels(float distance)
    {
        return FingerGestures.Convert(distance, DistanceUnit, DistanceUnit.Pixels);
    }

    // RVA: 0x192F380
    public float ToSqrPixels(float distance)
    {
        float pixels = ToPixels(distance);
        return pixels * pixels;
    }

    // RVA: 0x192F3A4
    protected GestureRecognizer() : base()
    {
        requiredFingerCount = 1;
        DistanceUnit = DistanceUnit.Centimeters;
        MaxSimultaneousGestures = 1;
        UseSendMessage = true;
    }

    // RVA: 0x192F3C4
    static GestureRecognizer()
    {
        EmptyFingerList = new FingerGestures.FingerList();
    }
}

public class FingerClusterManager : MonoBehaviour
{
    [System.Serializable] public class Cluster
    {
        public int Id;
        public float StartTime;
        public FingerGestures.FingerList Fingers;

        // RVA: 0x1A2CAE4
        public void Reset()
        {
            Fingers.Clear();
        }

        // RVA: 0x1A2CA80
        public Cluster() : base()
        {
            Fingers = new FingerGestures.FingerList();
        }
    }

    public DistanceUnit DistanceUnit;
    public float ClusterRadius;
    public float TimeTolerance;
    private int lastUpdateFrame;
    private int nextClusterId;
    private List<Cluster> clusters;
    private List<Cluster> clusterPool;
    private FingerGestures.FingerList fingersAdded;
    private FingerGestures.FingerList fingersRemoved;

    // RVA: 0x1A2C03C
    public FingerGestures.IFingerList FingersAdded => fingersAdded;
    // RVA: 0x1A2C044
    public FingerGestures.IFingerList FingersRemoved => fingersRemoved;
    // RVA: 0x1A2C04C
    public List<Cluster> Clusters => clusters;
    // RVA: 0x1A2C054
    public List<Cluster> GetClustersPool() => clusterPool;

    // RVA: 0x1A2C05C
    private void Awake()
    {
        clusters = new List<Cluster>();
        clusterPool = new List<Cluster>();
        fingersAdded = new FingerGestures.FingerList();
        fingersRemoved = new FingerGestures.FingerList();
    }

    // RVA: 0x1A2C188
    public void Update()
    {
        if (lastUpdateFrame == Time.frameCount) return;
        lastUpdateFrame = Time.frameCount;

        fingersAdded.Clear();
        fingersRemoved.Clear();

        for (int i = 0; i < FingerGestures.Instance.MaxFingers; i++)
        {
            FingerGestures.Finger finger = FingerGestures.GetFinger(i);
            if (finger.Phase != FingerGestures.FingerPhase.None)
            {
                if (finger.PreviousPhase == FingerGestures.FingerPhase.None) fingersAdded.Add(finger);
            }
            else if (finger.PreviousPhase != FingerGestures.FingerPhase.None)
            {
                fingersRemoved.Add(finger);
            }
        }

        for (int i = 0; i < fingersRemoved.Count; i++)
        {
            FingerGestures.Finger finger = fingersRemoved[i];
            for (int j = clusters.Count - 1; j >= 0; j--)
            {
                Cluster cluster = clusters[j];
                if (cluster.Fingers.Remove(finger) && cluster.Fingers.Count == 0)
                {
                    clusters.RemoveAt(j);
                    clusterPool.Add(cluster);
                }
            }
        }

        for (int i = 0; i < fingersAdded.Count; i++)
        {
            FingerGestures.Finger finger = fingersAdded[i];
            Cluster cluster = FindExistingCluster(finger);
            if (cluster == null)
            {
                cluster = NewCluster();
                cluster.StartTime = finger.StarTime;
            }
            cluster.Fingers.Add(finger);
        }
    }

    // RVA: 0x1A2C9B4
    public Cluster FindClusterById(int clusterId)
    {
        // RVA: 0x1A2CA78 / 0x1A2CC5C（闭包构造器和谓词）
        return clusters.Find(c => c.Id == clusterId);
    }

    // RVA: 0x1A2C8C0
    private Cluster NewCluster()
    {
        Cluster cluster;
        if (clusterPool.Count > 0)
        {
            cluster = clusterPool[clusterPool.Count - 1];
            cluster.Reset();
            clusterPool.RemoveAt(clusterPool.Count - 1);
        }
        else cluster = new Cluster();
        cluster.Id = nextClusterId++;
        clusters.Add(cluster);
        return cluster;
    }

    // RVA: 0x1A2C730
    private Cluster FindExistingCluster(FingerGestures.Finger finger)
    {
        float limit = FingerGestures.Convert(ClusterRadius * ClusterRadius, DistanceUnit, DistanceUnit.Pixels);
        float nearest = float.MaxValue;
        Cluster best = null;
        for (int i = 0; i < clusters.Count; i++)
        {
            Cluster cluster = clusters[i];
            if (finger.StarTime - cluster.StartTime > TimeTolerance) continue;
            float distance = Vector2.SqrMagnitude(finger.Position - cluster.Fingers.GetAveragePosition());
            if (distance < nearest && distance < limit)
            {
                nearest = distance;
                best = cluster;
            }
        }
        return best;
    }

    // RVA: 0x1A2CC3C
    public FingerClusterManager() : base()
    {
        ClusterRadius = 250f;
        TimeTolerance = 0.5f;
        lastUpdateFrame = -1;
        nextClusterId = 1;
    }
}

public abstract class FGInputProvider : MonoBehaviour
{
    public abstract int MaxSimultaneousFingers { get; }
    public abstract void GetInputState(int fingerIndex, out bool down, out Vector2 position);

    // RVA: 0x1753278
    protected FGInputProvider() { }
}
