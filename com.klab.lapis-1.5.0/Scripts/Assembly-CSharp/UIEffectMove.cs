// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIEffectMove
//  UI 位移特效：按 AnimationCurve 在 moveDuration 内从起点移动到目标 Transform，
//  结束后调用并释放 Lua 回调。
// =============================================================================

using LuaInterface;
using Oz.Utility;
using UnityEngine;

public class UIEffectMove : MonoBehaviour
{
    private Vector3 defaultPos;
    public AnimationCurve moveCurve;
    public float moveDuration;
    public Transform targetTrans;
    private bool isMoving;
    private Vector3 startPos;
    private float timer;
    private LuaFunction luaCallback;

    // RVA: 0x19DF540
    private void Start()
    {
        defaultPos = transform.position;
    }

    // RVA: 0x19DF57C
    public void Play(Transform target, float x, float y, LuaFunction luaFunction)
    {
        targetTrans = target;
        GameObjectUtil.SetRectTransformAnchoredPosition(gameObject, x, y);
        gameObject.SetActive(true);
        isMoving = true;
        timer = 0f;
        luaCallback = luaFunction;
    }

    // RVA: 0x19DF658
    public void Play(Transform target, Transform from, LuaFunction luaFunction)
    {
        transform.position = from.position;
        startPos = from.position;
        targetTrans = target;
        gameObject.SetActive(true);
        isMoving = true;
        timer = 0f;
        luaCallback = luaFunction;
    }

    // RVA: 0x19DF704
    public GameObject GetGameObject()
    {
        return gameObject;
    }

    // RVA: 0x19DF70C
    public Vector3 Move(Vector3 start, Vector3 end, float time)
    {
        float normalized = Mathf.InverseLerp(0f, moveDuration, time);
        float weight = moveCurve.Evaluate(normalized);
        return Vector3.Lerp(start, end, weight);
    }

    // RVA: 0x19DF818
    private void Update()
    {
        if (!isMoving)
        {
            return;
        }
        timer += Time.deltaTime;
        Vector3 position = Move(startPos, targetTrans.position, timer);
        transform.position = position;
        if (timer > moveDuration)
        {
            isMoving = false;
            if (luaCallback != null)
            {
                luaCallback.Call();
                luaCallback.Dispose();
                luaCallback = null;
            }
        }
    }

    // RVA: 0x19DF920
    public UIEffectMove()
    {
        defaultPos = Vector3.zero;
        startPos = Vector3.zero;
    }
}
