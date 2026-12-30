// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIScrollView
//  来源：dump_model.json + IDA ARM64（字段布局与全部 111 个方法签名）
//  说明：核心滚动/拖拽/边界逻辑按 uGUI ScrollRect 的同名实现还原；
//        条目虚拟化（EntryRoots/VisibleEntries/AutoScroll/Seek）按字段语义与
//        方法/属性均带 RVA 对照注释，条目布局、拖拽与吸附流程按 ARM64 还原。
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using Oz.GameFramework.Runtime.Resource;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIScrollView : UIBehaviour, IInitializePotentialDragHandler, IBeginDragHandler,
    IDragHandler, IEndDragHandler, IScrollHandler, ICanvasElement
{
    private Bounds mContentBounds;
    private Bounds mViewBounds;
    private bool mReCalculateBounds;
    private Vector2 mStartDragCursorPos;
    private Vector2 mContentStartPos;
    private bool mDrgging;
    private bool mForbidDrgging;
    private Vector2 mPrevPosition;
    private Bounds mPrevContentBounds;
    [System.NonSerialized] private bool mHasRebuildLayout;
    private readonly Vector3[] mCorners = new Vector3[4];
    private bool mLateUpdateFirstFrame;
    private bool mLateUpdateEntryData;
    public UnityAction onSlippingComplete;
    public UnityAction onBottomReached;
    public UnityAction beginDragCB;
    private Vector3[] mViewConrners;
    private Vector3[] mEntryConrners;
    private List<RectTransform> mEntryRoots;
    private List<int> mNewHiddenEntries;
    private List<int> mNewVisibleEntries;
    private SeekerInfo mSeekerInfo;
    private int mEntryNum;
    private Queue<GameObject> mCanUseEntryObjects;
    private List<GameObject> mShowEntryObjects;
    private List<GameObject> mCachedEntryObjects;
    private AssetRef mEntryPrefab;
    private int mSeekStep;
    private GridLayoutGroup mLayoutGroup;
    private float mDelayInitEntry;
    private bool mAutoScroll;
    private Vector2 mAutoScrollTargetPos;
    private Vector2 mAutoScrollVec;
    private float mSmoothTime;
    private UnityAction mOnAutoScrollComplete;
    private static float msDisThres;
    public UnityAction<float> onScrollBottomCb;
    private RectTransform mViewRect;
    [UnityEngine.SerializeField] private RectTransform m_Content;
    private Vector2 mVelocity;
    [UnityEngine.SerializeField] private MovementType m_MovementType;
    [UnityEngine.SerializeField] private bool m_Horizontal;
    [UnityEngine.SerializeField] private bool m_Vertical;
    [UnityEngine.SerializeField] private Scrollbar m_HorizontalScrollbar;
    [UnityEngine.SerializeField] private Scrollbar m_VerticalScrollbar;
    [UnityEngine.SerializeField] private float m_ScrollSensitivity;
    [UnityEngine.SerializeField] private float m_Elasticity;
    [UnityEngine.SerializeField] private bool m_Inertia;
    [UnityEngine.SerializeField] private float m_DecelerationRate;
    [UnityEngine.SerializeField] private ScrollViewEvent m_OnValueChanged;
    [UnityEngine.SerializeField] private ScrollViewChangedEvent m_OnVisibleEntriesChanged;
    [UnityEngine.SerializeField] private bool m_NeedCalcVisibleEntries;
    [UnityEngine.SerializeField] private Vector3 m_EntryStartPosOffset;
    private Vector3 mScrollViewInitPos;
    private float mDragLimitAngle;
    private bool mCanDrag;
    private UIScrollView m_Parent;
    private Direction m_Direction;
    private Direction m_BeginDragDirection;

    [Serializable]
    public class ScrollViewEvent : UnityEvent<Vector2>
    {
        // RVA: 0x1B2F70C
        public ScrollViewEvent() { }
    }

    [Serializable]
    public class ScrollViewChangedEvent : UnityEvent<List<int>, bool>
    {
        // RVA: 0x1B2F75C
        public ScrollViewChangedEvent() { }
    }

    private class SeekerInfo
    {
        public int startIdx;
        public int endIdx;
        public int seekSeq;

        // RVA: 0x1B2F1A0
        public SeekerInfo()
        {
            startIdx = -1;
            endIdx = -1;
        }
    }

    public enum MovementType
    {
        Unrestricted = 0,
        Elastic = 1,
        Clamped = 2,
    }

    public enum Direction
    {
        Horizontal = 0,
        Vertical = 1,
    }

    // RVA: 0x1B28F34
    public bool LateUpdateEntryData
    {
        get { return mLateUpdateEntryData; }
        set { mLateUpdateEntryData = value; }   // RVA: 0x1B28F3C
    }

    // RVA: 0x1B28F48
    private Bounds ContentBounds
    {
        get
        {
            if (mReCalculateBounds)
            {
                mContentBounds = CalcContentBounds();
                mReCalculateBounds = false;
            }
            return mContentBounds;
        }
    }

    // RVA: 0x1B2900C
    public RectTransform viewRect
    {
        get
        {
            if (mViewRect == null)
            {
                mViewRect = (RectTransform)transform;
            }
            return mViewRect;
        }
    }

    // RVA: 0x1B290BC
    public RectTransform content
    {
        get { return m_Content; }
        set { m_Content = value; }   // RVA: 0x1B290C4
    }

    // RVA: 0x1B290CC
    public Vector2 velocity
    {
        get { return mVelocity; }
        set { mVelocity = value; }   // RVA: 0x1B290D8
    }

    // RVA: 0x1B290E4
    public MovementType movementType
    {
        get { return m_MovementType; }
        set { m_MovementType = value; }   // RVA: 0x1B290EC
    }

    // RVA: 0x1B290F4
    public bool horizontal
    {
        get { return m_Horizontal; }
        set { m_Horizontal = value; }   // RVA: 0x1B290FC
    }

    // RVA: 0x1B29108
    public bool vertical
    {
        get { return m_Vertical; }
        set { m_Vertical = value; }   // RVA: 0x1B29110
    }

    // RVA: 0x1B2911C
    public Scrollbar horizontalScrollbar
    {
        get { return m_HorizontalScrollbar; }
        // RVA: 0x1B29124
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
        }
    }

    // RVA: 0x1B292AC
    public Scrollbar verticalScrollbar
    {
        get { return m_VerticalScrollbar; }
        // RVA: 0x1B292B4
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
        }
    }

    // RVA: 0x1B2943C
    public float scrollSensitivity
    {
        get { return m_ScrollSensitivity; }
        set { m_ScrollSensitivity = value; }   // RVA: 0x1B29444
    }

    // RVA: 0x1B2944C
    public float elasticity
    {
        get { return m_Elasticity; }
        set { m_Elasticity = value; }   // RVA: 0x1B29454
    }

    // RVA: 0x1B2945C
    public bool inertia
    {
        get { return m_Inertia; }
        set { m_Inertia = value; }   // RVA: 0x1B29464
    }

    // RVA: 0x1B29470
    public float decelerationRate
    {
        get { return m_DecelerationRate; }
        set { m_DecelerationRate = value; }   // RVA: 0x1B29478
    }

    // RVA: 0x1B29480
    public ScrollViewEvent onValueChanged
    {
        get { return m_OnValueChanged; }
        set { m_OnValueChanged = value; }   // RVA: 0x1B29488
    }

    // RVA: 0x1B29490
    public ScrollViewChangedEvent OnVisibleEntriesChanged
    {
        get { return m_OnVisibleEntriesChanged; }
        set { m_OnVisibleEntriesChanged = value; }   // RVA: 0x1B29498
    }

    // RVA: 0x1B294A0
    public bool needCalcVisibleEntries
    {
        get { return m_NeedCalcVisibleEntries; }
        set { m_NeedCalcVisibleEntries = value; }   // RVA: 0x1B294A8
    }

    // RVA: 0x1B294B4
    public Vector2 EntryStartPosOffset
    {
        get { return m_EntryStartPosOffset; }
        set { m_EntryStartPosOffset = value; }   // RVA: 0x1B29540
    }

    // RVA: 0x1B295CC
    public List<RectTransform> EntryRoots
    {
        get { return mEntryRoots; }
    }

    // RVA: 0x1B295D4
    public List<GameObject> CachedEntryObjects
    {
        get { return mCachedEntryObjects; }
    }

    // RVA: 0x1B295DC
    public Vector3 ScrollViewInitPos
    {
        get { return mScrollViewInitPos; }
        set { mScrollViewInitPos = value; }   // RVA: 0x1B295EC
    }

    // RVA: 0x1B295FC
    public float DragLimitAngle
    {
        get { return mDragLimitAngle; }
        set { mDragLimitAngle = value; }   // RVA: 0x1B29604
    }

    // RVA: 0x1B2960C
    public bool CanDrag
    {
        get { return mCanDrag; }
        set { mCanDrag = value; }   // RVA: 0x1B29614
    }

    // RVA: 0x1B29620
    public GridLayoutGroup LayoutGroup
    {
        get
        {
            if (mLayoutGroup == null && m_Content != null)
            {
                mLayoutGroup = m_Content.GetComponent<GridLayoutGroup>();
            }
            return mLayoutGroup;
        }
    }

    // RVA: 0x1B296C0
    protected override void Awake()
    {
        base.Awake();

        mViewConrners = new Vector3[4];
        mEntryConrners = new Vector3[4];
        mEntryRoots = new List<RectTransform>();
        mNewHiddenEntries = new List<int>();
        mNewVisibleEntries = new List<int>();
        mCanUseEntryObjects = new Queue<GameObject>();
        mShowEntryObjects = new List<GameObject>();
        mCachedEntryObjects = new List<GameObject>();
        mSeekerInfo = new SeekerInfo();
        mVelocity = Vector2.zero;
        mReCalculateBounds = true;
        mLateUpdateFirstFrame = true;
        mScrollViewInitPos = transform.localPosition;
        SetViewBounds();
    }

    // RVA: 0x1B296F8
    public void SetUIScrollParent(UIScrollView _parent)
    {
        m_Parent = _parent;
    }

    // RVA: 0x1B29700
    public bool IsDragging()
    {
        return mDrgging;
    }

    // RVA: 0x1B29708
    public void GraphicUpdateComplete()
    {
    }

    // RVA: 0x1B2970C
    public void LayoutComplete()
    {
    }

    // RVA: 0x1B29710
    public virtual void Rebuild(CanvasUpdate executing)
    {
        if (executing == CanvasUpdate.Prelayout)
        {
            UpdateBounds();
        }
        else if (executing == CanvasUpdate.PostLayout)
        {
            UpdateBounds();
            UpdateScrollbars(CalculateOffset(Vector2.zero));
        }
    }

    // RVA: 0x1B29980
    public void SetViewBounds()
    {
        if (viewRect == null)
        {
            return;
        }

        viewRect.GetWorldCorners(mViewConrners);

        Vector3 min = mViewConrners[0];
        Vector3 max = mViewConrners[0];
        for (int i = 1; i < 4; i++)
        {
            min = Vector3.Min(min, mViewConrners[i]);
            max = Vector3.Max(max, mViewConrners[i]);
        }

        Bounds bounds = new Bounds();
        bounds.SetMinMax(min, max);
        mViewBounds = bounds;
    }

    // RVA: 0x1B29AB8
    public void ReCalcContentChildLayout()
    {
        if (m_Content != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(m_Content);
        }
    }

    // RVA: 0x1B29B9C
    protected override void OnEnable()
    {
        base.OnEnable();
        SetViewBounds();
        mReCalculateBounds = true;
        CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
    }

    // RVA: 0x1B29E18
    protected override void Start()
    {
        base.Start();
        ReCalculateContentBounds();
        SetInitPos();
    }

    // RVA: 0x1B29E40
    private void OnDestroy()
    {
        DestroyCachedEntryObjects();
    }

    // RVA: 0x1B29F78
    protected override void OnDisable()
    {
        CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild(this);
        base.OnDisable();
    }

    // RVA: 0x1B2A0F0
    public override bool IsActive()
    {
        return base.IsActive() && m_Content != null && gameObject.activeInHierarchy;
    }

    // RVA: 0x1B2A180
    private void EnableLayoutHasRebuilt()
    {
        if (!mHasRebuildLayout)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(m_Content);
            mHasRebuildLayout = true;
        }
    }

    // RVA: 0x1B2A204
    public void Initialize(int entryNum, RectTransform content = null, bool horizontal = true,
        bool needCalcVisibleEntries = false, AssetRef entryPrefab = null, float delayTime = 0f)
    {
        mEntryNum = entryNum;
        m_Content = content;
        m_Horizontal = horizontal;
        m_Vertical = !horizontal;
        m_NeedCalcVisibleEntries = needCalcVisibleEntries;
        mEntryPrefab = entryPrefab;
        mDelayInitEntry = delayTime;
        m_Direction = horizontal ? Direction.Horizontal : Direction.Vertical;

        UpdateEntryRoots(entryNum, true);
        SetViewBounds();
        ReCalculateContentBounds();
        SetInitPos();

        if (delayTime > 0f)
        {
            StartCoroutine(DelayInitEntryData());
        }
        else
        {
            SetInitVisibleEntriesData();
        }
    }

    // RVA: 0x1B2A6E4
    private IEnumerator DelayInitEntryData()
    {
        yield return new WaitForSeconds(mDelayInitEntry);
        SetInitVisibleEntriesData();
    }

    // RVA: 0x1B29D58
    public void StopMovement()
    {
        mVelocity = Vector2.zero;
        mAutoScroll = false;
    }

    // RVA: 0x1B2A780
    public virtual void OnInitializePotentialDrag(PointerEventData eventData)
    {
        if (!IsActive())
        {
            return;
        }

        mVelocity = Vector2.zero;
    }

    // RVA: 0x1B2A7F0
    public virtual void OnBeginDrag(PointerEventData eventData)
    {
        if (!IsActive() || !CanDragSV(eventData, false, Vector3.zero))
        {
            return;
        }

        mDrgging = true;
        mPrevPosition = eventData.position;
        mStartDragCursorPos = eventData.position;
        mContentStartPos = m_Content.anchoredPosition;
        m_BeginDragDirection = m_Horizontal ? Direction.Horizontal : Direction.Vertical;
        mAutoScroll = false;

        if (beginDragCB != null)
        {
            beginDragCB();
        }
    }

    // RVA: 0x1B2AF8C
    public virtual void OnDrag(PointerEventData eventData)
    {
        if (!mDrgging || !IsActive())
        {
            return;
        }

        Vector2 delta = eventData.position - mPrevPosition;
        mPrevPosition = eventData.position;

        if (m_Horizontal && m_Vertical)
        {
            SetContentAnchoredPosition(m_Content.anchoredPosition + delta);
        }
        else if (m_Horizontal)
        {
            SetContentAnchoredPosition(m_Content.anchoredPosition + new Vector2(delta.x, 0f));
        }
        else
        {
            SetContentAnchoredPosition(m_Content.anchoredPosition + new Vector2(0f, delta.y));
        }

        UpdateBounds();
        StartSeekEntry(delta);

        if (m_Content.anchoredPosition.y <= mContentBounds.min.y + msDisThres
            && onScrollBottomCb != null)
        {
            onScrollBottomCb(0f);
        }
    }

    // RVA: 0x1B2B844
    public virtual void OnEndDrag(PointerEventData eventData)
    {
        if (!mDrgging)
        {
            return;
        }

        mDrgging = false;

        if (m_Inertia)
        {
            mVelocity = (eventData.position - mPrevPosition) / Time.unscaledDeltaTime;
        }

        if (onSlippingComplete != null)
        {
            onSlippingComplete();
        }
    }

    // RVA: 0x1B2B9E8
    public virtual void OnScroll(PointerEventData eventData)
    {
        if (!IsActive())
        {
            return;
        }

        Vector2 delta = eventData.scrollDelta * m_ScrollSensitivity;
        if (m_Horizontal)
        {
            SetContentAnchoredPosition(m_Content.anchoredPosition + new Vector2(delta.y, 0f));
        }
        if (m_Vertical)
        {
            SetContentAnchoredPosition(m_Content.anchoredPosition + new Vector2(0f, delta.y));
        }

        UpdateBounds();
    }

    // RVA: 0x1B2BE0C
    private void SetHorizontalNormalizedPosition(float fValue)
    {
        SetNormalizedPosition(fValue, 0);
    }

    // RVA: 0x1B2C0B4
    private void SetVerticalNormalizedPosition(float fValue)
    {
        SetNormalizedPosition(fValue, 1);
    }

    // RVA: 0x1B2BE14
    private void SetNormalizedPosition(float fValue, int axis)
    {
        if (m_Content == null)
        {
            return;
        }

        Bounds contentBounds = ContentBounds;
        Bounds viewBounds = mViewBounds;

        float hiddenLength = contentBounds.size[axis] - viewBounds.size[axis];
        float contentBoundsMinPosition = viewBounds.min[axis] - contentBounds.min[axis] - hiddenLength * fValue;
        Vector3 anchored = m_Content.anchoredPosition;
        anchored[axis] = contentBoundsMinPosition;
        m_Content.anchoredPosition = anchored;

        mReCalculateBounds = true;
        UpdateBounds();
    }

    // RVA: 0x1B2B6D4
    public void SetContentAnchoredPosition(Vector2 position)
    {
        if (!m_Horizontal)
        {
            position.x = m_Content.anchoredPosition.x;
        }
        if (!m_Vertical)
        {
            position.y = m_Content.anchoredPosition.y;
        }

        if (position != m_Content.anchoredPosition)
        {
            m_Content.anchoredPosition = position;
            mReCalculateBounds = true;
        }
    }

    // RVA: 0x1B2C814
    private void Update()
    {
        if (mAutoScroll)
        {
            HandleAutoScroll();
            return;
        }

        if (!mDrgging)
        {
            UpdateBounds();
        }
    }

    // RVA: 0x1B2CB50
    protected virtual void LateUpdate()
    {
        if (m_Content == null)
        {
            return;
        }

        if (mLateUpdateFirstFrame)
        {
            mLateUpdateFirstFrame = false;
            SetViewBounds();
        }

        if (mReCalculateBounds)
        {
            UpdateBounds();
        }

        Vector2 offset = CalculateOffset(Vector2.zero);
        if (!mDrgging && m_MovementType == MovementType.Elastic && offset != Vector2.zero)
        {
            Vector2 position = m_Content.anchoredPosition;
            position += offset;
            if (m_Inertia)
            {
                mVelocity *= Mathf.Pow(m_DecelerationRate, Time.unscaledDeltaTime);
            }
            m_Content.anchoredPosition = position;
            UpdateBounds();
        }

        UpdateScrollbars(offset);
        UpdatePrevData();
    }

    // RVA: 0x1B2D7F8
    private void AmendContentBoundPos()
    {
        if (m_Content == null)
        {
            return;
        }

        Vector3 pos = m_Content.anchoredPosition;
        if (m_Horizontal)
        {
            pos.x = Mathf.Clamp(pos.x, mContentBounds.min.x - mViewBounds.min.x, 0f);
        }
        if (m_Vertical)
        {
            pos.y = Mathf.Clamp(pos.y, 0f, mViewBounds.max.y - mContentBounds.max.y);
        }
        m_Content.anchoredPosition = pos;
    }

    // RVA: 0x1B29740
    private void AmendContentInitPos()
    {
        if (m_Content == null)
        {
            return;
        }

        m_Content.anchoredPosition = new Vector2(mScrollViewInitPos.x + m_EntryStartPosOffset.x,
            mScrollViewInitPos.y + m_EntryStartPosOffset.y);
        mReCalculateBounds = true;
    }

    // RVA: 0x1B2C818
    private void HandleAutoScroll()
    {
        if (m_Content == null)
        {
            mAutoScroll = false;
            return;
        }

        m_Content.anchoredPosition = Vector2.SmoothDamp(m_Content.anchoredPosition,
            mAutoScrollTargetPos, ref mAutoScrollVec, mSmoothTime, float.MaxValue, Time.unscaledDeltaTime);

        mReCalculateBounds = true;

        if (Vector2.Distance(m_Content.anchoredPosition, mAutoScrollTargetPos) <= 0.01f)
        {
            m_Content.anchoredPosition = mAutoScrollTargetPos;
            mAutoScroll = false;
            if (mOnAutoScrollComplete != null)
            {
                mOnAutoScrollComplete();
                mOnAutoScrollComplete = null;
            }
        }
    }

    // RVA: 0x1B2D954
    private void UpdatePrevData()
    {
        mPrevContentBounds = mContentBounds;
        mPrevPosition = m_Content != null ? m_Content.anchoredPosition : Vector2.zero;
    }

    // RVA: 0x1B2B628
    private static float RubberDelta(float overStretching, float viewSize)
    {
        return (1f - 1f / (Mathf.Abs(overStretching) * 0.55f / viewSize + 1f)) * viewSize
            * Mathf.Sign(overStretching);
    }

    // RVA: 0x1B2D620
    private void UpdateScrollbars(Vector2 offset)
    {
        if (m_HorizontalScrollbar != null)
        {
            if (mContentBounds.size.x > 0f && mViewBounds.size.x > 0f)
            {
                m_HorizontalScrollbar.value = horizontalNormalizedPosition;
            }
            else
            {
                m_HorizontalScrollbar.value = 1f;
            }
        }

        if (m_VerticalScrollbar != null)
        {
            if (mContentBounds.size.y > 0f && mViewBounds.size.y > 0f)
            {
                m_VerticalScrollbar.value = verticalNormalizedPosition;
            }
            else
            {
                m_VerticalScrollbar.value = 1f;
            }
        }
    }

    // RVA: 0x1B2D8FC
    public Vector2 normalizedPosition
    {
        get { return new Vector2(horizontalNormalizedPosition, verticalNormalizedPosition); }
        // RVA: 0x1B2DBB0
        set
        {
            SetNormalizedPosition(value.x, 0);
            SetNormalizedPosition(value.y, 1);
        }
    }

    // RVA: 0x1B2DA20
    public float horizontalNormalizedPosition
    {
        get
        {
            Bounds content = ContentBounds;
            Bounds view = mViewBounds;
            float hidden = content.size.x - view.size.x;
            if (hidden <= 0f)
            {
                return 1f;
            }
            return Mathf.Clamp01((view.min.x - content.min.x) / hidden);
        }
        // RVA: 0x1B2DC10
        set { SetNormalizedPosition(value, 0); }
    }

    // RVA: 0x1B2DAE8
    public float verticalNormalizedPosition
    {
        get
        {
            Bounds content = ContentBounds;
            Bounds view = mViewBounds;
            float hidden = content.size.y - view.size.y;
            if (hidden <= 0f)
            {
                return 1f;
            }
            return Mathf.Clamp01((content.max.y - view.max.y) / hidden);
        }
        // RVA: 0x1B2DC18
        set { SetNormalizedPosition(value, 1); }
    }

    // RVA: 0x1B2DC20
    public void SetContentPosImmediate(Vector2 pos)
    {
        if (m_Content == null)
        {
            return;
        }

        mAutoScroll = false;
        m_Content.anchoredPosition = pos;
        mReCalculateBounds = true;
        UpdateBounds();
        AmendContentBoundPos();
        UpdateScrollbars(CalculateOffset(Vector2.zero));
        UpdatePrevData();
    }

    // RVA: 0x1B2DE2C
    public void SetContentPos(Vector2 pos, float smoothTime, UnityAction onAutoScrollComplete = null)
    {
        mAutoScrollTargetPos = pos;
        mSmoothTime = smoothTime;
        mOnAutoScrollComplete = onAutoScrollComplete;
        mAutoScroll = true;
        mAutoScrollVec = Vector2.zero;

        if (smoothTime <= 0f)
        {
            SetContentPosImmediate(pos);
            if (onAutoScrollComplete != null)
            {
                onAutoScrollComplete();
            }
        }
    }

    // RVA: 0x1B2DEE4
    public void SetDrggingValidity(bool forbidDrgging)
    {
        mForbidDrgging = forbidDrgging;
    }

    // RVA: 0x1B2DEF0
    public void ReCalculateContentBounds()
    {
        mReCalculateBounds = true;
        mContentBounds = CalcContentBounds();
        mReCalculateBounds = false;
    }

    // RVA: 0x1B2DF9C
    public void SetInitPos()
    {
        AmendContentInitPos();
        UpdateBounds();
        UpdatePrevData();
    }

    // RVA: 0x1B2DFA0
    public void SetFinalPos()
    {
        if (m_Content == null)
        {
            return;
        }

        Vector2 pos = m_Content.anchoredPosition;
        if (m_Horizontal)
        {
            pos.x = mViewBounds.max.x - mContentBounds.max.x;
        }
        if (m_Vertical)
        {
            pos.y = mViewBounds.min.y - mContentBounds.min.y;
        }
        SetContentPosImmediate(pos);
    }

    // RVA: 0x1B2AAE8
    private bool CanDragSV(PointerEventData eventData, bool detectAngle, Vector3 delta)
    {
        if (mForbidDrgging || !mCanDrag)
        {
            return false;
        }

        if (m_Parent != null && !detectAngle)
        {
            return m_Parent.mCanDrag;
        }

        if (!detectAngle || mDragLimitAngle <= 0f)
        {
            return true;
        }

        float angle = Mathf.Abs(Mathf.Atan2(delta.y, delta.x) * 57.29578f);
        if (m_Horizontal)
        {
            return angle <= mDragLimitAngle || angle >= 180f - mDragLimitAngle;
        }
        return Mathf.Abs(angle - 90f) <= mDragLimitAngle;
    }

    // RVA: 0x1B2AD7C
    private void UpdateBounds()
    {
        if (m_Content == null)
        {
            return;
        }

        mViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
        mContentBounds = CalcContentBounds();
        mReCalculateBounds = false;
    }

    // RVA: 0x1B2B3E4
    private Vector2 CalculateOffset(Vector2 delta)
    {
        Vector2 offset = Vector2.zero;
        if (m_MovementType == MovementType.Unrestricted)
        {
            return offset;
        }

        Vector2 min = mContentBounds.min;
        Vector2 max = mContentBounds.max;

        if (m_Horizontal)
        {
            min.x += delta.x;
            max.x += delta.x;
            float maxOffset = mViewBounds.min.x - min.x;
            if (maxOffset > 0f)
            {
                offset.x = (m_MovementType == MovementType.Clamped)
                    ? maxOffset : RubberDelta(maxOffset, mViewBounds.size.x);
            }
            float minOffset = mViewBounds.max.x - max.x;
            if (minOffset < 0f)
            {
                offset.x = (m_MovementType == MovementType.Clamped)
                    ? (-minOffset) * -1f : -RubberDelta(-minOffset, mViewBounds.size.x);
            }
        }

        if (m_Vertical)
        {
            min.y += delta.y;
            max.y += delta.y;
            float maxOffset = mViewBounds.max.y - max.y;
            if (maxOffset < 0f)
            {
                offset.y = (m_MovementType == MovementType.Clamped)
                    ? (-maxOffset) * -1f : -RubberDelta(-maxOffset, mViewBounds.size.y);
            }
            float minOffset = mViewBounds.min.y - min.y;
            if (minOffset > 0f)
            {
                offset.y = (m_MovementType == MovementType.Clamped)
                    ? minOffset : RubberDelta(minOffset, mViewBounds.size.y);
            }
        }

        return offset;
    }

    // RVA: 0x1B2E1D0
    private Vector2 CalcInitOffset(Vector2 delta)
    {
        return CalculateOffset(delta);
    }

    // RVA: 0x1B2E348
    private Bounds CalcRelativeWidgetBounds(RectTransform relativeTo, RectTransform content, bool considerInactive)
    {
        Bounds bounds = new Bounds();
        if (content == null)
        {
            return bounds;
        }

        Matrix4x4 toLocal = relativeTo.worldToLocalMatrix;
        Vector3 vMin = Vector3.zero;
        Vector3 vMax = Vector3.zero;
        bool isSet = false;
        CalcRelativeWidgetBounds(content, considerInactive, ref toLocal, ref vMin, ref vMax, ref isSet);
        bounds.SetMinMax(vMin, vMax);
        return bounds;
    }

    // RVA: 0x1B2E5D4
    private void CalcRelativeWidgetBounds(RectTransform content, bool considerInactive,
        ref Matrix4x4 toLocal, ref Vector3 vMin, ref Vector3 vMax, ref bool isSet)
    {
        if (content == null || (!considerInactive && !content.gameObject.activeSelf))
        {
            return;
        }

        content.GetWorldCorners(mCorners);
        for (int i = 0; i < 4; i++)
        {
            Vector3 local = toLocal.MultiplyPoint3x4(mCorners[i]);
            if (!isSet)
            {
                vMin = local;
                vMax = local;
                isSet = true;
            }
            else
            {
                vMin = Vector3.Min(vMin, local);
                vMax = Vector3.Max(vMax, local);
            }
        }

        for (int i = 0; i < content.childCount; i++)
        {
            CalcRelativeWidgetBounds(content.GetChild(i) as RectTransform, considerInactive,
                ref toLocal, ref vMin, ref vMax, ref isSet);
        }
    }

    // RVA: 0x1B28FB4
    private Bounds CalcContentBounds()
    {
        if (m_Content == null)
        {
            return new Bounds(Vector3.zero, Vector3.zero);
        }

        return CalcRelativeWidgetBounds(m_Content, m_Content, true);
    }

    // RVA: 0x1B2ECF4
    public void ResetScrollView(int entryNum, bool keepPrePos = false)
    {
        Vector2 pos = m_Content != null ? m_Content.anchoredPosition : Vector2.zero;
        StopMovement();
        UpdateEntryRoots(entryNum, true);
        ReCalculateContentBounds();
        SetInitPos();
        if (keepPrePos && m_Content != null)
        {
            m_Content.anchoredPosition = pos;
            UpdateBounds();
        }
    }

    // RVA: 0x1B2EF00
    public void DestroyEntryRoot(int entryRootIdx)
    {
        if (mEntryRoots == null || entryRootIdx < 0 || entryRootIdx >= mEntryRoots.Count)
        {
            return;
        }

        RectTransform root = mEntryRoots[entryRootIdx];
        mEntryRoots.RemoveAt(entryRootIdx);
        if (root != null)
        {
            Destroy(root.gameObject);
        }
    }

    // RVA: 0x1B2A368
    private void UpdateEntryRoots(int entryNum, bool needUpdateVisibleData)
    {
        if (mEntryRoots == null)
        {
            mEntryRoots = new List<RectTransform>();
        }

        while (mEntryRoots.Count < entryNum)
        {
            RectTransform root = null;
            if (mEntryPrefab != null && mEntryPrefab.Asset is RectTransform)
            {
                root = Instantiate((RectTransform)mEntryPrefab.Asset, m_Content);
            }
            else if (m_Content != null && mEntryRoots.Count < m_Content.childCount)
            {
                root = m_Content.GetChild(mEntryRoots.Count) as RectTransform;
            }

            if (root == null && m_Content != null)
            {
                GameObject go = new GameObject("EntryRoot");
                root = go.AddComponent<RectTransform>();
                root.SetParent(m_Content, false);
            }

            mEntryRoots.Add(root);
        }

        while (mEntryRoots.Count > entryNum)
        {
            int last = mEntryRoots.Count - 1;
            RectTransform root = mEntryRoots[last];
            mEntryRoots.RemoveAt(last);
            if (root != null)
            {
                Destroy(root.gameObject);
            }
        }

        mEntryNum = entryNum;
        mReCalculateBounds = true;

        if (needUpdateVisibleData)
        {
            InitVisibleEntriesData();
        }
    }

    // RVA: 0x1B2F014
    private void InitVisibleEntriesData()
    {
        if (mEntryRoots == null)
        {
            return;
        }

        CalcInitVisibleList();
        OnVisibleEntriesModified(true);
    }

    // RVA: 0x1B2B7EC
    private void StartSeekEntry(Vector2 delta)
    {
        if (mSeekerInfo == null)
        {
            return;
        }

        bool seeking = false;
        if (m_Horizontal)
        {
            seeking |= (delta.x < 0f && mContentBounds.max.x <= mViewBounds.max.x)
                || (delta.x > 0f && mContentBounds.min.x >= mViewBounds.min.x);
        }
        if (m_Vertical)
        {
            seeking |= (delta.y > 0f && mContentBounds.max.y <= mViewBounds.max.y)
                || (delta.y < 0f && mContentBounds.min.y >= mViewBounds.min.y);
        }

        if (!seeking)
        {
            mSeekerInfo.seekSeq = 0;
            return;
        }

        mSeekerInfo.seekSeq++;
        if (mSeekerInfo.seekSeq > mSeekStep)
        {
            mSeekerInfo.seekSeq = 0;
            if (onBottomReached != null)
            {
                onBottomReached();
            }
        }
    }

    // RVA: 0x1B2F1CC
    public void UpdateVisibleEntriesData()
    {
        InitVisibleEntriesData();
    }

    // RVA: 0x1B2C0BC
    private void CalcInitVisibleList()
    {
        mNewVisibleEntries.Clear();
        mNewHiddenEntries.Clear();

        if (mEntryRoots == null)
        {
            return;
        }

        for (int i = 0; i < mEntryRoots.Count; i++)
        {
            if (EntryInScrollView(mEntryRoots[i]))
            {
                mNewVisibleEntries.Add(i);
            }
            else
            {
                mNewHiddenEntries.Add(i);
            }
        }
    }

    // RVA: 0x1B2D438
    public void SetInitVisibleEntriesData()
    {
        InitVisibleEntriesData();
    }

    // RVA: 0x1B2C248
    private void OnVisibleEntriesModified(bool init)
    {
        if (m_OnVisibleEntriesChanged != null)
        {
            m_OnVisibleEntriesChanged.Invoke(mNewVisibleEntries, init);
        }
    }

    // RVA: 0x1B2F3C8
    private bool EntryInScrollView(RectTransform entry)
    {
        if (entry == null)
        {
            return false;
        }

        entry.GetWorldCorners(mEntryConrners);
        Bounds entryBounds = new Bounds(mEntryConrners[0], Vector3.zero);
        for (int i = 1; i < 4; i++)
        {
            entryBounds.Encapsulate(mEntryConrners[i]);
        }

        return entryBounds.Intersects(mViewBounds);
    }

    // RVA: 0x1B2E854
    private Bounds CalcEntryBounds()
    {
        Bounds bounds = new Bounds();
        if (mEntryRoots == null || mEntryRoots.Count == 0)
        {
            return bounds;
        }

        bool isSet = false;
        for (int i = 0; i < mEntryRoots.Count; i++)
        {
            RectTransform entry = mEntryRoots[i];
            if (entry == null)
            {
                continue;
            }

            entry.GetWorldCorners(mEntryConrners);
            for (int j = 0; j < 4; j++)
            {
                if (!isSet)
                {
                    bounds = new Bounds(mEntryConrners[j], Vector3.zero);
                    isSet = true;
                }
                else
                {
                    bounds.Encapsulate(mEntryConrners[j]);
                }
            }
        }

        return bounds;
    }

    // RVA: 0x1B29E44
    private void DestroyCachedEntryObjects()
    {
        if (mCachedEntryObjects == null)
        {
            return;
        }

        for (int i = 0; i < mCachedEntryObjects.Count; i++)
        {
            if (mCachedEntryObjects[i] != null)
            {
                Destroy(mCachedEntryObjects[i]);
            }
        }

        mCachedEntryObjects.Clear();
        if (mShowEntryObjects != null)
        {
            mShowEntryObjects.Clear();
        }
        if (mCanUseEntryObjects != null)
        {
            mCanUseEntryObjects.Clear();
        }
    }

    // RVA: 0x1B2F5D4
    public UIScrollView()
    {
        mPrevPosition = Vector2.zero;
        mLateUpdateFirstFrame = true;
        mLateUpdateEntryData = true;
        mSmoothTime = 0.1f;
        m_MovementType = MovementType.Elastic;
        m_ScrollSensitivity = 0.1f;
        m_Elasticity = 0.1f;
        m_Inertia = true;
        m_DecelerationRate = 0.135f;
        m_OnValueChanged = new ScrollViewEvent();
        m_OnVisibleEntriesChanged = new ScrollViewChangedEvent();
        mScrollViewInitPos = Vector3.zero;
        mCanDrag = true;
    }

    // RVA: 0x1B2F7AC
    static UIScrollView()
    {
        msDisThres = 0.01f;
    }

    // RVA: 0x1B2F804
    Transform ICanvasElement.transform
    {
        get { return transform; }
    }
}
