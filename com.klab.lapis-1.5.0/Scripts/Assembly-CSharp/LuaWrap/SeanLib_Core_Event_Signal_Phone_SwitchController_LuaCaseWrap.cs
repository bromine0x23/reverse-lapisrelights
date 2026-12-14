// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x17C88A8
using System;
using LuaInterface;
using SeanLib.Core.Event;

public class SeanLib_Core_Event_Signal_Phone_SwitchController_LuaCaseWrap
{
    // RVA: 0x17C8614
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Signal<Phone_SwitchController.LuaCase>), null, "Signal_Phone_SwitchController_LuaCase");
        L.RegFunction("AddEventListener", AddEventListener);
        L.RegFunction("RemoveEventListener", RemoveEventListener);
        L.RegFunction("Clear", Clear);
        L.RegFunction("Dispatch", Dispatch);
        L.RegFunction("DebugString", DebugString);
        L.RegFunction("New", _CreateSeanLib_Core_Event_Signal_Phone_SwitchController_LuaCase);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x17C7B24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSeanLib_Core_Event_Signal_Phone_SwitchController_LuaCase(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: SeanLib.Core.Event.Signal<Phone_SwitchController.LuaCase>.New");
            ToLua.PushObject(L, new Signal<Phone_SwitchController.LuaCase>());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17C7CE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddEventListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Signal<Phone_SwitchController.LuaCase> obj = (Signal<Phone_SwitchController.LuaCase>)ToLua.CheckObject<Signal<Phone_SwitchController.LuaCase>>(L, 1);
            Action<Phone_SwitchController.LuaCase> arg0 = (Action<Phone_SwitchController.LuaCase>)ToLua.CheckDelegate<Action<Phone_SwitchController.LuaCase>>(L, 2);
            obj.AddEventListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17C7ECC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveEventListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Signal<Phone_SwitchController.LuaCase> obj = (Signal<Phone_SwitchController.LuaCase>)ToLua.CheckObject<Signal<Phone_SwitchController.LuaCase>>(L, 1);
            Action<Phone_SwitchController.LuaCase> arg0 = (Action<Phone_SwitchController.LuaCase>)ToLua.CheckDelegate<Action<Phone_SwitchController.LuaCase>>(L, 2);
            obj.RemoveEventListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17C80B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Signal<Phone_SwitchController.LuaCase> obj = (Signal<Phone_SwitchController.LuaCase>)ToLua.CheckObject<Signal<Phone_SwitchController.LuaCase>>(L, 1);
            obj.Clear();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17C8244
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Dispatch(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Signal<Phone_SwitchController.LuaCase> obj = (Signal<Phone_SwitchController.LuaCase>)ToLua.CheckObject<Signal<Phone_SwitchController.LuaCase>>(L, 1);
            Phone_SwitchController.LuaCase arg0 = (Phone_SwitchController.LuaCase)ToLua.CheckObject<Phone_SwitchController.LuaCase>(L, 2);
            obj.Dispatch(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17C8448
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DebugString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Signal<Phone_SwitchController.LuaCase> obj = (Signal<Phone_SwitchController.LuaCase>)ToLua.CheckObject<Signal<Phone_SwitchController.LuaCase>>(L, 1);
            string ret = obj.DebugString();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
