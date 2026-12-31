// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIScrollTest
//  来源：dump_model.json + IDA ARM64（字段布局与 123 个方法签名）
//  说明：按 ARM64 指令、字段偏移与 MethodInfo 核对虚拟列表、布局和吸附。
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIScrollTest : UIBehaviour, IInitializePotentialDragHandler, IBeginDragHandler,
    IEndDragHandler, IDragHandler, IScrollHandler, ICanvasElement, ILayoutGroup, ILayoutController
{
    [Serializable]
    public struct AttachSnap
    {
        public float VelocityThreshold;
        public float Duration;
    }

    public enum DateType
    {
        Month = 0,
        Day = 1,
    }

    public enum MovementType
    {
        Unrestricted = 0,
        Elastic = 1,
        Clamped = 2,
    }

    public enum ScrollbarVisibility
    {
        Permanent = 0,
        AutoHide = 1,
        AutoHideAndExpandViewport = 2,
    }

    public enum MotionType
    {
        Horizontal = 0,
        Vertical = 1,
    }

    private class ItemInfo
    {
        public RectTransform transform;   // 0x10
        public int virtualIndex;          // 0x18
        public int actualIndex;           // 0x1C
        public bool active;               // 0x20
        public bool renderable;           // 0x21
        public Text text;                 // 0x28
        public int sortIdx;               // 0x30

        // RVA: 0x1B1CB98
        public ItemInfo(RectTransform trans)
        {
            transform = trans;
            trans.anchorMin = Vector2.up;
            trans.anchorMax = Vector2.up;
            trans.pivot = Vector2.one * 0.5f;
            trans.gameObject.SetActive(false);
            active = false;
            virtualIndex = actualIndex = int.MaxValue;
            text = trans.GetComponent<Text>();
            sortIdx = int.MaxValue;
        }

        // RVA: 0x1B1D008
        public void Destroy()
        {
            if (transform != null) UnityEngine.Object.Destroy(transform.gameObject);
        }

        // RVA: 0x1B1CCAC
        public Vector3 position
        {
            get { return transform.position; }
            set { if (transform != null) transform.anchoredPosition = new Vector2(value.x, value.y); }   // RVA: 0x1B1CCC8
        }

        // RVA: 0x1B1CD8C
        public void set_scale(float value)
        {
            if (transform != null) transform.localScale = new Vector3(value, value, value);
        }

        // RVA: 0x1B1CE68
        public void UpdateActive()
        {
            if (transform.gameObject.activeSelf != active)
            {
                transform.gameObject.SetActive(active);
            }
        }

        // RVA: 0x1B1CEE0
        public void UpdateIndex(int virIdx, uint len)
        {
            virtualIndex = virIdx;
            if (len == 0)
            {
                actualIndex = 0;
                return;
            }
            if (virIdx < 0) actualIndex = (int)len + (virIdx + 1) % (int)len - 1;
            else actualIndex = virIdx >= len ? virIdx % (int)len : virIdx;
            sortIdx = actualIndex + 1 < 5 ? actualIndex + 13 : actualIndex + 1;
            transform.gameObject.name = actualIndex.ToString();
            text.text = actualIndex == 0 ? len.ToString() : actualIndex.ToString();
        }
    }

    public class AutoScrollState
    {
        public bool Enable;
        public float Duration;
        public float StartTime;
        public Vector2 EndScrollPosition;

        // RVA: 0x1B1CB90
        public AutoScrollState() { }
    }

    public delegate void OnChanged(int idx);

    [Serializable]
    public class ScrollRectEvent : UnityEvent<Vector2>
    {
        // RVA: 0x1B1D42C
        public ScrollRectEvent() { }
    }

    [Serializable]
    public class ScrollRenderEvent : UnityEvent<int, Transform>
    {
        // RVA: 0x1B1D47C
        public ScrollRenderEvent() { }
    }

    [Serializable]
    public class ScrollChangeEvent : UnityEvent<bool>
    {
        // RVA: 0x1B1D3DC
        public ScrollChangeEvent() { }
    }

    [UnityEngine.SerializeField] private RectTransform m_ViewPort;
    [UnityEngine.SerializeField] private RectTransform m_Content;
    [UnityEngine.SerializeField] private RectTransform m_Prefab;
    [UnityEngine.SerializeField] private uint m_NumItems;
    [UnityEngine.SerializeField] private MotionType m_MotionType;
    [UnityEngine.SerializeField] private MovementType m_MovementType;
    [UnityEngine.SerializeField] private DateType m_DateType;
    [UnityEngine.SerializeField] private float m_Elasticity;
    [UnityEngine.SerializeField] private bool m_Inertia;
    [UnityEngine.SerializeField] private float m_DecelerationRate;
    [UnityEngine.SerializeField] private float m_ScrollSensitivity;
    [UnityEngine.SerializeField] private RectOffset m_Margin;
    [UnityEngine.SerializeField] private uint m_FixedCount;
    [UnityEngine.SerializeField] private Vector2 m_ItemSize;
    [UnityEngine.SerializeField] private Vector2 m_Space;
    [UnityEngine.SerializeField] private bool m_Loop;
    [UnityEngine.SerializeField] private bool m_AutoAttach;
    [UnityEngine.SerializeField] private AttachSnap m_AttachSnap;
    [UnityEngine.SerializeField] private bool m_ScaleCurve;
    [UnityEngine.SerializeField] private AnimationCurve m_ScaleAnimation;
    [UnityEngine.SerializeField] private Scrollbar m_HorizontalScrollbar;
    [UnityEngine.SerializeField] private Scrollbar m_VerticalScrollbar;
    [UnityEngine.SerializeField] private ScrollbarVisibility m_HorizontalScrollbarVisibility;
    [UnityEngine.SerializeField] private ScrollbarVisibility m_VerticalScrollbarVisibility;
    [UnityEngine.SerializeField] private float m_HorizontalScrollbarSpacing;
    [UnityEngine.SerializeField] private float m_VerticalScrollbarSpacing;
    [UnityEngine.SerializeField] private ScrollRectEvent m_OnValueChanged;
    [UnityEngine.SerializeField] private ScrollRenderEvent m_OnItemRender;
    [UnityEngine.SerializeField] private ScrollChangeEvent m_OnScrollChange;
    public bool isMoving;
    private Vector2 m_PointerStartLocalCursor;
    private Vector2 m_ContentStartPosition;
    private Bounds m_ContentBounds;
    private Bounds m_ViewBounds;
    private Vector2 m_Velocity;
    private bool m_Dragging;
    private Vector2 m_PrevPosition;
    private Bounds m_PrevContentBounds;
    private Bounds m_PrevViewBounds;
    [System.NonSerialized] private bool m_HasRebuiltLayout;
    private bool m_HSliderExpand;
    private bool m_VSliderExpand;
    private float m_HSliderHeight;
    private float m_VSliderWidth;
    [System.NonSerialized] private RectTransform m_Rect;
    private RectTransform m_HorizontalScrollbarRect;
    private RectTransform m_VerticalScrollbarRect;
    private DrivenRectTransformTracker m_Tracker;
    private bool m_HasInit;
    private int m_TotalLine;
    private int m_MaxInit;
    private int m_StartIdx;
    private int m_EndIdx;
    public int m_CurLine;
    private List<ItemInfo> m_VirtualItems = new List<ItemInfo>();
    private readonly AutoScrollState m_AutoScrollState = new AutoScrollState();
    private readonly Dictionary<int, ItemInfo> tmpContains = new Dictionary<int, ItemInfo>();
    private readonly Queue<ItemInfo> tmpPool = new Queue<ItemInfo>();
    public OnChanged onChanged;
    private readonly Vector3[] m_Corners = new Vector3[4];

    // RVA: 0x173815C
    public RectTransform viewport
    {
        get { return m_ViewPort; }
        set { m_ViewPort = value; SetDirtyCaching(); }   // RVA: 0x1738164
    }

    // RVA: 0x1738230
    public RectTransform content
    {
        get { return m_Content; }
        set { m_Content = value; }   // RVA: 0x1738238
    }

    // RVA: 0x1738240
    public RectTransform prefab
    {
        get { return m_Prefab; }
        set { SetPrefab(value); }   // RVA: 0x1738248
    }

    // RVA: 0x17383B8
    public uint numItems
    {
        get { return m_NumItems; }
        set { SetNumItems(value); }   // RVA: 0x17383C0
    }

    // RVA: 0x17388BC
    public MotionType motionType
    {
        get { return m_MotionType; }
        set { m_MotionType = value; }   // RVA: 0x17388C4
    }

    // RVA: 0x17388CC
    public MovementType movementType
    {
        get { return m_MovementType; }
        set { m_MovementType = value; }   // RVA: 0x17388D4
    }

    // RVA: 0x17388DC
    public DateType dateType
    {
        get { return m_DateType; }
        set { m_DateType = value; }   // RVA: 0x17388E4
    }

    // RVA: 0x17388EC
    public float elasticity
    {
        get { return m_Elasticity; }
        set { m_Elasticity = value; }   // RVA: 0x17388F4
    }

    // RVA: 0x17388FC
    public bool inertia
    {
        get { return m_Inertia; }
        set { m_Inertia = value; }   // RVA: 0x1738904
    }

    // RVA: 0x1738910
    public float decelerationRate
    {
        get { return m_DecelerationRate; }
        set { m_DecelerationRate = value; }   // RVA: 0x1738918
    }

    // RVA: 0x1738920
    public float scrollSensitivity
    {
        get { return m_ScrollSensitivity; }
        set { m_ScrollSensitivity = value; }   // RVA: 0x1738928
    }

    // RVA: 0x1738930
    public RectOffset margin
    {
        // 原生 getter 每次创建零边距，GetLoopIndex 则直接读 m_Margin。
        get { return new RectOffset(0, 0, 0, 0); }
        set { m_Margin = value; }   // RVA: 0x173899C
    }

    // RVA: 0x17389A4
    public uint fixedCount
    {
        get { return m_FixedCount; }
        set { m_FixedCount = value; }   // RVA: 0x17389AC
    }

    // RVA: 0x17389B4
    public Vector2 itemSize
    {
        get { return m_ItemSize; }
        set { m_ItemSize = value; }   // RVA: 0x17389BC
    }

    // RVA: 0x17389C4
    public Vector2 space
    {
        get { return m_Space; }
        set { m_Space = value; }   // RVA: 0x17389CC
    }

    // RVA: 0x17389D4
    public bool loop
    {
        get { return m_Loop; }
        set { SetLoop(value); }   // RVA: 0x17389DC
    }

    // RVA: 0x1738AD0
    public bool autoAttach
    {
        get { return m_AutoAttach; }
        set { m_AutoAttach = value; }   // RVA: 0x1738AD8
    }

    // RVA: 0x1738AE4
    public AttachSnap attachSnap
    {
        get { return m_AttachSnap; }
        set { m_AttachSnap = value; }   // RVA: 0x1738AEC
    }

    // RVA: 0x1738AF4
    public bool scaleCurve
    {
        get { return m_ScaleCurve; }
        set { m_ScaleCurve = value; }   // RVA: 0x1738AFC
    }

    // RVA: 0x1738B08
    public AnimationCurve scaleAnimation
    {
        get { return m_ScaleAnimation; }
        set { m_ScaleAnimation = value; }   // RVA: 0x1738B10
    }

    // RVA: 0x1738B18
    public Scrollbar horizontalScrollbar
    {
        get { return m_HorizontalScrollbar; }
        // RVA: 0x1738B20
        set
        {
            if (m_HorizontalScrollbar != null)
            {
                m_HorizontalScrollbar.onValueChanged.RemoveListener(SetHorizontalNormalizedPosition);
            }

            m_HorizontalScrollbar = value;

            if (m_HorizontalScrollbar != null)
            {
                m_HorizontalScrollbar.onValueChanged.AddListener(SetHorizontalNormalizedPosition);
            }
            SetDirtyCaching();
        }
    }

    // RVA: 0x1738C94
    public Scrollbar verticalScrollbar
    {
        get { return m_VerticalScrollbar; }
        // RVA: 0x1738C9C
        set
        {
            if (m_VerticalScrollbar != null)
            {
                m_VerticalScrollbar.onValueChanged.RemoveListener(SetVerticalNormalizedPosition);
            }

            m_VerticalScrollbar = value;

            if (m_VerticalScrollbar != null)
            {
                m_VerticalScrollbar.onValueChanged.AddListener(SetVerticalNormalizedPosition);
            }
            SetDirtyCaching();
        }
    }

    // RVA: 0x1738E10
    public ScrollbarVisibility horizontalScrollbarVisibility
    {
        get { return m_HorizontalScrollbarVisibility; }
        set { m_HorizontalScrollbarVisibility = value; SetDirtyCaching(); }   // RVA: 0x1738E18
    }

    // RVA: 0x1738E20
    public ScrollbarVisibility verticalScrollbarVisibility
    {
        get { return m_VerticalScrollbarVisibility; }
        set { m_VerticalScrollbarVisibility = value; SetDirtyCaching(); }   // RVA: 0x1738E28
    }

    // RVA: 0x1738E30
    public float horizontalScrollbarSpacing
    {
        get { return m_HorizontalScrollbarSpacing; }
        set { m_HorizontalScrollbarSpacing = value; SetDirty(); }   // RVA: 0x1738E38
    }

    // RVA: 0x1738ED8
    public float verticalScrollbarSpacing
    {
        get { return m_VerticalScrollbarSpacing; }
        set { m_VerticalScrollbarSpacing = value; SetDirty(); }   // RVA: 0x1738EE0
    }

    // RVA: 0x1738EE8
    public ScrollRectEvent onValueChanged
    {
        get { return m_OnValueChanged; }
        set { m_OnValueChanged = value; }   // RVA: 0x1738EF0
    }

    // RVA: 0x1738EF8
    public ScrollRenderEvent onItemRender
    {
        get { return m_OnItemRender; }
        set { m_OnItemRender = value; }   // RVA: 0x1738F00
    }

    // RVA: 0x1738F08
    public ScrollChangeEvent onScrollChange
    {
        get { return m_OnScrollChange; }
        set { m_OnScrollChange = value; }   // RVA: 0x1738F10
    }

    // RVA: 0x1738F18
    public Vector2 velocity
    {
        get { return m_Velocity; }
        set { m_Velocity = value; }   // RVA: 0x1738F24
    }

    // RVA: 0x1738F30
    private RectTransform rectTransform
    {
        get
        {
            if (m_Rect == null)
            {
                m_Rect = GetComponent<RectTransform>();
            }
            return m_Rect;
        }
    }

    // RVA: 0x1738FC8
    public AutoScrollState autoScrollState
    {
        get { return m_AutoScrollState; }
    }

    // RVA: 0x1738FD0
    protected UIScrollTest()
    {
        m_MotionType = MotionType.Vertical;
        m_Elasticity = 0.1f;
        m_Inertia = true;
        m_DecelerationRate = 0.135f;
        m_ScrollSensitivity = 1f;
        m_FixedCount = 1;
        m_AttachSnap = new AttachSnap { VelocityThreshold = 10f, Duration = 1f };
        m_ScaleAnimation = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0.5f));
        m_OnValueChanged = new ScrollRectEvent();
        m_OnItemRender = new ScrollRenderEvent();
        m_OnScrollChange = new ScrollChangeEvent();
        m_PointerStartLocalCursor = Vector2.zero;
        m_ContentStartPosition = Vector2.zero;
        m_PrevPosition = Vector2.zero;
    }

    // RVA: 0x173929C
    void ICanvasElement.Rebuild(CanvasUpdate executing)
    {
        if (executing == CanvasUpdate.Prelayout)
        {
            UpdateCachedData();
        }
        else if (executing == CanvasUpdate.PostLayout)
        {
            UpdateBounds();
            UpdateScrollbars(Vector2.zero);
            UpdatePrevData();
            m_HasRebuiltLayout = true;
        }
    }

    // RVA: 0x1739D50
    void ICanvasElement.LayoutComplete()
    {
        if (IsActive() && !m_HasInit && m_ViewPort.rect.size.x > 0f && m_ViewPort.rect.size.y > 0f)
            StartCoroutine(RebuildList());
    }

    // RVA: 0x1739E74
    void ICanvasElement.GraphicUpdateComplete()
    {
    }

    // RVA: 0x1739350
    private void UpdateCachedData()
    {
        if (m_ViewPort == null) return;
        Transform root = transform;
        m_HorizontalScrollbarRect = m_HorizontalScrollbar != null
            ? m_HorizontalScrollbar.transform as RectTransform : null;
        m_VerticalScrollbarRect = m_VerticalScrollbar != null
            ? m_VerticalScrollbar.transform as RectTransform : null;

        bool viewIsChild = viewport.parent == root;
        bool hScrollbarIsChild = !m_HorizontalScrollbarRect || m_HorizontalScrollbarRect.parent == root;
        bool vScrollbarIsChild = !m_VerticalScrollbarRect || m_VerticalScrollbarRect.parent == root;
        bool allChildren = viewIsChild && hScrollbarIsChild && vScrollbarIsChild;
        m_HSliderExpand = allChildren && m_HorizontalScrollbarRect
            && m_HorizontalScrollbarVisibility == ScrollbarVisibility.AutoHideAndExpandViewport;
        m_VSliderExpand = allChildren && m_VerticalScrollbarRect
            && m_VerticalScrollbarVisibility == ScrollbarVisibility.AutoHideAndExpandViewport;
        m_HSliderHeight = m_HorizontalScrollbarRect != null ? m_HorizontalScrollbarRect.rect.height : 0f;
        m_VSliderWidth = m_VerticalScrollbarRect != null ? m_VerticalScrollbarRect.rect.width : 0f;
    }

    // RVA: 0x1739E78
    protected override void OnEnable()
    {
        base.OnEnable();
        if (m_HorizontalScrollbar) m_HorizontalScrollbar.onValueChanged.AddListener(SetHorizontalNormalizedPosition);
        if (m_VerticalScrollbar) m_VerticalScrollbar.onValueChanged.AddListener(SetVerticalNormalizedPosition);
        if (m_ViewPort == null)
        {
            Transform view = transform.Find("Viewport");
            m_ViewPort = view ? view as RectTransform : rectTransform;
        }
        CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
    }

    // RVA: 0x173A0C8
    protected override void OnDisable()
    {
        CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild(this);

        if (m_HorizontalScrollbar != null)
        {
            m_HorizontalScrollbar.onValueChanged.RemoveListener(SetHorizontalNormalizedPosition);
        }
        if (m_VerticalScrollbar != null)
        {
            m_VerticalScrollbar.onValueChanged.RemoveListener(SetVerticalNormalizedPosition);
        }
        m_HasRebuiltLayout = false;
        m_Tracker.Clear();
        m_Velocity = Vector2.zero;
        LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
        base.OnDisable();
    }

    // RVA: 0x173A2DC
    public override bool IsActive()
    {
        return base.IsActive() && m_Content != null;
    }

    // RVA: 0x173A36C
    private void EnsureLayoutHasRebuilt()
    {
        if (!m_HasRebuiltLayout && !CanvasUpdateRegistry.IsRebuildingLayout())
        {
            Canvas.ForceUpdateCanvases();
        }
    }

    // RVA: 0x173A3F0
    public void StopMovement()
    {
        m_Velocity = Vector2.zero;
    }

    // RVA: 0x173A460
    public void OnScroll(PointerEventData data)
    {
        if (!IsActive())
        {
            return;
        }

        EnsureLayoutHasRebuilt();
        UpdateBounds();

        Vector2 delta = data.scrollDelta;
        delta.y = -delta.y;
        if (m_MotionType == MotionType.Vertical)
        {
            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y)) delta.y = delta.x;
            delta.x = 0f;
        }
        if (m_MotionType == MotionType.Horizontal)
        {
            if (Mathf.Abs(delta.y) > Mathf.Abs(delta.x)) delta.x = delta.y;
            delta.y = 0f;
        }

        Vector2 position = m_Content.anchoredPosition + delta * m_ScrollSensitivity;
        if (m_MovementType == MovementType.Clamped)
            position += CalculateOffset(position - m_Content.anchoredPosition);
        SetContentAnchoredPosition(position);
        UpdateBounds();
    }

    // RVA: 0x173A9C0
    public void OnInitializePotentialDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        m_Velocity = Vector2.zero;
    }

    // RVA: 0x173AA4C
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || !IsActive()) return;
        UpdateBounds();
        m_PointerStartLocalCursor = Vector2.zero;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, eventData.position,
            eventData.pressEventCamera, out m_PointerStartLocalCursor);
        m_ContentStartPosition = m_Content.anchoredPosition;
        m_Dragging = true;
    }

    // RVA: 0x173AB74
    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        m_Dragging = false;
    }

    // RVA: 0x173AB98
    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || !IsActive())
        {
            return;
        }

        Vector2 localCursor;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, eventData.position,
            eventData.pressEventCamera, out localCursor))
        {
            return;
        }

        UpdateBounds();
        Vector2 position = m_ContentStartPosition + (localCursor - m_PointerStartLocalCursor);
        Vector2 offset = CalculateOffset(position - m_Content.anchoredPosition);
        position += offset;
        if (m_MovementType == MovementType.Elastic)
        {
            if (offset.x != 0f) position.x -= RubberDelta(offset.x, m_ViewBounds.size.x);
            if (offset.y != 0f) position.y -= RubberDelta(offset.y, m_ViewBounds.size.y);
        }
        SetContentAnchoredPosition(position);
    }

    // RVA: 0x173A898
    protected void SetContentAnchoredPosition(Vector2 position)
    {
        if (m_MotionType != MotionType.Horizontal)
        {
            position.x = m_Content.anchoredPosition.x;
        }
        if (m_MotionType != MotionType.Vertical)
        {
            position.y = m_Content.anchoredPosition.y;
        }

        if (position != m_Content.anchoredPosition)
        {
            m_Content.anchoredPosition = position;
            UpdateBounds();
        }
    }

    // RVA: 0x173AE48
    protected void LateUpdate()
    {
        if (m_Content == null)
        {
            return;
        }

        EnsureLayoutHasRebuilt();
        UpdateBounds();

        float dt = Time.unscaledDeltaTime;
        Vector2 offset = CalculateOffset(Vector2.zero);
        if ((m_Dragging || offset != Vector2.zero || m_Velocity != Vector2.zero) && !isMoving)
        {
            m_OnScrollChange.Invoke(true);
            isMoving = true;
        }

        if (m_AutoScrollState.Enable)
        {
            float t = Mathf.Clamp01((Time.unscaledTime - m_AutoScrollState.StartTime)
                / Mathf.Max(m_AutoScrollState.Duration, float.Epsilon));
            float progress = EaseInOutCubic(0f, 1f, t);
            SetContentAnchoredPosition(Vector2.Lerp(m_Content.anchoredPosition,
                m_AutoScrollState.EndScrollPosition, progress));
            if (Vector2.Distance(m_Content.anchoredPosition, m_AutoScrollState.EndScrollPosition) <= 0.1)
            {
                SetContentAnchoredPosition(m_AutoScrollState.EndScrollPosition);
                m_AutoScrollState.Enable = false;
                onChanged?.Invoke(GetSelectIdx());
                isMoving = false;
                m_OnScrollChange.Invoke(false);
            }
        }
        else if (!m_Dragging && (offset != Vector2.zero || m_Velocity != Vector2.zero))
        {
            Vector2 position = m_Content.anchoredPosition;
            if (m_MovementType == MovementType.Elastic && offset != Vector2.zero)
            {
                if (m_AutoAttach)
                    ScrollTo(int.MaxValue, m_AttachSnap.Duration);
                else
                {
                    Vector2 speed = m_Velocity;
                    position = Vector2.SmoothDamp(m_Content.anchoredPosition, m_Content.anchoredPosition + offset,
                        ref speed, m_Elasticity, float.PositiveInfinity, dt);
                    m_Velocity = speed;
                }
            }
            else if (m_Inertia)
            {
                m_Velocity.x *= Mathf.Pow(m_DecelerationRate, dt);
                m_Velocity.y *= Mathf.Pow(m_DecelerationRate, dt);
                position += m_Velocity * dt;
                if (m_AutoAttach && m_Velocity.magnitude <= m_AttachSnap.VelocityThreshold)
                    ScrollTo(int.MaxValue, m_AttachSnap.Duration);
            }
            else m_Velocity = Vector2.zero;

            if (m_Velocity != Vector2.zero)
            {
                if (m_MovementType == MovementType.Clamped)
                {
                    offset = CalculateOffset(position - m_Content.anchoredPosition);
                    position += offset;
                }
                SetContentAnchoredPosition(position);
            }
        }

        if (m_Dragging && m_Inertia)
        {
            Vector3 speed = (m_Content.anchoredPosition - m_PrevPosition) / dt;
            m_Velocity = Vector3.Lerp(m_Velocity, speed, dt * 10f);
            if (m_Velocity == Vector2.zero) m_Velocity = new Vector2(0.001f, 0.001f);
        }

        if (m_ViewBounds != m_PrevViewBounds || m_ContentBounds != m_PrevContentBounds
            || m_Content.anchoredPosition != m_PrevPosition)
        {
            UpdateScrollbars(offset);
            m_OnValueChanged.Invoke(normalizedPosition);
            UpdatePrevData();
            UpdatePosition();
            if (!m_ScaleCurve) return;
            float view = GetViewSize();
            int count = m_VirtualItems.Count;
            for (int i = 0; i < count; i++)
            {
                ItemInfo item = m_VirtualItems[i];
                if (!item.active) continue;
                Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(m_ViewPort, item.transform);
                float center = m_MotionType == MotionType.Horizontal ? bounds.center.x : bounds.center.y;
                item.set_scale(m_ScaleAnimation.Evaluate(Mathf.Abs(center) / view));
            }
        }
    }

    // RVA: 0x1739C6C
    private void UpdatePrevData()
    {
        if (m_Content != null)
        {
            m_PrevPosition = m_Content.anchoredPosition;
        }
        else
        {
            m_PrevPosition = Vector2.zero;
        }

        m_PrevContentBounds = m_ContentBounds;
        m_PrevViewBounds = m_ViewBounds;
    }

    // RVA: 0x1739A4C
    private void UpdateScrollbars(Vector2 offset)
    {
        if (m_HorizontalScrollbar != null)
        {
            m_HorizontalScrollbar.size = m_ContentBounds.size.x > 0f
                ? Mathf.Clamp01((m_ViewBounds.size.x - Mathf.Abs(offset.x)) / m_ContentBounds.size.x) : 1f;
            m_HorizontalScrollbar.value = horizontalNormalizedPosition;
        }
        if (m_VerticalScrollbar != null)
        {
            m_VerticalScrollbar.size = m_ContentBounds.size.y > 0f
                ? Mathf.Clamp01((m_ViewBounds.size.y - Mathf.Abs(offset.y)) / m_ContentBounds.size.y) : 1f;
            m_VerticalScrollbar.value = verticalNormalizedPosition;
        }
    }

    // RVA: 0x173BA9C
    public Vector2 normalizedPosition
    {
        get { return new Vector2(horizontalNormalizedPosition, verticalNormalizedPosition); }
        // RVA: 0x173C26C
        set
        {
            SetNormalizedPosition(value.x, 0);
            SetNormalizedPosition(value.y, 1);
        }
    }

    // RVA: 0x173C0F4
    public float horizontalNormalizedPosition
    {
        get
        {
            UpdateBounds();
            if (m_ContentBounds.size.x <= m_ViewBounds.size.x)
                return m_ViewBounds.min.x > m_ContentBounds.min.x ? 1f : 0f;
            return (m_ViewBounds.min.x - m_ContentBounds.min.x) / (m_ContentBounds.size.x - m_ViewBounds.size.x);
        }
        // RVA: 0x173C4C0
        set { SetNormalizedPosition(value, 0); }
    }

    // RVA: 0x173C1B0
    public float verticalNormalizedPosition
    {
        get
        {
            UpdateBounds();
            if (m_ContentBounds.size.y <= m_ViewBounds.size.y)
                return m_ViewBounds.min.y > m_ContentBounds.min.y ? 1f : 0f;
            return (m_ViewBounds.min.y - m_ContentBounds.min.y) / (m_ContentBounds.size.y - m_ViewBounds.size.y);
        }
        // RVA: 0x173C4C8
        set { SetNormalizedPosition(value, 1); }
    }

    // RVA: 0x173C4D0
    private void SetHorizontalNormalizedPosition(float value)
    {
        SetNormalizedPosition(value, 0);
    }

    // RVA: 0x173C4D8
    private void SetVerticalNormalizedPosition(float value)
    {
        SetNormalizedPosition(value, 1);
    }

    // RVA: 0x173C2A8
    private void SetNormalizedPosition(float value, int axis)
    {
        EnsureLayoutHasRebuilt();
        UpdateBounds();

        float hidden = m_ContentBounds.size[axis] - m_ViewBounds.size[axis];
        float min = m_ViewBounds.min[axis] - hidden * value;
        float next = min + m_Content.localPosition[axis] - m_ContentBounds.min[axis];
        Vector3 pos = m_Content.localPosition;
        if (Mathf.Abs(pos[axis] - next) > 0.01f)
        {
            pos[axis] = next;
            m_Content.localPosition = pos;
            m_Velocity[axis] = 0f;
            UpdateBounds();
        }
    }

    // RVA: 0x173AD9C
    private float RubberDelta(float overStretching, float viewSize)
    {
        return (1f - 1f / (Mathf.Abs(overStretching) * 0.55f / viewSize + 1f)) * viewSize
            * Mathf.Sign(overStretching);
    }

    // RVA: 0x173C4E0
    protected override void OnRectTransformDimensionsChange()
    {
        SetDirty();
    }

    // RVA: 0x173C4E4
    private bool hScrollingNeeded
    {
        get
        {
            return !Application.isPlaying
                || m_ContentBounds.size.x > m_ViewBounds.size.x + 0.01f;
        }
    }

    // RVA: 0x173C54C
    private bool vScrollingNeeded
    {
        get
        {
            return !Application.isPlaying
                || m_ContentBounds.size.y > m_ViewBounds.size.y + 0.01f;
        }
    }

    // RVA: 0x173C5B4
    public virtual void SetLayoutHorizontal()
    {
        m_Tracker.Clear();
        if (m_HSliderExpand || m_VSliderExpand)
        {
            m_Tracker.Add(this, m_ViewPort, DrivenTransformProperties.Anchors |
                DrivenTransformProperties.SizeDelta | DrivenTransformProperties.AnchoredPosition);
            m_ViewPort.anchorMin = Vector2.zero;
            m_ViewPort.anchorMax = Vector2.one;
            m_ViewPort.sizeDelta = Vector2.zero;
            m_ViewPort.anchoredPosition = Vector2.zero;
            LayoutRebuilder.ForceRebuildLayoutImmediate(m_Content);
            m_ViewBounds = new Bounds(m_ViewPort.rect.center, m_ViewPort.rect.size);
            m_ContentBounds = GetBounds();
            if (m_VSliderExpand && vScrollingNeeded)
            {
                m_ViewPort.sizeDelta = new Vector2(-(m_VSliderWidth + m_VerticalScrollbarSpacing), m_ViewPort.sizeDelta.y);
                LayoutRebuilder.ForceRebuildLayoutImmediate(m_Content);
                m_ViewBounds = new Bounds(m_ViewPort.rect.center, m_ViewPort.rect.size);
                m_ContentBounds = GetBounds();
            }
        }
        if (m_HSliderExpand && hScrollingNeeded)
        {
            m_ViewPort.sizeDelta = new Vector2(m_ViewPort.sizeDelta.x, -(m_HSliderHeight + m_HorizontalScrollbarSpacing));
            m_ViewBounds = new Bounds(m_ViewPort.rect.center, m_ViewPort.rect.size);
            m_ContentBounds = GetBounds();
        }
        if (m_VSliderExpand && vScrollingNeeded && m_ViewPort.sizeDelta.x == 0f && m_ViewPort.sizeDelta.y < 0f)
            m_ViewPort.sizeDelta = new Vector2(-(m_VSliderWidth + m_VerticalScrollbarSpacing), m_ViewPort.sizeDelta.y);
    }

    // RVA: 0x173CDBC
    public virtual void SetLayoutVertical()
    {
        UpdateScrollbarLayout();
        m_ViewBounds = new Bounds(m_ViewPort.rect.center, m_ViewPort.rect.size);
        m_ContentBounds = GetBounds();
    }

    // RVA: 0x173D238
    private void UpdateScrollbarVisibility()
    {
        if (m_VerticalScrollbar && m_VerticalScrollbarVisibility != ScrollbarVisibility.Permanent
            && m_VerticalScrollbar.gameObject.activeSelf != vScrollingNeeded)
            m_VerticalScrollbar.gameObject.SetActive(vScrollingNeeded);
        if (m_HorizontalScrollbar && m_HorizontalScrollbarVisibility != ScrollbarVisibility.Permanent
            && m_HorizontalScrollbar.gameObject.activeSelf != hScrollingNeeded)
            m_HorizontalScrollbar.gameObject.SetActive(hScrollingNeeded);
    }

    // RVA: 0x173CF10
    private void UpdateScrollbarLayout()
    {
        if (m_VSliderExpand && m_HorizontalScrollbar)
        {
            var bar = m_HorizontalScrollbarRect;
            m_Tracker.Add(this, bar, DrivenTransformProperties.AnchorMinX | DrivenTransformProperties.AnchorMaxX
                | DrivenTransformProperties.AnchoredPositionX | DrivenTransformProperties.SizeDeltaX);
            bar.anchorMin = new Vector2(0f, bar.anchorMin.y);
            bar.anchorMax = new Vector2(1f, bar.anchorMax.y);
            bar.anchoredPosition = new Vector2(0f, bar.anchoredPosition.y);
            bar.sizeDelta = new Vector2(vScrollingNeeded ? -(m_VSliderWidth + m_VerticalScrollbarSpacing) : 0f,
                bar.sizeDelta.y);
        }

        if (m_HSliderExpand && m_VerticalScrollbar)
        {
            var bar = m_VerticalScrollbarRect;
            m_Tracker.Add(this, bar, DrivenTransformProperties.AnchorMinY | DrivenTransformProperties.AnchorMaxY
                | DrivenTransformProperties.AnchoredPositionY | DrivenTransformProperties.SizeDeltaY);
            bar.anchorMin = new Vector2(bar.anchorMin.x, 0f);
            bar.anchorMax = new Vector2(bar.anchorMax.x, 1f);
            bar.anchoredPosition = new Vector2(bar.anchoredPosition.x, 0f);
            bar.sizeDelta = new Vector2(bar.sizeDelta.x,
                hScrollingNeeded ? -(m_HSliderHeight + m_HorizontalScrollbarSpacing) : 0f);
        }
    }

    // RVA: 0x1739748
    private void UpdateBounds()
    {
        if (m_ViewPort == null) return;
        m_ViewBounds = new Bounds(m_ViewPort.rect.center, m_ViewPort.rect.size);
        m_ContentBounds = GetBounds();
        if (m_Content == null) return;
        Vector3 size = m_ContentBounds.size;
        Vector3 center = m_ContentBounds.center;
        Vector3 extra = m_ViewBounds.size - size;
        if (extra.x > 0f)
        {
            center.x -= extra.x * (m_Content.pivot.x - 0.5f);
            size.x = m_ViewBounds.size.x;
        }
        if (extra.y > 0f)
        {
            center.y -= extra.y * (m_Content.pivot.y - 0.5f);
            size.y = m_ViewBounds.size.y;
        }
        m_ContentBounds.size = size;
        m_ContentBounds.center = center;
    }

    // RVA: 0x173CB14
    private Bounds GetBounds()
    {
        if (m_Content == null) return new Bounds();
        Vector3 min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        Vector3 max = new Vector3(float.MinValue, float.MinValue, float.MinValue);
        Matrix4x4 matrix = m_ViewPort.worldToLocalMatrix;
        m_Content.GetWorldCorners(m_Corners);
        for (int i = 0; i < 4; i++)
        {
            Vector3 p = matrix.MultiplyPoint3x4(m_Corners[i]);
            min = Vector3.Min(p, min);
            max = Vector3.Max(p, max);
        }
        Bounds bounds = new Bounds(min, Vector3.zero);
        bounds.Encapsulate(max);
        return bounds;
    }

    // RVA: 0x173A6B8
    private Vector2 CalculateOffset(Vector2 delta)
    {
        if (m_MovementType == MovementType.Unrestricted)
        {
            return Vector2.zero;
        }

        Vector2 offset = Vector2.zero;
        Vector2 min = m_ContentBounds.min;
        Vector2 max = m_ContentBounds.max;

        if (m_MotionType == MotionType.Horizontal)
        {
            min.x += delta.x;
            max.x += delta.x;
            if (min.x > m_ViewBounds.min.x) offset.x = m_ViewBounds.min.x - min.x;
            else if (max.x < m_ViewBounds.max.x) offset.x = m_ViewBounds.max.x - max.x;
        }
        if (m_MotionType == MotionType.Vertical)
        {
            min.y += delta.y;
            max.y += delta.y;
            if (max.y < m_ViewBounds.max.y) offset.y = m_ViewBounds.max.y - max.y;
            else if (min.y > m_ViewBounds.min.y) offset.y = m_ViewBounds.min.y - min.y;
        }

        return offset;
    }

    // RVA: 0x1738E40
    protected void SetDirty()
    {
        if (!IsActive())
        {
            return;
        }

        LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
    }

    // RVA: 0x173816C
    protected void SetDirtyCaching()
    {
        if (!IsActive())
        {
            return;
        }

        CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
        LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
    }

    // RVA: 0x173C090
    private float GetViewSize()
    {
        return m_MotionType == MotionType.Vertical ? m_ViewPort.rect.height : m_ViewPort.rect.width;
    }

    // RVA: 0x173D3C0
    private float GetCellSize(int axis = -1)
    {
        if (axis == -1) axis = m_MotionType == MotionType.Horizontal ? 0 : 1;
        return m_ItemSize[axis] + m_Space[axis];
    }

    // RVA: 0x173BAF4
    private void UpdatePosition(bool forceRender = false)
    {
        int line = GetLoopIndex();
        if (line == m_CurLine && !forceRender) return;
        m_CurLine = line;
        m_StartIdx = (int)m_FixedCount * line;
        m_EndIdx = m_StartIdx + m_MaxInit;
        if (!m_Loop && m_EndIdx >= m_NumItems) m_EndIdx = (int)m_NumItems;

        tmpContains.Clear();
        tmpPool.Clear();
        int count = m_VirtualItems.Count;
        if (count == 0) return;
        for (int i = 0; i < count; i++)
        {
            ItemInfo item = m_VirtualItems[i];
            item.active = item.virtualIndex >= m_StartIdx && item.virtualIndex < m_EndIdx;
            if (item.active) tmpContains.Add(item.virtualIndex, item);
            else tmpPool.Enqueue(item);
            item.renderable = false;
        }

        for (int start = m_StartIdx; start < m_EndIdx; start += (int)m_FixedCount, line++)
        {
            for (int slot = 0; slot < m_FixedCount && start + slot < m_EndIdx; slot++)
            {
                int index = start + slot;
                if (tmpContains.ContainsKey(index))
                {
                    tmpContains[index].renderable = forceRender;
                    continue;
                }
                ItemInfo item = tmpPool.Dequeue();
                if (m_MotionType == MotionType.Vertical)
                {
                    Vector2 pos = new Vector2((slot + 0.5f) * m_ItemSize.x + slot * m_Space.x,
                        -(line + 0.5f) * m_ItemSize.y - line * m_Space.y);
                    item.position = pos + new Vector2(margin.left, m_Loop ? 0 : -margin.top);
                }
                else
                {
                    Vector2 pos = new Vector2((line + 0.5f) * m_ItemSize.x + line * m_Space.x,
                        -(slot + 0.5f) * m_ItemSize.y - slot * m_Space.y);
                    item.position = pos + new Vector2(m_Loop ? 0 : margin.left, margin.top);
                }
                item.UpdateIndex(index, m_NumItems);
                item.active = item.renderable = true;
            }
        }

        for (int i = 0; i < count; i++)
        {
            ItemInfo item = m_VirtualItems[i];
            item.UpdateActive();
            if (item.renderable) m_OnItemRender.Invoke(item.actualIndex, item.transform);
            item.renderable = false;
        }
    }

    // RVA: 0x173D6BC
    private Vector2 CalculateClosestPosition(int target)
    {
        Vector2 result = Vector2.zero;
        bool horizontal = m_MotionType == MotionType.Horizontal;
        int index = target == int.MaxValue
            ? GetLoopIndex(GetCellSize() * (horizontal ? -0.5f : 0.5f))
            : GetClosestLoopIndex(target);
        if (horizontal)
            result.x = -((m_Loop ? 0 : margin.left) + m_ItemSize.x * index + m_Space.x * (index - 1));
        else
            result.y = (m_Loop ? 0 : margin.top) + m_ItemSize.y * index + m_Space.y * (index - 1);
        return result;
    }

    // RVA: 0x173D970
    private int GetClosestLoopIndex(int index)
    {
        int length = (int)m_NumItems;
        int delta = GetLoopPosition(index, length) - GetLoopPosition(m_CurLine, length);
        if (Mathf.Abs(delta) > m_NumItems / 2)
            delta = (int)Mathf.Sign(-delta) * (length - Mathf.Abs(delta));
        return m_CurLine + delta;
    }

    // RVA: 0x173DB0C
    public void BackTop()
    {
        ScrollTo(0, 0f);
    }

    // RVA: 0x173B9C8
    public void ScrollTo(int index, float duration)
    {
        m_Velocity = Vector2.zero;
        m_AutoScrollState.Enable = true;
        m_AutoScrollState.Duration = duration;
        m_AutoScrollState.StartTime = Time.unscaledTime;
        m_AutoScrollState.EndScrollPosition = CalculateClosestPosition(index);
    }

    // RVA: 0x173DAD8
    private int GetLoopPosition(int index, int length)
    {
        if (index < 0) return length - 1 + (index + 1) % length;
        return index > length - 1 ? index % length : index;
    }

    // RVA: 0x173824C
    private void SetPrefab(RectTransform rt)
    {
        int count = m_VirtualItems.Count;
        for (int i = 0; i < count; i++)
        {
            ItemInfo item = m_VirtualItems[0];
            m_VirtualItems.RemoveAt(0);
            item.Destroy();
        }
        m_ItemSize = Vector2.zero;
        m_Prefab = rt;
        if (rt == null) return;
        rt.gameObject.SetActive(false);
        Vector2 size = rt.sizeDelta;
        if (m_ItemSize.x <= 0f) m_ItemSize.x = size.x;
        if (m_ItemSize.y <= 0f) m_ItemSize.y = size.y;
    }

    // RVA: 0x17383C4
    private void SetNumItems(uint num)
    {
        m_NumItems = num;
        if (!Application.isPlaying || !m_HasInit || !m_Content || !m_Prefab || !m_ViewPort) return;
        int capacity = m_Loop ? m_MaxInit : Mathf.Min((int)num, m_MaxInit);
        for (int i = m_VirtualItems.Count; i < capacity; i++)
            m_VirtualItems.Add(new ItemInfo(CreateItem()));

        m_TotalLine = Mathf.CeilToInt((float)num / m_FixedCount);
        float width, height;
        if (m_MotionType == MotionType.Horizontal)
        {
            width = margin.left + margin.right + m_ItemSize.x * m_TotalLine
                + m_Space.x * Mathf.Clamp(m_TotalLine, 0, m_TotalLine - 1);
            height = margin.top + margin.bottom + m_ItemSize.y * m_FixedCount
                + m_Space.y * Mathf.Clamp(m_FixedCount, 0f, m_FixedCount - 1);
            if (m_ViewPort.rect.height > height) height = m_ViewPort.rect.height;
        }
        else
        {
            width = margin.left + margin.right + m_ItemSize.x * m_FixedCount
                + m_Space.x * Mathf.Clamp(m_FixedCount, 0f, m_FixedCount - 1);
            height = margin.top + margin.bottom + m_ItemSize.y * m_TotalLine
                + m_Space.y * Mathf.Clamp(m_TotalLine, 0, m_TotalLine - 1);
            if (m_ViewPort.rect.width > width) width = m_ViewPort.rect.width;
        }
        m_Content.sizeDelta = new Vector2(width, height);
        UpdatePosition(true);
    }

    // RVA: 0x17389E4
    private void SetLoop(bool isLoop)
    {
        if (isLoop)
            for (int i = m_VirtualItems.Count; i < m_MaxInit; i++)
                m_VirtualItems.Add(new ItemInfo(CreateItem()));
        m_Loop = isLoop;
        UpdatePosition(true);
    }

    // RVA: 0x1739E04
    private IEnumerator RebuildList()
    {
        // MoveNext: 0x1B1C7C0
        if (!Application.isPlaying || !m_HasInit || !m_Content || !m_Prefab || !m_ViewPort)
            yield return null;
        yield return new WaitForEndOfFrame();
        m_Content.anchorMin = new Vector2(0f, 1f);
        m_Content.anchorMax = new Vector2(0f, 1f);
        m_Content.pivot = new Vector2(0f, 1f);
        SetPrefab(m_Prefab);
        m_MaxInit = (Mathf.CeilToInt(GetViewSize() / GetCellSize()) + 1) * (int)m_FixedCount;
        var fitter = m_Content.GetComponent<ContentSizeFitter>();
        if (fitter != null) fitter.enabled = false;
        var layout = m_Content.GetComponent<LayoutGroup>();
        if (layout != null) layout.enabled = false;
        m_HasInit = true;
        SetNumItems(m_NumItems);
    }

    // RVA: 0x173DCA8
    public void ResetList()
    {
        StartCoroutine(RebuildList());
    }

    // RVA: 0x173DCA0
    public void RefreshList()
    {
        UpdatePosition(true);
    }

    // RVA: 0x173D424
    private int GetLoopIndex(float offset = 0f)
    {
        bool horizontal = m_MotionType == MotionType.Horizontal;
        float position = Mathf.Round(horizontal ? m_Content.anchoredPosition.x : m_Content.anchoredPosition.y) + offset;
        if (m_Loop) return Mathf.FloorToInt((horizontal ? -position : position) / GetCellSize());
        if (horizontal)
        {
            if (position >= 0f) return 0;
            return Mathf.FloorToInt(Mathf.Abs(position + m_Margin.left) / GetCellSize());
        }
        if (position < 0f) return 0;
        return Mathf.FloorToInt(Mathf.Abs(position - m_Margin.top) / GetCellSize());
    }

    // RVA: 0x173DB18
    private RectTransform CreateItem()
    {
        if (!m_Prefab) return null;
        GameObject item = Instantiate(m_Prefab.gameObject);
        item.transform.SetParent(m_Content);
        item.transform.localScale = Vector3.one;
        item.transform.localPosition = Vector3.one;
        return item.transform as RectTransform;
    }

    // RVA: 0x173B928
    private float EaseInOutCubic(float start, float end, float value)
    {
        value /= 0.5f;
        if (value < 1f)
        {
            return (end - start) * 0.5f * value * value * value + start;
        }

        value -= 2f;
        return (end - start) * 0.5f * (value * value * value + 2f) + start;
    }

    // RVA: 0x173B980
    public int GetSelectIdx()
    {
        int length = (int)m_NumItems;
        int value = m_CurLine % length + 1;
        if (m_CurLine < 0) return value < 1 ? value + length : value;
        return value > length ? value - length : value;
    }

    // RVA: 0x173DCD4
    public void SetItemsState(bool gray)
    {
        if (m_VirtualItems == null) return;
        for (int i = 0; i < m_VirtualItems.Count; i++)
        {
            m_VirtualItems[i].text.color = gray ? Color.gray : Color.black;
        }
    }

    // RVA: 0x173DDF0
    Transform ICanvasElement.transform
    {
        get { return transform; }
    }
}
