// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SuperScrollView
{
public class LoopListView2 : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
	private class SnapData
	{
		public SnapStatus mSnapStatus;
		public int mSnapTargetIndex;
		public float mTargetSnapVal;
		public float mCurSnapVal;
		public bool mIsForceSnapTo;
// RVA: 0x1AC4648
		public void Clear()
		{
			mSnapStatus = SnapStatus.NoTargetSet;
			mIsForceSnapTo = false;
		}
// RVA: 0x1ACB6E4
		public SnapData()
		{
		}
	}
	private Dictionary<string, ItemPool> mItemPoolDict = new Dictionary<string, ItemPool>();
	private List<ItemPool> mItemPoolList = new List<ItemPool>();
	[SerializeField]
	private List<ItemPrefabConfData> mItemPrefabDataList = new List<ItemPrefabConfData>();
	[SerializeField]
	private ListItemArrangeType mArrangeType;
	private List<LoopListViewItem2> mItemList = new List<LoopListViewItem2>();
	public RectTransform mContainerTrans;
	public ScrollRect mScrollRect;
	private RectTransform mScrollRectTransform;
	private RectTransform mViewPortRectTransform;
	private float mItemDefaultWithPaddingSize = 20f;
	private int mItemTotalCount;
	private bool mIsVertList;
	private Func<LoopListView2, int, LoopListViewItem2> mOnGetItemByIndex;
	private Vector3[] mItemWorldCorners = new Vector3[4];
	private Vector3[] mViewPortRectLocalCorners = new Vector3[4];
	private int mCurReadyMinItemIndex;
	private int mCurReadyMaxItemIndex;
	private bool mNeedCheckNextMinItem = true;
	private bool mNeedCheckNextMaxItem = true;
	private ItemPosMgr mItemPosMgr;
	private float mDistanceForRecycle0 = 300f;
	private float mDistanceForNew0 = 200f;
	private float mDistanceForRecycle1 = 300f;
	private float mDistanceForNew1 = 200f;
	[SerializeField]
	private bool mSupportScrollBar = true;
	private bool mIsDraging;
	private PointerEventData mPointerEventData;
	public Action mOnBeginDragAction;
	public Action mOnDragingAction;
	public Action mOnEndDragAction;
	private int mLastItemIndex;
	private float mLastItemPadding;
	private float mSmoothDumpVel;
	private float mSmoothDumpRate = 0.3f;
	private float mSnapFinishThreshold = 0.1f;
	private float mSnapVecThreshold = 145f;
	[SerializeField]
	private bool mItemSnapEnable;
	private Vector3 mLastFrameContainerPos = Vector3.zero;
	public Action<LoopListView2, LoopListViewItem2> mOnSnapItemFinished;
	public Action<LoopListView2, LoopListViewItem2> mOnSnapNearestChanged;
	private int mCurSnapNearestItemIndex = -1;
	private Vector2 mAdjustedVec;
	private bool mNeedAdjustVec;
	private int mLeftSnapUpdateExtraCount = 1;
	[SerializeField]
	private Vector2 mViewPortSnapPivot = Vector2.zero;
	[SerializeField]
	private Vector2 mItemSnapPivot = Vector2.zero;
	private ClickEventListener mScrollBarClickEventListener;
	private SnapData mCurSnapData = new SnapData();
	private Vector3 mLastSnapCheckPos = Vector3.zero;
	public bool mListViewInited;
	private int mListUpdateCheckFrameCount;
	public ListItemArrangeType ArrangeType
	{
// RVA: 0x1AC3C38
		get
		{
			return mArrangeType;
		}
// RVA: 0x1AC3C40
		set
		{
			mArrangeType = value;
		}
	}
	public bool IsVertList
	{
// RVA: 0x1AC3C48
		get
		{
			return mIsVertList;
		}
	}
	public int ItemTotalCount
	{
// RVA: 0x1AC3C50
		get
		{
			return mItemTotalCount;
		}
	}
	public RectTransform ContainerTrans
	{
// RVA: 0x1AC3C58
		get
		{
			return mContainerTrans;
		}
	}
	public ScrollRect ScrollRect
	{
// RVA: 0x1AC3C60
		get
		{
			return mScrollRect;
		}
	}
	public bool IsDraging
	{
// RVA: 0x1AC3C68
		get
		{
			return mIsDraging;
		}
	}
	public bool ItemSnapEnable
	{
// RVA: 0x1AC3C70
		get
		{
			return mItemSnapEnable;
		}
// RVA: 0x1AC3C78
		set
		{
			mItemSnapEnable = value;
		}
	}
	public bool SupportScrollBar
	{
// RVA: 0x1AC3C84
		get
		{
			return mSupportScrollBar;
		}
// RVA: 0x1AC3C8C
		set
		{
			mSupportScrollBar = value;
		}
	}
	public int ShownItemCount
	{
// RVA: 0x1AC5BD8
		get
		{
			return mItemList.Count;
		}
	}
	public float ViewPortSize
	{
// RVA: 0x1AC5C28
		get
		{
			return mIsVertList ? ViewPortHeight : ViewPortWidth;
		}
	}
	public float ViewPortWidth
	{
// RVA: 0x1AC5C88
		get
		{
			return mViewPortRectTransform.rect.width;
		}
	}
	public float ViewPortHeight
	{
// RVA: 0x1AC5CCC
		get
		{
			return mViewPortRectTransform.rect.height;
		}
	}
	public int CurSnapNearestItemIndex
	{
// RVA: 0x1AC9444
		get
		{
			return mCurSnapNearestItemIndex;
		}
	}
// RVA: 0x1AC3C98
	public ItemPrefabConfData GetItemPrefabConfData(string prefabName)
	{
		foreach (ItemPrefabConfData data in mItemPrefabDataList)
			if (data.mItemPrefab != null && data.mItemPrefab.name == prefabName) return data;
		return null;
	}
// RVA: 0x1AC3E1C
	public void OnItemPrefabChanged(string prefabName)
	{
		ItemPrefabConfData data = GetItemPrefabConfData(prefabName);
		if (data == null || !mItemPoolDict.TryGetValue(prefabName, out ItemPool pool)) return;
		int index = -1;
		Vector3 pos = Vector3.zero;
		if (mItemList.Count > 0)
		{
			index = mItemList[0].ItemIndex;
			pos = mItemList[0].CachedRectTransform.localPosition;
		}
		RecycleAllItem();
		ClearAllTmpRecycledItem();
		pool.DestroyAllItem();
		pool.Init(data.mItemPrefab, data.mPadding, data.mStartPosOffset, data.mInitCreateCount, mContainerTrans);
		if (index >= 0) RefreshAllShownItemWithFirstIndexAndPos(index, pos);
	}
// RVA: 0x1AC4380
	public void InitListView(int itemTotalCount, Func<LoopListView2, int, LoopListViewItem2> onGetItemByIndex, [Optional] LoopListViewInitParam initParam)
	{
		if (initParam != null)
		{
			mDistanceForRecycle0 = initParam.mDistanceForRecycle0;
			mDistanceForNew0 = initParam.mDistanceForNew0;
			mDistanceForRecycle1 = initParam.mDistanceForRecycle1;
			mDistanceForNew1 = initParam.mDistanceForNew1;
			mSmoothDumpRate = initParam.mSmoothDumpRate;
			mSnapFinishThreshold = initParam.mSnapFinishThreshold;
			mSnapVecThreshold = initParam.mSnapVecThreshold;
			mItemDefaultWithPaddingSize = initParam.mItemDefaultWithPaddingSize;
		}
		mScrollRect = gameObject.GetComponent<ScrollRect>();
		if (mScrollRect == null) return;
		mCurSnapData.Clear();
		mItemPosMgr = new ItemPosMgr(mItemDefaultWithPaddingSize);
		mScrollRectTransform = mScrollRect.GetComponent<RectTransform>();
		mContainerTrans = mScrollRect.content;
		mViewPortRectTransform = mScrollRect.viewport;
		if (mViewPortRectTransform == null) mViewPortRectTransform = mScrollRectTransform;
		mIsVertList = mArrangeType == ListItemArrangeType.TopToBottom || mArrangeType == ListItemArrangeType.BottomToTop;
		mScrollRect.horizontal = !mIsVertList;
		mScrollRect.vertical = mIsVertList;
		SetScrollbarListener();
		AdjustPivot(mViewPortRectTransform);
		AdjustAnchor(mContainerTrans);
		AdjustContainerPivot(mContainerTrans);
		InitItemPool();
		mOnGetItemByIndex = onGetItemByIndex;
		mListViewInited = true;
		ResetListView();
		SetListItemCount(itemTotalCount);
	}
// RVA: 0x1AC4654
	private void SetScrollbarListener()
	{
		mScrollBarClickEventListener = null;
		Scrollbar bar = mIsVertList ? mScrollRect.verticalScrollbar : mScrollRect.horizontalScrollbar;
		if (bar == null) return;
		mScrollBarClickEventListener = ClickEventListener.Get(bar.gameObject);
		mScrollBarClickEventListener.SetPointerUpHandler(OnPointerUpInScrollBar);
		mScrollBarClickEventListener.SetPointerDownHandler(OnPointerDownInScrollBar);
	}
// RVA: 0x1AC4F58
	private void OnPointerDownInScrollBar(GameObject obj)
	{
		mCurSnapData.Clear();
	}
// RVA: 0x1AC4F78
	private void OnPointerUpInScrollBar(GameObject obj)
	{
		ForceSnapUpdateCheck();
	}
// RVA: 0x1AC4D48
	public void ResetListView()
	{
		mViewPortRectTransform.GetLocalCorners(mViewPortRectLocalCorners);
		mContainerTrans.localPosition = Vector3.zero;
		ForceSnapUpdateCheck();
	}
// RVA: 0x1AC4DF0
	public void SetListItemCount(int itemCount, bool resetPos = true)
	{
		if (mItemTotalCount == itemCount) return;
		mCurSnapData.Clear();
		mItemTotalCount = itemCount;
		if (itemCount < 0) mSupportScrollBar = false;
		mItemPosMgr.SetItemMaxCount(mSupportScrollBar ? itemCount : 0);
		if (mItemTotalCount == 0)
		{
			mNeedCheckNextMinItem = mNeedCheckNextMaxItem = false;
			mCurReadyMinItemIndex = mCurReadyMaxItemIndex = 0;
			RecycleAllItem();
			ClearAllTmpRecycledItem();
			UpdateContentSize();
			return;
		}
		mLeftSnapUpdateExtraCount = 1;
		mNeedCheckNextMinItem = mNeedCheckNextMaxItem = true;
		if (resetPos || mItemList.Count == 0) MovePanelToItemIndex(0, 0f);
		else if (mItemList[mItemList.Count - 1].ItemIndex > mItemTotalCount - 1)
			MovePanelToItemIndex(mItemTotalCount - 1, 0f);
		else
		{
			UpdateContentSize();
			UpdateAllShownItemsPos();
		}
	}
// RVA: 0x1AC5AE8
	public LoopListViewItem2 GetShownItemByItemIndex(int itemIndex)
	{
		int count = mItemList.Count;
		if (count == 0 || itemIndex < mItemList[0].ItemIndex || itemIndex > mItemList[count - 1].ItemIndex)
			return null;
		return mItemList[itemIndex - mItemList[0].ItemIndex];
	}
// RVA: 0x1AC5D10
	public LoopListViewItem2 GetShownItemByIndex(int index)
	{
		return index < 0 || index >= mItemList.Count ? null : mItemList[index];
	}
// RVA: 0x1AC5D94
	public LoopListViewItem2 GetShownItemByIndexWithoutCheck(int index)
	{
		return mItemList[index];
	}
// RVA: 0x1AC5E0C
	public int GetIndexInShownItemList(LoopListViewItem2 item)
	{
		if (item == null) return -1;
		int count = mItemList.Count;
		for (int i = 0; i < count; i++)
			if (mItemList[i] == item) return i;
		return -1;
	}
// RVA: 0x1AC5F18
	public void DoActionForEachShownItem(Action<LoopListViewItem2, object> action, object param)
	{
		if (action == null) return;
		int count = mItemList.Count;
		for (int i = 0; i < count; i++) action(mItemList[i], param);
	}
// RVA: 0x1AC5FE4
	public LoopListViewItem2 NewListViewItem(string itemPrefabName)
	{
		if (!mItemPoolDict.TryGetValue(itemPrefabName, out ItemPool pool)) return null;
		LoopListViewItem2 item = pool.GetItem();
		RectTransform rect = item.GetComponent<RectTransform>();
		rect.SetParent(mContainerTrans);
		rect.localScale = Vector3.one;
		rect.localPosition = Vector3.zero;
		rect.localEulerAngles = Vector3.zero;
		item.ParentListView = this;
		return item;
	}
// RVA: 0x1AC6104
	public void OnItemSizeChanged(int itemIndex)
	{
		LoopListViewItem2 item = GetShownItemByItemIndex(itemIndex);
		if (item == null) return;
		if (mSupportScrollBar)
			SetItemSize(itemIndex, mIsVertList ? item.CachedRectTransform.rect.height : item.CachedRectTransform.rect.width, item.Padding);
		UpdateContentSize();
		UpdateAllShownItemsPos();
	}
// RVA: 0x1AC6264
	public void RefreshItemByItemIndex(int itemIndex)
	{
		LoopListViewItem2 old = GetShownItemByItemIndex(itemIndex);
		if (old == null) return;
		int first = mItemList[0].ItemIndex;
		int offset = itemIndex - first;
		Vector3 pos = old.CachedRectTransform.localPosition;
		RecycleItemTmp(old);
		LoopListViewItem2 item = GetNewItemByIndex(itemIndex);
		if (item == null)
		{
			RefreshAllShownItemWithFirstIndex(first);
			return;
		}
		mItemList[offset] = item;
		if (mIsVertList) pos.x = item.StartPosOffset;
		else pos.y = item.StartPosOffset;
		item.CachedRectTransform.localPosition = pos;
		OnItemSizeChanged(itemIndex);
		ClearAllTmpRecycledItem();
	}
// RVA: 0x1AC6828
	public void FinishSnapImmediately()
	{
		UpdateSnapMove(true);
	}
// RVA: 0x1AC5054
	public void MovePanelToItemIndex(int itemIndex, float offset)
	{
		mScrollRect.StopMovement();
		mCurSnapData.Clear();
		if (itemIndex < 0 || mItemTotalCount == 0) return;
		if (mItemTotalCount > 0 && itemIndex >= mItemTotalCount) itemIndex = mItemTotalCount - 1;
		offset = Mathf.Max(offset, 0f);
		Vector3 pos = Vector3.zero;
		float size = ViewPortSize;
		if (offset > size) offset = size;
		switch (mArrangeType)
		{
			case ListItemArrangeType.TopToBottom: pos.y = -Mathf.Max(mContainerTrans.localPosition.y, 0f) - offset; break;
			case ListItemArrangeType.BottomToTop: pos.y = offset - Mathf.Min(mContainerTrans.localPosition.y, 0f); break;
			case ListItemArrangeType.LeftToRight: pos.x = offset - Mathf.Min(mContainerTrans.localPosition.x, 0f); break;
			case ListItemArrangeType.RightToLeft: pos.x = -Mathf.Max(mContainerTrans.localPosition.x, 0f) - offset; break;
		}
		RecycleAllItem();
		LoopListViewItem2 item = GetNewItemByIndex(itemIndex);
		if (item != null)
		{
			if (mIsVertList) pos.x = item.StartPosOffset;
			else pos.y = item.StartPosOffset;
			item.CachedRectTransform.localPosition = pos;
			if (mSupportScrollBar)
				SetItemSize(itemIndex, mIsVertList ? item.CachedRectTransform.rect.height : item.CachedRectTransform.rect.width, item.Padding);
			mItemList.Add(item);
			UpdateContentSize();
			UpdateListView(size + 100f, size + 100f, size, size);
			AdjustPanelPos();
		}
		ClearAllTmpRecycledItem();
	}
// RVA: 0x1AC7178
	public void RefreshAllShownItem()
	{
		if (mItemList.Count != 0) RefreshAllShownItemWithFirstIndex(mItemList[0].ItemIndex);
	}
// RVA: 0x1AC6644
	public void RefreshAllShownItemWithFirstIndex(int firstItemIndex)
	{
		int count = mItemList.Count;
		if (count == 0) return;
		Vector3 pos = mItemList[0].CachedRectTransform.localPosition;
		RecycleAllItem();
		for (int i = 0; i < count; i++)
		{
			int index = firstItemIndex + i;
			LoopListViewItem2 item = GetNewItemByIndex(index);
			if (item == null) break;
			if (mIsVertList) pos.x = item.StartPosOffset;
			else pos.y = item.StartPosOffset;
			item.CachedRectTransform.localPosition = pos;
			if (mSupportScrollBar)
				SetItemSize(index, mIsVertList ? item.CachedRectTransform.rect.height : item.CachedRectTransform.rect.width, item.Padding);
			mItemList.Add(item);
		}
		UpdateContentSize();
		UpdateAllShownItemsPos();
		ClearAllTmpRecycledItem();
	}
// RVA: 0x1AC41F4
	public void RefreshAllShownItemWithFirstIndexAndPos(int firstItemIndex, Vector3 pos)
	{
		RecycleAllItem();
		LoopListViewItem2 item = GetNewItemByIndex(firstItemIndex);
		if (item == null) return;
		if (mIsVertList) pos.x = item.StartPosOffset;
		else pos.y = item.StartPosOffset;
		item.CachedRectTransform.localPosition = pos;
		if (mSupportScrollBar)
			SetItemSize(firstItemIndex, mIsVertList ? item.CachedRectTransform.rect.height : item.CachedRectTransform.rect.width, item.Padding);
		mItemList.Add(item);
		UpdateContentSize();
		UpdateAllShownItemsPos();
		UpdateListView(mDistanceForRecycle0, mDistanceForRecycle1, mDistanceForNew0, mDistanceForNew1);
		ClearAllTmpRecycledItem();
	}
// RVA: 0x1AC647C
	private void RecycleItemTmp(LoopListViewItem2 item)
	{
		if (item == null || string.IsNullOrEmpty(item.ItemPrefabName)) return;
		if (mItemPoolDict.TryGetValue(item.ItemPrefabName, out ItemPool pool)) pool.RecycleItem(item);
	}
// RVA: 0x1AC4150
	private void ClearAllTmpRecycledItem()
	{
		int count = mItemPoolList.Count;
		for (int i = 0; i < count; i++) mItemPoolList[i].ClearTmpRecycledItem();
	}
// RVA: 0x1AC404C
	private void RecycleAllItem()
	{
		foreach (LoopListViewItem2 item in mItemList) RecycleItemTmp(item);
		mItemList.Clear();
	}
// RVA: 0x1AC4988
	private void AdjustContainerPivot(RectTransform rtf)
	{
		AdjustPivot(rtf);
	}
// RVA: 0x1AC4828
	private void AdjustPivot(RectTransform rtf)
	{
		Vector2 pivot = rtf.pivot;
		switch (mArrangeType)
		{
			case ListItemArrangeType.TopToBottom: pivot.y = 1f; break;
			case ListItemArrangeType.BottomToTop: pivot.y = 0f; break;
			case ListItemArrangeType.LeftToRight: pivot.x = 0f; break;
			case ListItemArrangeType.RightToLeft: pivot.x = 1f; break;
		}
		rtf.pivot = pivot;
	}
// RVA: 0x1AC71EC
	private void AdjustContainerAnchor(RectTransform rtf)
	{
		AdjustAnchor(rtf);
	}
// RVA: 0x1AC48A4
	private void AdjustAnchor(RectTransform rtf)
	{
		Vector2 min = rtf.anchorMin, max = rtf.anchorMax;
		switch (mArrangeType)
		{
			case ListItemArrangeType.TopToBottom: min.y = max.y = 1f; break;
			case ListItemArrangeType.BottomToTop: min.y = max.y = 0f; break;
			case ListItemArrangeType.LeftToRight: min.x = max.x = 0f; break;
			case ListItemArrangeType.RightToLeft: min.x = max.x = 1f; break;
		}
		rtf.anchorMin = min;
		rtf.anchorMax = max;
	}
// RVA: 0x1AC4A04
	public void InitItemPool()
	{
		foreach (ItemPrefabConfData data in mItemPrefabDataList)
		{
			GameObject prefab = data.mItemPrefab;
			if (prefab == null) continue;
			string name = prefab.name;
			if (mItemPoolDict.ContainsKey(name)) continue;
			RectTransform rect = prefab.GetComponent<RectTransform>();
			if (rect == null) continue;
			AdjustAnchor(rect);
			AdjustPivot(rect);
			if (prefab.GetComponent<LoopListViewItem2>() == null) prefab.AddComponent<LoopListViewItem2>();
			ItemPool pool = new ItemPool();
			pool.Init(prefab, data.mPadding, data.mStartPosOffset, data.mInitCreateCount, mContainerTrans);
			mItemPoolDict.Add(name, pool);
			mItemPoolList.Add(pool);
		}
	}
// RVA: 0x1AC72D0
	public virtual void OnBeginDrag(PointerEventData eventData)
	{
		if (eventData.button != PointerEventData.InputButton.Left) return;
		mIsDraging = true;
		mCurSnapData.Clear();
		CacheDragPointerEventData(eventData);
		mOnBeginDragAction?.Invoke();
	}
// RVA: 0x1AC7454
	public virtual void OnEndDrag(PointerEventData eventData)
	{
		if (eventData.button != PointerEventData.InputButton.Left) return;
		mIsDraging = false;
		mPointerEventData = null;
		mOnEndDragAction?.Invoke();
		ForceSnapUpdateCheck();
	}
// RVA: 0x1AC74AC
	public virtual void OnDrag(PointerEventData eventData)
	{
		if (eventData.button != PointerEventData.InputButton.Left) return;
		CacheDragPointerEventData(eventData);
		mOnDragingAction?.Invoke();
	}
// RVA: 0x1AC7330
	private void CacheDragPointerEventData(PointerEventData eventData)
	{
		if (mPointerEventData == null) mPointerEventData = new PointerEventData(EventSystem.current);
		mPointerEventData.button = eventData.button;
		mPointerEventData.position = eventData.position;
		mPointerEventData.pointerPressRaycast = eventData.pointerPressRaycast;
		mPointerEventData.pointerCurrentRaycast = eventData.pointerCurrentRaycast;
	}
// RVA: 0x1AC6554
	private LoopListViewItem2 GetNewItemByIndex(int index)
	{
		if (index < 0 && mSupportScrollBar || mItemTotalCount > 0 && index >= mItemTotalCount) return null;
		LoopListViewItem2 item = mOnGetItemByIndex(this, index);
		if (item == null) return null;
		item.ItemIndex = index;
		item.ItemCreatedCheckFrameCount = mListUpdateCheckFrameCount;
		return item;
	}
// RVA: 0x1AC620C
	private void SetItemSize(int itemIndex, float itemSize, float padding)
	{
		mItemPosMgr.SetItemSize(itemIndex, itemSize + padding);
		if (itemIndex < mLastItemIndex) return;
		mLastItemIndex = itemIndex;
		mLastItemPadding = padding;
	}
// RVA: 0x1AC74F4
	private void GetPlusItemIndexAndPosAtGivenPos(float pos, ref int index, ref float itemPos)
	{
		mItemPosMgr.GetItemIndexAndPosAtGivenPos(pos, ref index, ref itemPos);
	}
// RVA: 0x1AC7510
	private float GetItemPos(int itemIndex)
	{
		return mItemPosMgr.GetItemPos(itemIndex);
	}
// RVA: 0x1AC752C
	public Vector3 GetItemCornerPosInViewPort(LoopListViewItem2 item, ItemCornerEnum corner = ItemCornerEnum.LeftBottom)
	{
		item.CachedRectTransform.GetWorldCorners(mItemWorldCorners);
		return mViewPortRectTransform.InverseTransformPoint(mItemWorldCorners[(int)corner]);
	}
// RVA: 0x1AC6918
	private void AdjustPanelPos()
	{
		if (mItemList.Count == 0) return;
		UpdateAllShownItemsPos();
		float viewSize = ViewPortSize;
		float contentSize = GetContentPanelSize();
		LoopListViewItem2 first = mItemList[0], last = mItemList[mItemList.Count - 1];
		bool reset;
		float gap = 0f;
		switch (mArrangeType)
		{
			case ListItemArrangeType.TopToBottom:
				reset = contentSize <= viewSize || GetItemCornerPosInViewPort(first, ItemCornerEnum.LeftTop).y < mViewPortRectLocalCorners[1].y;
				if (!reset) gap = GetItemCornerPosInViewPort(last).y - mViewPortRectLocalCorners[0].y;
				break;
			case ListItemArrangeType.BottomToTop:
				reset = contentSize <= viewSize || GetItemCornerPosInViewPort(first).y > mViewPortRectLocalCorners[0].y;
				if (!reset) gap = mViewPortRectLocalCorners[1].y - GetItemCornerPosInViewPort(last, ItemCornerEnum.LeftTop).y;
				break;
			case ListItemArrangeType.LeftToRight:
				reset = contentSize <= viewSize || GetItemCornerPosInViewPort(first, ItemCornerEnum.LeftTop).x > mViewPortRectLocalCorners[1].x;
				if (!reset) gap = mViewPortRectLocalCorners[2].x - GetItemCornerPosInViewPort(last, ItemCornerEnum.RightTop).x;
				break;
			case ListItemArrangeType.RightToLeft:
				reset = contentSize <= viewSize || GetItemCornerPosInViewPort(first, ItemCornerEnum.RightTop).x < mViewPortRectLocalCorners[2].x;
				if (!reset) gap = GetItemCornerPosInViewPort(last, ItemCornerEnum.LeftTop).x - mViewPortRectLocalCorners[1].x;
				break;
			default: return;
		}
		if (reset)
		{
			Vector3 pos = mContainerTrans.localPosition;
			if (mIsVertList) pos.y = 0f;
			else pos.x = 0f;
			mContainerTrans.localPosition = pos;
			first.CachedRectTransform.localPosition = mIsVertList
				? new Vector3(first.StartPosOffset, 0f, 0f) : new Vector3(0f, first.StartPosOffset, 0f);
		}
		else
		{
			if (gap <= 0f) return;
			Vector3 pos = first.CachedRectTransform.localPosition;
			switch (mArrangeType)
			{
				case ListItemArrangeType.TopToBottom: pos.y -= gap; break;
				case ListItemArrangeType.BottomToTop: pos.y += gap; break;
				case ListItemArrangeType.LeftToRight: pos.x += gap; break;
				case ListItemArrangeType.RightToLeft: pos.x -= gap; break;
			}
			first.CachedRectTransform.localPosition = pos;
		}
		UpdateAllShownItemsPos();
	}
// RVA: 0x1AC7760
	private void Update()
	{
		if (!mListViewInited) return;
		if (mNeedAdjustVec)
		{
			mNeedAdjustVec = false;
			if ((mIsVertList ? mScrollRect.velocity.y * mAdjustedVec.y : mScrollRect.velocity.x * mAdjustedVec.x) > 0f)
				mScrollRect.velocity = mAdjustedVec;
		}
		if (mSupportScrollBar) mItemPosMgr.Update(false);
		UpdateSnapMove();
		UpdateListView(mDistanceForRecycle0, mDistanceForRecycle1, mDistanceForNew0, mDistanceForNew1);
		ClearAllTmpRecycledItem();
		mLastFrameContainerPos = mContainerTrans.localPosition;
	}
// RVA: 0x1AC6830
	private void UpdateSnapMove(bool immediate = false)
	{
		if (!mItemSnapEnable) return;
		if (mIsVertList) UpdateSnapVertical(immediate);
		else UpdateSnapHorizontal(immediate);
	}
// RVA: 0x1AC8774
	public void UpdateAllShownItemSnapData()
	{
		if (!mItemSnapEnable || mItemList.Count == 0) return;
		ScanSnapPositions(false);
	}
// RVA: 0x1AC7840
	private void UpdateSnapVertical(bool immediate = false)
	{
		UpdateSnapAxis(true, immediate);
	}
// RVA: 0x1AC9230
	private void UpdateCurSnapData()
	{
		if (mItemList.Count == 0)
		{
			mCurSnapData.Clear();
			return;
		}
		if (mCurSnapData.mSnapStatus == SnapStatus.SnapMoveFinish)
		{
			if (mCurSnapData.mSnapTargetIndex == mCurSnapNearestItemIndex) return;
			mCurSnapData.mSnapStatus = SnapStatus.NoTargetSet;
		}
		if (mCurSnapData.mSnapStatus == SnapStatus.SnapMoving)
		{
			if (mCurSnapData.mSnapTargetIndex == mCurSnapNearestItemIndex || mCurSnapData.mIsForceSnapTo) return;
			mCurSnapData.mSnapStatus = SnapStatus.NoTargetSet;
		}
		if (mCurSnapData.mSnapStatus == SnapStatus.NoTargetSet)
		{
			if (GetShownItemByItemIndex(mCurSnapNearestItemIndex) == null) return;
			mCurSnapData.mSnapTargetIndex = mCurSnapNearestItemIndex;
			mCurSnapData.mSnapStatus = SnapStatus.TargetHasSet;
			mCurSnapData.mIsForceSnapTo = false;
		}
		if (mCurSnapData.mSnapStatus != SnapStatus.TargetHasSet) return;
		LoopListViewItem2 target = GetShownItemByItemIndex(mCurSnapData.mSnapTargetIndex);
		if (target == null)
		{
			mCurSnapData.Clear();
			return;
		}
		UpdateAllShownItemSnapData();
		mCurSnapData.mTargetSnapVal = target.DistanceWithViewPortSnapCenter;
		mCurSnapData.mCurSnapVal = 0f;
		mCurSnapData.mSnapStatus = SnapStatus.SnapMoving;
	}
// RVA: 0x1AC9210
	public void ClearSnapData()
	{
		mCurSnapData.Clear();
	}
// RVA: 0x1AC9408
	public void SetSnapTargetItemIndex(int itemIndex)
	{
		mCurSnapData.mSnapTargetIndex = itemIndex;
		mCurSnapData.mSnapStatus = SnapStatus.TargetHasSet;
		mCurSnapData.mIsForceSnapTo = true;
	}
// RVA: 0x1AC4F94
	public void ForceSnapUpdateCheck()
	{
		if (mLeftSnapUpdateExtraCount <= 0) mLeftSnapUpdateExtraCount = 1;
	}
// RVA: 0x1AC7FD4
	private void UpdateSnapHorizontal(bool immediate = false)
	{
		UpdateSnapAxis(false, immediate);
	}

	// 0x1AC8774 写入距离；0x1AC7840、0x1AC7FD4 只查找最近项。共用相同的坐标递推。
	private int ScanSnapPositions(bool nearestOnly)
	{
		int count = mItemList.Count;
		bool negative = mArrangeType == ListItemArrangeType.TopToBottom || mArrangeType == ListItemArrangeType.RightToLeft;
		bool vertical = mArrangeType == ListItemArrangeType.TopToBottom || mArrangeType == ListItemArrangeType.BottomToTop;
		ItemCornerEnum corner;
		switch (mArrangeType)
		{
			case ListItemArrangeType.TopToBottom:
			case ListItemArrangeType.LeftToRight: corner = ItemCornerEnum.LeftTop; break;
			case ListItemArrangeType.BottomToTop: corner = ItemCornerEnum.LeftBottom; break;
			case ListItemArrangeType.RightToLeft: corner = ItemCornerEnum.RightTop; break;
			default: return -1;
		}
		Vector3 start = GetItemCornerPosInViewPort(mItemList[0], corner);
		float edge = vertical ? start.y : start.x;
		float pivot = vertical ? mViewPortSnapPivot.y : mViewPortSnapPivot.x;
		float length = vertical ? ViewPortHeight : ViewPortWidth;
		float center = negative ? -(1f - pivot) * length : pivot * length;
		float best = float.MaxValue;
		for (int i = 0; i < count; i++)
		{
			LoopListViewItem2 item = mItemList[i];
			float itemPivot = vertical ? mItemSnapPivot.y : mItemSnapPivot.x;
			float itemCenter = negative ? edge - item.ItemSize * (1f - itemPivot) : edge + item.ItemSize * itemPivot;
			float distance = center - itemCenter;
			if (nearestOnly)
			{
				float abs = Mathf.Abs(distance);
				if (!(abs < best)) return i - 1;
				best = abs;
			}
			else item.DistanceWithViewPortSnapCenter = distance;
			edge = negative ? edge - item.ItemSizeWithPadding : edge + item.ItemSizeWithPadding;
		}
		return count - 1;
	}

	// 0x1AC7840、0x1AC7FD4 的轴向公共逻辑。
	private void UpdateSnapAxis(bool vertical, bool immediate)
	{
		if (!mItemSnapEnable || mItemList.Count == 0) return;
		Vector3 pos = mContainerTrans.localPosition;
		float current = vertical ? pos.y : pos.x;
		float previous = vertical ? mLastSnapCheckPos.y : mLastSnapCheckPos.x;
		mLastSnapCheckPos = pos;
		if (current != previous || mLeftSnapUpdateExtraCount > 0)
		{
			if (current == previous) mLeftSnapUpdateExtraCount--;
			int nearest = ScanSnapPositions(true);
			if (nearest < 0) mCurSnapNearestItemIndex = -1;
			else
			{
				int old = mCurSnapNearestItemIndex;
				mCurSnapNearestItemIndex = mItemList[nearest].ItemIndex;
				if (old != mCurSnapNearestItemIndex) mOnSnapNearestChanged?.Invoke(this, mItemList[nearest]);
			}
		}
		if (!CanSnap())
		{
			mCurSnapData.Clear();
			return;
		}
		float velocity = vertical ? mScrollRect.velocity.y : mScrollRect.velocity.x;
		UpdateCurSnapData();
		if (mCurSnapData.mSnapStatus != SnapStatus.SnapMoving) return;
		if (Mathf.Abs(velocity) > 0f) mScrollRect.StopMovement();
		float oldValue = mCurSnapData.mCurSnapVal;
		mCurSnapData.mCurSnapVal = Mathf.SmoothDamp(oldValue, mCurSnapData.mTargetSnapVal, ref mSmoothDumpVel, mSmoothDumpRate);
		if (immediate || Mathf.Abs(mCurSnapData.mTargetSnapVal - mCurSnapData.mCurSnapVal) < mSnapFinishThreshold)
		{
			mCurSnapData.mSnapStatus = SnapStatus.SnapMoveFinish;
			current = current + mCurSnapData.mTargetSnapVal - oldValue;
			if (mOnSnapItemFinished != null)
			{
				LoopListViewItem2 item = GetShownItemByItemIndex(mCurSnapNearestItemIndex);
				if (item != null) mOnSnapItemFinished(this, item);
			}
		}
		else current += mCurSnapData.mCurSnapVal - oldValue;
		switch (mArrangeType)
		{
			case ListItemArrangeType.TopToBottom: pos.y = Mathf.Clamp(current, 0f, mViewPortRectLocalCorners[0].y + mContainerTrans.rect.height); break;
			case ListItemArrangeType.BottomToTop: pos.y = Mathf.Clamp(current, mViewPortRectLocalCorners[1].y - mContainerTrans.rect.height, 0f); break;
			case ListItemArrangeType.LeftToRight: pos.x = Mathf.Clamp(current, mViewPortRectLocalCorners[2].x - mContainerTrans.rect.width, 0f); break;
			case ListItemArrangeType.RightToLeft: pos.x = Mathf.Clamp(current, 0f, mViewPortRectLocalCorners[1].x + mContainerTrans.rect.width); break;
			default: return;
		}
		mContainerTrans.localPosition = pos;
	}
// RVA: 0x1AC8EE0
	private bool CanSnap()
	{
		if (mIsDraging || mScrollBarClickEventListener != null && mScrollBarClickEventListener.IsPressd) return false;
		if (mIsVertList ? mContainerTrans.rect.height <= ViewPortHeight : mContainerTrans.rect.width <= ViewPortWidth) return false;
		float speed = Mathf.Abs(mIsVertList ? mScrollRect.velocity.y : mScrollRect.velocity.x);
		if (speed > mSnapVecThreshold) return false;
		if (speed < 2f) return true;
		Vector3 pos = mContainerTrans.localPosition;
		switch (mArrangeType)
		{
			case ListItemArrangeType.TopToBottom: return pos.y >= -3f && pos.y <= mViewPortRectLocalCorners[0].y + mContainerTrans.rect.height + 3f;
			case ListItemArrangeType.BottomToTop: return pos.y <= 3f && pos.y >= mViewPortRectLocalCorners[1].y - mContainerTrans.rect.height - 3f;
			case ListItemArrangeType.LeftToRight: return pos.x <= 3f && pos.x >= mViewPortRectLocalCorners[2].x - mContainerTrans.rect.width - 3f;
			case ListItemArrangeType.RightToLeft: return pos.x >= -3f && pos.x <= mViewPortRectLocalCorners[1].x + mContainerTrans.rect.width + 3f;
			default: return true;
		}
	}
// RVA: 0x1AC6854
	public void UpdateListView(float distanceForRecycle0, float distanceForRecycle1, float distanceForNew0, float distanceForNew1)
	{
		mListUpdateCheckFrameCount++;
		int limit = mSupportScrollBar ? 999 : 50;
		if (mIsVertList)
		{
			for (int i = 1; i < limit; i++)
				if (!UpdateForVertList(distanceForRecycle0, distanceForRecycle1, distanceForNew0, distanceForNew1)) break;
		}
		else
		{
			for (int i = 1; i < limit; i++)
				if (!UpdateForHorizontalList(distanceForRecycle0, distanceForRecycle1, distanceForNew0, distanceForNew1)) break;
		}
	}
// RVA: 0x1AC944C
	private bool UpdateForVertList(float distanceForRecycle0, float distanceForRecycle1, float distanceForNew0, float distanceForNew1)
	{
		return UpdateVisibleRange(true, mArrangeType == ListItemArrangeType.TopToBottom,
			distanceForRecycle0, distanceForRecycle1, distanceForNew0, distanceForNew1);
	}
// RVA: 0x1ACA1D4
	private bool UpdateForHorizontalList(float distanceForRecycle0, float distanceForRecycle1, float distanceForNew0, float distanceForNew1)
	{
		return UpdateVisibleRange(false, mArrangeType != ListItemArrangeType.LeftToRight,
			distanceForRecycle0, distanceForRecycle1, distanceForNew0, distanceForNew1);
	}

	// 0x1AC944C、0x1ACA1D4：一次至多增删一项，按排列方向统一距离符号。
	private bool UpdateVisibleRange(bool vertical, bool negative, float recycle0, float recycle1, float add0, float add1)
	{
		int count = mItemList.Count;
		if (mItemTotalCount == 0)
		{
			if (count > 0) RecycleAllItem();
			return false;
		}
		if (count == 0)
		{
			float offset = vertical ? mContainerTrans.localPosition.y : mContainerTrans.localPosition.x;
			float pos = negative ? -Mathf.Max(offset, 0f) : -Mathf.Min(offset, 0f);
			int index = 0;
			if (mSupportScrollBar)
			{
				GetPlusItemIndexAndPosAtGivenPos(negative ? -pos : pos, ref index, ref pos);
				if (negative) pos = -pos;
			}
			LoopListViewItem2 item = GetNewItemByIndex(index);
			if (item == null) return false;
			if (mSupportScrollBar) SetItemSize(index, vertical ? item.CachedRectTransform.rect.height : item.CachedRectTransform.rect.width, item.Padding);
			mItemList.Add(item);
			item.CachedRectTransform.localPosition = vertical
				? new Vector3(item.StartPosOffset, pos, 0f) : new Vector3(pos, item.StartPosOffset, 0f);
			UpdateContentSize();
			return true;
		}

		float viewStart = vertical ? (negative ? mViewPortRectLocalCorners[1].y : mViewPortRectLocalCorners[0].y)
			: (negative ? mViewPortRectLocalCorners[2].x : mViewPortRectLocalCorners[1].x);
		float viewEnd = vertical ? (negative ? mViewPortRectLocalCorners[0].y : mViewPortRectLocalCorners[1].y)
			: (negative ? mViewPortRectLocalCorners[1].x : mViewPortRectLocalCorners[2].x);
		LoopListViewItem2 first = mItemList[0];
		first.CachedRectTransform.GetWorldCorners(mItemWorldCorners);
		Vector3 topLeft = mViewPortRectTransform.InverseTransformPoint(mItemWorldCorners[1]);
		Vector3 opposite = mViewPortRectTransform.InverseTransformPoint(mItemWorldCorners[vertical ? 0 : 2]);
		float start = vertical ? (negative ? topLeft.y : opposite.y) : (negative ? opposite.x : topLeft.x);
		float end = vertical ? (negative ? opposite.y : topLeft.y) : (negative ? topLeft.x : opposite.x);
		if (!mIsDraging && first.ItemCreatedCheckFrameCount != mListUpdateCheckFrameCount &&
			(negative ? end - viewStart : viewStart - end) > recycle0)
		{
			mItemList.RemoveAt(0);
			RecycleItemTmp(first);
			if (!mSupportScrollBar)
			{
				UpdateContentSize();
				CheckIfNeedUpdataItemPos();
			}
			return true;
		}
		LoopListViewItem2 last = mItemList[count - 1];
		last.CachedRectTransform.GetWorldCorners(mItemWorldCorners);
		topLeft = mViewPortRectTransform.InverseTransformPoint(mItemWorldCorners[1]);
		opposite = mViewPortRectTransform.InverseTransformPoint(mItemWorldCorners[vertical ? 0 : 2]);
		float lastStart = vertical ? (negative ? topLeft.y : opposite.y) : (negative ? opposite.x : topLeft.x);
		float lastEnd = vertical ? (negative ? opposite.y : topLeft.y) : (negative ? topLeft.x : opposite.x);
		if (!mIsDraging && last.ItemCreatedCheckFrameCount != mListUpdateCheckFrameCount &&
			(negative ? viewEnd - lastStart : lastStart - viewEnd) > recycle1)
		{
			mItemList.RemoveAt(count - 1);
			RecycleItemTmp(last);
			if (!mSupportScrollBar)
			{
				UpdateContentSize();
				CheckIfNeedUpdataItemPos();
			}
			return true;
		}
		if ((negative ? viewEnd - lastEnd : lastEnd - viewEnd) < add1)
		{
			if (last.ItemIndex > mCurReadyMaxItemIndex)
			{
				mCurReadyMaxItemIndex = last.ItemIndex;
				mNeedCheckNextMaxItem = true;
			}
			int index = last.ItemIndex + 1;
			if (index <= mCurReadyMaxItemIndex || mNeedCheckNextMaxItem)
			{
				LoopListViewItem2 item = GetNewItemByIndex(index);
				if (item != null)
				{
					if (mSupportScrollBar) SetItemSize(index, vertical ? item.CachedRectTransform.rect.height : item.CachedRectTransform.rect.width, item.Padding);
					mItemList.Add(item);
					float pos = vertical ? last.CachedRectTransform.localPosition.y : last.CachedRectTransform.localPosition.x;
					float size = vertical ? last.CachedRectTransform.rect.height : last.CachedRectTransform.rect.width;
					pos = negative ? pos - size - last.Padding : pos + size + last.Padding;
					item.CachedRectTransform.localPosition = vertical
						? new Vector3(item.StartPosOffset, pos, 0f) : new Vector3(pos, item.StartPosOffset, 0f);
					UpdateContentSize();
					CheckIfNeedUpdataItemPos();
					if (index > mCurReadyMaxItemIndex) mCurReadyMaxItemIndex = index;
					return true;
				}
				mNeedCheckNextMaxItem = false;
				if (!vertical || negative) mCurReadyMaxItemIndex = last.ItemIndex;
				CheckIfNeedUpdataItemPos();
			}
		}
		if ((negative ? start - viewStart : viewStart - start) < add0)
		{
			if (first.ItemIndex < mCurReadyMinItemIndex)
			{
				mCurReadyMinItemIndex = first.ItemIndex;
				mNeedCheckNextMinItem = true;
			}
			int index = first.ItemIndex - 1;
			if (index < mCurReadyMinItemIndex && !mNeedCheckNextMinItem) return false;
			LoopListViewItem2 item = GetNewItemByIndex(index);
			if (item == null)
			{
				mNeedCheckNextMinItem = false;
				if (!vertical || negative) mCurReadyMinItemIndex = first.ItemIndex;
				return false;
			}
			if (mSupportScrollBar) SetItemSize(index, vertical ? item.CachedRectTransform.rect.height : item.CachedRectTransform.rect.width, item.Padding);
			mItemList.Insert(0, item);
			float pos = vertical ? first.CachedRectTransform.localPosition.y : first.CachedRectTransform.localPosition.x;
			float size = vertical ? item.CachedRectTransform.rect.height : item.CachedRectTransform.rect.width;
			pos = negative ? pos + size + item.Padding : pos - size - item.Padding;
			item.CachedRectTransform.localPosition = vertical
				? new Vector3(item.StartPosOffset, pos, 0f) : new Vector3(pos, item.StartPosOffset, 0f);
			UpdateContentSize();
			CheckIfNeedUpdataItemPos();
			if (index < mCurReadyMinItemIndex) mCurReadyMinItemIndex = index;
			return true;
		}
		return false;
	}
// RVA: 0x1AC75AC
	private float GetContentPanelSize()
	{
		if (mSupportScrollBar)
		{
			float total = mItemPosMgr.mTotalSize;
			return total > 0f ? Mathf.Max(total - mLastItemPadding, 0f) : 0f;
		}
		int count = mItemList.Count;
		if (count == 0) return 0f;
		float size = 0f;
		for (int i = 0; i < count - 1; i++) size += mItemList[i].ItemSizeWithPadding;
		return size + mItemList[count - 1].ItemSize;
	}
// RVA: 0x1ACAF78
	private void CheckIfNeedUpdataItemPos()
	{
		if (mItemList.Count == 0) return;
		LoopListViewItem2 first = mItemList[0], last = mItemList[mItemList.Count - 1];
		float size = GetContentPanelSize();
		float begin, end;
		switch (mArrangeType)
		{
			case ListItemArrangeType.TopToBottom: begin = -first.TopY; end = -last.BottomY; break;
			case ListItemArrangeType.BottomToTop: begin = first.BottomY; end = last.TopY; break;
			case ListItemArrangeType.LeftToRight: begin = first.LeftX; end = last.RightX; break;
			case ListItemArrangeType.RightToLeft: begin = -first.RightX; end = -last.LeftX; break;
			default: return;
		}
		if (begin < 0f || first.ItemIndex == mCurReadyMinItemIndex && begin != 0f ||
			end > size || last.ItemIndex == mCurReadyMaxItemIndex && end != size)
			UpdateAllShownItemsPos();
	}
// RVA: 0x1AC5328
	private void UpdateAllShownItemsPos()
	{
		int count = mItemList.Count;
		if (count == 0) return;
		mAdjustedVec = (mContainerTrans.localPosition - mLastFrameContainerPos) / Time.deltaTime;
		if ((uint)mArrangeType <= (uint)ListItemArrangeType.RightToLeft)
		{
			bool vertical = mArrangeType == ListItemArrangeType.TopToBottom || mArrangeType == ListItemArrangeType.BottomToTop;
			bool negative = mArrangeType == ListItemArrangeType.TopToBottom || mArrangeType == ListItemArrangeType.RightToLeft;
			float pos = mSupportScrollBar ? GetItemPos(mItemList[0].ItemIndex) : 0f;
			if (negative) pos = -pos;
			Vector3 old = mItemList[0].CachedRectTransform.localPosition;
			float delta = pos - (vertical ? old.y : old.x);
			for (int i = 0; i < count; i++)
			{
				LoopListViewItem2 item = mItemList[i];
				item.CachedRectTransform.localPosition = vertical
					? new Vector3(item.StartPosOffset, pos, 0f) : new Vector3(pos, item.StartPosOffset, 0f);
				float size = vertical ? item.CachedRectTransform.rect.height : item.CachedRectTransform.rect.width;
				pos = negative ? pos - size - item.Padding : pos + size + item.Padding;
			}
			if (delta != 0f)
			{
				Vector3 container = mContainerTrans.localPosition;
				if (vertical) container.y -= delta;
				else container.x -= delta;
				if (mArrangeType == ListItemArrangeType.TopToBottom) container.z = 0f;
				mContainerTrans.localPosition = container;
			}
		}
		if (!mIsDraging) return;
		mScrollRect.OnBeginDrag(mPointerEventData);
		mScrollRect.Rebuild(CanvasUpdate.PostLayout);
		mScrollRect.velocity = mAdjustedVec;
		mNeedAdjustVec = true;
	}
// RVA: 0x1AC4FB0
	private void UpdateContentSize()
	{
		float size = GetContentPanelSize();
		if (mIsVertList)
		{
			if (mContainerTrans.rect.height != size) mContainerTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
		}
		else if (mContainerTrans.rect.width != size)
			mContainerTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
	}
// RVA: 0x1ACB4EC
	public LoopListView2()
	{
	}
}

}
