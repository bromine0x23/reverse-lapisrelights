// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIDropObject
//  UI 拖放接收目标：进入/离开/放置时触发回调，并可切换目标 Image 的灰度材质。
// =============================================================================

using System;
using Oz.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIDropObject : MonoBehaviour, IPointerEnterHandler, IDropHandler, IPointerExitHandler
{
    private Image mImage;
    private Color mNormalColor;
    private Action<GameObject, GameObject> mOnDrop;
    private Action<GameObject> mOnEnter;
    private Action<GameObject> mOnLeave;
    private bool needColor;
    public bool CanDrop;

    // RVA: 0x19DC650
    private void Awake()
    {
        mImage = GetComponent<Image>();
        if (mImage != null)
        {
            mNormalColor = mImage.color;
        }
    }

    // RVA: 0x19DC704
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!CanDrop)
        {
            return;
        }
        if (mOnEnter != null)
        {
            mOnEnter(eventData.pointerEnter);
        }
        if (needColor)
        {
            UIBehaviourUtil.SetImageGray(mImage, 1);
        }
    }

    // RVA: 0x19DC7A0
    public void OnDrop(PointerEventData eventData)
    {
        if (!CanDrop || eventData == null || mOnDrop == null)
        {
            return;
        }
        mOnDrop(gameObject, eventData.pointerDrag);
    }

    // RVA: 0x19DC834
    public void OnPointerExit(PointerEventData eventData)
    {
        if (!CanDrop)
        {
            return;
        }
        if (mOnLeave != null)
        {
            mOnLeave(eventData.pointerEnter);
        }
        if (needColor)
        {
            UIBehaviourUtil.SetImageGray(mImage, 0);
        }
    }

    // RVA: 0x19DC8D0
    public void SetDropCallback(Action<GameObject, GameObject> dropCallback)
    {
        mOnDrop = dropCallback;
    }

    // RVA: 0x19DC8D8
    public void SetDropCallbackWithNoColor(Action<GameObject, GameObject> dropCallback)
    {
        needColor = false;
        mOnDrop = dropCallback;
    }

    // RVA: 0x19DC8E4
    public void SetEnterAndLeaveCallback(Action<GameObject> enterCallback, Action<GameObject> leaveCallback)
    {
        mOnEnter = enterCallback;
        mOnLeave = leaveCallback;
    }

    // RVA: 0x19DC8EC
    public UIDropObject()
    {
        needColor = true;
        CanDrop = true;
    }
}
