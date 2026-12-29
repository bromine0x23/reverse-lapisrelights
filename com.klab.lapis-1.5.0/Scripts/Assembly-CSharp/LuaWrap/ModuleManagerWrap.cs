// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x169B210
using System;
using System.Collections.Generic;
using LuaInterface;

public class ModuleManagerWrap
{
    // RVA: 0x169AF5C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ModuleManager), typeof(Module), null);
        L.RegFunction("InitModule", InitModule);
        L.RegFunction("Init", Init);
        L.RegFunction("ShowModuleList", ShowModuleList);
        L.RegFunction("Dispose", Dispose);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("_modules", get__modules, set__modules);
        L.EndClass();
    }

    // RVA: 0x169A244
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InitModule(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ModuleManager obj = (ModuleManager)ToLua.CheckObject<ModuleManager>(L, 1);
            Module arg0 = (Module)ToLua.CheckObject<Module>(L, 2);
            Module o = obj.InitModule<Module>(arg0);
            ToLua.Push(L, o);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169A460
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ModuleManager obj = (ModuleManager)ToLua.CheckObject<ModuleManager>(L, 1);
            obj.Init();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169A614
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ShowModuleList(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ModuleManager obj = (ModuleManager)ToLua.CheckObject<ModuleManager>(L, 1);
            obj.ShowModuleList();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169A798
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Dispose(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ModuleManager obj = (ModuleManager)ToLua.CheckObject<ModuleManager>(L, 1);
            obj.Dispose();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169A94C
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

    // RVA: 0x169AB90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get__modules(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((ModuleManager)o)._modules);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index _modules on a nil value"); }
    }

    // RVA: 0x169AD38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set__modules(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ModuleManager)o)._modules = (List<Module>)ToLua.CheckObject(L, 2, typeof(List<Module>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index _modules on a nil value"); }
    }
}
