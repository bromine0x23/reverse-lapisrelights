// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UISelectorDragParent
//  将拖拽事件转发给父级 UISelector。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using UnityEngine;
using UnityEngine.EventSystems;

public class UISelectorDragParent : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
    private UISelector mUISelector;

    // RVA: 0x1DF3DFC
    private void OnEnable()
    {
        mUISelector = GetComponentInParent<UISelector>();
    }

    // RVA: 0x1DF3E54
    public void OnBeginDrag(PointerEventData data)
    {
        if (mUISelector == null)
        {
            mUISelector = GetComponentInParent<UISelector>();
        }
        if (mUISelector != null && data != null)
        {
            mUISelector.mIsDragging = true;
            mUISelector.mDeltaTime = mUISelector.timeInterval;
        }
    }

    // RVA: 0x1DF3F48
    public void OnDrag(PointerEventData eventData)
    {
        if (mUISelector != null)
        {
            mUISelector.OnDrag(eventData);
        }
    }

    // RVA: 0x1DF3FEC
    public void OnEndDrag(PointerEventData eventData)
    {
        if (mUISelector != null)
        {
            mUISelector.mIsDragging = false;
        }
    }

    // RVA: 0x1DF4074
    public UISelectorDragParent()
    {
    }
}
