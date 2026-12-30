// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

namespace SuperScrollView
{
public class ItemPool
{
	private GameObject mPrefabObj;
	private string mPrefabName;
	private int mInitCreateCount = 1;
	private float mPadding;
	private float mStartPosOffset;
	private List<LoopListViewItem2> mTmpPooledItemList = new List<LoopListViewItem2>();
	private List<LoopListViewItem2> mPooledItemList = new List<LoopListViewItem2>();
	// RVA: 0x1D7788C
	private static int mCurItemIdCount;
	// RVA: 0x1D7788C
	static ItemPool() { }
	private RectTransform mItemParent;
// RVA: 0x1D771A0
	public ItemPool()
	{
	}
// RVA: 0x1D77238
	public void Init(GameObject prefabObj, float padding, float startPosOffset, int createCount, RectTransform parent)
	{
		mPrefabObj = prefabObj;
		mPrefabName = prefabObj.name;
		mInitCreateCount = createCount;
		mPadding = padding;
		mStartPosOffset = startPosOffset;
		mItemParent = parent;
		mPrefabObj.SetActive(false);
		for (int i = 0; i < mInitCreateCount; i++) RecycleItemReal(CreateItem());
	}
// RVA: 0x1D77534
	public LoopListViewItem2 GetItem()
	{
		mCurItemIdCount++;
		LoopListViewItem2 item;
		var list = mTmpPooledItemList.Count > 0 ? mTmpPooledItemList : mPooledItemList;
		if (list.Count > 0)
		{
			int index = list.Count - 1;
			item = list[index];
			list.RemoveAt(index);
			item.gameObject.SetActive(true);
		}
		else item = CreateItem();
		item.Padding = mPadding;
		item.ItemId = mCurItemIdCount;
		return item;
	}
// RVA: 0x1D77678
	public void DestroyAllItem()
	{
		ClearTmpRecycledItem();
		int count = mPooledItemList.Count;
		for (int i = 0; i < count; i++)
			Object.DestroyImmediate(mPooledItemList[i].gameObject);
		mPooledItemList.Clear();
	}
// RVA: 0x1D772E4
	public LoopListViewItem2 CreateItem()
	{
		GameObject obj = Object.Instantiate(mPrefabObj, Vector3.zero, Quaternion.identity, mItemParent);
		obj.SetActive(true);
		RectTransform rect = obj.GetComponent<RectTransform>();
		rect.localScale = Vector3.one;
		rect.localPosition = Vector3.zero;
		rect.localEulerAngles = Vector3.zero;
		LoopListViewItem2 item = obj.GetComponent<LoopListViewItem2>();
		item.ItemPrefabName = mPrefabName;
		item.StartPosOffset = mStartPosOffset;
		return item;
	}
// RVA: 0x1D774AC
	private void RecycleItemReal(LoopListViewItem2 item)
	{
		item.gameObject.SetActive(false);
		mPooledItemList.Add(item);
	}
// RVA: 0x1D77824
	public void RecycleItem(LoopListViewItem2 item)
	{
		mTmpPooledItemList.Add(item);
	}
// RVA: 0x1D77768
	public void ClearTmpRecycledItem()
	{
		int count = mTmpPooledItemList.Count;
		if (count == 0) return;
		for (int i = 0; i < count; i++) RecycleItemReal(mTmpPooledItemList[i]);
		mTmpPooledItemList.Clear();
	}
}

}
