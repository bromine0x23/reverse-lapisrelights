// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x180C858
using System;
using LuaInterface;
using UnityEngine.UI;

public class HistoryLineWrap
{
    // RVA: 0x180C52C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(HistoryLine), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("RefreshData", RefreshData);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Lua_UpdateLine", get_Lua_UpdateLine, set_Lua_UpdateLine);
        L.RegVar("avator", get_avator, set_avator);
        L.RegVar("volEventName", get_volEventName, set_volEventName);
        L.RegVar("VolButton", get_VolButton, set_VolButton);
        L.EndClass();
    }

    // RVA: 0x180B310
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RefreshData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            HistoryLine obj = (HistoryLine)ToLua.CheckObject<HistoryLine>(L, 1);
            HistoryLine.Data arg0 = (HistoryLine.Data)ToLua.CheckObject<HistoryLine.Data>(L, 2);
            obj.RefreshData(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x180B508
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

    // RVA: 0x180B74C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Lua_UpdateLine(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((HistoryLine)o).Lua_UpdateLine);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Lua_UpdateLine on a nil value"); }
    }

    // RVA: 0x180B910
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_avator(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((HistoryLine)o).avator);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index avator on a nil value"); }
    }

    // RVA: 0x180BAB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_volEventName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((HistoryLine)o).volEventName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index volEventName on a nil value"); }
    }

    // RVA: 0x180BC74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_VolButton(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((HistoryLine)o).VolButton);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index VolButton on a nil value"); }
    }

    // RVA: 0x180BE14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Lua_UpdateLine(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HistoryLine)o).Lua_UpdateLine = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Lua_UpdateLine on a nil value"); }
    }

    // RVA: 0x180BFB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_avator(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HistoryLine)o).avator = (Image)ToLua.CheckObject<Image>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index avator on a nil value"); }
    }

    // RVA: 0x180C1A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_volEventName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HistoryLine)o).volEventName = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index volEventName on a nil value"); }
    }

    // RVA: 0x180C344
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_VolButton(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HistoryLine)o).VolButton = (Button)ToLua.CheckObject<Button>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index VolButton on a nil value"); }
    }
}
