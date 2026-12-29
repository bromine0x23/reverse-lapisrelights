// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x16339F8
using System;
using AR;
using LuaInterface;
using UnityEngine.Events;

public class AR_ARUIWrap
{
    // RVA: 0x16335A4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ARUI), typeof(ModuleManager), null);
        L.RegFunction("SetState", SetState);
        L.RegFunction("ShowVisualARPlane", ShowVisualARPlane);
        L.RegFunction("HideVisualARPlane", HideVisualARPlane);
        L.RegFunction("MockPut", MockPut);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("placeOnPlane", get_placeOnPlane, set_placeOnPlane);
        L.RegVar("step", get_step, set_step);
        L.RegVar("OnPut", get_OnPut, set_OnPut);
        L.RegVar("OnSet", get_OnSet, set_OnSet);
        L.RegVar("OnStart", get_OnStart, set_OnStart);
        L.EndClass();
    }

    // RVA: 0x1631B10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var ui = (ARUI)ToLua.CheckObject<ARUI>(L, 1);
            ui.SetState((int)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1631CDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ShowVisualARPlane(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var ui = (ARUI)ToLua.CheckObject<ARUI>(L, 1);
            ui.ShowVisualARPlane();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1631E60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int HideVisualARPlane(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var ui = (ARUI)ToLua.CheckObject<ARUI>(L, 1);
            ui.HideVisualARPlane();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1631FE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MockPut(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var ui = (ARUI)ToLua.CheckObject<ARUI>(L, 1);
            ui.MockPut();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1632168
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object left = ToLua.ToObject(L, 1);
            object right = ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, (UnityEngine.Object)left == (UnityEngine.Object)right);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16323AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_placeOnPlane(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ARUI)o).placeOnPlane);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index placeOnPlane on a nil value"); }
    }

    // RVA: 0x163254C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_step(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ARUI)o).step);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index step on a nil value"); }
    }

    // RVA: 0x1632708
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnPut(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ARUI)o).OnPut);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnPut on a nil value"); }
    }

    // RVA: 0x16328A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnSet(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ARUI)o).OnSet);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnSet on a nil value"); }
    }

    // RVA: 0x1632A48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnStart(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ARUI)o).OnStart);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnStart on a nil value"); }
    }

    // RVA: 0x1632BE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_placeOnPlane(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (PlaceOnPlane)ToLua.CheckObject<PlaceOnPlane>(L, 2);
            ((ARUI)o).placeOnPlane = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index placeOnPlane on a nil value"); }
    }

    // RVA: 0x1632DD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_step(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (ARUI.ARStep)ToLua.CheckObject(L, 2, typeof(ARUI.ARStep));
            ((ARUI)o).step = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index step on a nil value"); }
    }

    // RVA: 0x1632FEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnPut(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (UnityEvent)ToLua.CheckObject<UnityEvent>(L, 2);
            ((ARUI)o).OnPut = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnPut on a nil value"); }
    }

    // RVA: 0x16331D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnSet(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (UnityEvent)ToLua.CheckObject<UnityEvent>(L, 2);
            ((ARUI)o).OnSet = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnSet on a nil value"); }
    }

    // RVA: 0x16333BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnStart(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (UnityEvent)ToLua.CheckObject<UnityEvent>(L, 2);
            ((ARUI)o).OnStart = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnStart on a nil value"); }
    }
}
