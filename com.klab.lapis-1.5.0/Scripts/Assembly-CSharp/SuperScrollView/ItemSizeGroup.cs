// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================


namespace SuperScrollView
{
public class ItemSizeGroup
{
	public float[] mItemSizeArray;
	public float[] mItemStartPosArray;
	public int mItemCount;
	private int mDirtyBeginIndex;
	public float mGroupSize;
	public float mGroupStartPos;
	public float mGroupEndPos;
	public int mGroupIndex;
	private float mItemDefaultSize;
	public bool IsDirty
	{
// RVA: 0x1AC39CC
		get
		{
			return mDirtyBeginIndex < mItemCount;
		}
	}
// RVA: 0x1AC3848
	public ItemSizeGroup(int index, float itemDefaultSize)
	{
		mGroupIndex = index;
		mItemDefaultSize = itemDefaultSize;
		Init();
	}
// RVA: 0x1AC3890
	public void Init()
	{
		mItemSizeArray = new float[ItemPosMgr.mItemMaxCountPerGroup];
		if (mItemDefaultSize != 0f)
			for (int i = 0; i < mItemSizeArray.Length; i++)
				mItemSizeArray[i] = mItemDefaultSize;
		mItemStartPosArray = new float[ItemPosMgr.mItemMaxCountPerGroup];
		mItemStartPosArray[0] = 0f;
		mItemCount = ItemPosMgr.mItemMaxCountPerGroup;
		mGroupSize = mItemDefaultSize * mItemSizeArray.Length;
		mDirtyBeginIndex = mItemDefaultSize == 0f ? mItemCount : 0;
	}
// RVA: 0x1AC3988
	public float GetItemStartPos(int index)
	{
		return mGroupStartPos + mItemStartPosArray[index];
	}
// RVA: 0x1AC39DC
	public float SetItemSize(int index, float size)
	{
		float old = mItemSizeArray[index];
		if (size == old) return 0f;
		mItemSizeArray[index] = size;
		if (mDirtyBeginIndex > index) mDirtyBeginIndex = index;
		float delta = size - old;
		mGroupSize += delta;
		return delta;
	}
// RVA: 0x1AC3A4C
	public void SetItemCount(int count)
	{
		if (mItemCount == count) return;
		mItemCount = count;
		RecalcGroupSize();
	}
// RVA: 0x1AC3A64
	public void RecalcGroupSize()
	{
		mGroupSize = 0f;
		for (int i = 0; i < mItemCount; i++)
			mGroupSize += mItemSizeArray[i];
	}
// RVA: 0x1AC3ACC
	public int GetItemIndexByPos(float pos)
	{
		int low = 0, high = mItemCount - 1;
		while (low <= high)
		{
			int mid = (low + high) / 2;
			float start = mItemStartPosArray[mid];
			float end = start + mItemSizeArray[mid];
			if (start <= pos && end >= pos) return mid;
			if (end < pos) low = mid + 1;
			else high = mid - 1;
		}
		return -1;
	}
// RVA: 0x1AC3B94
	public void UpdateAllItemStartPos()
	{
		if (mDirtyBeginIndex >= mItemCount) return;
		for (int i = mDirtyBeginIndex > 1 ? mDirtyBeginIndex : 1; i < mItemCount; i++)
			mItemStartPosArray[i] = mItemStartPosArray[i - 1] + mItemSizeArray[i - 1];
		mDirtyBeginIndex = mItemCount;
	}
}

}
