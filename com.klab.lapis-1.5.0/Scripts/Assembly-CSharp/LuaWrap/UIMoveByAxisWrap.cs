// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x172FFA0
using System;
using DG.Tweening;
using LuaInterface;
using UnityEngine;

public class UIMoveByAxisWrap
{
    // RVA: 0x172FD2C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIMoveByAxis), typeof(MonoBehaviour), null);
        L.RegFunction("SetParam", SetParam);
        L.RegFunction("SetParamForDelayPlay", SetParamForDelayPlay);
        L.RegFunction("MoveBackwards", MoveBackwards);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("onComplete", get_onComplete, set_onComplete);
        L.EndClass();
    }

    // RVA: 0x172F058
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetParam(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            UIMoveByAxis obj = (UIMoveByAxis)ToLua.CheckObject<UIMoveByAxis>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 4);
            UIMoveByAxis.MoveAxis arg3 = (UIMoveByAxis.MoveAxis)ToLua.CheckObject(L, 5,
                typeof(UIMoveByAxis.MoveAxis));
            obj.SetParam(arg0, arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x172F31C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetParamForDelayPlay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 6);
            UIMoveByAxis obj = (UIMoveByAxis)ToLua.CheckObject<UIMoveByAxis>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 4);
            UIMoveByAxis.MoveAxis arg3 = (UIMoveByAxis.MoveAxis)ToLua.CheckObject(L, 5,
                typeof(UIMoveByAxis.MoveAxis));
            float arg4 = (float)LuaDLL.luaL_checknumber(L, 6);
            obj.SetParamForDelayPlay(arg0, arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x172F5F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MoveBackwards(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIMoveByAxis obj = (UIMoveByAxis)ToLua.CheckObject<UIMoveByAxis>(L, 1);
            obj.MoveBackwards();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x172F77C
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

    // RVA: 0x172F9C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onComplete(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIMoveByAxis)o).onComplete);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onComplete on a nil value"); }
    }

    // RVA: 0x172FB60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onComplete(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIMoveByAxis)o).onComplete = (TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onComplete on a nil value"); }
    }

    // RVA: 0x172FFA0
    public UIMoveByAxisWrap()
    {
    }
}
