// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UILoopScrollViewItem
//  循环滚动列表条目：维护原始/实际索引、中心偏移与选中状态。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using UnityEngine;
using UnityEngine.Events;

public class UILoopScrollViewItem : MonoBehaviour
{
    public UnityAction<UILoopScrollViewItem, bool> onSelectStateChanged;
    private int mOriginalIndex;
    private int mCurRealIndex;
    private float mDCurveCenterOffset;
    private bool mIsCenter;
    private RectTransform mRT;

    public int OriginalIndex
    {
        // RVA: 0x172932C
        get { return mOriginalIndex; }

        // RVA: 0x1729334
        set { mOriginalIndex = value; }
    }

    public int RealIndex
    {
        // RVA: 0x172933C
        get { return mCurRealIndex; }

        // RVA: 0x1729344
        set { mCurRealIndex = value; }
    }

    public float CenterOffSet
    {
        // RVA: 0x172934C
        get { return mDCurveCenterOffset; }

        // RVA: 0x1729354
        set { mDCurveCenterOffset = value; }
    }

    // RVA: 0x17290B8
    public void UpdateItem(Vector3 pos, int siblingIndex, float scaleValue)
    {
        SetPosition(pos);
        SetItemDepth(siblingIndex);
        mRT.localScale = new Vector3(scaleValue, scaleValue, Vector3.one.z);
    }

    // RVA: 0x17286FC
    public void SetSelectState(bool isCenter)
    {
        if (mIsCenter == isCenter)
        {
            return;
        }
        mIsCenter = isCenter;
        if (onSelectStateChanged != null)
        {
            onSelectStateChanged(this, isCenter);
        }
    }

    // RVA: 0x1728C44
    public void SetPosition(Vector3 pos)
    {
        if (mRT == null)
        {
            return;
        }
        mRT.anchoredPosition3D = pos;
    }

    // RVA: 0x1728154
    public Vector3 GetPosition()
    {
        if (mRT == null)
        {
            return Vector3.zero;
        }
        return mRT.anchoredPosition3D;
    }

    // RVA: 0x172935C
    private void Awake()
    {
        mIsCenter = false;
        mRT = transform as RectTransform;
    }

    // RVA: 0x1728A5C
    public void SetItemDepth(int siblingIndex)
    {
        mRT.SetSiblingIndex(siblingIndex - 1);
    }

    // RVA: 0x17293D4
    public UILoopScrollViewItem()
    {
    }
}
