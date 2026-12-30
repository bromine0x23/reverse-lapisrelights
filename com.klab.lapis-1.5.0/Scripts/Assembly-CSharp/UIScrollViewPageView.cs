// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIScrollViewPageView
//  来源：dump_model.json + IDA ARM64
//        0x1B31074 / 0x1B3122C / 0x1B31318 / 0x1B313C8 / 0x1B31474
//        0x1B314FC / 0x1B315B8 / 0x1B31668 / 0x1B31874 / 0x1B31924
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIScrollViewPageView : UIBehaviour, IInitializePotentialDragHandler, IBeginDragHandler,
    IDragHandler, IEndDragHandler, IScrollHandler
{
        public class ScrollViewEvent : UnityEvent<int>
    {
        // RVA: 0x1B31A98
        public ScrollViewEvent() { }
    }

    private GameObject scrollViewObject;    // 0x18
    private UIScrollView scrollView;        // 0x20
    private float targethorizontal;         // 0x28
    private bool isDrag;                    // 0x2C
    private List<float> posList = new List<float>();   // 0x30
    private int currentPageIndex;           // 0x38
    private bool stopMove;                  // 0x3C
    public float smooting;                  // 0x40
    public float sensitivity;               // 0x44
    private float startTime;                // 0x48
    private float startDragHorizontal;      // 0x4C
    [UnityEngine.SerializeField] private ScrollViewEvent m_OnPageChanged; // 0x50

    public ScrollViewEvent OnPageChanged
    {
        // RVA: 0x1B31064
        get { return m_OnPageChanged; }
        // RVA: 0x1B3106C
        set { m_OnPageChanged = value; }
    }

    // RVA: 0x1B31074
    private void Awake()
    {
        scrollViewObject = gameObject;
        scrollView = scrollViewObject.GetComponent<UIScrollView>();

        if (scrollView == null || scrollView.content == null)
        {
            return;
        }

        RectTransform contentRect = scrollView.content.GetComponent<RectTransform>();
        float preferred = LayoutUtility.GetPreferredSize(contentRect, 1);
        float width = scrollView.content.GetComponent<RectTransform>().rect.width;

        posList.Add(0f);

        float total = preferred - width;
        int childCount = scrollView.content.transform.childCount;
        for (int i = 1; i < childCount - 1; i++)
        {
            posList.Add(i * width / total);
        }

        posList.Add(1f);
    }

    // RVA: 0x1B3122C
    private void Update()
    {
        if (isDrag || stopMove)
        {
            return;
        }

        startTime += Time.deltaTime;

        float t = startTime * smooting;
        float current = scrollView.horizontalNormalizedPosition;
        float value = Mathf.Lerp(current, targethorizontal, t);
        scrollView.horizontalNormalizedPosition = value;

        if (t >= 1f)
        {
            stopMove = true;
        }
    }

    // RVA: 0x1B31318
    public virtual void OnInitializePotentialDrag(PointerEventData eventData)
    {
        if (scrollView != null)
        {
            scrollView.OnInitializePotentialDrag(eventData);
        }
    }

    // RVA: 0x1B313C8
    public void PageTo(int index)
    {
        if (index < 0)
        {
            return;
        }

        if (posList.Count <= index)
        {
            return;
        }

        scrollView.horizontalNormalizedPosition = posList[index];
        SetPageIndex(index);
    }

    // RVA: 0x1B31474
    private void SetPageIndex(int index)
    {
        if (currentPageIndex == index)
        {
            return;
        }

        currentPageIndex = index;
        m_OnPageChanged.Invoke(index);
    }

    // RVA: 0x1B314FC
    public virtual void OnBeginDrag(PointerEventData eventData)
    {
        if (scrollView != null)
        {
            scrollView.OnBeginDrag(eventData);
            isDrag = true;
            startDragHorizontal = scrollView.horizontalNormalizedPosition;
        }
    }

    // RVA: 0x1B315B8
    public virtual void OnDrag(PointerEventData eventData)
    {
        if (scrollView != null)
        {
            scrollView.OnDrag(eventData);
        }
    }

    // RVA: 0x1B31668
    public void OnEndDrag(PointerEventData eventData)
    {
        if (scrollView == null)
        {
            return;
        }

        scrollView.OnEndDrag(eventData);

        float current = scrollView.horizontalNormalizedPosition;
        float value = Mathf.Clamp01(current + (current - startDragHorizontal) * sensitivity);

        int nearest = 0;
        float min = Mathf.Abs(posList[0] - value);
        for (int i = 1; i < posList.Count; i++)
        {
            float diff = Mathf.Abs(posList[i] - value);
            if (diff < min)
            {
                min = diff;
                nearest = i;
            }
        }

        int target;
        if (nearest - currentPageIndex < 2)
        {
            target = nearest;
        }
        else
        {
            target = currentPageIndex + 1;
        }

        if (target - currentPageIndex <= -2)
        {
            target = currentPageIndex - 1;
        }

        SetPageIndex(target);
        targethorizontal = posList[target];
        isDrag = false;
        startTime = 0f;
        stopMove = false;
    }

    // RVA: 0x1B31874
    public virtual void OnScroll(PointerEventData eventData)
    {
        if (scrollView != null)
        {
            scrollView.OnScroll(eventData);
        }
    }

    // RVA: 0x1B31924
    public void RefreshPageIndex(int count)
    {
        posList.Clear();
        posList.Add(0f);

        float denom = count - 1;
        for (int i = 1; i < count - 1; i++)
        {
            posList.Add(i / denom);
        }

        posList.Add(1f);
    }

    // RVA: 0x1B319F0
    public UIScrollViewPageView()
    {
        currentPageIndex = -1;
        stopMove = true;
        smooting = 4f;
        sensitivity = 2f;
        m_OnPageChanged = new ScrollViewEvent();
    }
}
