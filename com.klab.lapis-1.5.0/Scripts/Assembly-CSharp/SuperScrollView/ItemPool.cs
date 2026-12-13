// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

// RVA: 0x1D7788C  .cctor
namespace SuperScrollView
{
public class ItemPool
{
	private GameObject mPrefabObj;
	private string mPrefabName;
	private int mInitCreateCount;
	private float mPadding;
	private float mStartPosOffset;
	private List<LoopListViewItem2> mTmpPooledItemList;
	private List<LoopListViewItem2> mPooledItemList;
	private static int mCurItemIdCount;
	private RectTransform mItemParent;
// RVA: 0x1D771A0
	public ItemPool()
	{
	}
// RVA: 0x1D77238
	public void Init(GameObject prefabObj, float padding, float startPosOffset, int createCount, RectTransform parent)
	{
	}
// RVA: 0x1D77534
	public LoopListViewItem2 GetItem()
	{
		return null;
	}
// RVA: 0x1D77678
	public void DestroyAllItem()
	{
	}
// RVA: 0x1D772E4
	public LoopListViewItem2 CreateItem()
	{
		return null;
	}
// RVA: 0x1D774AC
	private void RecycleItemReal(LoopListViewItem2 item)
	{
	}
// RVA: 0x1D77824
	public void RecycleItem(LoopListViewItem2 item)
	{
	}
// RVA: 0x1D77768
	public void ClearTmpRecycledItem()
	{
	}
}

}
