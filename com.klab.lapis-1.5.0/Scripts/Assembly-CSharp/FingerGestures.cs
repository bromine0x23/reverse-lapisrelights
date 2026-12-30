// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  FingerGestures（全局命名空间，MonoBehaviour）
//  来源：dump_model.json + IDA ARM64（finger-gestures.json / finger-gestures-b.json）
//  说明：全部 49 个方法按反汇编还原；InitNodes 未见调用点但仍保留实现。
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public partial class FingerGestures : MonoBehaviour
{
    public enum FingerPhase
    {
        None = 0,
        Begin = 1,
        Moving = 2,
        Stationary = 3,
    }

    public enum SwipeDirection
    {
        Right = 1,
        Left = 2,
        Up = 4,
        Down = 8,
        UpperLeftDiagonal = 16,
        UpperRightDiagonal = 32,
        LowerRightDiagonal = 64,
        LowerLeftDiagonal = 128,
        None = 0,
        Vertical = 12,
        Horizontal = 3,
        Cross = 15,
        UpperDiagonals = 48,
        LowerDiagonals = 192,
        Diagonals = 240,
        All = 255,
    }

    public delegate void EventHandler();
    public delegate bool GlobalTouchFilterDelegate(int fingerIndex, Vector2 position);

    public interface IFingerList : IEnumerable<Finger>, IEnumerable
    {
        Finger this[int index] { get; }
        int Count { get; }
        Vector2 GetAverageStartPosition();
        Vector2 GetAveragePosition();
        Vector2 GetAveragePreviousPosition();
        float GetAverageDistanceFromStart();
        Finger GetOldest();
        bool AllMoving();
        bool MovingInSameDirection(float tolerance);
    }

    public class InputProviderEvent
    {
        public FGInputProvider inputProviderPrefab;   // 0x10
    }

    public class Finger
    {
        private int index;                                    // 0x10
        private FingerPhase phase;                            // 0x14
        private FingerPhase prevPhase;                        // 0x18
        private Vector2 pos;                                  // 0x1C
        private Vector2 startPos;                             // 0x24
        private Vector2 prevPos;                              // 0x2C
        private Vector2 deltaPos;                             // 0x34
        private float startTime;                              // 0x3C
        private float lastMoveTime;                           // 0x40
        private float distFromStart;                          // 0x44
        private bool moved;                                   // 0x48
        private bool filteredOut;                             // 0x49
        private Collider collider;                            // 0x50
        private Collider prevCollider;                        // 0x58
        private float elapsedTimeStationary;                  // 0x60
        private List<GestureRecognizer> gestureRecognizers;   // 0x68
        private Dictionary<string, object> extendedProperties; // 0x70

        // RVA: 0x1A31DA8
        public int Index => index;
        // RVA: 0x1A2C558
        public bool IsDown => phase != FingerPhase.None;
        // RVA: 0x1A31DB0
        public FingerPhase Phase => phase;
        // RVA: 0x1A31DB8
        public FingerPhase PreviousPhase => prevPhase;
        // RVA: 0x1A2C568
        public bool WasDown => prevPhase != FingerPhase.None;
        // RVA: 0x1A3184C
        public bool IsMoving => phase == FingerPhase.Moving;
        // RVA: 0x1A31DC0
        public bool WasMoving => prevPhase == FingerPhase.Moving;
        // RVA: 0x1A31DD0
        public bool IsStationary => phase == FingerPhase.Stationary;
        // RVA: 0x1A31DE0
        public bool WasStationary => prevPhase == FingerPhase.Stationary;
        // RVA: 0x1A31DF0
        public bool Moved => moved;
        // RVA: 0x1A31DF8
        public float StarTime => startTime;
        // RVA: 0x1A31E00
        public Vector2 StartPosition => startPos;
        // RVA: 0x1A31E08
        public Vector2 Position => pos;
        // RVA: 0x1A31E10
        public Vector2 PreviousPosition => prevPos;
        // RVA: 0x1A31E18
        public Vector2 DeltaPosition => deltaPos;
        // RVA: 0x1A31E20
        public float DistanceFromStart => distFromStart;
        // RVA: 0x1A31E28
        public bool IsFiltered => filteredOut;
        // RVA: 0x1A31E30
        public float TimeStationary => elapsedTimeStationary;
        // RVA: 0x1A31E38
        public List<GestureRecognizer> GestureRecognizers => gestureRecognizers;
        // RVA: 0x1A31E40
        public Dictionary<string, object> ExtendedProperties => extendedProperties;

        // RVA: 0x1A30BC8
        public Finger(int index)
        {
            pos = Vector2.zero;
            startPos = Vector2.zero;
            prevPos = Vector2.zero;
            deltaPos = Vector2.zero;
            filteredOut = true;
            gestureRecognizers = new List<GestureRecognizer>();
            extendedProperties = new Dictionary<string, object>();
            this.index = index;
        }

        // RVA: 0x1A31E48
        public override string ToString() => "Finger" + index;

        // RVA: 0x1A31EC8
        public static implicit operator bool(Finger finger) => finger != null;

        // RVA: 0x1A30CE8
        internal void Update(bool newDownState, Vector2 newPos)
        {
            if (filteredOut && !newDownState) filteredOut = false;

            // phase==None 且按下时先走全局过滤（0x1A30D54）
            if (phase == FingerPhase.None && newDownState)
            {
                FingerGestures owner = instance;
                if (owner != null && owner.globalTouchFilterFunc != null
                    && !owner.globalTouchFilterFunc(index, newPos))
                {
                    filteredOut = true;
                    prevPhase = phase;
                    phase = FingerPhase.None;
                    return;
                }
            }

            prevPhase = phase;

            if (!newDownState)
            {
                // 0x1A30F78：抬起帧仅重置 phase
                phase = FingerPhase.None;
                return;
            }

            if (phase == FingerPhase.None)
            {
                // 0x1A30EB0：首帧按下
                pos = newPos;
                startPos = newPos;
                prevPos = newPos;
                phase = FingerPhase.Begin;
                deltaPos = Vector2.zero;
                moved = false;
                lastMoveTime = 0f;
                startTime = Time.time;
                elapsedTimeStationary = 0f;
                distFromStart = 0f;
                return;
            }

            // 0x1A30DB0：移动统计
            prevPos = pos;
            pos = newPos;
            distFromStart = Vector3.Distance(startPos, pos);
            deltaPos = pos - prevPos;

            if (deltaPos.sqrMagnitude > 0f)
            {
                lastMoveTime = Time.time;
                phase = FingerPhase.Moving;
                moved = true;
                return;
            }

            if (phase == FingerPhase.Moving && Time.time - lastMoveTime <= 0.05f)
            {
                // 0x1A30FA0：静止判定窗口内保持 Moving
                moved = true;
                return;
            }

            // 0x1A30F3C：进入 Stationary
            phase = FingerPhase.Stationary;
            if (prevPhase == FingerPhase.Stationary) elapsedTimeStationary += Time.deltaTime;
            else elapsedTimeStationary = 0f;
        }
    }

    [System.Serializable] public class FingerList : IFingerList
    {
        [UnityEngine.SerializeField] private List<Finger> list;   // 0x10

        public delegate T FingerPropertyGetterDelegate<T>(Finger finger);

        private static FingerPropertyGetterDelegate<Vector2> delGetFingerStartPosition;
        private static FingerPropertyGetterDelegate<Vector2> delGetFingerPosition;
        private static FingerPropertyGetterDelegate<Vector2> delGetFingerPreviousPosition;
        private static FingerPropertyGetterDelegate<float> delGetFingerDistanceFromStart;

        // RVA: 0x1A2C114
        public FingerList()
        {
            list = new List<Finger>();
        }

        // RVA: 0x1A31ED4
        public FingerList(List<Finger> list)
        {
            this.list = list;
        }

        // RVA: 0x1A2C600
        public Finger this[int index] => list[index];
        // RVA: 0x1A2C6E0
        public int Count => list.Count;

        // RVA: 0x1A31F00
        public IEnumerator<Finger> GetEnumerator() => list.GetEnumerator();
        // RVA: 0x1A31F8C
        IEnumerator IEnumerable.GetEnumerator() => list.GetEnumerator();

        // RVA: 0x1A2C578
        public void Add(Finger touch) => list.Add(touch);
        // RVA: 0x1A2C678
        public bool Remove(Finger touch) => list.Remove(touch);
        // RVA: 0x1A31F90
        public bool Contains(Finger touch) => list.Contains(touch);
        // RVA: 0x1A31FF8
        public void AddRange(IEnumerable<Finger> touches) => list.AddRange(touches);
        // RVA: 0x1A2C464
        public void Clear() => list.Clear();

        // RVA: 0x1A32060
        public Vector2 AverageVector(FingerPropertyGetterDelegate<Vector2> getProperty)
        {
            Vector2 sum = Vector2.zero;
            if (list.Count == 0) return sum;
            for (int i = 0; i < list.Count; i++) sum += getProperty(list[i]);
            return sum / list.Count;
        }

        // RVA: 0x1A321F0
        public float AverageFloat(FingerPropertyGetterDelegate<float> getProperty)
        {
            float sum = 0f;
            if (list.Count == 0) return sum;
            for (int i = 0; i < list.Count; i++) sum += getProperty(list[i]);
            return sum / list.Count;
        }

        // RVA: 0x1A322DC
        private static Vector2 GetFingerStartPosition(Finger finger) => finger.StartPosition;
        // RVA: 0x1A322F4
        private static Vector2 GetFingerPosition(Finger finger) => finger.Position;
        // RVA: 0x1A3230C
        private static Vector2 GetFingerPreviousPosition(Finger finger) => finger.PreviousPosition;
        // RVA: 0x1A32324
        private static float GetFingerDistanceFromStart(Finger finger) => finger.DistanceFromStart;

        // RVA: 0x1A3233C
        public Vector2 GetAverageStartPosition() => AverageVector(delGetFingerStartPosition);
        // RVA: 0x1A2CBCC
        public Vector2 GetAveragePosition() => AverageVector(delGetFingerPosition);
        // RVA: 0x1A323AC
        public Vector2 GetAveragePreviousPosition() => AverageVector(delGetFingerPreviousPosition);
        // RVA: 0x1A3241C
        public float GetAverageDistanceFromStart() => AverageFloat(delGetFingerDistanceFromStart);

        // RVA: 0x1A3248C
        public Finger GetOldest()
        {
            Finger oldest = null;
            foreach (Finger finger in list)
            {
                if (oldest == null || finger.StarTime < oldest.StarTime) oldest = finger;
            }
            return oldest;
        }

        // RVA: 0x1A32598
        public bool MovingInSameDirection(float tolerance)
        {
            if (list.Count < 2) return true;
            Vector2 dir = list[0].DeltaPosition.normalized;
            for (int i = 1; i < list.Count; i++)
            {
                if (Vector2.Dot(dir, list[i].DeltaPosition.normalized) < tolerance) return false;
            }
            return true;
        }

        // RVA: 0x1A32784
        public bool AllMoving()
        {
            if (list.Count == 0) return false;
            for (int i = 0; i < list.Count; i++)
            {
                if (!list[i].IsMoving) return false;
            }
            return true;
        }

        // RVA: 0x1A32838
        static FingerList()
        {
            delGetFingerStartPosition = GetFingerStartPosition;
            delGetFingerPosition = GetFingerPosition;
            delGetFingerPreviousPosition = GetFingerPreviousPosition;
            delGetFingerDistanceFromStart = GetFingerDistanceFromStart;
        }
    }

    public static readonly RuntimePlatform[] TouchScreenPlatforms;   // 0x0
    public bool makePersistent;                                       // 0x18
    public bool detectUnityRemote;                                    // 0x19
    public FGInputProvider mouseInputProviderPrefab;                  // 0x20
    public FGInputProvider touchInputProviderPrefab;                  // 0x28
    private FingerClusterManager fingerClusterManager;                // 0x30
    private FGInputProvider inputProvider;                            // 0x38
    private Finger[] fingers;                                         // 0x40
    private FingerList touches;                                       // 0x48
    private GlobalTouchFilterDelegate globalTouchFilterFunc;          // 0x50
    private Transform[] fingerNodes;                                  // 0x58

    private static List<GestureRecognizer> gestureRecognizers;        // 0x20
    private static FingerGestures instance;                           // 0x28
    private static readonly SwipeDirection[] AngleToDirectionMap;     // 0x30
    private static float screenDPI;                                   // 0x38

    private const float DESKTOP_SCREEN_STANDARD_DPI = 96f;
    private const float INCHES_TO_CENTIMETERS = 2.54f;
    private const float CENTIMETERS_TO_INCHES = 0.39370078f;

    // RVA: 0x1A2F4A0 / 0x1A2F590
    public static event Gesture.EventHandler OnGestureEvent;
    // RVA: 0x1A2F680 / 0x1A2F770
    public static event FingerEventDetector<FingerEvent>.FingerEventHandler OnFingerEvent;
    // RVA: 0x1A2F860 / 0x1A2F950
    public static event EventHandler OnInputProviderChanged;

    // RVA: 0x1A2FA40
    internal static void FireEvent(Gesture gesture)
    {
        if (OnGestureEvent != null) OnGestureEvent(gesture);
    }

    // RVA: 0x1A2D7E4
    internal static void FireEvent(FingerEvent eventData)
    {
        if (OnFingerEvent != null) OnFingerEvent(eventData);
    }

    // RVA: 0x1A2FAF0
    public static FingerClusterManager DefaultClusterManager => instance.fingerClusterManager;

    // RVA: 0x1A2FBA0
    public static FingerGestures Instance => instance;

    // RVA: 0x1A2FDB8
    public FGInputProvider InputProvider => inputProvider;

    // RVA: 0x1A2FDC0
    public static bool IsTouchScreenPlatform(RuntimePlatform platform)
    {
        for (int i = 0; i < TouchScreenPlatforms.Length; i++)
        {
            if (TouchScreenPlatforms[i] == platform) return true;
        }
        return false;
    }

    // RVA: 0x1A2C5E0
    public int MaxFingers => inputProvider.MaxSimultaneousFingers;

    // RVA: 0x1A2C4BC
    public static Finger GetFinger(int index) => instance.fingers[index];

    // RVA: 0x1A30484
    public static IFingerList Touches => instance.touches;

    // RVA: 0x1A304F8
    public static List<GestureRecognizer> RegisteredGestureRecognizers => gestureRecognizers;

    // RVA: 0x1A30560
    public static void Register(GestureRecognizer recognizer)
    {
        if (!gestureRecognizers.Contains(recognizer)) gestureRecognizers.Add(recognizer);
    }

    // RVA: 0x1A30630
    public static void Unregister(GestureRecognizer recognizer)
    {
        gestureRecognizers.Remove(recognizer);
    }

    // RVA: 0x1A30FB4 / 0x1A31028
    public static GlobalTouchFilterDelegate GlobalTouchFilter
    {
        get { return instance.globalTouchFilterFunc; }
        set { instance.globalTouchFilterFunc = value; }
    }

    // RVA: 0x1A310A0
    protected bool ShouldProcessTouch(int fingerIndex, Vector2 position)
    {
        return globalTouchFilterFunc == null || globalTouchFilterFunc(fingerIndex, position);
    }

    // RVA: 0x1A31A24 / 0x1A31B24
    public static float ScreenDPI
    {
        get
        {
            if (screenDPI <= 0f)
            {
                screenDPI = Screen.dpi;
                if (screenDPI <= 0f) screenDPI = DESKTOP_SCREEN_STANDARD_DPI;
            }
            return screenDPI;
        }
        set { screenDPI = value; }
    }

    // RVA: 0x1A31B98 / 0x1A31BA0
    public object Index { get; internal set; }

    // RVA: 0x1A2CAFC
    public static float Convert(float distance, DistanceUnit fromUnit, DistanceUnit toUnit)
    {
        float dpi = ScreenDPI;
        if (fromUnit == DistanceUnit.Inches) distance *= dpi;
        else if (fromUnit == DistanceUnit.Centimeters) distance = distance * CENTIMETERS_TO_INCHES * dpi;

        if (toUnit == DistanceUnit.Inches) distance /= dpi;
        else if (toUnit == DistanceUnit.Centimeters) distance = (distance / dpi) * INCHES_TO_CENTIMETERS;

        return distance;
    }

    // RVA: 0x1A31BA8
    public static Vector2 Convert(Vector2 v, DistanceUnit fromUnit, DistanceUnit toUnit)
    {
        return new Vector2(Convert(v.x, fromUnit, toUnit), Convert(v.y, fromUnit, toUnit));
    }

    // RVA: 0x1A31808
    public static bool UsingUnityRemote() => false;

    // RVA: 0x1A31810
    public static bool AllFingersMoving(Finger finger0, Finger finger1)
    {
        return finger0.IsMoving && finger1.IsMoving;
    }

    // RVA: 0x1A3185C
    public static bool FingersMovedInOppositeDirections(Finger finger0, Finger finger1, float minDOT)
    {
        return Vector2.Dot(finger0.DeltaPosition.normalized, finger1.DeltaPosition.normalized) < minDOT;
    }

    // RVA: 0x1A31954
    public static float SignedAngle(Vector2 from, Vector2 to)
    {
        return Mathf.Atan2(from.x * to.y - from.y * to.x, Vector2.Dot(from, to));
    }

    // RVA: 0x1A3175C
    public static float NormalizeAngle360(float angleInDegrees)
    {
        angleInDegrees %= 360f;
        if (angleInDegrees < 0f) angleInDegrees += 360f;
        return angleInDegrees;
    }

    // RVA: 0x1A315A4
    public static SwipeDirection GetSwipeDirection(Vector2 dir, float tolerance)
    {
        float angle = NormalizeAngle360(Mathf.Atan2(dir.y, dir.x) * 57.29578f);
        float halfSectorSize = 360f / 8f * 0.5f;
        tolerance = Mathf.Max(0f, Mathf.Clamp01(tolerance) * halfSectorSize);

        for (int i = 0; i < 8; i++)
        {
            float sectorCenter = i * (halfSectorSize * 2f);
            if (angle <= sectorCenter + halfSectorSize
                && Mathf.Abs(Mathf.DeltaAngle(angle, sectorCenter)) <= tolerance)
            {
                return AngleToDirectionMap[i];
            }
        }
        return SwipeDirection.None;
    }

    // RVA: 0x1A31790
    public static SwipeDirection GetSwipeDirection(Vector2 dir)
    {
        return GetSwipeDirection(dir, 1f);
    }

    // RVA: 0x1A2FC08
    private void Init()
    {
        InitInputProvider();

        fingerClusterManager = GetComponent<FingerClusterManager>();
        if (fingerClusterManager == null)
            fingerClusterManager = gameObject.AddComponent<FingerClusterManager>();
    }

    // RVA: 0x1A2FCC4
    private void InitInputProvider()
    {
        InputProviderEvent ev = new InputProviderEvent();
        ev.inputProviderPrefab = IsTouchScreenPlatform(Application.platform)
            ? touchInputProviderPrefab
            : mouseInputProviderPrefab;

        gameObject.SendMessage("OnSelectInputProvider", ev, SendMessageOptions.DontRequireReceiver);
        InstallInputProvider(ev.inputProviderPrefab);
    }

    // RVA: 0x1A2FEB0
    public void InstallInputProvider(FGInputProvider inputProviderPrefab)
    {
        if (inputProviderPrefab != null)
        {
            Debug.Log("FingerGestures: using " + inputProviderPrefab.name);

            if (inputProvider != null) Destroy(inputProvider.gameObject);

            inputProvider = Instantiate(inputProviderPrefab);
            inputProvider.name = inputProviderPrefab.name;
            inputProvider.transform.parent = transform;

            InitFingers(inputProvider.MaxSimultaneousFingers);

            if (OnInputProviderChanged != null) OnInputProviderChanged();
        }
        else
        {
            Debug.LogError("Invalid InputProvider (null)");
        }
    }

    // RVA: 0x1A306B8
    private void CheckInit()
    {
        if (instance == null)
        {
            instance = this;
            Init();
        }
        else if (instance != this)
        {
            Debug.LogWarning("There is already an instance of FingerGestures created ("
                + instance.name + "). Destroying new one.");
            Destroy(gameObject);
        }
    }

    // RVA: 0x1A306B4
    private void Awake() { CheckInit(); }

    // RVA: 0x1A308C0
    private void Start() { CheckInit(); }

    // RVA: 0x1A308C4
    private void OnEnable() { CheckInit(); }

    // RVA: 0x1A308C8
    private void Update()
    {
        if (inputProvider == null) return;

        bool blocked = false;
        if (EventSystem.current != null)
        {
            if (Input.GetMouseButton(0) && EventSystem.current.IsPointerOverGameObject())
                blocked = true;

            if (!blocked)
            {
                int touchCount = Input.touchCount;
                for (int i = 0; i < touchCount; i++)
                {
                    Touch touch = Input.GetTouch(i);
                    if (EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                    {
                        blocked = true;
                        break;
                    }
                }
            }
        }

        if (!blocked) UpdateFingers();
    }

    // RVA: 0x1A30148
    private void InitFingers(int count)
    {
        fingers = new Finger[count];
        for (int i = 0; i < count; i++) fingers[i] = new Finger(i);

        touches = new FingerList();
    }

    // RVA: 0x1A30CCC
    public int GetFingersCount() => fingers.Length;

    // RVA: 0x1A30AA4
    private void UpdateFingers()
    {
        touches.Clear();

        for (int i = 0; i < fingers.Length; i++)
        {
            Finger finger = fingers[i];
            bool newDownState;
            Vector2 newPos;
            inputProvider.GetInputState(finger.Index, out newDownState, out newPos);
            finger.Update(newDownState, newPos);

            if (finger.Phase != FingerPhase.None) touches.Add(finger);
        }
    }

    // RVA: 0x1A31358
    private Transform CreateNode(string name, Transform parent)
    {
        GameObject go = new GameObject(name);
        go.transform.parent = parent;
        return go.transform;
    }

    // RVA: 0x1A313F0
    private void InitNodes()
    {
        if (fingerNodes != null)
        {
            for (int i = 0; i < fingerNodes.Length; i++)
                Destroy(fingerNodes[i].gameObject);
        }

        fingerNodes = new Transform[fingers.Length];
        for (int i = 0; i < fingerNodes.Length; i++)
            fingerNodes[i] = CreateNode("Finger" + i, transform);
    }

    // RVA: 0x1A31C64
    public FingerGestures() : base()
    {
        makePersistent = true;
        detectUnityRemote = true;
    }

    // RVA: 0x1A31C74
    static FingerGestures()
    {
        // 元数据 FieldRVA：0x5615FC（4 × int）
        TouchScreenPlatforms = new RuntimePlatform[]
        {
            RuntimePlatform.IPhonePlayer,
            RuntimePlatform.Android,
            RuntimePlatform.BlackBerryPlayer,
            RuntimePlatform.WP8Player,
        };

        // 元数据 FieldRVA：0x5611DC（8 × int）
        AngleToDirectionMap = new SwipeDirection[]
        {
            SwipeDirection.Right,
            SwipeDirection.UpperRightDiagonal,
            SwipeDirection.Up,
            SwipeDirection.UpperLeftDiagonal,
            SwipeDirection.Left,
            SwipeDirection.LowerLeftDiagonal,
            SwipeDirection.Down,
            SwipeDirection.LowerRightDiagonal,
        };

        gestureRecognizers = new List<GestureRecognizer>();
        screenDPI = 0f;
    }
}
