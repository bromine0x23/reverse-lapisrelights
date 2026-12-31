// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIScrollView
//  来源：dump_model.json + IDA ARM64（字段布局与全部 111 个方法签名）
//  依据：libil2cpp.so ARM64 0x1B28F34–0x1B2F92C，含延迟初始化迭代器。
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
                mReCalculateBounds = false;
                mContentBounds = CalcContentBounds();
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
            if (mLayoutGroup == null)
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

        m_Direction = m_Horizontal ? Direction.Horizontal : Direction.Vertical;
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
        if (executing == CanvasUpdate.PostLayout)
        {
            AmendContentInitPos();
            mHasRebuildLayout = true;
        }
    }

    // RVA: 0x1B29980
    public void SetViewBounds()
    {
        mViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
    }

    // RVA: 0x1B29AB8
    public void ReCalcContentChildLayout()
    {
        if (mLayoutGroup == null) return;
        mLayoutGroup.CalculateLayoutInputHorizontal();
        mLayoutGroup.CalculateLayoutInputVertical();
        mLayoutGroup.SetLayoutHorizontal();
        mLayoutGroup.SetLayoutVertical();
    }

    // RVA: 0x1B29B9C
    protected override void OnEnable()
    {
        base.OnEnable();
        if (m_HorizontalScrollbar != null)
            m_HorizontalScrollbar.onValueChanged.AddListener(SetHorizontalNormalizedPosition);
        if (m_VerticalScrollbar != null)
            m_VerticalScrollbar.onValueChanged.AddListener(SetVerticalNormalizedPosition);
        if (mNewVisibleEntries != null) StopMovement();
        else CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
    }

    // RVA: 0x1B29E18
    protected override void Start()
    {
        SetViewBounds();
        mLateUpdateFirstFrame = true;
    }

    // RVA: 0x1B29E40
    private void OnDestroy()
    {
        DestroyCachedEntryObjects();
    }

    // RVA: 0x1B29F78
    protected override void OnDisable()
    {
        if (m_HorizontalScrollbar != null)
            m_HorizontalScrollbar.onValueChanged.RemoveListener(SetHorizontalNormalizedPosition);
        if (m_VerticalScrollbar != null)
            m_VerticalScrollbar.onValueChanged.RemoveListener(SetVerticalNormalizedPosition);
        mHasRebuildLayout = false;
        base.OnDisable();
    }

    // RVA: 0x1B2A0F0
    public override bool IsActive()
    {
        return base.IsActive() && m_Content != null;
    }

    // RVA: 0x1B2A180
    private void EnableLayoutHasRebuilt()
    {
        if (!mHasRebuildLayout && !CanvasUpdateRegistry.IsRebuildingLayout())
            Canvas.ForceUpdateCanvases();
    }

    // RVA: 0x1B2A204
    public void Initialize(int entryNum, RectTransform content = null, bool horizontal = true,
        bool needCalcVisibleEntries = false, AssetRef entryPrefab = null, float delayTime = 0f)
    {
        m_Content = content;
        mDelayInitEntry = delayTime;
        if (horizontal) m_Horizontal = true;
        else m_Vertical = true;
        m_NeedCalcVisibleEntries = needCalcVisibleEntries;
        mLateUpdateFirstFrame = mLateUpdateEntryData = true;
        SetViewBounds();
        if (!needCalcVisibleEntries) return;
        mEntryPrefab = entryPrefab;
        if (LayoutGroup != null) mSeekStep = LayoutGroup.constraintCount;
        DestroyCachedEntryObjects();
        UpdateEntryRoots(entryNum, false);
        if (mDelayInitEntry > 0f) StartCoroutine(DelayInitEntryData());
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
        mVelocity = Vector3.zero;
    }

    // RVA: 0x1B2A780
    public virtual void OnInitializePotentialDrag(PointerEventData eventData)
    {
        mVelocity = Vector2.zero;
    }

    // RVA: 0x1B2A7F0
    public virtual void OnBeginDrag(PointerEventData eventData)
    {
        mCanDrag = CanDragSV(eventData, true, eventData.delta);
        if (!mCanDrag) return;
        if (m_Parent)
        {
            m_BeginDragDirection = Mathf.Abs(eventData.delta.x) > Mathf.Abs(eventData.delta.y)
                ? Direction.Horizontal : Direction.Vertical;
            if (m_BeginDragDirection != m_Direction)
            {
                ExecuteEvents.Execute(m_Parent.gameObject, eventData, ExecuteEvents.beginDragHandler);
                return;
            }
        }
        mReCalculateBounds = true;
        UpdateBounds();
        mStartDragCursorPos = Vector3.zero;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(viewRect, eventData.position,
            eventData.pressEventCamera, out mStartDragCursorPos);
        mContentStartPos = m_Content.anchoredPosition;
        mDrgging = true;
        beginDragCB?.Invoke();
    }

    // RVA: 0x1B2AF8C
    public virtual void OnDrag(PointerEventData eventData)
    {
        if (!mCanDrag || eventData.pointerCurrentRaycast.gameObject == null) return;
        if (m_Parent && m_BeginDragDirection != m_Direction)
        {
            ExecuteEvents.Execute(m_Parent.gameObject, eventData, ExecuteEvents.dragHandler);
            return;
        }
        Vector2 cursor;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(viewRect, eventData.position,
            eventData.pressEventCamera, out cursor)) return;
        Vector2 delta = cursor - mStartDragCursorPos;
        UpdateBounds();
        Vector2 pos = mContentStartPos + delta;
        Vector2 offset = CalculateOffset(pos - m_Content.anchoredPosition);
        pos += offset;
        if (m_MovementType.Equals(MovementType.Elastic))
        {
            if (offset.x != 0f) pos.x -= RubberDelta(offset.x, mViewBounds.size.x);
            if (offset.y != 0f) pos.y -= RubberDelta(offset.y, mViewBounds.size.y);
        }
        SetContentAnchoredPosition(pos);
        StartSeekEntry(eventData.delta);
        mAutoScroll = false;
        if (onScrollBottomCb != null)
            onScrollBottomCb(Mathf.Abs(m_Content.anchoredPosition.y) + viewRect.sizeDelta.y - mContentBounds.size.y);
    }

    // RVA: 0x1B2B844
    public virtual void OnEndDrag(PointerEventData eventData)
    {
        if (!mCanDrag) return;
        if (m_Parent && m_BeginDragDirection != m_Direction)
        {
            ExecuteEvents.Execute(m_Parent.gameObject, eventData, ExecuteEvents.endDragHandler);
            return;
        }
        mDrgging = false;
        onSlippingComplete?.Invoke();
        if (mContentBounds.min.y > mViewBounds.min.y) onBottomReached?.Invoke();
    }

    // RVA: 0x1B2B9E8
    public virtual void OnScroll(PointerEventData eventData)
    {
        if (!IsActive()) return;
        if (m_Parent && m_BeginDragDirection != m_Direction)
        {
            ExecuteEvents.Execute(m_Parent.gameObject, eventData, ExecuteEvents.scrollHandler);
            return;
        }
        EnableLayoutHasRebuilt();
        UpdateBounds();
        Vector2 delta = eventData.delta;
        delta.y = -delta.y;
        if (m_Vertical && !m_Horizontal)
        {
            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y)) delta.y = delta.x;
            delta.x = 0f;
        }
        if (m_Horizontal && !m_Vertical)
        {
            if (Mathf.Abs(delta.y) > Mathf.Abs(delta.x)) delta.x = delta.y;
            delta.y = 0f;
        }
        Vector2 pos = m_Content.anchoredPosition + delta * m_ScrollSensitivity;
        if (m_MovementType.Equals(MovementType.Clamped))
            pos += CalculateOffset(pos - m_Content.anchoredPosition);
        Vector3 movement = pos - m_Content.anchoredPosition;
        SetContentAnchoredPosition(pos);
        UpdateBounds();
        StartSeekEntry(movement);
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
        UpdateBounds();
        Bounds bounds = ContentBounds;
        float hidden = bounds.size[axis] - mViewBounds.size[axis];
        float target = mViewBounds.min[axis] - hidden * fValue + m_Content.localPosition[axis] - bounds.min[axis];
        Vector3 pos = m_Content.localPosition;
        if (Mathf.Abs(pos[axis] - target) > msDisThres)
        {
            pos[axis] = target;
            m_Content.localPosition = pos;
            mVelocity[axis] = 0f;
            UpdateBounds();
            if (mEntryRoots != null)
            {
                CalcInitVisibleList();
                OnVisibleEntriesModified(false);
            }
        }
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
            UpdateBounds();
        }
    }

    // RVA: 0x1B2C814
    private void Update()
    {
        HandleAutoScroll();
    }

    // RVA: 0x1B2CB50
    protected virtual void LateUpdate()
    {
        if (m_Content == null || mAutoScroll) return;
        EnableLayoutHasRebuilt();
        if (mLateUpdateEntryData)
        {
            if (m_NeedCalcVisibleEntries && Mathf.Approximately(0f, mDelayInitEntry) && mLateUpdateFirstFrame)
            {
                mLateUpdateFirstFrame = false;
                SetInitVisibleEntriesData();
                AmendContentInitPos();
            }
            mLateUpdateEntryData = false;
        }
        float dt = Time.unscaledDeltaTime;
        Vector2 offset = Vector2.zero;
        if (m_Horizontal)
        {
            float left = mContentBounds.min.x - m_EntryStartPosOffset.x;
            float right = mContentBounds.max.x;
            if (left > mViewBounds.min.x) offset.x = mViewBounds.min.x - left;
            else if (right < mViewBounds.max.x) offset.x = mViewBounds.max.x - right;
        }
        else if (m_Vertical)
        {
            float bottom = mContentBounds.min.y;
            float top = mContentBounds.max.y - m_EntryStartPosOffset.y;
            if (top < mViewBounds.max.y) offset.y = mViewBounds.max.y - top;
            else if (bottom > mViewBounds.min.y) offset.y = mViewBounds.min.y - bottom;
        }
        m_EntryStartPosOffset = Vector2.zero;
        if (!mDrgging && (Vector2.Distance(offset, Vector2.zero) > msDisThres ||
            Vector2.Distance(mVelocity, Vector2.zero) > msDisThres))
        {
            Vector2 position = m_Content.anchoredPosition;
            for (int axis = 0; axis < 2; axis++)
            {
                if (m_MovementType.Equals(MovementType.Elastic) && !Mathf.Approximately(offset[axis], 0f))
                {
                    float speed = mVelocity[axis];
                    position[axis] = Mathf.SmoothDamp(m_Content.anchoredPosition[axis],
                        m_Content.anchoredPosition[axis] + offset[axis], ref speed, m_Elasticity, float.PositiveInfinity, dt);
                    mVelocity[axis] = speed;
                }
                else if (m_Inertia)
                {
                    mVelocity[axis] *= Mathf.Pow(m_DecelerationRate, dt);
                    if (Mathf.Abs(mVelocity[axis]) < 1f) mVelocity[axis] = 0f;
                    position[axis] += dt * mVelocity[axis];
                }
                else mVelocity[axis] = 0f;
            }
            if (Vector2.Distance(mVelocity, Vector2.zero) > msDisThres)
            {
                if (m_MovementType.Equals(MovementType.Clamped))
                {
                    offset = CalculateOffset(position - m_Content.anchoredPosition);
                    position += offset;
                }
                SetContentAnchoredPosition(position);
                StartSeekEntry(offset);
            }
        }
        if (mDrgging && m_Inertia)
        {
            Vector2 speed = (m_Content.anchoredPosition - mPrevPosition) / dt;
            mVelocity = Vector2.Lerp(mVelocity, speed, dt * 10f);
        }
        if (mContentBounds != mPrevContentBounds || m_Content.anchoredPosition != mPrevPosition)
        {
            UpdateScrollbars(offset);
            AmendContentBoundPos();
            m_OnValueChanged.Invoke(normalizedPosition);
            UpdatePrevData();
        }
    }

    // RVA: 0x1B2D7F8
    private void AmendContentBoundPos()
    {
        Vector2 center = new Vector2(mContentBounds.center.x, mContentBounds.center.y);
        mContentBounds.center = center + m_Content.anchoredPosition - mPrevPosition;
    }

    // RVA: 0x1B29740
    private void AmendContentInitPos()
    {
        if (mViewRect == null) SetViewBounds();
        Vector2 pos = Vector2.zero;
        if (!Mathf.Approximately(mScrollViewInitPos.sqrMagnitude, 0f)) pos = mScrollViewInitPos;
        SetContentAnchoredPosition(pos);
        mReCalculateBounds = true;
        UpdateBounds();
        Vector2 offset = CalculateOffset(Vector2.zero);
        if (offset.sqrMagnitude > msDisThres)
        {
            SetContentAnchoredPosition(offset);
            mPrevPosition = Vector2.zero;
            AmendContentBoundPos();
        }
        UpdateScrollbars(pos);
        UpdatePrevData();
        StopMovement();
    }

    // RVA: 0x1B2C818
    private void HandleAutoScroll()
    {
        if (!mAutoScroll) return;
        float dt = Time.unscaledDeltaTime;
        Vector2 start = m_Content.anchoredPosition;
        Vector2 pos = start;
        Vector2 delta = mAutoScrollTargetPos - start;
        for (int axis = 0; axis < 2; axis++)
        {
            if (Mathf.Abs(delta[axis]) > msDisThres)
            {
                float speed = mAutoScrollVec[axis];
                float current = m_Content.anchoredPosition[axis];
                pos[axis] = Mathf.SmoothDamp(current, current + delta[axis], ref speed, mSmoothTime, float.PositiveInfinity, dt);
                mAutoScrollVec[axis] = speed;
            }
        }
        if (delta.sqrMagnitude <= msDisThres)
        {
            pos = mAutoScrollTargetPos;
            mAutoScroll = false;
            SetContentAnchoredPosition(pos);
            StartSeekEntry(pos - start);
            mAutoScrollVec = Vector2.zero;
            mOnAutoScrollComplete?.Invoke();
        }
        if (mAutoScroll)
        {
            SetContentAnchoredPosition(pos);
            StartSeekEntry(pos - start);
        }
    }

    // RVA: 0x1B2D954
    private void UpdatePrevData()
    {
        mPrevPosition = m_Content == null ? Vector2.zero : m_Content.anchoredPosition;
        mPrevContentBounds = mContentBounds;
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
        if (m_HorizontalScrollbar)
        {
            m_HorizontalScrollbar.size = Mathf.Clamp01((mViewBounds.size.x - Mathf.Abs(offset.x)) / mContentBounds.size.x);
            m_HorizontalScrollbar.value = horizontalNormalizedPosition;
        }

        if (m_VerticalScrollbar)
        {
            m_VerticalScrollbar.size = Mathf.Clamp01((mViewBounds.size.y - Mathf.Abs(offset.y)) / mContentBounds.size.y);
            m_VerticalScrollbar.value = verticalNormalizedPosition;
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
            if (m_Horizontal) UpdateBounds();
            if (mContentBounds.size.x <= mViewBounds.size.x)
                return mViewBounds.min.x > mContentBounds.min.x ? 1f : 0f;
            return (mViewBounds.min.x - mContentBounds.min.x) / (mContentBounds.size.x - mViewBounds.size.x);
        }
        // RVA: 0x1B2DC10
        set { SetNormalizedPosition(value, 0); }
    }

    // RVA: 0x1B2DAE8
    public float verticalNormalizedPosition
    {
        get
        {
            if (m_Vertical) UpdateBounds();
            if (mContentBounds.size.y <= mViewBounds.size.y)
                return mViewBounds.min.y > mContentBounds.min.y ? 1f : 0f;
            return (mViewBounds.min.y - mContentBounds.min.y) / (mContentBounds.size.y - mViewBounds.size.y);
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

        Bounds bounds = ContentBounds;
        float dx = bounds.size.x - mViewBounds.size.x;
        float dy = bounds.size.y - mViewBounds.size.y;
        if (m_Horizontal)
        {
            if (dx < pos.x) pos.x = dx;
        }
        else if (dy < pos.y) pos.y = dy;
        Vector2 delta = pos - m_Content.anchoredPosition;
        SetContentAnchoredPosition(pos);
        mReCalculateBounds = true;
        UpdateBounds();
        UpdateScrollbars(delta);
        UpdatePrevData();
        StartSeekEntry(delta);
        StopMovement();
    }

    // RVA: 0x1B2DE2C
    public void SetContentPos(Vector2 pos, float smoothTime, UnityAction onAutoScrollComplete = null)
    {
        if (m_Content == null) return;
        mAutoScrollTargetPos = pos;
        mSmoothTime = smoothTime;
        mOnAutoScrollComplete = onAutoScrollComplete;
        mAutoScroll = true;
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
        UpdateBounds();
        UpdateScrollbars(CalculateOffset(Vector2.zero));
    }

    // RVA: 0x1B2DF9C
    public void SetInitPos()
    {
        AmendContentInitPos();
    }

    // RVA: 0x1B2DFA0
    public void SetFinalPos()
    {
        mReCalculateBounds = true;
        UpdateBounds();
        Vector2 delta = Vector2.zero;
        if (m_Horizontal && mContentBounds.max.x >= mViewBounds.max.x)
            delta.x = mViewBounds.max.x - mContentBounds.max.x;
        if (m_Vertical && mContentBounds.min.y <= mViewBounds.min.y)
            delta.y = mViewBounds.min.y - mContentBounds.min.y;
        Vector2 pos = m_Content.anchoredPosition + delta;
        if (delta.sqrMagnitude > msDisThres)
        {
            SetContentAnchoredPosition(pos);
            mReCalculateBounds = true;
            UpdateBounds();
        }
        UpdateScrollbars(Vector2.zero);
        UpdatePrevData();
        CalcInitVisibleList();
        OnVisibleEntriesModified(false);
        StopMovement();
    }

    // RVA: 0x1B2AAE8
    private bool CanDragSV(PointerEventData eventData, bool detectAngle, Vector3 delta)
    {
        if (eventData == null || !eventData.button.Equals(PointerEventData.InputButton.Left)
            || !IsActive() || mForbidDrgging) return false;
        if (detectAngle && mDragLimitAngle > 0f)
        {
            if (Mathf.Approximately(delta.sqrMagnitude, 0f)) delta = eventData.delta;
            Vector3 axis = m_Horizontal ? Vector3.right : Vector3.up;
            if (Vector3.Angle(axis * Mathf.Sign(m_Horizontal ? delta.x : delta.y), delta) > mDragLimitAngle)
            {
                mCanDrag = false;
                return false;
            }
        }
        return true;
    }

    // RVA: 0x1B2AD7C
    private void UpdateBounds()
    {
        Bounds bounds = ContentBounds;
        if (m_Content == null) return;
        Vector3 size = bounds.size;
        Vector3 center = bounds.center;
        Vector3 view = mViewBounds.size;
        Vector3 extra = view - size;
        if (extra.x > 0f)
        {
            center.x -= extra.x * (m_Content.pivot.x - 0.5f);
            size.x = view.x;
        }
        if (extra.y > 0f)
        {
            center.y -= extra.y * (m_Content.pivot.y - 0.5f);
            size.y = view.y;
        }
        mContentBounds.center = center;
        mContentBounds.size = size;
    }

    // RVA: 0x1B2B3E4
    private Vector2 CalculateOffset(Vector2 delta)
    {
        Vector2 offset = Vector2.zero;
        if (m_MovementType.Equals(MovementType.Unrestricted))
        {
            return offset;
        }

        Vector2 min = mContentBounds.min;
        Vector2 max = mContentBounds.max;

        if (m_Horizontal)
        {
            min.x += delta.x - m_EntryStartPosOffset.x;
            max.x += delta.x;
            if (min.x > mViewBounds.min.x) offset.x = mViewBounds.min.x - min.x;
            else if (max.x < mViewBounds.max.x) offset.x = mViewBounds.max.x - max.x;
        }

        if (m_Vertical)
        {
            min.y += delta.y;
            max.y += delta.y - m_EntryStartPosOffset.y;
            if (max.y < mViewBounds.max.y) offset.y = mViewBounds.max.y - max.y;
            else if (min.y > mViewBounds.min.y) offset.y = mViewBounds.min.y - min.y;
        }
        m_EntryStartPosOffset = Vector2.zero;
        return offset;
    }

    // RVA: 0x1B2E1D0
    private Vector2 CalcInitOffset(Vector2 delta)
    {
        Vector2 offset = Vector2.zero;
        if (m_MovementType.Equals(MovementType.Unrestricted)) return offset;
        if (m_Horizontal) offset.x = mViewBounds.min.x - (mContentBounds.min.x + (delta.x - m_EntryStartPosOffset.x));
        if (m_Vertical) offset.y = mViewBounds.max.y - (mContentBounds.max.y + (delta.y - m_EntryStartPosOffset.y));
        return offset;
    }

    // RVA: 0x1B2E348
    private Bounds CalcRelativeWidgetBounds(RectTransform relativeTo, RectTransform content, bool considerInactive)
    {
        if (relativeTo != null && content != null)
        {
            bool isSet = false;
            Matrix4x4 toLocal = relativeTo.worldToLocalMatrix;
            Vector3 vMin = new Vector3(float.MaxValue, float.MaxValue, 0f);
            Vector3 vMax = new Vector3(float.MinValue, float.MinValue, 0f);
            CalcRelativeWidgetBounds(content, considerInactive, ref toLocal, ref vMin, ref vMax, ref isSet);
            if (isSet)
            {
                Bounds bounds = new Bounds(vMin, Vector3.zero);
                bounds.Encapsulate(vMax);
                return bounds;
            }
        }
        return new Bounds(Vector3.zero, Vector3.zero);
    }

    // RVA: 0x1B2E5D4
    private void CalcRelativeWidgetBounds(RectTransform content, bool considerInactive,
        ref Matrix4x4 toLocal, ref Vector3 vMin, ref Vector3 vMax, ref bool isSet)
    {
        if (content == null || (!considerInactive && !content.gameObject.activeSelf)) return;
        content.GetWorldCorners(mCorners);
        for (int i = 0; i < 4; i++)
        {
            Vector3 local = toLocal.MultiplyPoint3x4(mCorners[i]);
            for (int axis = 0; axis < 2; axis++)
            {
                if (local[axis] > vMax[axis]) vMax[axis] = local[axis];
                if (local[axis] < vMin[axis]) vMin[axis] = local[axis];
            }
        }
        isSet = true;
        int count = content.childCount;
        for (int i = 0; i < count; i++)
        {
            CalcRelativeWidgetBounds(content.GetChild(i) as RectTransform, considerInactive,
                ref toLocal, ref vMin, ref vMax, ref isSet);
        }
    }

    // RVA: 0x1B28FB4
    private Bounds CalcContentBounds()
    {
        return m_NeedCalcVisibleEntries ? CalcEntryBounds() : CalcRelativeWidgetBounds(viewRect, m_Content, false);
    }

    // RVA: 0x1B2ECF4
    public void ResetScrollView(int entryNum, bool keepPrePos = false)
    {
        int count = mShowEntryObjects.Count;
        for (int i = 0; i < count; i++)
        {
            GameObject cell = mShowEntryObjects[i];
            if (cell == null) continue;
            mCanUseEntryObjects.Enqueue(cell);
            cell.transform.SetParent(null);
            cell.SetActive(false);
        }
        mShowEntryObjects.Clear();
        mVelocity = Vector2.zero;
        UpdateEntryRoots(entryNum, false);
        ReCalcContentChildLayout();
        ReCalculateContentBounds();
        if (!keepPrePos)
            SetContentAnchoredPosition(CalcInitOffset(Vector2.zero) + m_Content.anchoredPosition);
        CalcInitVisibleList();
        OnVisibleEntriesModified(false);
    }

    // RVA: 0x1B2EF00
    public void DestroyEntryRoot(int entryRootIdx)
    {
        if (entryRootIdx < 0 || entryRootIdx >= mEntryRoots.Count) return;
        RectTransform root = mEntryRoots[entryRootIdx];
        mEntryRoots.Remove(root);
        mEntryNum = mEntryRoots.Count;
        Destroy(root.gameObject);
    }

    // RVA: 0x1B2A368
    private void UpdateEntryRoots(int entryNum, bool needUpdateVisibleData)
    {
        if (!m_NeedCalcVisibleEntries) return;
        InitVisibleEntriesData();
        if (mEntryNum == entryNum) return;
        if (mEntryNum < entryNum)
        {
            int count = entryNum - mEntryNum;
            for (int i = 0; i < count; i++)
            {
                GameObject go = new GameObject("EntryRoot" + (mEntryNum + i + 1));
                RectTransform root = go.AddComponent<RectTransform>();
                if (root != null) mEntryRoots.Add(root);
                go.layer = m_Content.gameObject.layer;
                go.transform.SetParent(m_Content.gameObject.transform);
                go.transform.localPosition = Vector3.zero;
                go.transform.localRotation = Quaternion.identity;
                go.transform.localScale = Vector3.one;
            }
        }
        else
        {
            int remove = mEntryNum - entryNum;
            for (int i = entryNum; i < mEntryNum; i++) Destroy(mEntryRoots[i].gameObject);
            mEntryRoots.RemoveRange(mEntryNum - remove, remove);
        }
        mEntryNum = entryNum;
    }

    // RVA: 0x1B2F014
    private void InitVisibleEntriesData()
    {
        if (mEntryRoots != null) return;
        mEntryRoots = new List<RectTransform>();
        mNewHiddenEntries = new List<int>();
        mNewVisibleEntries = new List<int>();
        mViewConrners = new Vector3[4];
        mEntryConrners = new Vector3[4];
        viewRect.GetLocalCorners(mViewConrners);
        mSeekerInfo = new SeekerInfo();
        mCanUseEntryObjects = new Queue<GameObject>();
        mCachedEntryObjects = new List<GameObject>();
        mShowEntryObjects = new List<GameObject>();
    }

    // RVA: 0x1B2B7EC
    private void StartSeekEntry(Vector2 delta)
    {
        if (!m_NeedCalcVisibleEntries || mSeekerInfo == null) return;
        if (m_Horizontal)
        {
            if (delta.x > 0f) mSeekerInfo.seekSeq = 1;
            else if (delta.x < 0f) mSeekerInfo.seekSeq = 0;
        }
        else if (m_Vertical)
        {
            if (delta.y > 0f) mSeekerInfo.seekSeq = 0;
            else if (delta.y < 0f) mSeekerInfo.seekSeq = 1;
        }
        UpdateVisibleEntriesData();
    }

    // RVA: 0x1B2F1CC
    public void UpdateVisibleEntriesData()
    {
        if (!m_NeedCalcVisibleEntries || mEntryRoots == null || mEntryRoots.Count == 0) return;
        mNewVisibleEntries.Clear();
        mNewHiddenEntries.Clear();
        while (true)
        {
            int i = mSeekerInfo.seekSeq == 0 ? mSeekerInfo.startIdx : mSeekerInfo.endIdx;
            if (i < 0 || i >= mEntryRoots.Count || EntryInScrollView(mEntryRoots[i])) break;
            mNewHiddenEntries.Add(i);
            if (mSeekerInfo.seekSeq == 0) mSeekerInfo.startIdx++;
            else mSeekerInfo.endIdx--;
        }
        while (true)
        {
            int i = mSeekerInfo.seekSeq == 0 ? mSeekerInfo.endIdx + 1 : mSeekerInfo.startIdx - 1;
            if (i < 0 || i >= mEntryRoots.Count || !EntryInScrollView(mEntryRoots[i])) break;
            mNewVisibleEntries.Add(i);
            if (mSeekerInfo.seekSeq == 0) mSeekerInfo.endIdx = i;
            else mSeekerInfo.startIdx = i;
        }
        OnVisibleEntriesModified(false);
    }

    // RVA: 0x1B2C0BC
    private void CalcInitVisibleList()
    {
        if (mEntryRoots == null || mEntryRoots.Count == 0) return;
        mNewVisibleEntries.Clear();
        mNewHiddenEntries.Clear();
        mSeekerInfo.startIdx = -1;
        mSeekerInfo.endIdx = -1;
        int count = mEntryRoots.Count;
        for (int i = 0; i < count; i++)
        {
            RectTransform root = mEntryRoots[i];
            if (root == null) continue;
            if (EntryInScrollView(root))
            {
                mNewVisibleEntries.Add(i);
                if (mSeekerInfo.startIdx == -1) mSeekerInfo.startIdx = i;
                else mSeekerInfo.endIdx = i;
            }
            else mNewHiddenEntries.Add(i);
        }
    }

    // RVA: 0x1B2D438
    public void SetInitVisibleEntriesData()
    {
        if (!m_NeedCalcVisibleEntries || mNewVisibleEntries == null) return;
        CalcInitVisibleList();
        if (mNewVisibleEntries.Count > 0 && mEntryPrefab != null)
        {
            int count = mNewVisibleEntries.Count + mSeekStep;
            for (int i = 0; i < count; i++)
            {
                if (mCachedEntryObjects.Count > i) continue;
                GameObject cell = Instantiate(mEntryPrefab.Asset as GameObject);
                if (cell == null) continue;
                mCanUseEntryObjects.Enqueue(cell);
                mCachedEntryObjects.Add(cell);
                cell.name = "Cell" + (i + 1);
                cell.SetActive(false);
            }
        }
        OnVisibleEntriesModified(true);
    }

    // RVA: 0x1B2C248
    private void OnVisibleEntriesModified(bool init)
    {
        if (mNewVisibleEntries == null || (mNewVisibleEntries.Count == 0 && mNewHiddenEntries.Count == 0))
            return;
        int roots = mEntryRoots.Count;
        if (roots == 0) return;
        if (!init)
        {
            int hidden = mNewHiddenEntries.Count;
            for (int i = 0; i < hidden; i++)
            {
                int index = mNewHiddenEntries[i];
                if (index >= roots || mEntryRoots[index].childCount == 0) continue;
                Transform child = mEntryRoots[index].GetChild(0);
                if (child == null) continue;
                mCanUseEntryObjects.Enqueue(child.gameObject);
                if (mShowEntryObjects.Contains(child.gameObject)) mShowEntryObjects.Remove(child.gameObject);
                child.SetParent(null);
                child.gameObject.SetActive(false);
            }
        }
        int visible = mNewVisibleEntries.Count;
        for (int i = 0; i < visible; i++)
        {
            GameObject root = mEntryRoots[mNewVisibleEntries[i]].gameObject;
            if (root == null || root.transform.childCount > 0) continue;
            GameObject cell = null;
            if (mCanUseEntryObjects.Count > 0) cell = mCanUseEntryObjects.Dequeue();
            else if (mEntryPrefab != null && mEntryPrefab.IsVaild)
            {
                cell = Instantiate(mEntryPrefab.Asset as GameObject);
                if (cell != null)
                {
                    cell.name = "Cell" + (i + 1);
                    mCachedEntryObjects.Add(cell);
                }
            }
            // 0x1B2C688：即使未取到对象也先加入显示列表，随后访问 layer。
            mShowEntryObjects.Add(cell);
            cell.layer = root.layer;
            cell.transform.SetParent(root.transform);
            cell.transform.localPosition = Vector3.zero;
            cell.transform.localRotation = Quaternion.identity;
            cell.transform.localScale = Vector3.one;
            cell.SetActive(true);
        }
        if (mNewVisibleEntries != null) m_OnVisibleEntriesChanged.Invoke(mNewVisibleEntries, init);
    }

    // RVA: 0x1B2F3C8
    private bool EntryInScrollView(RectTransform entry)
    {
        if (entry == null) return false;
        entry.GetWorldCorners(mEntryConrners);
        Matrix4x4 local = viewRect.worldToLocalMatrix;
        if (m_Horizontal && (local.MultiplyPoint3x4(mEntryConrners[3]).x < mViewConrners[0].x ||
            local.MultiplyPoint3x4(mEntryConrners[0]).x > mViewConrners[3].x)) return false;
        if (m_Vertical && (local.MultiplyPoint3x4(mEntryConrners[2]).y < mViewConrners[0].y ||
            local.MultiplyPoint3x4(mEntryConrners[0]).y > mViewConrners[2].y)) return false;
        return true;
    }

    // RVA: 0x1B2E854
    private Bounds CalcEntryBounds()
    {
        if (viewRect == null) return new Bounds(Vector3.zero, Vector3.zero);
        Matrix4x4 toLocal = viewRect.worldToLocalMatrix;
        Vector3 vMin = new Vector3(float.MaxValue, float.MaxValue, 0f);
        Vector3 vMax = new Vector3(float.MinValue, float.MinValue, 0f);
        for (int entry = 0; entry < mEntryNum; entry++)
        {
            mEntryRoots[entry].GetWorldCorners(mCorners);
            for (int i = 0; i < 4; i++)
            {
                Vector3 local = toLocal.MultiplyPoint3x4(mCorners[i]);
                for (int axis = 0; axis < 2; axis++)
                {
                    if (local[axis] > vMax[axis]) vMax[axis] = local[axis];
                    if (local[axis] < vMin[axis]) vMin[axis] = local[axis];
                }
            }
        }
        m_Content.GetWorldCorners(mCorners);
        for (int i = 0; i < 4; i++)
        {
            Vector3 local = toLocal.MultiplyPoint3x4(mCorners[i]);
            for (int axis = 0; axis < 2; axis++)
            {
                if (local[axis] > vMax[axis]) vMax[axis] = local[axis];
                if (local[axis] < vMin[axis]) vMin[axis] = local[axis];
            }
        }
        Bounds bounds = new Bounds(vMin, Vector3.zero);
        bounds.Encapsulate(vMax);
        return bounds;
    }

    // RVA: 0x1B29E44
    private void DestroyCachedEntryObjects()
    {
        if (mCachedEntryObjects == null) return;
        int count = mCachedEntryObjects.Count;
        for (int i = 0; i < count; i++)
        {
            Destroy(mCachedEntryObjects[i]);
            mCachedEntryObjects[i] = null;
        }
        mCachedEntryObjects.Clear();
        mCanUseEntryObjects?.Clear();
        mShowEntryObjects.Clear();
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
