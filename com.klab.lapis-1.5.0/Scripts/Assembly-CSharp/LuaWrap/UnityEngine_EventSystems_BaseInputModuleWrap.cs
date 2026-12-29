// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x23E2494
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnityEngine_EventSystems_BaseInputModuleWrap
{
    // RVA: 0x23E20DC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(BaseInputModule), typeof(UIBehaviour), null);
        L.RegFunction("Process", Process);
        L.RegFunction("IsPointerOverGameObject", IsPointerOverGameObject);
        L.RegFunction("ShouldActivateModule", ShouldActivateModule);
        L.RegFunction("DeactivateModule", DeactivateModule);
        L.RegFunction("ActivateModule", ActivateModule);
        L.RegFunction("UpdateModule", UpdateModule);
        L.RegFunction("IsModuleSupported", IsModuleSupported);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("input", get_input, null);
        L.RegVar("inputOverride", get_inputOverride, set_inputOverride);
        L.EndClass();
    }

    // RVA: 0x23E0C78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Process(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            BaseInputModule obj = (BaseInputModule)ToLua.CheckObject<BaseInputModule>(L, 1);
            obj.Process();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E0E30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsPointerOverGameObject(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            BaseInputModule obj = (BaseInputModule)ToLua.CheckObject<BaseInputModule>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            bool ret = obj.IsPointerOverGameObject(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E1050
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ShouldActivateModule(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            BaseInputModule obj = (BaseInputModule)ToLua.CheckObject<BaseInputModule>(L, 1);
            bool ret = obj.ShouldActivateModule();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E1244
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DeactivateModule(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            BaseInputModule obj = (BaseInputModule)ToLua.CheckObject<BaseInputModule>(L, 1);
            obj.DeactivateModule();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E13FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ActivateModule(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            BaseInputModule obj = (BaseInputModule)ToLua.CheckObject<BaseInputModule>(L, 1);
            obj.ActivateModule();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E15B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateModule(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            BaseInputModule obj = (BaseInputModule)ToLua.CheckObject<BaseInputModule>(L, 1);
            obj.UpdateModule();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E176C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsModuleSupported(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            BaseInputModule obj = (BaseInputModule)ToLua.CheckObject<BaseInputModule>(L, 1);
            bool ret = obj.IsModuleSupported();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E1960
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

    // RVA: 0x23E1BA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_input(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            BaseInput ret = ((BaseInputModule)o).input;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index input on a nil value"); }
    }

    // RVA: 0x23E1D54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_inputOverride(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            BaseInput ret = ((BaseInputModule)o).inputOverride;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index inputOverride on a nil value"); }
    }

    // RVA: 0x23E1EF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_inputOverride(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((BaseInputModule)o).inputOverride = (BaseInput)ToLua.CheckObject<BaseInput>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index inputOverride on a nil value"); }
    }

}
