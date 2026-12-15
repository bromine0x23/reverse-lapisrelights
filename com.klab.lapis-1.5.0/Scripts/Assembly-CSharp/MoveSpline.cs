// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  MoveSpline
//  按 AnimationCurve 与 duration 驱动 HermiteSpline 控制点移动，完成后回调 LuaFunction。
// =============================================================================

using LuaInterface;
using UnityEngine;

public class MoveSpline : HermiteSpline
{
    public float duration;
    public AnimationCurve moveCurve;
    private bool isMove;
    private float moveTime;
    protected LuaFunction _luaFunction;

    public float MoveTime
    {
        // RVA: 0x169FC9C
        get { return moveTime; }
    }

    // RVA: 0x169FCA4
    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.W))
        {
            isMove = true;
            moveTime = 0f;
        }
        if (!isMove)
        {
            return;
        }
        if (moveTime > duration)
        {
            StopMove();
        }
        float t = Mathf.InverseLerp(0f, duration, moveTime);
        float curveT = moveCurve.Evaluate(t);
        transform.position = Interpolate(curveT);
        moveTime += Time.deltaTime;
    }

    // RVA: 0x169FDC4
    public void StartMove()
    {
        isMove = true;
        moveTime = 0f;
    }

    // RVA: 0x169FDD4
    private void StopMove()
    {
        transform.position = Interpolate(1f);
        isMove = false;
        if (_luaFunction != null)
        {
            _luaFunction.Call();
            _luaFunction.Dispose();
        }
    }

    // RVA: 0x169FE64
    public void SetComplete(LuaFunction luaFunction)
    {
        if (_luaFunction != null)
        {
            _luaFunction.Dispose();
        }
        _luaFunction = luaFunction;
    }

    // RVA: 0x169FEB4
    public MoveSpline()
    {
        moveTime = 1f;
    }
}
