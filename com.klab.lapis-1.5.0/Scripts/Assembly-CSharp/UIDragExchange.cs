// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIDragExchange
//  拖拽交换控制器：拖动 UIDragExchangeObject，落点交换索引与位置。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIDragExchange : MonoBehaviour
{
    private RectTransform m_CanvasRectTransform;
    public List<UIDragExchangeObject> m_ListDragExchangeObj;
    private bool m_IsDragging;
    private Action<int> m_BeginDragEvent;
    private Action<int, int> m_EndDragEvent;
    private UIDragExchangeObject m_DragExchangeObj;
    private Vector2 m_DragExchangeObjPosition;

    public bool IsDragging
    {
        // RVA: 0x19D596C
        get { return m_IsDragging; }
    }

    public Action<int> BeginDragEvent
    {
        // RVA: 0x19D5974
        set { m_BeginDragEvent = value; }
    }

    public Action<int, int> EndDragEvent
    {
        // RVA: 0x19D597C
        set { m_EndDragEvent = value; }
    }

    // RVA: 0x19D5984
    private void Awake()
    {
        m_IsDragging = false;
        m_CanvasRectTransform = Oz.Framework.UIModule.UIManager.RootCanvasTransform;
    }

    // RVA: 0x19D59B0
    private void Start()
    {
        for (int i = 0; i < m_ListDragExchangeObj.Count; i++)
        {
            m_ListDragExchangeObj[i].ObjIndex = i + 1;
        }
    }

    // RVA: 0x19D5A44
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData == null)
        {
            return;
        }
        if (m_IsDragging)
        {
            return;
        }
        if (eventData.pointerCurrentRaycast.gameObject == null)
        {
            return;
        }
        m_DragExchangeObj =
            eventData.pointerCurrentRaycast.gameObject.GetComponent<UIDragExchangeObject>();
        if (m_DragExchangeObj == null)
        {
            return;
        }
        m_DragExchangeObjPosition = m_DragExchangeObj.transform.localPosition;
        if (m_BeginDragEvent != null)
        {
            m_BeginDragEvent(m_DragExchangeObj.ObjIndex);
        }
        SetDragPosition(eventData);
        m_IsDragging = true;
    }

    // RVA: 0x19D5D20
    public void OnDrag(PointerEventData eventData)
    {
        if (eventData == null)
        {
            return;
        }
        if (!m_IsDragging)
        {
            return;
        }
        if (m_DragExchangeObj == null)
        {
            return;
        }
        SetDragPosition(eventData);
    }

    // RVA: 0x19D5DC8
    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData == null)
        {
            return;
        }
        if (m_DragExchangeObj == null)
        {
            return;
        }
        UIDragExchangeObject component = null;
        if (eventData.pointerCurrentRaycast.gameObject != null)
        {
            component = eventData.pointerCurrentRaycast.gameObject
                .GetComponent<UIDragExchangeObject>();
        }
        int num;
        int num2;
        if (component != null && component.ObjIndex != m_DragExchangeObj.ObjIndex)
        {
            num = m_DragExchangeObj.ObjIndex;
            num2 = component.ObjIndex;
            component.ObjIndex = num;
            m_DragExchangeObj.ObjIndex = num2;
            m_DragExchangeObj.transform.localPosition = component.transform.localPosition;
            component.transform.localPosition = m_DragExchangeObjPosition;
        }
        else
        {
            num = m_DragExchangeObj.ObjIndex;
            num2 = num;
            m_DragExchangeObj.transform.localPosition = m_DragExchangeObjPosition;
        }
        if (m_EndDragEvent != null)
        {
            m_EndDragEvent(num, num2);
        }
        m_IsDragging = false;
        m_DragExchangeObj = null;
    }

    // RVA: 0x19D5BCC
    private void SetDragPosition(PointerEventData eventData)
    {
        Vector3 worldPoint = Vector3.zero;
        if (eventData == null)
        {
            return;
        }
        if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(
                m_CanvasRectTransform, eventData.position, eventData.pressEventCamera,
                out worldPoint))
        {
            return;
        }
        if (m_DragExchangeObj != null)
        {
            m_DragExchangeObj.transform.position = worldPoint;
        }
    }

    // RVA: 0x19D6034
    public UIDragExchange()
    {
    }
}
