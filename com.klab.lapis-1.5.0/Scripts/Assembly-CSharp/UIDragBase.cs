// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIDragBase
//  Start 缓存自身与父级 UIScrollView 的方向；拖拽时按首次位移方向分派父/自身
//  ScrollView 的 OnDrag，并临时关闭另一方的方向；结束拖拽后恢复原始方向。
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIDragBase : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private enum V
    {
        parent = 0,
        mine = 1,
        none = 2,
    }

    private UIScrollView mineScrollView;
    private UIScrollView parentScrollView;
    public Action onEndDrag;
    public Action onDrag;
    private bool mineHor;
    private bool mineVer;
    private bool parentVer;
    private bool parentHor;
    private UIDragBase.V isParent;

    // RVA: 0x19D4294
    public void Start()
    {
        mineScrollView = transform.GetComponent<UIScrollView>();
        mineHor = mineScrollView.horizontal;
        mineVer = mineScrollView.vertical;
        parentScrollView = transform.parent.GetComponentInParent<UIScrollView>();
        parentVer = parentScrollView.vertical;
        parentHor = parentScrollView.horizontal;
    }

    // RVA: 0x19D4354
    public void OnBeginDrag(PointerEventData eventData)
    {
        mineScrollView.OnBeginDrag(eventData);
        parentScrollView.OnBeginDrag(eventData);
    }

    // RVA: 0x19D43A8
    public void OnDrag(PointerEventData eventData)
    {
        if (isParent == UIDragBase.V.none)
        {
            float dx = eventData.position.x - eventData.pressPosition.x;
            float dy = eventData.position.y - eventData.pressPosition.y;
            isParent = dx * dx > dy * dy ? UIDragBase.V.mine : UIDragBase.V.parent;
        }

        if (isParent == UIDragBase.V.parent)
        {
            parentScrollView.OnDrag(eventData);
            mineScrollView.horizontal = false;
            mineScrollView.vertical = false;
        }
        else if (isParent == UIDragBase.V.mine)
        {
            mineScrollView.OnDrag(eventData);
            parentScrollView.horizontal = false;
            parentScrollView.vertical = false;
        }

        if (onDrag != null)
        {
            onDrag();
        }
    }

    // RVA: 0x19D44F8
    public void OnEndDrag(PointerEventData eventData)
    {
        mineScrollView.OnEndDrag(eventData);
        parentScrollView.OnEndDrag(eventData);
        parentScrollView.horizontal = parentHor;
        parentScrollView.vertical = parentVer;
        mineScrollView.horizontal = mineHor;
        mineScrollView.vertical = mineVer;
        isParent = UIDragBase.V.none;
        if (onEndDrag != null)
        {
            onEndDrag();
        }
    }

    // RVA: 0x19D45B0
    public UIDragBase()
    {
        isParent = UIDragBase.V.none;
    }
}
