// Lapis Re:Lights 1.5.0 — dump.cs + ARM64 libil2cpp.so
using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class UISelector : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
    public enum MoveDirection { Left = 0, Right = 1 }
    public delegate void OnChanged(GameObject obj);

    public List<UISelectorObject> objects;
    public int selectedIdx;
    public float timeInterval;
    public float strength;
    public float transitionTime;
    public Vector3 selectedScale;
    public float selectedAlpha;
    public bool dragEnable;
    protected Vector3[] mInitPosition;
    protected Vector3[] mInitScale;
    protected Quaternion[] mInitRotation;
    protected float[] mInitAlpha;
    protected int[] mSubIdx;
    private float mDeltaTime;
    private int mMoveFinishedObjectNum;
    private bool mIsDragging;
    public bool isLerp;
    public bool isScale;
    public OnChanged onChanged;
    public Action onMoveFinished;

    // RVA: 0x1DF29A4
    private void Awake() { }

    // RVA: 0x1DF29A8
    private void Start() { CacheVars(); }

    // RVA: 0x1DF2C5C
    public UISelectorObject GetObjectAt(int index) { return objects[index]; }

    // RVA: 0x1DF29AC
    private void CacheVars()
    {
        int count = objects.Count;
        mInitPosition = new Vector3[count];
        mInitScale = new Vector3[count];
        mInitRotation = new Quaternion[count];
        mInitAlpha = new float[count];
        mSubIdx = new int[count];
        for (int i = 0; i < count; i++)
        {
            UISelectorObject item = objects[i];
            item.Index = i;
            mInitPosition[i] = item.cachedTransform.localPosition;
            mInitRotation[i] = item.cachedTransform.localRotation;
            mInitScale[i] = Vector3.one * item.Scale;
            mInitAlpha[i] = item.Alpha;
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

    // RVA: 0x1DF2D64
    public void ReGenData() { CacheVars(); }

    // RVA: 0x1DF2D68
    public int Size { get { return objects == null ? 0 : objects.Count; } }

    // RVA: 0x1DF2DBC
    public int Center { get { return Size < 1 ? -1 : Mathf.FloorToInt(Size * 0.5f); } }

    // RVA: 0x1DF2E50
    public UISelectorObject Selected { get { return objects != null && objects.Count > selectedIdx ? objects[selectedIdx] : null; } }

    // RVA: 0x1DF2ECC
    public void Previous() { if (dragEnable) PreviousIgnoreDragEnable(); }

    // RVA: 0x1DF3268
    public void Next() { if (dragEnable) NextIgnoreDragEnable(); }

    // RVA: 0x1DF2EDC
    public void PreviousIgnoreDragEnable()
    {
        if (objects == null || objects.Count == 0) return;
        mMoveFinishedObjectNum = 0;
        int count = objects.Count;
        UISelectorObject last = objects[count - 1];
        objects.RemoveAt(count - 1);
        objects.Insert(0, last);
        for (int i = 0; i < count; i++)
        {
            UISelectorObject item = objects[i];
            item.cachedTransform.SetSiblingIndex(mSubIdx[i]);
            SpringPosition.Begin(item.gameObject, mInitPosition[i], strength, i != 0 && isLerp, isScale)
                .onFinished = OnObjectMoveFinished;
            item.DOFade(mInitAlpha[i], transitionTime);
            item.transform.DOScale(mInitScale[i], transitionTime);
            item.transform.DORotateQuaternion(mInitRotation[i], transitionTime);
        }
        Selected.cachedTransform.DOScale(selectedScale, transitionTime);
        objects[selectedIdx].DOFade(selectedAlpha, transitionTime);
        objects[0].Refresh();
        onChanged?.Invoke(objects[0].gameObject);
    }

    // RVA: 0x1DF3278
    public void NextIgnoreDragEnable()
    {
        if (objects == null || objects.Count == 0) return;
        mMoveFinishedObjectNum = 0;
        int count = objects.Count;
        UISelectorObject first = objects[0];
        objects.RemoveAt(0);
        objects.Add(first);
        for (int i = 0; i < count; i++)
        {
            UISelectorObject item = objects[i];
            item.cachedTransform.SetSiblingIndex(mSubIdx[i]);
            SpringPosition.Begin(item.gameObject, mInitPosition[i], strength, i != count - 1 && isLerp, isScale)
                .onFinished = OnObjectMoveFinished;
            item.DOFade(mInitAlpha[i], transitionTime);
            item.transform.DOScale(mInitScale[i], transitionTime);
            item.transform.DORotateQuaternion(mInitRotation[i], transitionTime);
        }
        Selected.cachedTransform.DOScale(selectedScale, transitionTime);
        objects[selectedIdx].DOFade(selectedAlpha, transitionTime);
        objects[count - 1].Refresh();
        onChanged?.Invoke(objects[0].gameObject);
    }

    // RVA: 0x1DF3AF0
    public void SetObjects(UISelectorObject[] so)
    {
        if (so == null) return;
        objects.Clear();
        foreach (UISelectorObject item in so) objects.Add(item);
    }

    // RVA: 0x1DF3BC4
    private void OnObjectMoveFinished()
    {
        if (++mMoveFinishedObjectNum == objects.Count) onMoveFinished?.Invoke();
    }

    // RVA: 0x1DF3C40
    public void OnBeginDrag(PointerEventData data)
    {
        if (data == null) return;
        mIsDragging = true;
        mDeltaTime = timeInterval;
    }

    // RVA: 0x1DF3C58
    public void OnDrag(PointerEventData eventData)
    {
        if (eventData == null || !dragEnable) return;
        mDeltaTime += Time.unscaledDeltaTime;
        if (mDeltaTime < timeInterval) return;
        if (eventData.delta.x > 0f) Previous();
        else Next();
        mDeltaTime = 0f;
    }

    // RVA: 0x1DF3CDC
    public void OnEndDrag(PointerEventData eventData) { mIsDragging = false; }

    // RVA: 0x1DF3CE4
    public bool IsDragging { get { return mIsDragging; } }

    // RVA: 0x1DF3CEC
    public UISelector()
    {
        objects = new List<UISelectorObject>();
        timeInterval = 0.5f;
        strength = 8f;
        transitionTime = 0.2f;
        selectedScale = Vector3.one;
        selectedAlpha = 1f;
        dragEnable = isLerp = isScale = true;
    }
}
