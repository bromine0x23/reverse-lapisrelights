// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1722038
using System;
using System.Collections.Generic;
using LuaInterface;

public class UIHistoryWrap
{
    // RVA: 0x1721D5C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIHistory), typeof(UIView), null);
        L.RegFunction("AddData", AddData);
        L.RegFunction("Refresh", Refresh);
        L.RegFunction("Show", Show);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("display", get_display, set_display);
        L.RegVar("Datas", get_Datas, set_Datas);
        L.EndClass();
    }

    // RVA: 0x1720E78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIHistory obj = (UIHistory)ToLua.CheckObject<UIHistory>(L, 1);
            HistoryLine.Data arg0 = (HistoryLine.Data)ToLua.CheckObject<HistoryLine.Data>(L, 2);
            obj.AddData(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1721070
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Refresh(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIHistory obj = (UIHistory)ToLua.CheckObject<UIHistory>(L, 1);
            obj.Refresh();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17211F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Show(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIHistory obj = (UIHistory)ToLua.CheckObject<UIHistory>(L, 1);
            obj.Show(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17213C4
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

    // RVA: 0x1721608
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_display(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIHistory)o).display);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index display on a nil value"); }
    }

    // RVA: 0x17217A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Datas(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UIHistory)o).Datas);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Datas on a nil value"); }
    }

    // RVA: 0x1721950
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_display(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIHistory)o).display = (HistoryDisplay)ToLua.CheckObject<HistoryDisplay>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index display on a nil value"); }
    }

    // RVA: 0x1721B38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Datas(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIHistory)o).Datas = (List<HistoryLine.Data>)ToLua.CheckObject(L, 2, typeof(List<HistoryLine.Data>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Datas on a nil value"); }
    }
}
