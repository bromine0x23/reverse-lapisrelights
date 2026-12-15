// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIDragLoopScrollView
//  将 EventTrigger 的拖拽事件转发给 UILoopScrollView。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using UnityEngine;
using UnityEngine.EventSystems;

public class UIDragLoopScrollView : EventTrigger
{
    private UILoopScrollView mScrollView;

    // RVA: 0x19D7C54
    public void SetScrollView(UILoopScrollView scrollView)
    {
        mScrollView = scrollView;
    }

    // RVA: 0x19D7C5C
    public override void OnBeginDrag(PointerEventData eventData)
    {
        base.OnBeginDrag(eventData);
        if (mScrollView != null)
        {
            mScrollView.OnBeginDragView();
        }
    }

    // RVA: 0x19D7D10
    public override void OnDrag(PointerEventData eventData)
    {
        base.OnDrag(eventData);
        if (mScrollView != null)
        {
            mScrollView.OnDragView(eventData.delta);
        }
    }

    // RVA: 0x19D7DCC
    public override void OnEndDrag(PointerEventData eventData)
    {
        base.OnEndDrag(eventData);
        if (mScrollView != null)
        {
            mScrollView.OnDragViewEnd();
        }
    }

    // RVA: 0x19D7E80
    public UIDragLoopScrollView()
    {
    }
}
