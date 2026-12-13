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
		}
// RVA: 0x1ACB6E4
		public SnapData()
		{
		}
	}
	private Dictionary<string, ItemPool> mItemPoolDict;
	private List<ItemPool> mItemPoolList;
	[SerializeField]
	private List<ItemPrefabConfData> mItemPrefabDataList;
	[SerializeField]
	private ListItemArrangeType mArrangeType;
	private List<LoopListViewItem2> mItemList;
	public RectTransform mContainerTrans;
	public ScrollRect mScrollRect;
	private RectTransform mScrollRectTransform;
	private RectTransform mViewPortRectTransform;
	private float mItemDefaultWithPaddingSize;
	private int mItemTotalCount;
	private bool mIsVertList;
	private Func<LoopListView2, int, LoopListViewItem2> mOnGetItemByIndex;
	private Vector3[] mItemWorldCorners;
	private Vector3[] mViewPortRectLocalCorners;
	private int mCurReadyMinItemIndex;
	private int mCurReadyMaxItemIndex;
	private bool mNeedCheckNextMinItem;
	private bool mNeedCheckNextMaxItem;
	private ItemPosMgr mItemPosMgr;
	private float mDistanceForRecycle0;
	private float mDistanceForNew0;
	private float mDistanceForRecycle1;
	private float mDistanceForNew1;
	[SerializeField]
	private bool mSupportScrollBar;
	private bool mIsDraging;
	private PointerEventData mPointerEventData;
	public Action mOnBeginDragAction;
	public Action mOnDragingAction;
	public Action mOnEndDragAction;
	private int mLastItemIndex;
	private float mLastItemPadding;
	private float mSmoothDumpVel;
	private float mSmoothDumpRate;
	private float mSnapFinishThreshold;
	private float mSnapVecThreshold;
	[SerializeField]
	private bool mItemSnapEnable;
	private Vector3 mLastFrameContainerPos;
	public Action<LoopListView2, LoopListViewItem2> mOnSnapItemFinished;
	public Action<LoopListView2, LoopListViewItem2> mOnSnapNearestChanged;
	private int mCurSnapNearestItemIndex;
	private Vector2 mAdjustedVec;
	private bool mNeedAdjustVec;
	private int mLeftSnapUpdateExtraCount;
	[SerializeField]
	private Vector2 mViewPortSnapPivot;
	[SerializeField]
	private Vector2 mItemSnapPivot;
	private ClickEventListener mScrollBarClickEventListener;
	private SnapData mCurSnapData;
	private Vector3 mLastSnapCheckPos;
	public bool mListViewInited;
	private int mListUpdateCheckFrameCount;
	public ListItemArrangeType ArrangeType
	{
// RVA: 0x1AC3C38
		get
		{
			return default(ListItemArrangeType);
		}
// RVA: 0x1AC3C40
		set
		{
		}
	}
	public bool IsVertList
	{
// RVA: 0x1AC3C48
		get
		{
			return default(bool);
		}
	}
	public int ItemTotalCount
	{
// RVA: 0x1AC3C50
		get
		{
			return default(int);
		}
	}
	public RectTransform ContainerTrans
	{
// RVA: 0x1AC3C58
		get
		{
			return null;
		}
	}
	public ScrollRect ScrollRect
	{
// RVA: 0x1AC3C60
		get
		{
			return null;
		}
	}
	public bool IsDraging
	{
// RVA: 0x1AC3C68
		get
		{
			return default(bool);
		}
	}
	public bool ItemSnapEnable
	{
// RVA: 0x1AC3C70
		get
		{
			return default(bool);
		}
// RVA: 0x1AC3C78
		set
		{
		}
	}
	public bool SupportScrollBar
	{
// RVA: 0x1AC3C84
		get
		{
			return default(bool);
		}
// RVA: 0x1AC3C8C
		set
		{
		}
	}
	public int ShownItemCount
	{
// RVA: 0x1AC5BD8
		get
		{
			return default(int);
		}
	}
	public float ViewPortSize
	{
// RVA: 0x1AC5C28
		get
		{
			return default(float);
		}
	}
	public float ViewPortWidth
	{
// RVA: 0x1AC5C88
		get
		{
			return default(float);
		}
	}
	public float ViewPortHeight
	{
// RVA: 0x1AC5CCC
		get
		{
			return default(float);
		}
	}
	public int CurSnapNearestItemIndex
	{
// RVA: 0x1AC9444
		get
		{
			return default(int);
		}
	}
// RVA: 0x1AC3C98
	public ItemPrefabConfData GetItemPrefabConfData(string prefabName)
	{
		return null;
	}
// RVA: 0x1AC3E1C
	public void OnItemPrefabChanged(string prefabName)
	{
	}
// RVA: 0x1AC4380
	public void InitListView(int itemTotalCount, Func<LoopListView2, int, LoopListViewItem2> onGetItemByIndex, [Optional] LoopListViewInitParam initParam)
	{
	}
// RVA: 0x1AC4654
	private void SetScrollbarListener()
	{
	}
// RVA: 0x1AC4F58
	private void OnPointerDownInScrollBar(GameObject obj)
	{
	}
// RVA: 0x1AC4F78
	private void OnPointerUpInScrollBar(GameObject obj)
	{
	}
// RVA: 0x1AC4D48
	public void ResetListView()
	{
	}
// RVA: 0x1AC4DF0
	public void SetListItemCount(int itemCount, bool resetPos = true)
	{
	}
// RVA: 0x1AC5AE8
	public LoopListViewItem2 GetShownItemByItemIndex(int itemIndex)
	{
		return null;
	}
