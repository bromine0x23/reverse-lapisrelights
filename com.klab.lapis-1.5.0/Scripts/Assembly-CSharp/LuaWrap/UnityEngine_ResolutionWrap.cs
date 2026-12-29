// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x2404CF8
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_ResolutionWrap
{
    // RVA: 0x2404A50
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Resolution), null, null);
        L.RegFunction("New", _CreateUnityEngine_Resolution);
        L.RegFunction("ToString", ToString);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("width", get_width, set_width);
        L.RegVar("height", get_height, set_height);
        L.RegVar("refreshRate", get_refreshRate, set_refreshRate);
        L.EndClass();
    }

    // RVA: 0x2403BDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Resolution(IntPtr L)
    {
        try
        {
            ToLua.PushValue<Resolution>(L, default(Resolution));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2403C5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Resolution obj = (Resolution)ToLua.CheckObject(L, 1, typeof(Resolution));
            string ret = obj.ToString();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2403E68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_width(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Resolution)o).width;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index width on a nil value"); }
    }

    // RVA: 0x2404408
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_width(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Resolution obj = (Resolution)o;
            obj.width = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index width on a nil value"); }
    }

    // RVA: 0x2404048
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_height(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Resolution)o).height;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index height on a nil value"); }
    }

    // RVA: 0x2404620
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_height(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Resolution obj = (Resolution)o;
            obj.height = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index height on a nil value"); }
    }

    // RVA: 0x2404228
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_refreshRate(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Resolution)o).refreshRate;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index refreshRate on a nil value"); }
    }

    // RVA: 0x2404838
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_refreshRate(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Resolution obj = (Resolution)o;
            obj.refreshRate = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index refreshRate on a nil value"); }
    }

}
