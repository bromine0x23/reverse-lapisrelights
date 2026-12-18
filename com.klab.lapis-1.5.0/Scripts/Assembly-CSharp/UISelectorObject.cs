// Lapis Re:Lights 1.5.0 — dump.cs + ARM64 libil2cpp.so
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UISelectorObject : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
    public delegate void RefreshDelegate(int index);
    public RefreshDelegate onRefresh;
    private Transform mTrans;
    private Graphic[] mGraphics;
    private float mAlpha;
    private float mScale;
    private UISelector mUISelector;
    private UISelectorSpecialEdition mUISelectorSpeEdit;

    // RVA: 0x1DF407C
    private void Awake()
    {
        mGraphics = gameObject.GetComponentsInChildren<Graphic>();
        mUISelector = GetComponentInParent<UISelector>();
        mUISelectorSpeEdit = GetComponentInParent<UISelectorSpecialEdition>();
    }

    // RVA: 0x1DF4114
    public void SetAlpha(float alpha)
    {
        for (int i = 0; i < mGraphics.Length; i++)
        {
            Graphic graphic = mGraphics[i];
            if (graphic == null || Mathf.Approximately(graphic.color.a, 0f)) continue;
            Color color = graphic.color;
            color.a = alpha;
            graphic.color = color;
        }
    }

    // RVA: 0x1DF4274
    public void SetScale(float scale) { cachedTransform.localScale = Vector3.one * scale; }

    // RVA: 0x1DF4314
    public void SetAngleY(float angle) { cachedTransform.localRotation = Quaternion.Euler(0f, angle, 0f); }

    // RVA: 0x1DF43B4 / 0x1DF43BC
    public int Index { get; set; }

    // RVA: 0x1DF3744
    public void Refresh() { onRefresh?.Invoke(Index); }

    // RVA: 0x1DF4624
    public void Hide(bool hide) { gameObject.SetActive(!hide); }

    // RVA: 0x1DF2CD4
    public Transform cachedTransform
    {
        get
        {
            if (mTrans == null) mTrans = transform;
            return mTrans;
        }
    }

    public float Alpha
    {
        // RVA: 0x1DF465C
        get { return mAlpha; }
        // RVA: 0x1DF4664
        set
        {
            if (Mathf.Approximately(mAlpha, value)) return;
            mAlpha = value;
            SetAlpha(mAlpha);
        }
    }

    public float Scale
    {
        // RVA: 0x1DF4704
        get { return mScale; }
        // RVA: 0x1DF470C
        set
        {
            if (Mathf.Approximately(mScale, value)) return;
            mScale = value;
            mScale = Mathf.Max(0f, mScale);
            SetScale(mScale);
        }
    }

    // RVA: 0x1DF35F0
    public void DOFade(float endValue, float duration)
    {
        for (int i = 0; i < mGraphics.Length; i++)
        {
            Graphic graphic = mGraphics[i];
            if (graphic == null || Mathf.Approximately(graphic.color.a, 0f)) continue;
            graphic.DOFade(endValue, duration);
        }
    }

    // RVA: 0x1DF47D4
    public void OnBeginDrag(PointerEventData data)
    {
        mUISelector = GetComponentInParent<UISelector>();
        mUISelectorSpeEdit = GetComponentInParent<UISelectorSpecialEdition>();
        if (mUISelector != null) mUISelector.OnBeginDrag(data);
        else if (mUISelectorSpeEdit != null) mUISelectorSpeEdit.OnBeginDrag(data);
    }

    // RVA: 0x1DF4930
    public void OnDrag(PointerEventData eventData)
    {
        if (mUISelector != null) mUISelector.OnDrag(eventData);
        else if (mUISelectorSpeEdit != null) mUISelectorSpeEdit.OnDrag(eventData);
    }

    // RVA: 0x1DF5144
    public void OnEndDrag(PointerEventData eventData)
    {
        if (mUISelector != null) mUISelector.OnEndDrag(eventData);
        else if (mUISelectorSpeEdit != null) mUISelectorSpeEdit.OnEndDrag(eventData);
    }

    // RVA: 0x1DF525C
    public UISelectorObject() { mAlpha = mScale = 1f; }
}
