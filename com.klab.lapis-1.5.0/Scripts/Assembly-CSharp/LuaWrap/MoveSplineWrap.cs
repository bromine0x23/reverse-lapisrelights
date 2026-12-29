// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x16A1018
using System;
using LuaInterface;
using UnityEngine;

public class MoveSplineWrap
{
    // RVA: 0x16A0D38
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(MoveSpline), typeof(HermiteSpline), null);
        L.RegFunction("StartMove", StartMove);
        L.RegFunction("SetComplete", SetComplete);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("duration", get_duration, set_duration);
        L.RegVar("moveCurve", get_moveCurve, set_moveCurve);
        L.RegVar("MoveTime", get_MoveTime, null);
        L.EndClass();
    }

    // RVA: 0x169FEC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StartMove(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MoveSpline obj = (MoveSpline)ToLua.CheckObject<MoveSpline>(L, 1);
            obj.StartMove();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16A0050
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            MoveSpline obj = (MoveSpline)ToLua.CheckObject<MoveSpline>(L, 1);
            LuaFunction arg0 = ToLua.CheckLuaFunction(L, 2);
            obj.SetComplete(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16A0200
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

    // RVA: 0x16A0444
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_duration(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((MoveSpline)o).duration;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index duration on a nil value"); }
    }

    // RVA: 0x16A0614
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_moveCurve(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            AnimationCurve ret = ((MoveSpline)o).moveCurve;
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index moveCurve on a nil value"); }
    }

    // RVA: 0x16A07B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MoveTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((MoveSpline)o).MoveTime;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MoveTime on a nil value"); }
    }

    // RVA: 0x16A0984
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_duration(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((MoveSpline)o).duration = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index duration on a nil value"); }
    }

    // RVA: 0x16A0B50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_moveCurve(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((MoveSpline)o).moveCurve = (AnimationCurve)ToLua.CheckObject<AnimationCurve>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index moveCurve on a nil value"); }
    }

    // RVA: 0x16A1018
    public MoveSplineWrap()
    {
    }
}
