// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIMoveByAxis
//  按指定 X/Y 轴以 DOTween 在 mDuration（及可选延迟）内移动 RectTransform
//  anchoredPosition，并把 onComplete 挂到补间完成回调。
// =============================================================================

using DG.Tweening;
using UnityEngine;

public class UIMoveByAxis : MonoBehaviour
{
    public TweenCallback onComplete;
    private float mStartValue;
    private float mEndValue;
    private float mDuration;
    private float mDelayTime;
    private UIMoveByAxis.MoveAxis mMoveAxis;
    private Vector3 mDefaultPos;
    private RectTransform mRT;

    public enum MoveAxis
    {
        X = 0,
        Y = 1,
    }

    // RVA: 0x172EC04
    private void Awake()
    {
        mRT = GetComponent<RectTransform>();
        mDefaultPos = mRT.anchoredPosition;
    }

    // RVA: 0x172ECB4
    public void SetParam(float startValue, float endValue, float duration, UIMoveByAxis.MoveAxis axis)
    {
        mStartValue = startValue;
        mEndValue = endValue;
        mDuration = duration;
        mMoveAxis = axis;
        AmendStartPos();
        DoMove();
    }

    // RVA: 0x172EEB4
    public void SetParamForDelayPlay(float startValue, float endValue, float duration,
        UIMoveByAxis.MoveAxis axis, float delayTime)
    {
        mStartValue = startValue;
        mEndValue = endValue;
        mMoveAxis = axis;
        mDuration = duration;
        mDelayTime = delayTime;
        AmendStartPos();
        DoMoveForDelay();
    }

    // RVA: 0x172EF84
    public void MoveBackwards()
    {
        if (mRT == null)
        {
            return;
        }
        if (mMoveAxis == UIMoveByAxis.MoveAxis.X)
        {
            mRT.DOAnchorPosX(mStartValue, mDuration).onComplete = onComplete;
        }
        else if (mMoveAxis == UIMoveByAxis.MoveAxis.Y)
        {
            mRT.DOAnchorPosY(mStartValue, mDuration).onComplete = onComplete;
        }
    }

    // RVA: 0x172EE4C
    private void DoMove()
    {
        if (mMoveAxis == UIMoveByAxis.MoveAxis.X)
        {
            mRT.DOAnchorPosX(mEndValue, mDuration).onComplete = onComplete;
        }
        else if (mMoveAxis == UIMoveByAxis.MoveAxis.Y)
        {
            mRT.DOAnchorPosY(mEndValue, mDuration).onComplete = onComplete;
        }
    }

    // RVA: 0x172EEE4
    private void DoMoveForDelay()
    {
        Tweener tweener;
        if (mMoveAxis == UIMoveByAxis.MoveAxis.X)
        {
            tweener = mRT.DOAnchorPosX(mEndValue, mDuration);
        }
        else if (mMoveAxis == UIMoveByAxis.MoveAxis.Y)
        {
            tweener = mRT.DOAnchorPosY(mEndValue, mDuration);
        }
        else
        {
            return;
        }
        tweener.SetDelay(mDelayTime).onComplete = onComplete;
    }

    // RVA: 0x172ECE4
    private void AmendStartPos()
    {
        if (mRT == null)
        {
            return;
        }
        float current = mMoveAxis == UIMoveByAxis.MoveAxis.X ? mDefaultPos.x : mDefaultPos.y;
        if (Mathf.Approximately(current, mStartValue))
        {
            return;
        }
        Vector3 pos;
        if (mMoveAxis == UIMoveByAxis.MoveAxis.X)
        {
            pos = new Vector3(mStartValue, mDefaultPos.y, 0f);
        }
        else
        {
            pos = new Vector3(mDefaultPos.x, mStartValue, 0f);
        }
        mRT.anchoredPosition = pos;
    }

    // RVA: 0x172F050
    public UIMoveByAxis()
    {
    }
}
