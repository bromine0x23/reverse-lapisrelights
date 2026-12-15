// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SpringPosition
//  NGUI 风格弹簧位移/缩放组件：Update 按世界/本地坐标逐帧 SpringLerp 到 target，
//  到达阈值后置目标、通知 onFinished/eventReceiver 并关闭组件。
// =============================================================================

using System;
using UnityEngine;

public class SpringPosition : MonoBehaviour
{
    public delegate void OnFinished();

    public static SpringPosition current;
    public Vector3 target;
    public float strength;
    public bool worldSpace;
    public bool ignoreTimeScale;
    public bool isDrag;
    public OnFinished onFinished;
    [SerializeField]
    [HideInInspector]
    private GameObject eventReceiver;
    [SerializeField]
    [HideInInspector]
    public string callWhenFinished;
    private Transform mTrans;
    private float mThreshold;
    private bool IsLerp;
    private bool IsScale;

    // RVA: 0x1D6F950
    private void Start()
    {
        mTrans = transform;
    }

    // RVA: 0x1D6F978
    private void Update()
    {
        if (isDrag)
        {
            return;
        }

        float delta = ignoreTimeScale ? Time.unscaledTime : Time.deltaTime;

        if (worldSpace)
        {
            if (mThreshold == 0f)
            {
                mThreshold = 0.001f;
            }
            if (IsScale && ((mTrans.localPosition.x < 0f && target.x > 0f) ||
                (mTrans.localPosition.x > 0f && target.x < 0f)))
            {
                mTrans.localScale = Vector3.zero;
            }
            mTrans.position = IsLerp
                ? SpringLerp(mTrans.position, target, strength, delta)
                : target;
            if (mThreshold >= (target - mTrans.position).sqrMagnitude ||
                Mathf.Approximately(mThreshold, (target - mTrans.localPosition).sqrMagnitude))
            {
                mTrans.position = target;
                NotifyListeners();
                enabled = false;
            }
        }
        else
        {
            if (mThreshold == 0f)
            {
                mThreshold = 0.001f;
            }
            if (IsScale && ((mTrans.localPosition.x < 0f && target.x > 0f) ||
                (mTrans.localPosition.x > 0f && target.x < 0f)))
            {
                mTrans.localScale = Vector3.zero;
            }
            mTrans.localPosition = IsLerp
                ? SpringLerp(mTrans.localPosition, target, strength, delta)
                : target;
            if (mThreshold >= (target - mTrans.localPosition).sqrMagnitude ||
                Mathf.Approximately(mThreshold, (target - mTrans.localPosition).sqrMagnitude))
            {
                mTrans.localPosition = target;
                NotifyListeners();
                enabled = false;
            }
        }
    }

    // RVA: 0x1D6FF74
    private void NotifyListeners()
    {
        current = this;
        if (onFinished != null)
        {
            if (mTrans.localScale == Vector3.zero)
            {
                mTrans.localScale = Vector3.one;
            }
            onFinished();
        }
        if (eventReceiver != null && !string.IsNullOrEmpty(callWhenFinished))
        {
            eventReceiver.SendMessage(callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
        }
        current = null;
    }

    // RVA: 0x1D70310
    public static SpringPosition Begin(GameObject go, Vector3 pos, float strength, bool isLerp, bool isScale)
    {
        SpringPosition component = go.GetComponent<SpringPosition>();
        if (component == null)
        {
            component = go.AddComponent<SpringPosition>();
        }
        component.target = pos;
        component.strength = strength;
        component.IsLerp = isLerp;
        component.IsScale = isScale;
        component.onFinished = null;
        if (!component.enabled)
        {
            component.mThreshold = 0f;
            component.enabled = true;
        }
        return component;
    }

    // RVA: 0x1D6FEA8
    public static Vector3 SpringLerp(Vector3 from, Vector3 to, float strength, float deltaTime)
    {
        float t = SpringLerp(strength, deltaTime);
        return Vector3.Lerp(from, to, t);
    }

    // RVA: 0x1D70438
    public static float SpringLerp(float strength, float deltaTime)
    {
        deltaTime = Mathf.Min(deltaTime, 1f);
        int count = Mathf.RoundToInt(deltaTime * 1000f);
        if (count < 1)
        {
            return 0f;
        }
        float step = strength * 0.001f;
        float result = 0f;
        for (int i = 0; i < count; i++)
        {
            result = Mathf.Lerp(result, 1f, step);
        }
        return result;
    }

    // RVA: 0x1D7052C
    public SpringPosition()
    {
        target = Vector3.zero;
        strength = 10f;
        IsLerp = true;
    }
}
