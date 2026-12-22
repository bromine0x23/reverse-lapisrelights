// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System.Collections.Generic;

namespace SuperScrollView
{
public class ItemPosMgr
{
	public const int mItemMaxCountPerGroup = 100;
	private List<ItemSizeGroup> mItemSizeGroupList = new List<ItemSizeGroup>();
	private int mDirtyBeginIndex = int.MaxValue;
	public float mTotalSize;
	public float mItemDefaultSize;
// RVA: 0x1D77890
	public ItemPosMgr(float itemDefaultSize)
	{
		mItemDefaultSize = itemDefaultSize;
	}
// RVA: 0x1D77924
	public void SetItemMaxCount(int maxCount)
	{
		int count = maxCount / mItemMaxCountPerGroup;
		int tail = maxCount % mItemMaxCountPerGroup;
		if (tail > 0) count++;
		else tail = mItemMaxCountPerGroup;
		mDirtyBeginIndex = 0;
		mTotalSize = 0f;
		int oldCount = mItemSizeGroupList.Count;
		if (oldCount > count)
			mItemSizeGroupList.RemoveRange(count, oldCount - count);
		else
			for (int i = oldCount; i < count; i++)
				mItemSizeGroupList.Add(new ItemSizeGroup(i, mItemDefaultSize));
		if (count == 0) return;
		for (int i = 0; i < count - 1; i++)
			mItemSizeGroupList[i].SetItemCount(mItemMaxCountPerGroup);
		mItemSizeGroupList[count - 1].SetItemCount(tail);
		for (int i = 0; i < count; i++)
			mTotalSize += mItemSizeGroupList[i].mGroupSize;
	}
// RVA: 0x1D77B3C
	public void SetItemSize(int itemIndex, float size)
	{
		int group = itemIndex / mItemMaxCountPerGroup;
		float delta = mItemSizeGroupList[group].SetItemSize(itemIndex % mItemMaxCountPerGroup, size);
		if (delta != 0f && group < mDirtyBeginIndex) mDirtyBeginIndex = group;
		mTotalSize += delta;
	}
// RVA: 0x1D77C14
	public float GetItemPos(int itemIndex)
	{
		Update(true);
		return mItemSizeGroupList[itemIndex / mItemMaxCountPerGroup].GetItemStartPos(itemIndex % mItemMaxCountPerGroup);
	}
// RVA: 0x1D77E04
	public void GetItemIndexAndPosAtGivenPos(float pos, ref int index, ref float itemPos)
	{
		Update(true);
		index = 0;
		itemPos = 0f;
		int low = 0, high = mItemSizeGroupList.Count - 1;
		while (low <= high)
		{
			int mid = (low + high) / 2;
			ItemSizeGroup group = mItemSizeGroupList[mid];
			if (group.mGroupStartPos <= pos && group.mGroupEndPos >= pos)
			{
				int local = group.GetItemIndexByPos(pos - group.mGroupStartPos);
				if (local < 0) return;
				index = group.mGroupIndex * mItemMaxCountPerGroup + local;
				itemPos = group.GetItemStartPos(local);
				return;
			}
			if (group.mGroupEndPos < pos) low = mid + 1;
			else high = mid - 1;
		}
	}
// RVA: 0x1D77CC0
	public void Update(bool updateAll)
	{
		int count = mItemSizeGroupList.Count;
		int updated = 0;
		while (mDirtyBeginIndex < count)
		{
			int i = mDirtyBeginIndex;
			ItemSizeGroup group = mItemSizeGroupList[i];
			mDirtyBeginIndex++;
			group.UpdateAllItemStartPos();
			group.mGroupStartPos = i == 0 ? 0f : mItemSizeGroupList[i - 1].mGroupEndPos;
			group.mGroupEndPos = group.mGroupStartPos + group.mGroupSize;
			if (++updated >= 2 && !updateAll) break;
		}
	}
}

}