// RVA: 0x1AC5D10
	public LoopListViewItem2 GetShownItemByIndex(int index)
	{
		return null;
	}
// RVA: 0x1AC5D94
	public LoopListViewItem2 GetShownItemByIndexWithoutCheck(int index)
	{
		return null;
	}
// RVA: 0x1AC5E0C
	public int GetIndexInShownItemList(LoopListViewItem2 item)
	{
		return default(int);
	}
// RVA: 0x1AC5F18
	public void DoActionForEachShownItem(Action<LoopListViewItem2, object> action, object param)
	{
	}
// RVA: 0x1AC5FE4
	public LoopListViewItem2 NewListViewItem(string itemPrefabName)
	{
		return null;
	}
// RVA: 0x1AC6104
	public void OnItemSizeChanged(int itemIndex)
	{
	}
// RVA: 0x1AC6264
	public void RefreshItemByItemIndex(int itemIndex)
	{
	}
// RVA: 0x1AC6828
	public void FinishSnapImmediately()
	{
	}
// RVA: 0x1AC5054
	public void MovePanelToItemIndex(int itemIndex, float offset)
	{
	}
// RVA: 0x1AC7178
	public void RefreshAllShownItem()
	{
	}
// RVA: 0x1AC6644
	public void RefreshAllShownItemWithFirstIndex(int firstItemIndex)
	{
	}
// RVA: 0x1AC41F4
	public void RefreshAllShownItemWithFirstIndexAndPos(int firstItemIndex, Vector3 pos)
	{
	}
// RVA: 0x1AC647C
	private void RecycleItemTmp(LoopListViewItem2 item)
	{
	}
// RVA: 0x1AC4150
	private void ClearAllTmpRecycledItem()
	{
	}
// RVA: 0x1AC404C
	private void RecycleAllItem()
	{
	}
// RVA: 0x1AC4988
	private void AdjustContainerPivot(RectTransform rtf)
	{
	}
// RVA: 0x1AC4828
	private void AdjustPivot(RectTransform rtf)
	{
	}
// RVA: 0x1AC71EC
	private void AdjustContainerAnchor(RectTransform rtf)
	{
	}
// RVA: 0x1AC48A4
	private void AdjustAnchor(RectTransform rtf)
	{
	}
// RVA: 0x1AC4A04
	public void InitItemPool()
	{
	}
// RVA: 0x1AC72D0
	public virtual void OnBeginDrag(PointerEventData eventData)
	{
	}
// RVA: 0x1AC7454
	public virtual void OnEndDrag(PointerEventData eventData)
	{
	}
// RVA: 0x1AC74AC
	public virtual void OnDrag(PointerEventData eventData)
	{
	}
// RVA: 0x1AC7330
	private void CacheDragPointerEventData(PointerEventData eventData)
	{
	}
// RVA: 0x1AC6554
	private LoopListViewItem2 GetNewItemByIndex(int index)
	{
		return null;
	}
// RVA: 0x1AC620C
	private void SetItemSize(int itemIndex, float itemSize, float padding)
	{
	}
// RVA: 0x1AC74F4
	private void GetPlusItemIndexAndPosAtGivenPos(float pos, ref int index, ref float itemPos)
	{
	}
// RVA: 0x1AC7510
	private float GetItemPos(int itemIndex)
	{
		return default(float);
	}
// RVA: 0x1AC752C
	public Vector3 GetItemCornerPosInViewPort(LoopListViewItem2 item, ItemCornerEnum corner = ItemCornerEnum.LeftBottom)
	{
		return default(Vector3);
	}
// RVA: 0x1AC6918
	private void AdjustPanelPos()
	{
	}
// RVA: 0x1AC7760
	private void Update()
	{
	}
// RVA: 0x1AC6830
	private void UpdateSnapMove(bool immediate = false)
	{
	}
// RVA: 0x1AC8774
	public void UpdateAllShownItemSnapData()
	{
	}
// RVA: 0x1AC7840
	private void UpdateSnapVertical(bool immediate = false)
	{
	}
// RVA: 0x1AC9230
	private void UpdateCurSnapData()
	{
	}
// RVA: 0x1AC9210
	public void ClearSnapData()
	{
	}
// RVA: 0x1AC9408
	public void SetSnapTargetItemIndex(int itemIndex)
	{
	}
// RVA: 0x1AC4F94
	public void ForceSnapUpdateCheck()
	{
	}
// RVA: 0x1AC7FD4
	private void UpdateSnapHorizontal(bool immediate = false)
	{
	}
// RVA: 0x1AC8EE0
	private bool CanSnap()
	{
		return default(bool);
	}
// RVA: 0x1AC6854
	public void UpdateListView(float distanceForRecycle0, float distanceForRecycle1, float distanceForNew0, float distanceForNew1)
	{
	}
// RVA: 0x1AC944C
	private bool UpdateForVertList(float distanceForRecycle0, float distanceForRecycle1, float distanceForNew0, float distanceForNew1)
	{
		return default(bool);
	}
// RVA: 0x1ACA1D4
	private bool UpdateForHorizontalList(float distanceForRecycle0, float distanceForRecycle1, float distanceForNew0, float distanceForNew1)
	{
		return default(bool);
	}
// RVA: 0x1AC75AC
	private float GetContentPanelSize()
	{
		return default(float);
	}
// RVA: 0x1ACAF78
	private void CheckIfNeedUpdataItemPos()
	{
	}
// RVA: 0x1AC5328
	private void UpdateAllShownItemsPos()
	{
	}
// RVA: 0x1AC4FB0
	private void UpdateContentSize()
	{
	}
// RVA: 0x1ACB4EC
	public LoopListView2()
	{
	}
}

}
