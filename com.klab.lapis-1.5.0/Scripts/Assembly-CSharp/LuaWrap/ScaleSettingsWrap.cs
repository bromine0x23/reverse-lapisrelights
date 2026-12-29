// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1B792C8
using System;
using LuaInterface;

public class ScaleSettingsWrap
{
    // RVA: 0x1B78E88
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ScaleSettings), typeof(UnityEngine.ScriptableObject), null);
        L.RegFunction("New", _CreateScaleSettings);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("IsLoli", get_IsLoli, set_IsLoli);
        L.RegVar("ScaleRatio", get_ScaleRatio, set_ScaleRatio);
        L.RegVar("ListScaleData", get_ListScaleData, null);
        L.RegVar("BreastUp", get_BreastUp, set_BreastUp);
        L.RegVar("BreastDown", get_BreastDown, set_BreastDown);
        L.RegVar("BreastLarger", get_BreastLarger, set_BreastLarger);
        L.RegVar("BreastSmall", get_BreastSmall, set_BreastSmall);
        L.EndClass();
    }

    // RVA: 0x1B77378
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateScaleSettings(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: ScaleSettings.New");
            ToLua.Push(L, new ScaleSettings());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B7752C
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

    // RVA: 0x1B77770
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsLoli(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((ScaleSettings)o).IsLoli);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsLoli on a nil value"); }
    }

    // RVA: 0x1B77938
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ScaleRatio(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ScaleSettings)o).ScaleRatio);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ScaleRatio on a nil value"); }
    }

    // RVA: 0x1B77B08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ListScaleData(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((ScaleSettings)o).ListScaleData);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ListScaleData on a nil value"); }
    }

    // RVA: 0x1B77CB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_BreastUp(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((ScaleSettings)o).BreastUp);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BreastUp on a nil value"); }
    }

    // RVA: 0x1B77E74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_BreastDown(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((ScaleSettings)o).BreastDown);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BreastDown on a nil value"); }
    }

    // RVA: 0x1B78038
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_BreastLarger(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((ScaleSettings)o).BreastLarger);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BreastLarger on a nil value"); }
    }

    // RVA: 0x1B781FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_BreastSmall(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((ScaleSettings)o).BreastSmall);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BreastSmall on a nil value"); }
    }

    // RVA: 0x1B783C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_IsLoli(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScaleSettings)o).IsLoli = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsLoli on a nil value"); }
    }

    // RVA: 0x1B7858C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ScaleRatio(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScaleSettings)o).ScaleRatio = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ScaleRatio on a nil value"); }
    }

    // RVA: 0x1B78758
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_BreastUp(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScaleSettings)o).BreastUp = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BreastUp on a nil value"); }
    }

    // RVA: 0x1B78924
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_BreastDown(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScaleSettings)o).BreastDown = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BreastDown on a nil value"); }
    }

    // RVA: 0x1B78AF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_BreastLarger(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScaleSettings)o).BreastLarger = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BreastLarger on a nil value"); }
    }

    // RVA: 0x1B78CBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_BreastSmall(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScaleSettings)o).BreastSmall = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BreastSmall on a nil value"); }
    }
}
