// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using UnityEngine;

namespace SuperScrollView
{
public class LoopListViewItem2 : MonoBehaviour
{
	private int mItemIndex = -1;
	private int mItemId = -1;
	private LoopListView2 mParentListView;
	private bool mIsInitHandlerCalled;
	private string mItemPrefabName;
	private RectTransform mCachedRectTransform;
	private float mPadding;
	private float mDistanceWithViewPortSnapCenter;
	private int mItemCreatedCheckFrameCount;
	private float mStartPosOffset;
	private object mUserObjectData;
	private int mUserIntData1;
	private int mUserIntData2;
	private string mUserStringData1;
	private string mUserStringData2;
	public object UserObjectData
	{
// RVA: 0x1ACB778
		get
		{
			return mUserObjectData;
		}
// RVA: 0x1ACB780
		set
		{
			mUserObjectData = value;
		}
	}
	public int UserIntData1
	{
// RVA: 0x1ACB788
		get
		{
			return mUserIntData1;
		}
// RVA: 0x1ACB790
		set
		{
			mUserIntData1 = value;
		}
	}
	public int UserIntData2
	{
// RVA: 0x1ACB798
		get
		{
			return mUserIntData2;
		}
// RVA: 0x1ACB7A0
		set
		{
			mUserIntData2 = value;
		}
	}
	public string UserStringData1
	{
// RVA: 0x1ACB7A8
		get
		{
			return mUserStringData1;
		}
// RVA: 0x1ACB7B0
		set
		{
			mUserStringData1 = value;
		}
	}
	public string UserStringData2
	{
// RVA: 0x1ACB7B8
		get
		{
			return mUserStringData2;
		}
// RVA: 0x1ACB7C0
		set
		{
			mUserStringData2 = value;
		}
	}
	public float DistanceWithViewPortSnapCenter
	{
// RVA: 0x1ACB7C8
		get
		{
			return mDistanceWithViewPortSnapCenter;
		}
// RVA: 0x1ACB7D0
		set
		{
			mDistanceWithViewPortSnapCenter = value;
		}
	}
	public float StartPosOffset
	{
// RVA: 0x1ACB7D8
		get
		{
			return mStartPosOffset;
		}
// RVA: 0x1ACB7E0
		set
		{
			mStartPosOffset = value;
		}
	}
	public int ItemCreatedCheckFrameCount
	{
// RVA: 0x1ACB7E8
		get
		{
			return mItemCreatedCheckFrameCount;
		}
// RVA: 0x1ACB7F0
		set
		{
			mItemCreatedCheckFrameCount = value;
		}
	}
	public float Padding
	{
// RVA: 0x1ACB7F8
		get
		{
			return mPadding;
		}
// RVA: 0x1ACB800
		set
		{
			mPadding = value;
		}
	}
	public RectTransform CachedRectTransform
	{
// RVA: 0x1AC3FA4
		get
		{
			if (mCachedRectTransform == null)
				mCachedRectTransform = gameObject.GetComponent<RectTransform>();
			return mCachedRectTransform;
		}
	}
	public string ItemPrefabName
	{
// RVA: 0x1ACB808
		get
		{
			return mItemPrefabName;
		}
// RVA: 0x1ACB810
		set
		{
			mItemPrefabName = value;
		}
	}
	public int ItemIndex
	{
// RVA: 0x1ACB818
		get
		{
			return mItemIndex;
		}
// RVA: 0x1ACB820
		set
		{
			mItemIndex = value;
		}
	}
	public int ItemId
	{
// RVA: 0x1ACB828
		get
		{
			return mItemId;
		}
// RVA: 0x1ACB830
		set
		{
			mItemId = value;
		}
	}
	public bool IsInitHandlerCalled
	{
// RVA: 0x1ACB838
		get
		{
			return mIsInitHandlerCalled;
		}
// RVA: 0x1ACB840
		set
		{
			mIsInitHandlerCalled = value;
		}
	}
	public LoopListView2 ParentListView
	{
// RVA: 0x1ACB84C
		get
		{
			return mParentListView;
		}
// RVA: 0x1ACB854
		set
		{
			mParentListView = value;
		}
	}
	public float TopY
	{
// RVA: 0x1ACB22C
		get
		{
			switch (mParentListView.ArrangeType)
			{
				case ListItemArrangeType.TopToBottom: return CachedRectTransform.localPosition.y;
				case ListItemArrangeType.BottomToTop: return CachedRectTransform.localPosition.y + CachedRectTransform.rect.height;
				default: return 0f;
			}
		}
	}
	public float BottomY
	{
// RVA: 0x1ACB2DC
		get
		{
			switch (mParentListView.ArrangeType)
			{
				case ListItemArrangeType.TopToBottom: return CachedRectTransform.localPosition.y - CachedRectTransform.rect.height;
				case ListItemArrangeType.BottomToTop: return CachedRectTransform.localPosition.y;
				default: return 0f;
			}
		}
	}
	public float LeftX
	{
// RVA: 0x1ACB38C
		get
		{
			switch (mParentListView.ArrangeType)
			{
				case ListItemArrangeType.LeftToRight: return CachedRectTransform.localPosition.x;
				case ListItemArrangeType.RightToLeft: return CachedRectTransform.localPosition.x - CachedRectTransform.rect.width;
				default: return 0f;
			}
		}
	}
	public float RightX
	{
// RVA: 0x1ACB43C
		get
		{
			switch (mParentListView.ArrangeType)
			{
				case ListItemArrangeType.LeftToRight: return CachedRectTransform.localPosition.x + CachedRectTransform.rect.width;
				case ListItemArrangeType.RightToLeft: return CachedRectTransform.localPosition.x;
				default: return 0f;
			}
		}
	}
	public float ItemSize
	{
// RVA: 0x1AC8E7C
		get
		{
			return mParentListView.IsVertList ? CachedRectTransform.rect.height : CachedRectTransform.rect.width;
		}
	}
	public float ItemSizeWithPadding
	{
// RVA: 0x1AC8E54
		get
		{
			return ItemSize + mPadding;
		}
	}
// RVA: 0x1ACB85C
	public LoopListViewItem2()
	{
	}
}

}
