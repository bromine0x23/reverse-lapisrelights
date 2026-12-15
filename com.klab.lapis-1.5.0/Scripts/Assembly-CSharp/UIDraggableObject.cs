// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIDraggableObject
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIDraggableObject : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IPointerExitHandler, IPointerEnterHandler
{
    private RectTransform mRectTrans;
    private RectTransform mCanvasRectTrans;
    private bool mIsDragging;
    private Action<PointerEventData> mOnBeginDrag;
    private GameObject mDragTarget;
    private GameObject mParentTarget;
    private bool mDragIsFollow;
    private bool mDragTargetEndActive;
    public UIScrollView relyOnSV;
    public bool CanDrag;
    public Action onEndDrag;
    public bool isLeave;
    public bool isMove;
    public Action mOnLeave;

    // RVA: 0x19D8B98
    private void Awake()
    {
        CanDrag = true;
        mCanvasRectTrans = Oz.Framework.UIModule.UIManager.RootCanvasTransform;
    }

    // RVA: 0x19D8BC8
    private void Start()
    {
        if (mDragTarget == null)
        {
            mDragTarget = gameObject;
        }
        if (mDragTarget != null)
        {
            mRectTrans = mDragTarget.transform as RectTransform;
        }
    }

    // RVA: 0x19D8CCC
    private void SetDragPosition(PointerEventData data)
    {
        if (data == null)
        {
            return;
        }
        Vector3 worldPoint = Vector3.zero;
        if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(mCanvasRectTrans, data.position, data.pressEventCamera, out worldPoint))
        {
            return;
        }
        if (!mDragIsFollow)
        {
            mRectTrans.position = worldPoint;
        }
        if (mDragTarget != null && mDragIsFollow)
        {
            mDragTarget.GetComponent<RectTransform>().position = worldPoint;
        }
    }

    // RVA: 0x19D8E50
    public void OnBeginDrag(PointerEventData data)
    {
        UIScrollView uIScrollView = relyOnSV;
        if (uIScrollView != null)
        {
            if (uIScrollView.CanDrag)
            {
                CanDrag = false;
                return;
            }
            uIScrollView.SetDrggingValidity(true);
            CanDrag = true;
        }
        if (data == null)
        {
            return;
        }
        if (mParentTarget)
        {
            isMove = true;
            mParentTarget.GetComponent<ScrollRect>().OnBeginDrag(data);
        }
        if (!CanDrag)
        {
            return;
        }
        mIsDragging = true;
        mDragTarget.SetActive(true);
        SetDragPosition(data);
        if (mOnBeginDrag != null)
        {
            mOnBeginDrag(data);
        }
        CanDrag = true;
    }

    // RVA: 0x19D8FB8
    public void OnDrag(PointerEventData eventData)
    {
        if (eventData == null)
        {
            return;
        }
        if (mParentTarget)
        {
            isMove = true;
            mParentTarget.GetComponent<ScrollRect>().OnDrag(eventData);
        }
        if (!CanDrag)
        {
            return;
        }
        SetDragPosition(eventData);
    }

    // RVA: 0x19D9098
    public void OnPointerExit(PointerEventData eventData)
    {
        if (mOnLeave != null)
        {
            mOnLeave();
        }
        isLeave = true;
    }

    // RVA: 0x19D90CC
    public void OnPointerEnter(PointerEventData eventData)
    {
        isLeave = false;
    }

    // RVA: 0x19D90D4
    public void OnEndDrag(PointerEventData arg)
    {
        mIsDragging = false;
        if (mDragTarget != null)
        {
            mDragTarget.SetActive(mDragTargetEndActive);
        }
        if (onEndDrag != null)
        {
            onEndDrag();
        }
        if (relyOnSV != null)
        {
            relyOnSV.SetDrggingValidity(false);
        }
        if (mRectTrans != null && !mDragIsFollow)
        {
            mRectTrans.localPosition = Vector3.zero;
            mRectTrans.gameObject.SetActive(true);
            mDragTarget.SetActive(mDragTargetEndActive);
        }
        mDragIsFollow = false;
        if (mParentTarget)
        {
            isMove = false;
            mParentTarget.GetComponent<ScrollRect>().OnEndDrag(arg);
        }
    }

    // RVA: 0x19D92D8
    public bool IsDragging()
    {
        return mIsDragging;
    }

    // RVA: 0x19D92E0
    public void SetDragTarget(GameObject target, bool DragTargetEndActive)
    {
        mDragTarget = target;
        mDragTargetEndActive = DragTargetEndActive;
    }

    // RVA: 0x19D92F0
    public void SetParentDragTarget(GameObject parentTarget)
    {
        mParentTarget = parentTarget;
    }

    // RVA: 0x19D92F8
    public void SetDragFollow(bool isFollow)
    {
        mDragIsFollow = isFollow;
    }

    // RVA: 0x19D9304
    public void SetBeginDragCallback(Action<PointerEventData> beginDrag)
    {
        mOnBeginDrag = beginDrag;
    }

    // RVA: 0x19D930C
    public void SetDragCallback(Action<PointerEventData> beginDrag)
    {
        mOnBeginDrag = beginDrag;
    }

    // RVA: 0x19D9314
    public UIDraggableObject()
    {
        CanDrag = true;
    }
}
