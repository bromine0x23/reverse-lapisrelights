// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIScrollViewContent
//  把 UI 拖拽/滚动事件转发给关联的 UIScrollView。
// =============================================================================

using UnityEngine;
using UnityEngine.EventSystems;

public class UIScrollViewContent : UIBehaviour, IInitializePotentialDragHandler, IBeginDragHandler,
    IDragHandler, IEndDragHandler, IScrollHandler
{
    public UIScrollView scrollView;

    // RVA: 0x1B2F934
    public virtual void OnInitializePotentialDrag(PointerEventData eventData)
    {
        if (scrollView != null)
        {
            scrollView.OnInitializePotentialDrag(eventData);
        }
    }

    // RVA: 0x1B2F9E4
    public virtual void OnBeginDrag(PointerEventData eventData)
    {
        if (scrollView != null)
        {
            scrollView.OnBeginDrag(eventData);
        }
    }

    // RVA: 0x1B2FA94
    public virtual void OnDrag(PointerEventData eventData)
    {
        if (scrollView != null)
        {
            scrollView.OnDrag(eventData);
        }
    }

    // RVA: 0x1B2FB44
    public virtual void OnEndDrag(PointerEventData eventData)
    {
        if (scrollView != null)
        {
            scrollView.OnEndDrag(eventData);
        }
    }

    // RVA: 0x1B2FBF4
    public virtual void OnScroll(PointerEventData eventData)
    {
        if (scrollView != null)
        {
            scrollView.OnScroll(eventData);
        }
    }

    // RVA: 0x1B2FCA4
    public UIScrollViewContent()
    {
    }
}
