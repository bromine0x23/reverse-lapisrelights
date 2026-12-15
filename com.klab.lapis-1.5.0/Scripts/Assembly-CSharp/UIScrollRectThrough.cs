// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIScrollRectThrough
//  根据初始拖动方向决定由自身 ScrollRect 处理，还是把拖拽/滚动事件转交给父对象。
// =============================================================================

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIScrollRectThrough : ScrollRect
{
    public enum Direction
    {
        Horizontal = 0,
        Vertical = 1,
    }

    private GameObject m_Parent;
    private Direction m_Direction;
    private Direction m_BeginDragDirection;

    // RVA: 0x1736C78
    protected override void Awake()
    {
        base.Awake();
        m_Direction = horizontal ? Direction.Horizontal : Direction.Vertical;
    }

    // RVA: 0x1736CB0
    public void SetEventParent(GameObject _Parent)
    {
        m_Parent = _Parent;
    }

    // RVA: 0x1736CB8
    public override void OnBeginDrag(PointerEventData eventData)
    {
        if (m_Parent)
        {
            m_BeginDragDirection = (Mathf.Abs(eventData.delta.x) <= Mathf.Abs(eventData.delta.y))
                ? Direction.Vertical
                : Direction.Horizontal;
            if (m_Direction != m_BeginDragDirection)
            {
                ExecuteEvents.Execute<IBeginDragHandler>(m_Parent, eventData, ExecuteEvents.beginDragHandler);
                return;
            }
        }
        base.OnBeginDrag(eventData);
    }

    // RVA: 0x1736E30
    public override void OnDrag(PointerEventData eventData)
    {
        if (m_Parent && m_BeginDragDirection != m_Direction)
        {
            ExecuteEvents.Execute<IDragHandler>(m_Parent, eventData, ExecuteEvents.dragHandler);
            return;
        }
        base.OnDrag(eventData);
    }

    // RVA: 0x1736F5C
    public override void OnEndDrag(PointerEventData eventData)
    {
        if (m_Parent && m_BeginDragDirection != m_Direction)
        {
            ExecuteEvents.Execute<IEndDragHandler>(m_Parent, eventData, ExecuteEvents.endDragHandler);
            return;
        }
        base.OnEndDrag(eventData);
    }

    // RVA: 0x1737088
    public override void OnScroll(PointerEventData eventData)
    {
        if (m_Parent && m_BeginDragDirection != m_Direction)
        {
            ExecuteEvents.Execute<IScrollHandler>(m_Parent, eventData, ExecuteEvents.scrollHandler);
            return;
        }
        base.OnScroll(eventData);
    }

    // RVA: 0x17371B4
    public UIScrollRectThrough()
    {
    }
}
