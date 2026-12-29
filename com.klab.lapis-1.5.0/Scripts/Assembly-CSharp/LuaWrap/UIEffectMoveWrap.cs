// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19E1230
using System;
using LuaInterface;
using UnityEngine;

public class UIEffectMoveWrap
{
    // RVA: 0x19E0EEC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIEffectMove), typeof(MonoBehaviour), null);
        L.RegFunction("Play", Play);
        L.RegFunction("GetGameObject", GetGameObject);
        L.RegFunction("Move", Move);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("moveCurve", get_moveCurve, set_moveCurve);
        L.RegVar("moveDuration", get_moveDuration, set_moveDuration);
        L.RegVar("targetTrans", get_targetTrans, set_targetTrans);
        L.EndClass();
    }

    // RVA: 0x19DF9A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                UIEffectMove obj = (UIEffectMove)ToLua.CheckObject<UIEffectMove>(L, 1);
                Transform arg0 = (Transform)ToLua.CheckObject<Transform>(L, 2);
                Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 3);
                LuaFunction arg2 = ToLua.CheckLuaFunction(L, 4);
                obj.Play(arg0, arg1, arg2);
                return 0;
            }
            if (count == 5)
            {
                UIEffectMove obj = (UIEffectMove)ToLua.CheckObject<UIEffectMove>(L, 1);
                Transform arg0 = (Transform)ToLua.CheckObject<Transform>(L, 2);
                float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
                float arg2 = (float)LuaDLL.luaL_checknumber(L, 4);
                LuaFunction arg3 = ToLua.CheckLuaFunction(L, 5);
                obj.Play(arg0, arg1, arg2, arg3);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UIEffectMove.Play");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19DFDF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGameObject(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIEffectMove obj = (UIEffectMove)ToLua.CheckObject<UIEffectMove>(L, 1);
            ToLua.PushSealed(L, obj.GetGameObject());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19DFF9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Move(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            UIEffectMove obj = (UIEffectMove)ToLua.CheckObject<UIEffectMove>(L, 1);
            Vector3 arg0 = ToLua.ToVector3(L, 2);
            Vector3 arg1 = ToLua.ToVector3(L, 3);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 4);
            Vector3 ret = obj.Move(arg0, arg1, arg2);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19E01FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object arg0 = (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object arg1 = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19E0440
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_moveCurve(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((UIEffectMove)o).moveCurve);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index moveCurve on a nil value"); }
    }

    // RVA: 0x19E05E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_moveDuration(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIEffectMove)o).moveDuration);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index moveDuration on a nil value"); }
    }

    // RVA: 0x19E07B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_targetTrans(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIEffectMove)o).targetTrans);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index targetTrans on a nil value"); }
    }

    // RVA: 0x19E0950
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_moveCurve(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIEffectMove)o).moveCurve = (AnimationCurve)ToLua.CheckObject<AnimationCurve>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index moveCurve on a nil value"); }
    }

    // RVA: 0x19E0B38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_moveDuration(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIEffectMove)o).moveDuration = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index moveDuration on a nil value"); }
    }

    // RVA: 0x19E0D04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_targetTrans(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIEffectMove)o).targetTrans = (Transform)ToLua.CheckObject<Transform>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index targetTrans on a nil value"); }
    }

    // RVA: 0x19E1230
    public UIEffectMoveWrap()
    {
    }
}
