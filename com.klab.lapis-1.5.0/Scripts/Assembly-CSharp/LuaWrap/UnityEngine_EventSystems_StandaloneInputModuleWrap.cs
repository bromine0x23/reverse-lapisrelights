// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24B126C
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnityEngine_EventSystems_StandaloneInputModuleWrap
{
    // RVA: 0x24B0CC8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(StandaloneInputModule), typeof(PointerInputModule), null);
        L.RegFunction("UpdateModule", UpdateModule);
        L.RegFunction("IsModuleSupported", IsModuleSupported);
        L.RegFunction("ShouldActivateModule", ShouldActivateModule);
        L.RegFunction("ActivateModule", ActivateModule);
        L.RegFunction("DeactivateModule", DeactivateModule);
        L.RegFunction("Process", Process);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("forceModuleActive", get_forceModuleActive, set_forceModuleActive);
        L.RegVar("inputActionsPerSecond", get_inputActionsPerSecond, set_inputActionsPerSecond);
        L.RegVar("repeatDelay", get_repeatDelay, set_repeatDelay);
        L.RegVar("horizontalAxis", get_horizontalAxis, set_horizontalAxis);
        L.RegVar("verticalAxis", get_verticalAxis, set_verticalAxis);
        L.RegVar("submitButton", get_submitButton, set_submitButton);
        L.RegVar("cancelButton", get_cancelButton, set_cancelButton);
        L.EndClass();
    }

    // RVA: 0x24AF218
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

    // RVA: 0x24AE750
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateModule(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            StandaloneInputModule obj = (StandaloneInputModule)ToLua.CheckObject<StandaloneInputModule>(L, 1);
            obj.UpdateModule();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24AECF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ActivateModule(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            StandaloneInputModule obj = (StandaloneInputModule)ToLua.CheckObject<StandaloneInputModule>(L, 1);
            obj.ActivateModule();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24AEEA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DeactivateModule(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            StandaloneInputModule obj = (StandaloneInputModule)ToLua.CheckObject<StandaloneInputModule>(L, 1);
            obj.DeactivateModule();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24AF060
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Process(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            StandaloneInputModule obj = (StandaloneInputModule)ToLua.CheckObject<StandaloneInputModule>(L, 1);
            obj.Process();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24AE908
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsModuleSupported(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            StandaloneInputModule obj = (StandaloneInputModule)ToLua.CheckObject<StandaloneInputModule>(L, 1);
            bool ret = obj.IsModuleSupported();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24AEAFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ShouldActivateModule(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            StandaloneInputModule obj = (StandaloneInputModule)ToLua.CheckObject<StandaloneInputModule>(L, 1);
            bool ret = obj.ShouldActivateModule();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24AF45C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_forceModuleActive(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((StandaloneInputModule)o).forceModuleActive;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index forceModuleActive on a nil value"); }
    }

    // RVA: 0x24B00D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_forceModuleActive(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((StandaloneInputModule)o).forceModuleActive = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index forceModuleActive on a nil value"); }
    }

    // RVA: 0x24AF624
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_inputActionsPerSecond(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((StandaloneInputModule)o).inputActionsPerSecond;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index inputActionsPerSecond on a nil value"); }
    }

    // RVA: 0x24B02A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_inputActionsPerSecond(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((StandaloneInputModule)o).inputActionsPerSecond = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index inputActionsPerSecond on a nil value"); }
    }

    // RVA: 0x24AF7F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_repeatDelay(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((StandaloneInputModule)o).repeatDelay;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index repeatDelay on a nil value"); }
    }

    // RVA: 0x24B046C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_repeatDelay(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((StandaloneInputModule)o).repeatDelay = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index repeatDelay on a nil value"); }
    }

    // RVA: 0x24AF9C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_horizontalAxis(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((StandaloneInputModule)o).horizontalAxis;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontalAxis on a nil value"); }
    }

    // RVA: 0x24B0638
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_horizontalAxis(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((StandaloneInputModule)o).horizontalAxis = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontalAxis on a nil value"); }
    }

    // RVA: 0x24AFB88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_verticalAxis(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((StandaloneInputModule)o).verticalAxis;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index verticalAxis on a nil value"); }
    }

    // RVA: 0x24B07DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_verticalAxis(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((StandaloneInputModule)o).verticalAxis = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index verticalAxis on a nil value"); }
    }

    // RVA: 0x24AFD4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_submitButton(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((StandaloneInputModule)o).submitButton;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index submitButton on a nil value"); }
    }

    // RVA: 0x24B0980
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_submitButton(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((StandaloneInputModule)o).submitButton = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index submitButton on a nil value"); }
    }

    // RVA: 0x24AFF10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cancelButton(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((StandaloneInputModule)o).cancelButton;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index cancelButton on a nil value"); }
    }

    // RVA: 0x24B0B24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_cancelButton(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((StandaloneInputModule)o).cancelButton = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index cancelButton on a nil value"); }
    }

}
