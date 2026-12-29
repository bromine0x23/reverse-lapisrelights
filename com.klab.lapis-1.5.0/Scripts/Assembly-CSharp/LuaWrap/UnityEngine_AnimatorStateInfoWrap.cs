// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1EF70F0
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_AnimatorStateInfoWrap
{
    // RVA: 0x1EF6D20
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AnimatorStateInfo), null, null);
        L.RegFunction("IsName", IsName);
        L.RegFunction("IsTag", IsTag);
        L.RegFunction("New", _CreateUnityEngine_AnimatorStateInfo);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("fullPathHash", get_fullPathHash, null);
        L.RegVar("shortNameHash", get_shortNameHash, null);
        L.RegVar("normalizedTime", get_normalizedTime, null);
        L.RegVar("length", get_length, null);
        L.RegVar("speed", get_speed, null);
        L.RegVar("speedMultiplier", get_speedMultiplier, null);
        L.RegVar("tagHash", get_tagHash, null);
        L.RegVar("loop", get_loop, null);
        L.EndClass();
    }

    // RVA: 0x1EF5880
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_AnimatorStateInfo(IntPtr L)
    {
        try
        {
            ToLua.PushValue<AnimatorStateInfo>(L, default(AnimatorStateInfo));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF5928
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsName(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AnimatorStateInfo obj = (AnimatorStateInfo)ToLua.CheckObject(L, 1, typeof(AnimatorStateInfo));
            string arg0 = ToLua.CheckString(L, 2);
            bool ret = obj.IsName(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            ToLua.SetBack(L, 1, obj);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF5B84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsTag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AnimatorStateInfo obj = (AnimatorStateInfo)ToLua.CheckObject(L, 1, typeof(AnimatorStateInfo));
            string arg0 = ToLua.CheckString(L, 2);
            bool ret = obj.IsTag(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            ToLua.SetBack(L, 1, obj);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF5DE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fullPathHash(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((AnimatorStateInfo)o).fullPathHash;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) {{ return LuaDLL.toluaL_exception(L, e, o, "attempt to index fullPathHash on a nil value"); }}
    }

    // RVA: 0x1EF5FC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shortNameHash(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((AnimatorStateInfo)o).shortNameHash;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) {{ return LuaDLL.toluaL_exception(L, e, o, "attempt to index shortNameHash on a nil value"); }}
    }

    // RVA: 0x1EF61A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_normalizedTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((AnimatorStateInfo)o).normalizedTime;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) {{ return LuaDLL.toluaL_exception(L, e, o, "attempt to index normalizedTime on a nil value"); }}
    }

    // RVA: 0x1EF6394
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_length(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((AnimatorStateInfo)o).length;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) {{ return LuaDLL.toluaL_exception(L, e, o, "attempt to index length on a nil value"); }}
    }

    // RVA: 0x1EF6580
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_speed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((AnimatorStateInfo)o).speed;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) {{ return LuaDLL.toluaL_exception(L, e, o, "attempt to index speed on a nil value"); }}
    }

    // RVA: 0x1EF676C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_speedMultiplier(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((AnimatorStateInfo)o).speedMultiplier;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) {{ return LuaDLL.toluaL_exception(L, e, o, "attempt to index speedMultiplier on a nil value"); }}
    }

    // RVA: 0x1EF6958
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_tagHash(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((AnimatorStateInfo)o).tagHash;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) {{ return LuaDLL.toluaL_exception(L, e, o, "attempt to index tagHash on a nil value"); }}
    }

    // RVA: 0x1EF6B3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_loop(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((AnimatorStateInfo)o).loop;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) {{ return LuaDLL.toluaL_exception(L, e, o, "attempt to index loop on a nil value"); }}
    }

}
