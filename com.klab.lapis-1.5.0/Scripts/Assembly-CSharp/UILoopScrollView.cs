// Lapis Re:Lights 1.5.0 — dump.cs + ARM64 libil2cpp.so
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class UILoopScrollView : MonoBehaviour
{
    public UnityAction<UILoopScrollViewItem> onTweenComplete;
    public UnityAction onChangeItem;
    public float centerScale;
    public float xSpace;
    public float cellWidth;
    public float yFixedPositionValue;
    public int startCenterIndex;
    public float lerpDuration;
    public float factor;
    public List<UILoopScrollViewItem> listItems;
    private bool mEnableLerpTween;
    private float mCurrentTime;
    private int mCenterIndex;
    private int mOffsetIndex;
    private UILoopScrollViewItem mCurCenterItem;
    private UILoopScrollViewItem mPreCenterItem;
    private bool mCanChangeItem;
    private float mDFactor;
    private List<Vector3> mItemOrginalPositions;
    private float mXPosAccValue;
    private float mTweenXValue;
    private float mPreTweenValue;
    private bool mIsTweenForBackToCenter;
    private Vector3 mCenterScale;

    // RVA: 0x1727904 / 0x172790C
    public bool EnableDrag { get; set; }

    // RVA: 0x1727918
    public void OnGotoNext()
    {
        if (!mCanChangeItem) return;
        onChangeItem?.Invoke();
        SetHorizontalTargetItemIndex(FindItemByRealIdx(mCenterIndex + 1));
    }

    // RVA: 0x1727B60
    public void OnGotoPrevious()
    {
        if (!mCanChangeItem) return;
        onChangeItem?.Invoke();
        SetHorizontalTargetItemIndex(FindItemByRealIdx(mCenterIndex - 1));
    }

    // RVA: 0x1727BB0
    public void OnBeginDragView()
    {
        if (mEnableLerpTween || !EnableDrag) return;
        mOffsetIndex = 0;
        mXPosAccValue = 0f;
        onChangeItem?.Invoke();
    }

    // RVA: 0x1727BE0
    public void OnDragView(Vector2 delta)
    {
        if (mEnableLerpTween || !EnableDrag) return;
        if (Mathf.Abs(delta.x) > 0f) HandleMove(delta.x * factor);
    }

    // RVA: 0x1727FD8
    public void OnDragViewEnd()
    {
        if (mEnableLerpTween || !EnableDrag) return;
        float min = float.MaxValue;
        int nearest = 0;
        for (int i = 0; i < listItems.Count; i++)
        {
            float distance = Mathf.Abs(listItems[i].GetPosition().x);
            if (distance < min)
            {
                min = distance;
                nearest = i;
                mTweenXValue = listItems[i].GetPosition().x;
            }
        }
        mXPosAccValue = 0f;
        mPreCenterItem = mCurCenterItem;
        mCurCenterItem = listItems[nearest];
        mIsTweenForBackToCenter = true;
        LerpTweenToTarget(mOffsetIndex, true);
    }

    // RVA: 0x1728260
    private void Awake()
    {
        EnableDrag = true;
        if (listItems == null) listItems = new List<UILoopScrollViewItem>();
        mItemOrginalPositions = new List<Vector3>();
    }

    // RVA: 0x1728300
    private void Start()
    {
        mCenterScale = new Vector3(centerScale, centerScale, centerScale);
        if (listItems.Count == 0) listItems = GetComponentsInChildren<UILoopScrollViewItem>().ToList();
        int count = listItems.Count;
        for (int i = 0; i < count; i++) mItemOrginalPositions.Add(Vector3.zero);
        mCanChangeItem = true;
        mDFactor = Mathf.RoundToInt(1f / count * 10000f) * 0.0001f;
        mCenterIndex = count / 2 + count % 2 - 1;
        float halfCenter = centerScale * cellWidth * .5f;
        for (int i = count - 1; i >= 0; i--)
        {
            int offset = i - mCenterIndex;
            float x = offset == 0 ? 0f : Mathf.Sign(offset) *
                (halfCenter + (cellWidth + xSpace) * (Mathf.Abs(offset) - 1) + cellWidth * .5f);
            mItemOrginalPositions[i] = new Vector3(x, yFixedPositionValue, 0f);
            UILoopScrollViewItem item = listItems[i];
            if (item == null) continue;
            item.OriginalIndex = item.RealIndex = i;
            item.SetSelectState(false);
            UIDragLoopScrollView drag = item.gameObject.GetComponent<UIDragLoopScrollView>();
            if (drag != null) drag.SetScrollView(this);
        }
        if (startCenterIndex < 0 || startCenterIndex >= count) startCenterIndex = mCenterIndex;
        mCurCenterItem = listItems[startCenterIndex];
        mOffsetIndex = mCenterIndex - startCenterIndex;
        LerpTweenToTarget(mOffsetIndex);
    }

    // RVA: 0x172820C
    private void LerpTweenToTarget(int offsetIndex, bool needTween = false, float moveOffsetSign = 0f)
    {
        if (needTween)
        {
            mCurrentTime = Time.realtimeSinceStartup;
            mXPosAccValue = mPreTweenValue = 0f;
        }
        else
        {
            RefreshScrollView(offsetIndex, moveOffsetSign);
            OnTweenComplete();
        }
        mEnableLerpTween = needTween;
    }

    // RVA: 0x1727C88
    private void HandleMove(float delta)
    {
        if (Mathf.Approximately(delta, 0f)) return;
        mXPosAccValue += delta;
        float width = Mathf.Approximately(cellWidth, 0f) ? 1f : cellWidth;
        int offset = (int)(Mathf.Abs(mXPosAccValue) / cellWidth);
        if (offset > 0)
        {
            mXPosAccValue = Mathf.Sign(mXPosAccValue) * (Mathf.Abs(mXPosAccValue) - width * offset);
            if (delta <= 0f) offset = -offset;
        }
        for (int i = 0; i < listItems.Count; i++)
        {
            UILoopScrollViewItem item = listItems[i];
            if (item == null) continue;
            item.SetItemDepth(GetSiblingIndex(item.RealIndex, delta));
            if (Mathf.Abs(offset) >= 1) RefreshSingleItem(item, offset, delta);
            float t = Mathf.Abs(mXPosAccValue) / width;
            int next = item.RealIndex + (delta > 0f ? 1 : -1);
            // 0x1727F14：右端越界时插值目标为 1。
            if (next >= listItems.Count) next = 1;
            else if (next < 0) next = listItems.Count - 1;
            item.SetPosition(Vector3.Slerp(GetPosValue(item.RealIndex), GetPosValue(next), t));
            RefreshItemScale(item);
        }
    }

    // RVA: 0x1728F54
    private void GobackToCenter(float delta)
    {
        if (Mathf.Approximately(delta, 0f)) return;
        for (int i = 0; i < listItems.Count; i++)
        {
            UILoopScrollViewItem item = listItems[i];
            if (item == null) continue;
            Vector3 pos = item.GetPosition();
            pos.x += delta;
            item.SetPosition(pos);
            RefreshItemScale(item);
        }
    }

    // RVA: 0x172907C
    private float GetDistanceToCenter() { return cellWidth * .5f * (centerScale + 1f); }

    // RVA: 0x1728D08
    private void RefreshItemScale(UILoopScrollViewItem itemScript)
    {
        if (itemScript == null) return;
        if (itemScript.RealIndex == mCenterIndex)
        {
            float t = Mathf.Abs(itemScript.GetPosition().x) / GetDistanceToCenter();
            itemScript.transform.localScale = Vector3.Slerp(mCenterScale, Vector3.one, t);
        }
        else if (itemScript.RealIndex == mCenterIndex - 1 || itemScript.RealIndex == mCenterIndex + 1)
        {
            float t = 1f - Mathf.Abs(itemScript.GetPosition().x) / GetDistanceToCenter();
            itemScript.transform.localScale = Vector3.Slerp(Vector3.one, mCenterScale, t);
        }
    }

    // RVA: 0x172878C
    private void RefreshScrollView(int offsetIdx, float moveOffsetSign)
    {
        int count = listItems.Count;
        for (int i = 0; i < count; i++)
        {
            UILoopScrollViewItem item = listItems[i];
            if (item != null) RefreshSingleItem(item, offsetIdx, moveOffsetSign);
        }
    }

    // RVA: 0x1728A7C
    private void RefreshSingleItem(UILoopScrollViewItem itemScript, int offsetIdx, float moveOffsetSign)
    {
        if (itemScript == null) return;
        int count = listItems.Count;
        itemScript.RealIndex += offsetIdx;
        if (itemScript.RealIndex >= count) itemScript.RealIndex -= count;
        else if (itemScript.RealIndex < 0) itemScript.RealIndex += count;
        float scale = GetScaleValue(itemScript.RealIndex);
        int sibling = GetSiblingIndex(itemScript.RealIndex, moveOffsetSign);
        itemScript.UpdateItem(GetPosValue(itemScript.RealIndex), sibling, scale);
    }

    // RVA: 0x1729184
    private void Update() { if (mEnableLerpTween) TweenViewToTarget(); }

    // RVA: 0x1729194
    private void TweenViewToTarget()
    {
        float elapsed = Time.realtimeSinceStartup - mCurrentTime;
        if (elapsed < lerpDuration)
        {
            float value = Mathf.Lerp(0f, Mathf.Abs(mTweenXValue), elapsed / lerpDuration);
            float delta = -Mathf.Sign(mTweenXValue) * (value - mPreTweenValue);
            if (mIsTweenForBackToCenter) GobackToCenter(delta);
            else HandleMove(delta);
            mPreTweenValue = value;
            return;
        }
        mTweenXValue = 0f;
        mEnableLerpTween = mIsTweenForBackToCenter = false;
        mCanChangeItem = true;
        if (mCurCenterItem != null) LerpTweenToTarget(mCenterIndex - mCurCenterItem.RealIndex);
    }

    // RVA: 0x1728884
    private void OnTweenComplete()
    {
        mOffsetIndex = 0;
        mPreTweenValue = 0f;
        if (mPreCenterItem != null) mPreCenterItem.SetSelectState(false);
        if (mCurCenterItem != null) mCurCenterItem.SetSelectState(true);
        onTweenComplete?.Invoke(mCurCenterItem);
    }

    // RVA: 0x1728988
    private int GetSiblingIndex(int itemIdx, float moveOffsetSign)
    {
        int count = listItems.Count;
        if (count == 0) return 0;
        int distance = Mathf.Abs(mCenterIndex - itemIdx);
        if (moveOffsetSign >= 0f && itemIdx > mCenterIndex) return count - itemIdx;
        if (moveOffsetSign < 0f && itemIdx < mCenterIndex) return itemIdx + 1;
        return count - distance;
    }

    // RVA: 0x172909C
    private float GetScaleValue(int itemIdx) { return itemIdx == mCenterIndex ? centerScale : 1f; }

    // RVA: 0x1728B9C
    private Vector3 GetPosValue(int itemIdx)
    {
        return mItemOrginalPositions.Count > itemIdx ? mItemOrginalPositions[itemIdx] : Vector3.zero;
    }

    // RVA: 0x1727A58
    private void SetHorizontalTargetItemIndex(UILoopScrollViewItem selectItem)
    {
        if (selectItem == null || !mCanChangeItem || mCurCenterItem == selectItem) return;
        mCanChangeItem = false;
        mIsTweenForBackToCenter = false;
        mPreCenterItem = mCurCenterItem;
        mCurCenterItem = selectItem;
        mTweenXValue = cellWidth * (selectItem.RealIndex - mCenterIndex);
        LerpTweenToTarget(mOffsetIndex, true);
    }

    // RVA: 0x1727968
    private UILoopScrollViewItem FindItemByRealIdx(int realIdx)
    {
        int count = listItems.Count;
        for (int i = 0; i < count; i++)
        {
            UILoopScrollViewItem item = listItems[i];
            if (item != null && item.RealIndex == realIdx) return item;
        }
        return null;
    }

    // RVA: 0x17292F0
    public UILoopScrollView()
    {
        centerScale = 1.2f;
        cellWidth = 10f;
        lerpDuration = .2f;
        factor = 1f;
        mCanChangeItem = true;
        mDFactor = .2f;
    }
}
