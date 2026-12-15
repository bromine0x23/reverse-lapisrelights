// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIHorn
//  跑马灯 Horn 文本：按文本宽度或参考宽度计算滚动区间，以 DOTween 循环左移。
// =============================================================================

using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UIHorn : MonoBehaviour
{
    private Text mText;
    private RectTransform mRT;
    private Vector3 mInitPos;
    private float mMinXPos;
    private float mMaxXPos;
    private float mSpeed;
    private Tweener mTweener;

    // RVA: 0x1722040
    private void Awake()
    {
        mText = GetComponent<Text>();
        mRT = mText.rectTransform;
        mInitPos = mRT.anchoredPosition;
    }

    // RVA: 0x1722100
    private void OnDestroy()
    {
        KillTweener();
    }

    // RVA: 0x1722134
    private void KillTweener()
    {
        if (mTweener != null)
        {
            mTweener.Kill(false);
            mTweener = null;
        }
    }

    // RVA: 0x1722168
    private void MoveToMinXPos()
    {
        float duration = (mRT.anchoredPosition.x - mMinXPos) / mSpeed;
        mTweener = mRT.DOAnchorPosX(mMinXPos, duration);
        mTweener.SetEase(Ease.Linear);
        // RVA: 0x17224EC (编译器生成闭包委托回调)
        mTweener.OnComplete(delegate
        {
            mTweener = null;
            mRT.anchoredPosition = new Vector3(mMaxXPos, mInitPos.y, 0f);
            MoveToMinXPos();
        });
    }

    // RVA: 0x1722238
    public void Init(float referWidth, float speed)
    {
        if (mText == null)
        {
            return;
        }
        if (mText.preferredWidth < referWidth)
        {
            return;
        }
        KillTweener();
        mMinXPos = mInitPos.x - mText.preferredWidth;
        mSpeed = speed;
        mMaxXPos = mInitPos.x + referWidth;
        mRT.anchoredPosition = mInitPos;
        MoveToMinXPos();
    }

    // RVA: 0x172239C
    public void InitByRectWidth(float referWidth, float speed)
    {
        if (mText == null)
        {
            return;
        }
        KillTweener();
        float width = mText.rectTransform.sizeDelta.x;
        mMinXPos = mInitPos.x - width;
        mSpeed = speed;
        mMaxXPos = mInitPos.x + referWidth;
        mRT.anchoredPosition = mInitPos;
        MoveToMinXPos();
    }

    // RVA: 0x17224E4
    public UIHorn()
    {
    }
}
