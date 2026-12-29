// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1B86400
using System;
using LuaInterface;
using UnityEngine;

public class ScenarioLanguageWrap
{
    // RVA: 0x1B85F94
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ScenarioLanguage), typeof(Module), null);
        L.RegFunction("Init", Init);
        L.RegFunction("Remove", Remove);
        L.RegFunction("Get", Get);
        L.RegFunction("Add", Add);
        L.RegFunction("Set", Set);
        L.RegFunction("Test", Test);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("data", get_data, set_data);
        L.RegVar("language", get_language, set_language);
        L.RegVar("UserKeyName", get_UserKeyName, set_UserKeyName);
        L.RegVar("testKey", get_testKey, set_testKey);
        L.EndClass();
    }

    // RVA: 0x1B844BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioLanguage obj = (ScenarioLanguage)ToLua.CheckObject<ScenarioLanguage>(L, 1);
            obj.Init();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B84670
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Remove(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ScenarioLanguage obj = (ScenarioLanguage)ToLua.CheckObject<ScenarioLanguage>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            LuaDLL.lua_pushboolean(L, obj.Remove(arg0));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B84864
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Get(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ScenarioLanguage obj = (ScenarioLanguage)ToLua.CheckObject<ScenarioLanguage>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            LuaDLL.lua_pushstring(L, obj.Get(arg0));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B84A50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Add(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ScenarioLanguage obj = (ScenarioLanguage)ToLua.CheckObject<ScenarioLanguage>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            string arg1 = ToLua.CheckString(L, 3);
            obj.Add(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B84C20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Set(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ScenarioLanguage obj = (ScenarioLanguage)ToLua.CheckObject<ScenarioLanguage>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            string arg1 = ToLua.CheckString(L, 3);
            obj.Set(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B84DF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Test(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioLanguage obj = (ScenarioLanguage)ToLua.CheckObject<ScenarioLanguage>(L, 1);
            obj.Test();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B84F70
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

    // RVA: 0x1B851B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_data(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioLanguage)o).data);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index data on a nil value"); }
    }

    // RVA: 0x1B85354
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_language(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioLanguage)o).language);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index language on a nil value"); }
    }

    // RVA: 0x1B854F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UserKeyName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((ScenarioLanguage)o).UserKeyName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index UserKeyName on a nil value"); }
    }

    // RVA: 0x1B856B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_testKey(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((ScenarioLanguage)o).testKey);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index testKey on a nil value"); }
    }

    // RVA: 0x1B8587C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_data(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioLanguage)o).data = (ScenarioLanguage.LanguageData)ToLua.CheckObject<ScenarioLanguage.LanguageData>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index data on a nil value"); }
    }

    // RVA: 0x1B85A64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_language(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioLanguage)o).language = (TextAsset)ToLua.CheckObject<TextAsset>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index language on a nil value"); }
    }

    // RVA: 0x1B85C4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_UserKeyName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioLanguage)o).UserKeyName = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index UserKeyName on a nil value"); }
    }

    // RVA: 0x1B85DF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_testKey(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioLanguage)o).testKey = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index testKey on a nil value"); }
    }
}
