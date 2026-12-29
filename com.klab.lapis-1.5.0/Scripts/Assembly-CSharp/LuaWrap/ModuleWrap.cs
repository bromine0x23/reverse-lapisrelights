// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x169CC9C
using System;
using LuaInterface;

public class ModuleWrap
{
    // RVA: 0x169C8BC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Module), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("Init", Init);
        L.RegFunction("Dispose", Dispose);
        L.RegFunction("RegistEvent", RegistEvent);
        L.RegFunction("UnRegistEvent", UnRegistEvent);
        L.RegFunction("Reset", Reset);
        L.RegFunction("HandleEvent", HandleEvent);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Init_index", get_Init_index, set_Init_index);
        L.RegVar("Dispose_index", get_Dispose_index, set_Dispose_index);
        L.RegVar("Kit", get_Kit, null);
        L.EndClass();
    }

    // RVA: 0x169B218
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Module obj = (Module)ToLua.CheckObject<Module>(L, 1);
            obj.Init();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169B3CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Dispose(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Module obj = (Module)ToLua.CheckObject<Module>(L, 1);
            obj.Dispose();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169B580
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RegistEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Module obj = (Module)ToLua.CheckObject<Module>(L, 1);
            obj.RegistEvent();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169B734
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnRegistEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Module obj = (Module)ToLua.CheckObject<Module>(L, 1);
            obj.UnRegistEvent();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169B8E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reset(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Module obj = (Module)ToLua.CheckObject<Module>(L, 1);
            obj.Reset();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169BA9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int HandleEvent(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                Module obj = (Module)ToLua.CheckObject<Module>(L, 1);
                obj.HandleEvent(null);
                return 0;
            }
            else if (count == 2)
            {
                Module obj = (Module)ToLua.CheckObject<Module>(L, 1);
                object arg0 = ToLua.ToVarObject(L, 2);
                obj.HandleEvent(arg0);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Module.HandleEvent");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169BDAC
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

    // RVA: 0x169BFF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Init_index(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Module)o).Init_index);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Init_index on a nil value"); }
    }

    // RVA: 0x169C1B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Dispose_index(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Module)o).Dispose_index);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Dispose_index on a nil value"); }
    }

    // RVA: 0x169C378
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Kit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Module)o).Kit);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Kit on a nil value"); }
    }

    // RVA: 0x169C524
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Init_index(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Module)o).Init_index = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Init_index on a nil value"); }
    }

    // RVA: 0x169C6F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Dispose_index(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Module)o).Dispose_index = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Dispose_index on a nil value"); }
    }
}
