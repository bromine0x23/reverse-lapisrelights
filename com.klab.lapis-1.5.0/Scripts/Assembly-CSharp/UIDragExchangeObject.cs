// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIDragExchangeObject
//  可拖拽条目，将主指针拖拽事件转发给父级 UIDragExchange。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using UnityEngine;
using UnityEngine.EventSystems;

public class UIDragExchangeObject : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
    private UIDragExchange m_UIDragExchange;
    public bool CanDrag;
    private int m_ObjIndex;

    public int ObjIndex
    {
        // RVA: 0x19D603C
        get { return m_ObjIndex; }

        // RVA: 0x19D6044
        set { m_ObjIndex = value; }
    }

    // RVA: 0x19D604C
    private void Awake()
    {
        CanDrag = true;
        m_UIDragExchange = GetComponentInParent<UIDragExchange>();
    }

    // RVA: 0x19D60AC
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.pointerId != 0)
        {
            return;
        }
        if (!CanDrag)
        {
            return;
        }
        if (m_UIDragExchange != null)
        {
            m_UIDragExchange.OnBeginDrag(eventData);
        }
    }

    // RVA: 0x19D6164
    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId != 0)
        {
            return;
        }
        if (!CanDrag)
        {
            return;
        }
        if (m_UIDragExchange != null)
        {
            m_UIDragExchange.OnDrag(eventData);
        }
    }

    // RVA: 0x19D621C
    public void OnEndDrag(PointerEventData eventData)
    {
        if (!CanDrag)
        {
            return;
        }
        if (m_UIDragExchange != null)
        {
            m_UIDragExchange.OnEndDrag(eventData);
        }
    }

    // RVA: 0x19D62C8
    public UIDragExchangeObject()
    {
    }
}
