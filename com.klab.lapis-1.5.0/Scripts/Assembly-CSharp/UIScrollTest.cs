// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIScrollTest
//  来源：dump_model.json + IDA ARM64（字段布局与 123 个方法签名）
//  说明：滚动/拖拽/边界/归一化与滚动条逻辑按 ScrollRect 同名实现还原；
//        循环列表虚拟化、自动吸附、滚动条展开等条目逻辑按字段与方法名还原，
//        方法/属性均带 RVA 对照注释，布局、拖拽与吸附流程按 ARM64 还原。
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
        get { return m_Margin; }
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
        m_Rect = rectTransform;
        m_HorizontalScrollbarRect = m_HorizontalScrollbar != null
            ? m_HorizontalScrollbar.transform as RectTransform : null;
        m_VerticalScrollbarRect = m_VerticalScrollbar != null
            ? m_VerticalScrollbar.transform as RectTransform : null;

        bool viewIsChild = viewport != null && viewport.parent == transform;
        bool hScrollbarIsChild = m_HorizontalScrollbarRect != null && m_HorizontalScrollbarRect.parent == transform;
        bool vScrollbarIsChild = m_VerticalScrollbarRect != null && m_VerticalScrollbarRect.parent == transform;

        m_HSliderExpand = (m_HorizontalScrollbarVisibility == ScrollbarVisibility.AutoHideAndExpandViewport)
            && !viewIsChild && hScrollbarIsChild;
        m_VSliderExpand = (m_VerticalScrollbarVisibility == ScrollbarVisibility.AutoHideAndExpandViewport)
            && !viewIsChild && vScrollbarIsChild;
        m_HSliderHeight = m_HorizontalScrollbarRect != null ? m_HorizontalScrollbarRect.rect.height : 0f;
        m_VSliderWidth = m_VerticalScrollbarRect != null ? m_VerticalScrollbarRect.rect.width : 0f;
    }

    // RVA: 0x1739E78
    protected override void OnEnable()
    {
        base.OnEnable();
        SetDirtyCaching();
    }

    // RVA: 0x173A0C8
    protected override void OnDisable()
    {
        m_Tracker.Clear();
        CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild(this);
        base.OnDisable();

        if (m_HorizontalScrollbar != null)
        {
            m_HorizontalScrollbar.onValueChanged.RemoveListener(SetHorizontalNormalizedPosition);
        }
        if (m_VerticalScrollbar != null)
        {
            m_VerticalScrollbar.onValueChanged.RemoveListener(SetVerticalNormalizedPosition);
        }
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
        m_AutoScrollState.Enable = false;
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

        Vector2 delta = data.scrollDelta * m_ScrollSensitivity;
        if (m_MotionType == MotionType.Vertical)
        {
            delta = new Vector2(0f, delta.y);
        }
        else
        {
            delta = new Vector2(delta.y, 0f);
        }

        SetContentAnchoredPosition(m_Content.anchoredPosition + delta);
        UpdateBounds();
        UpdatePosition(false);
    }

    // RVA: 0x173A9C0
    public void OnInitializePotentialDrag(PointerEventData eventData)
    {
        if (!IsActive())
        {
            return;
        }

        m_Velocity = Vector2.zero;
    }

    // RVA: 0x173AA4C
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!IsActive())
        {
            return;
        }

        if (!RectTransformUtility.RectangleContainsScreenPoint(viewport, eventData.position, eventData.pressEventCamera))
        {
            return;
        }

        m_PointerStartLocalCursor = Vector2.zero;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, eventData.position,
            eventData.pressEventCamera, out m_PointerStartLocalCursor);
        m_ContentStartPosition = m_Content.anchoredPosition;
        m_Dragging = true;
        m_AutoScrollState.Enable = false;
    }

    // RVA: 0x173AB74
    public void OnEndDrag(PointerEventData eventData)
    {
        m_Dragging = false;
    }

    // RVA: 0x173AB98
    public void OnDrag(PointerEventData eventData)
    {
        if (!m_Dragging || !IsActive())
        {
            return;
        }

        Vector2 localCursor;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, eventData.position,
            eventData.pressEventCamera, out localCursor))
        {
            return;
        }

        Vector2 delta = localCursor - m_PointerStartLocalCursor;
        SetContentAnchoredPosition(m_ContentStartPosition + delta);
        UpdateBounds();
        UpdatePosition(false);
    }

    // RVA: 0x173A898
    protected void SetContentAnchoredPosition(Vector2 position)
    {
        if (m_MotionType == MotionType.Vertical)
        {
            position.x = m_Content.anchoredPosition.x;
        }
        else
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

        if (!m_Dragging)
        {
            Vector2 offset = CalculateOffset(Vector2.zero);
            if (m_MovementType == MovementType.Elastic && offset != Vector2.zero)
            {
                Vector2 position = m_Content.anchoredPosition;
                position += offset;
                m_Content.anchoredPosition = position;
                UpdateBounds();
            }
            else if (m_Inertia && m_Velocity != Vector2.zero)
            {
                m_Velocity *= Mathf.Pow(m_DecelerationRate, Time.unscaledDeltaTime);
                if (m_Velocity.sqrMagnitude < 1f)
                {
                    m_Velocity = Vector2.zero;
                }
                m_Content.anchoredPosition += m_Velocity * Time.unscaledDeltaTime;
                UpdateBounds();
            }
        }

        if (m_AutoScrollState.Enable)
        {
            float t = Mathf.Clamp01((Time.unscaledTime - m_AutoScrollState.StartTime)
                / Mathf.Max(0.0001f, m_AutoScrollState.Duration));
            m_Content.anchoredPosition = Vector2.Lerp(m_Content.anchoredPosition,
                m_AutoScrollState.EndScrollPosition, t);
            UpdateBounds();
            if (t >= 1f)
            {
                m_AutoScrollState.Enable = false;
            }
        }

        UpdateScrollbars(CalculateOffset(Vector2.zero));
        UpdatePosition(false);
        UpdatePrevData();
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
            m_HorizontalScrollbar.value = m_ContentBounds.size.x > 0f ? horizontalNormalizedPosition : 1f;
        }
        if (m_VerticalScrollbar != null)
        {
            m_VerticalScrollbar.value = m_ContentBounds.size.y > 0f ? verticalNormalizedPosition : 1f;
        }
        if (m_OnValueChanged != null)
        {
            m_OnValueChanged.Invoke(normalizedPosition);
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
            float hidden = m_ContentBounds.size.x - m_ViewBounds.size.x;
            return hidden <= 0f ? 1f
                : Mathf.Clamp01((m_ViewBounds.min.x - m_ContentBounds.min.x) / hidden);
        }
        // RVA: 0x173C4C0
        set { SetNormalizedPosition(value, 0); }
    }

    // RVA: 0x173C1B0
    public float verticalNormalizedPosition
    {
        get
        {
            float hidden = m_ContentBounds.size.y - m_ViewBounds.size.y;
            return hidden <= 0f ? 1f
                : Mathf.Clamp01((m_ContentBounds.max.y - m_ViewBounds.max.y) / hidden);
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
        if (m_Content == null)
        {
            return;
        }

        EnsureLayoutHasRebuilt();
        UpdateBounds();

        float hidden = m_ContentBounds.size[axis] - m_ViewBounds.size[axis];
        float min = m_ViewBounds.min[axis] - m_ContentBounds.min[axis] - hidden * value;
        Vector3 pos = m_Content.anchoredPosition;
        pos[axis] = min;
        m_Content.anchoredPosition = pos;
        UpdateBounds();
        UpdatePosition(false);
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
            return Application.isPlaying
                || m_ContentBounds.size.x > m_ViewBounds.size.x + 0.01f;
        }
    }

    // RVA: 0x173C54C
    private bool vScrollingNeeded
    {
        get
        {
            return Application.isPlaying
                || m_ContentBounds.size.y > m_ViewBounds.size.y + 0.01f;
        }
    }

    // RVA: 0x173C5B4
    public virtual void SetLayoutHorizontal()
    {
        m_Tracker.Clear();
        UpdateScrollbarVisibility();
    }

    // RVA: 0x173CDBC
    public virtual void SetLayoutVertical()
    {
        m_Tracker.Clear();
        UpdateScrollbarLayout();
        UpdateBounds();
    }

    // RVA: 0x173D238
    private void UpdateScrollbarVisibility()
    {
        if (m_HorizontalScrollbar != null)
        {
            bool need = m_HorizontalScrollbarVisibility == ScrollbarVisibility.Permanent || hScrollingNeeded;
            if (m_HorizontalScrollbar.gameObject.activeSelf != need)
            {
                m_HorizontalScrollbar.gameObject.SetActive(need);
            }
        }

        if (m_VerticalScrollbar != null)
        {
            bool need = m_VerticalScrollbarVisibility == ScrollbarVisibility.Permanent || vScrollingNeeded;
            if (m_VerticalScrollbar.gameObject.activeSelf != need)
            {
                m_VerticalScrollbar.gameObject.SetActive(need);
            }
        }
    }

    // RVA: 0x173CF10
    private void UpdateScrollbarLayout()
    {
        if (m_VSliderExpand && m_VerticalScrollbar != null)
        {
            m_VerticalScrollbarRect.anchoredPosition = new Vector2(
                -m_VSliderWidth - m_VerticalScrollbarSpacing, m_VerticalScrollbarRect.anchoredPosition.y);
        }

        if (m_HSliderExpand && m_HorizontalScrollbar != null)
        {
            m_HorizontalScrollbarRect.anchoredPosition = new Vector2(
                m_HorizontalScrollbarRect.anchoredPosition.x, m_HSliderHeight + m_HorizontalScrollbarSpacing);
        }
    }

    // RVA: 0x1739748
    private void UpdateBounds()
    {
        m_ViewBounds = GetBounds();
        m_ContentBounds = m_Content != null ? new Bounds(m_Content.rect.center, m_Content.rect.size) : new Bounds();
    }

    // RVA: 0x173CB14
    private Bounds GetBounds()
    {
        Bounds bounds = new Bounds();
        if (viewport != null)
        {
            viewport.GetWorldCorners(m_Corners);
            bounds.SetMinMax(m_Corners[0], m_Corners[2]);
        }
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
            float maxOffset = m_ViewBounds.min.x - min.x;
            if (maxOffset > 0f)
            {
                offset.x = m_MovementType == MovementType.Clamped
                    ? maxOffset : RubberDelta(maxOffset, m_ViewBounds.size.x);
            }
            float minOffset = m_ViewBounds.max.x - max.x;
            if (minOffset < 0f)
            {
                offset.x = -RubberDelta(-minOffset, m_ViewBounds.size.x);
            }
        }
        else
        {
            min.y += delta.y;
            max.y += delta.y;
            float maxOffset = m_ViewBounds.max.y - max.y;
            if (maxOffset < 0f)
            {
                offset.y = -RubberDelta(-maxOffset, m_ViewBounds.size.y);
            }
            float minOffset = m_ViewBounds.min.y - min.y;
            if (minOffset > 0f)
            {
                offset.y = m_MovementType == MovementType.Clamped
                    ? minOffset : RubberDelta(minOffset, m_ViewBounds.size.y);
            }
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

        if (!CanvasUpdateRegistry.IsRebuildingLayout())
        {
            LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
        }
        else
        {
            StartCoroutine(DelayedSetDirty(rectTransform));
        }
    }

    private IEnumerator DelayedSetDirty(RectTransform rectTransform)
    {
        yield return null;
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
        m_HasRebuiltLayout = false;
    }

    // RVA: 0x173C090
    private float GetViewSize()
    {
        return viewport != null ? viewport.rect.height : 0f;
    }

    // RVA: 0x173D3C0
    private float GetCellSize(int axis = -1)
    {
        if (axis < 0)
        {
            axis = m_MotionType == MotionType.Vertical ? 1 : 0;
        }

        float size = axis == 0 ? m_ItemSize.x : m_ItemSize.y;
        if (size <= 0f && m_Prefab != null)
        {
            size = axis == 0 ? m_Prefab.rect.width : m_Prefab.rect.height;
        }
        return size;
    }

    // RVA: 0x173BAF4
    private void UpdatePosition(bool forceRender = false)
    {
        if (m_Content == null || m_NumItems == 0)
        {
            return;
        }

        int axis = m_MotionType == MotionType.Vertical ? 1 : 0;
        float cell = GetCellSize(axis) + (axis == 0 ? m_Space.x : m_Space.y);
        if (cell <= 0f)
        {
            return;
        }

        float offset = axis == 0 ? -m_Content.anchoredPosition.x : m_Content.anchoredPosition.y;
        int first = Mathf.Max(0, Mathf.FloorToInt(offset / cell) - 1);
        int viewCount = Mathf.CeilToInt(GetViewSize() / cell) + 3;
        int last = Mathf.Min((int)m_NumItems - 1, first + viewCount);

        m_StartIdx = first;
        m_EndIdx = last;
        m_CurLine = first;

        tmpContains.Clear();
        for (int i = 0; i < m_VirtualItems.Count; i++)
        {
            tmpContains[m_VirtualItems[i].virtualIndex] = m_VirtualItems[i];
        }

        for (int i = first; i <= last; i++)
        {
            ItemInfo info;
            if (!tmpContains.TryGetValue(i, out info))
            {
                info = GetOrCreateItem(i);
                m_VirtualItems.Add(info);
            }

            info.virtualIndex = i;
            info.active = true;
            info.UpdateActive();

            Vector3 pos = axis == 0
                ? new Vector3(i * cell, 0f, 0f)
                : new Vector3(0f, -i * cell, 0f);
            info.position = pos;

            if (m_ScaleCurve && m_ScaleAnimation != null)
            {
                float t = Mathf.InverseLerp(0f, GetViewSize(), Mathf.Abs(offset - i * cell));
                info.set_scale(m_ScaleAnimation.Evaluate(t));
            }

            if (m_OnItemRender != null)
            {
                m_OnItemRender.Invoke(i, info.transform);
            }
        }

        for (int i = m_VirtualItems.Count - 1; i >= 0; i--)
        {
            ItemInfo info = m_VirtualItems[i];
            if (info.virtualIndex < first || info.virtualIndex > last)
            {
                info.active = false;
                info.UpdateActive();
                tmpPool.Enqueue(info);
                m_VirtualItems.RemoveAt(i);
            }
        }

        if (m_OnScrollChange != null && (forceRender || m_StartIdx != first || m_EndIdx != last))
        {
            m_OnScrollChange.Invoke(m_Dragging);
        }

        isMoving = m_Dragging || m_Velocity != Vector2.zero || m_AutoScrollState.Enable;
    }

    private ItemInfo GetOrCreateItem(int virtualIndex)
    {
        ItemInfo info = tmpPool.Count > 0 ? tmpPool.Dequeue() : null;
        if (info == null)
        {
            RectTransform rt = CreateItem();
            info = new ItemInfo(rt);
            info.text = rt != null ? rt.GetComponentInChildren<Text>() : null;
        }

        info.virtualIndex = virtualIndex;
        info.actualIndex = virtualIndex;
        info.active = true;
        return info;
    }

    // RVA: 0x173D6BC
    private Vector2 CalculateClosestPosition(int target)
    {
        float cell = GetCellSize();
        float view = GetViewSize();
        float offset = target * cell;
        float contentLength = m_NumItems * cell;
        float hidden = contentLength - view;
        if (hidden <= 0f)
        {
            return Vector2.zero;
        }

        float value = Mathf.Clamp01((offset - view * 0.5f) / hidden);
        return m_MotionType == MotionType.Vertical
            ? new Vector2(0f, -value * hidden)
            : new Vector2(-value * hidden, 0f);
    }

    // RVA: 0x173D970
    private int GetClosestLoopIndex(int index)
    {
        if (!m_Loop || m_NumItems == 0)
        {
            return Mathf.Clamp(index, 0, (int)m_NumItems - 1);
        }
        return GetLoopPosition(index, (int)m_NumItems);
    }

    // RVA: 0x173DB0C
    public void BackTop()
    {
        ResetList();
        m_Content.anchoredPosition = m_MotionType == MotionType.Vertical
            ? new Vector2(m_Content.anchoredPosition.x, 0f)
            : new Vector2(0f, m_Content.anchoredPosition.y);
        UpdateBounds();
        UpdatePosition(true);
    }

    // RVA: 0x173B9C8
    public void ScrollTo(int index, float duration)
    {
        Vector2 target = CalculateClosestPosition(index);
        if (duration <= 0f)
        {
            m_Content.anchoredPosition = target;
            UpdateBounds();
            UpdatePosition(true);
            return;
        }

        m_AutoScrollState.Enable = true;
        m_AutoScrollState.Duration = duration;
        m_AutoScrollState.StartTime = Time.unscaledTime;
        m_AutoScrollState.EndScrollPosition = target;
    }

    // RVA: 0x173DAD8
    private int GetLoopPosition(int index, int length)
    {
        if (length <= 0)
        {
            return 0;
        }

        int value = index % length;
        return value < 0 ? value + length : value;
    }

    // RVA: 0x173824C
    private void SetPrefab(RectTransform rt)
    {
        m_Prefab = rt;
        SetDirty();
    }

    // RVA: 0x17383C4
    private void SetNumItems(uint num)
    {
        m_NumItems = num;
        m_HasInit = false;
        SetDirty();
    }

    // RVA: 0x17389E4
    private void SetLoop(bool isLoop)
    {
        m_Loop = isLoop;
        m_HasInit = false;
        SetDirty();
    }

    // RVA: 0x1739E04
    private IEnumerator RebuildList()
    {
        yield return null;
        RefreshList();
    }

    // RVA: 0x173DCA8
    public void ResetList()
    {
        for (int i = 0; i < m_VirtualItems.Count; i++)
        {
            if (m_VirtualItems[i].transform != null)
            {
                Destroy(m_VirtualItems[i].transform.gameObject);
            }
        }
        m_VirtualItems.Clear();
        tmpContains.Clear();
        tmpPool.Clear();
        m_HasInit = false;
    }

    // RVA: 0x173DCA0
    public void RefreshList()
    {
        ResetList();
        UpdateBounds();
        UpdatePosition(true);
    }

    // RVA: 0x173D424
    private int GetLoopIndex(float offset = 0f)
    {
        float cell = GetCellSize();
        if (cell <= 0f)
        {
            return 0;
        }

        int index = Mathf.FloorToInt((Mathf.Abs(offset) + GetViewSize() * 0.5f) / cell);
        return GetClosestLoopIndex(index);
    }

    // RVA: 0x173DB18
    private RectTransform CreateItem()
    {
        if (m_Prefab == null || m_Content == null)
        {
            return null;
        }

        return Instantiate(m_Prefab, m_Content);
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
        return GetLoopIndex(m_MotionType == MotionType.Vertical
            ? m_Content.anchoredPosition.y : -m_Content.anchoredPosition.x);
    }

    // RVA: 0x173DCD4
    public void SetItemsState(bool gray)
    {
        for (int i = 0; i < m_VirtualItems.Count; i++)
        {
            ItemInfo info = m_VirtualItems[i];
            if (info.text != null)
            {
                info.text.color = gray ? Color.gray : Color.white;
            }
        }
    }

    // RVA: 0x173DDF0
    Transform ICanvasElement.transform
    {
        get { return transform; }
    }
}
