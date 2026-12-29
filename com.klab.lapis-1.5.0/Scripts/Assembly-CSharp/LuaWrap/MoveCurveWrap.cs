// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x169FC94
using System;
using LuaInterface;
using Oz.GameFramework.Runtime.Resource;
using UnityEngine;

public class MoveCurveWrap
{
    // RVA: 0x169F9B8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(MoveCurve), typeof(UnityEngine.ScriptableObject), null);
        L.RegFunction("Move", Move);
        L.RegFunction("Duration", Duration);
        L.RegFunction("New", _CreateMoveCurve);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("duration", get_duration, set_duration);
        L.RegVar("moveCurve", get_moveCurve, set_moveCurve);
        L.EndClass();
    }

    // RVA: 0x169E870
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateMoveCurve(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: MoveCurve.New");
            ToLua.Push(L, new MoveCurve());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169EA28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Move(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4 && TypeChecker.CheckTypes<MoveCurve, Vector3, Vector3, float>(L, 1))
            {
                MoveCurve obj = (MoveCurve)ToLua.ToObject(L, 1);
                Vector3 arg0 = ToLua.ToVector3(L, 2);
                Vector3 arg1 = ToLua.ToVector3(L, 3);
                float arg2 = (float)LuaDLL.lua_tonumber(L, 4);
                Vector3 o = obj.Move(arg0, arg1, arg2);
                ToLua.Push(L, o);
                return 1;
            }
            else if (count == 4 && TypeChecker.CheckTypes<AssetRef, Vector3, Vector3, float>(L, 1))
            {
                AssetRef arg0 = (AssetRef)ToLua.ToObject(L, 1);
                Vector3 arg1 = ToLua.ToVector3(L, 2);
                Vector3 arg2 = ToLua.ToVector3(L, 3);
                float arg3 = (float)LuaDLL.lua_tonumber(L, 4);
                Vector3 o = MoveCurve.Move(arg0, arg1, arg2, arg3);
                ToLua.Push(L, o);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: MoveCurve.Move");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169EE88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Duration(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AssetRef arg0 = (AssetRef)ToLua.CheckObject<AssetRef>(L, 1);
            float o = MoveCurve.Duration(arg0);
            LuaDLL.lua_pushnumber(L, o);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169F050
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

    // RVA: 0x169F294
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_duration(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((MoveCurve)o).duration);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index duration on a nil value"); }
    }

    // RVA: 0x169F464
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_moveCurve(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((MoveCurve)o).moveCurve);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index moveCurve on a nil value"); }
    }

    // RVA: 0x169F604
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_duration(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((MoveCurve)o).duration = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index duration on a nil value"); }
    }

    // RVA: 0x169F7D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_moveCurve(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((MoveCurve)o).moveCurve = (AnimationCurve)ToLua.CheckObject<AnimationCurve>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index moveCurve on a nil value"); }
    }
}
