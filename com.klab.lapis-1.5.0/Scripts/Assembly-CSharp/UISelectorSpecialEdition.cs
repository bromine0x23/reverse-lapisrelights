// Lapis Re:Lights 1.5.0 — dump.cs + ARM64 libil2cpp.so
using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class UISelectorSpecialEdition : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
    public enum MoveDirection { Left = 0, Right = 1 }
    public delegate void OnChanged(GameObject obj);

    public List<UISelectorObject> objects;
    public int selectedIdx;
    public float strength;
    public float autoSwitchTime;
    [Tooltip("Manual drag distance required to switch to the next page")]
    public float dragDistance;
    public bool forbidDrag;
    public bool isLerp;
    public bool isScale;
    public bool isAlphaAnim;
    private bool m_DragEnable;
    protected Vector3[] mInitPosition;
    protected int[] mSubIdx;
    private int mMoveFinishedObjectNum;
    private bool mIsDragging;
    private float mDeltaTime;
    private Vector2 mStartPos;
    private Vector2 mBeginPos;
    private float mDistanceX;
    public OnChanged onChanged;
    public Action onMoveFinished;
    private Tween canvasTweenNew;
    private Tween canvasTweenOld;

    public bool DragEnable
    {
        // RVA: 0x1DF7770
        get { return m_DragEnable; }
        // RVA: 0x1DF7778
        set { if (!forbidDrag) m_DragEnable = value; }
    }

    // RVA: 0x1DF7790
    private void Awake()
    {
        objects = new List<UISelectorObject>();
        mIsDragging = false;
    }

    // RVA: 0x1DF77FC
    private void Start()
    {
        CacheVars();
        DragEnable = true;
    }

    // RVA: 0x1DF782C
    private void CacheVars()
    {
        int count = objects.Count;
        mInitPosition = new Vector3[count];
        mSubIdx = new int[count];
        for (int i = 0; i < count; i++)
        {
            UISelectorObject item = objects[i];
            item.Index = i;
            mInitPosition[i] = item.cachedTransform.localPosition;
            for (int j = 0; j < count; j++)
            {
                if (transform.GetChild(j) == item.cachedTransform)
                {
                    mSubIdx[i] = j;
                    break;
                }
            }
        }
        mMoveFinishedObjectNum = 0;
    }

    // RVA: 0x1DF79F4
    public void ReGenData() { CacheVars(); }

    // RVA: 0x1DF79F8
    public UISelectorObject GetObjectAt(int index) { return objects[index]; }

    // RVA: 0x1DF7A70
    public int Size { get { return objects == null ? 0 : objects.Count; } }

    // RVA: 0x1DF7AC4
    public int Center { get { return Size < 1 ? -1 : Mathf.FloorToInt(Size * 0.5f); } }

    // RVA: 0x1DF7B58
    public UISelectorObject Selected { get { return objects != null && objects.Count > selectedIdx ? objects[selectedIdx] : null; } }

    // RVA: 0x1DF7BD4
    public void Previous()
    {
        if (objects == null || objects.Count == 0) return;
        mMoveFinishedObjectNum = 0;
        int len = objects.Count;
        UISelectorObject last = objects[len - 1];
        objects.RemoveAt(len - 1);
        objects.Insert(0, last);
        for (int i = 0; i < len; i++)
        {
            UISelectorObject item = objects[i];
            item.cachedTransform.SetSiblingIndex(mSubIdx[i]);
            SpringPosition spring;
            if (i == 0 && Size == 2)
            {
                objects[1].transform.localPosition = objects[0].transform.localPosition + mInitPosition[0];
                spring = SpringPosition.Begin(item.gameObject, -mInitPosition[i], strength, isLerp, isScale);
            }
            else
            {
                spring = SpringPosition.Begin(item.gameObject, mInitPosition[i], strength, isLerp, isScale);
            }
            spring.onFinished = OnObjectMoveFinished;
        }
        objects[0].Refresh();
        onChanged?.Invoke(objects[0].gameObject);
    }

    // RVA: 0x1DF8364
    public void Next()
    {
        if (objects == null || objects.Count == 0) return;
        mMoveFinishedObjectNum = 0;
        UISelectorObject first = objects[0];
        objects.RemoveAt(0);
        objects.Add(first);
        for (int i = 0; i < Size; i++)
        {
            UISelectorObject item = objects[i];
            if (item != null)
            {
                item.cachedTransform.SetSiblingIndex(mSubIdx[Size - 1 - i]);
                if (i == 1 && Size == 2)
                    item.transform.localPosition = objects[0].transform.localPosition - mInitPosition[0];
                SpringPosition.Begin(item.gameObject, mInitPosition[i], strength, isLerp, isScale)
                    .onFinished = OnObjectMoveFinished;
            }
        }
        if (objects[Size - 1] != null) objects[Size - 1].Refresh();
        if (onChanged != null && objects[0] != null) onChanged(objects[0].gameObject);
    }

    // RVA: 0x1DF8860
    public void SetObjects(UISelectorObject[] so)
    {
        if (so == null) return;
        objects.Clear();
        foreach (UISelectorObject item in so) objects.Add(item);
    }

    // RVA: 0x1DF8934
    private void OnObjectMoveFinished()
    {
        if (++mMoveFinishedObjectNum == objects.Count) onMoveFinished?.Invoke();
    }

    // RVA: 0x1DF4908
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData == null || !DragEnable) return;
        mIsDragging = true;
        mStartPos = eventData.position;
        mBeginPos = eventData.position;
    }

    // RVA: 0x1DF4A20
    public void OnDrag(PointerEventData eventData)
    {
        if (eventData == null || !DragEnable) return;
        if (objects.Count == 2)
        {
            for (int i = 0; i < Size; i++)
            {
                SpringPosition spring = objects[i].gameObject.transform.GetComponent<SpringPosition>();
                if (spring) spring.isDrag = true;
            }
        }
        if (objects.Count != 0 && objects[0].GetComponent<RectTransform>().sizeDelta.x <= Mathf.Abs(mDistanceX))
        {
            ResetObjectPosition();
            DragEnable = false;
            return;
        }

        mDistanceX += eventData.position.x - mBeginPos.x;
        mBeginPos = eventData.position;
        objects[selectedIdx].gameObject.transform.localPosition =
            new Vector3(mInitPosition[selectedIdx].x + mDistanceX, 0f, 0f);
        if (mBeginPos.x < mStartPos.x)
        {
            if (Size == 2)
            {
                objects[selectedIdx == 1 ? 0 : 1].gameObject.transform.localPosition =
                    new Vector3(mDistanceX - mInitPosition[0].x, 0f, 0f);
            }
            else
            {
                ResetUISelectorObjectInitPosition(selectedIdx - 1);
                int next = selectedIdx + 1 < objects.Count ? selectedIdx + 1 : objects.Count - 1;
                objects[next].gameObject.transform.localPosition = new Vector3(mInitPosition[next].x + mDistanceX, 0f, 0f);
            }
        }
        else if (mBeginPos.x > mStartPos.x)
        {
            if (Size == 2)
            {
                objects[selectedIdx == 1 ? 0 : 1].gameObject.transform.localPosition =
                    objects[selectedIdx].gameObject.transform.localPosition + mInitPosition[0];
            }
            else
            {
                ResetUISelectorObjectInitPosition(selectedIdx + 1);
                int prev = selectedIdx + 1 < objects.Count ? Mathf.Max(0, selectedIdx - 1) : objects.Count - 1;
                objects[prev].gameObject.transform.localPosition = new Vector3(mInitPosition[prev].x + mDistanceX, 0f, 0f);
            }
        }
        else
        {
            ResetUISelectorObjectInitPosition(selectedIdx - 1);
            ResetUISelectorObjectInitPosition(selectedIdx + 1);
        }
    }

    // RVA: 0x1DF8FA0
    private void ResetUISelectorObjectInitPosition(int idx)
    {
        if (idx < 0) idx = Mathf.Max(0, objects.Count - 1);
        if (idx >= objects.Count) idx = objects.Count - 1;
        if (objects[idx] == null) return;
        if (objects[idx].gameObject.transform.localPosition.x != mInitPosition[idx].x)
            objects[idx].gameObject.transform.localPosition = new Vector3(mInitPosition[idx].x, 0f, 0f);
    }

    // RVA: 0x1DF5238
    public void OnEndDrag(PointerEventData eventData)
    {
        if (DragEnable) ResetObjectPosition();
        else DragEnable = true;
    }

    // RVA: 0x1DF89B0
    public void ResetObjectPosition()
    {
        if (Size == 2)
        {
            for (int i = 0; i < Size; i++)
            {
                SpringPosition spring = objects[i].gameObject.transform.GetComponent<SpringPosition>();
                if (spring) spring.isDrag = false;
            }
        }
        if (mDistanceX == 0f) return;
        if (mDistanceX > 0f && mDistanceX > dragDistance) Previous();
        else if (mDistanceX < 0f && Mathf.Abs(mDistanceX) > dragDistance) Next();
        else if (mDistanceX > 0f || mDistanceX < 0f)
        {
            objects[selectedIdx].gameObject.transform.DOLocalMoveX(mInitPosition[selectedIdx].x, 0.2f, false);
            if (Size == 2)
            {
                int other = selectedIdx == 1 ? 0 : 1;
                float x = mDistanceX > 0f ? mInitPosition[0].x : -mInitPosition[0].x;
                objects[other].gameObject.transform.DOLocalMoveX(x, 0.2f, false);
                SpringPosition spring = objects[other].gameObject.transform.GetComponent<SpringPosition>();
                if (spring) spring.enabled = false;
            }
            else
            {
                int other = mDistanceX > 0f ? Mathf.Max(0, selectedIdx - 1) : Mathf.Min(selectedIdx + 1, objects.Count - 1);
                objects[other].gameObject.transform.DOLocalMoveX(mInitPosition[other].x, 0.2f, false);
            }
        }
        mDistanceX = 0f;
        mDeltaTime = 0f;
        mIsDragging = false;
    }

    // RVA: 0x1DF91C0
    public bool IsDragging { get { return mIsDragging; } }

    // RVA: 0x1DF91C8
    public void AlpahAnimNext()
    {
        if (objects == null || objects.Count == 0) return;
        m_DragEnable = false;
        mMoveFinishedObjectNum = 0;
        int len = objects.Count;
        UISelectorObject oldItem = objects[selectedIdx];
        CanvasGroup canvasGroupOld = oldItem.transform.GetComponent<CanvasGroup>();
        if (canvasGroupOld == null) canvasGroupOld = oldItem.transform.gameObject.AddComponent<CanvasGroup>();
        canvasTweenOld = DOTween.To(() => canvasGroupOld.alpha, a => canvasGroupOld.alpha = a, 0f, 0.5f);

        UISelectorObject obj = objects[0];
        objects.RemoveAt(0);
        objects.Add(obj);
        UISelectorObject newItem = objects[selectedIdx];
        CanvasGroup canvasGroupNew = newItem.transform.GetComponent<CanvasGroup>();
        if (canvasGroupNew == null) canvasGroupNew = newItem.transform.gameObject.AddComponent<CanvasGroup>();
        newItem.gameObject.transform.localPosition = new Vector3(mInitPosition[selectedIdx].x, 0f, 0f);
        canvasGroupNew.alpha = 0f;
        canvasTweenNew = DOTween.To(() => canvasGroupNew.alpha, a => canvasGroupNew.alpha = a, 1f, 1f);

        // 0x1DF97FC
        canvasTweenOld.onComplete += () =>
        {
            canvasTweenOld = null;
            for (int i = 0; i < len; i++)
            {
                obj = objects[i];
                if (obj != null) obj.gameObject.transform.localPosition = new Vector3(mInitPosition[i].x, 0f, 0f);
            }
            if (onChanged != null && objects[0] != null) onChanged(objects[0].gameObject);
        };
        // 0x1DF9A0C
        canvasTweenNew.onComplete += () =>
        {
            canvasTweenNew = null;
            m_DragEnable = true;
            for (int i = 0; i < len; i++)
            {
                obj = objects[i];
                CanvasGroup group = obj.transform.GetComponent<CanvasGroup>();
                if (group) group.alpha = 1f;
            }
        };
    }

    // RVA: 0x1DF96B4
    private void Update()
    {
        if (mIsDragging) return;
        mDeltaTime += Time.unscaledDeltaTime;
        if (mDeltaTime > autoSwitchTime)
        {
            if (isAlphaAnim) AlpahAnimNext();
            else Next();
            mDeltaTime = 0f;
        }
    }

    // RVA: 0x1DF9720
    private void OnDestroy()
    {
        if (canvasTweenNew != null)
        {
            canvasTweenNew.Kill(false);
            canvasTweenNew = null;
        }
        if (canvasTweenOld != null)
        {
            canvasTweenOld.Kill(false);
            canvasTweenOld = null;
        }
    }

    // RVA: 0x1DF976C
    public UISelectorSpecialEdition()
    {
        strength = autoSwitchTime = 5f;
        dragDistance = 150f;
        isLerp = true;
    }
}
