// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x17C960C
using System;
using LuaInterface;
using SeanLib.Core.Event;

public class SeanLib_Core_Event_Signal_boolWrap
{
    // RVA: 0x17C9378
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Signal<bool>), null, "Signal_bool");
        L.RegFunction("AddEventListener", AddEventListener);
        L.RegFunction("RemoveEventListener", RemoveEventListener);
        L.RegFunction("Clear", Clear);
        L.RegFunction("Dispatch", Dispatch);
        L.RegFunction("DebugString", DebugString);
        L.RegFunction("New", _CreateSeanLib_Core_Event_Signal_bool);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x17C88B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSeanLib_Core_Event_Signal_bool(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: SeanLib.Core.Event.Signal<bool>.New");
            ToLua.PushObject(L, new Signal<bool>());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17C8A70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddEventListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Signal<bool> obj = (Signal<bool>)ToLua.CheckObject<Signal<bool>>(L, 1);
            Action<bool> arg0 = (Action<bool>)ToLua.CheckDelegate<Action<bool>>(L, 2);
            obj.AddEventListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17C8C58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveEventListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Signal<bool> obj = (Signal<bool>)ToLua.CheckObject<Signal<bool>>(L, 1);
            Action<bool> arg0 = (Action<bool>)ToLua.CheckDelegate<Action<bool>>(L, 2);
            obj.RemoveEventListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17C8E40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Signal<bool> obj = (Signal<bool>)ToLua.CheckObject<Signal<bool>>(L, 1);
            obj.Clear();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17C8FD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Dispatch(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Signal<bool> obj = (Signal<bool>)ToLua.CheckObject<Signal<bool>>(L, 1);
            bool arg0 = LuaDLL.luaL_checkboolean(L, 2);
            obj.Dispatch(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17C91AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DebugString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Signal<bool> obj = (Signal<bool>)ToLua.CheckObject<Signal<bool>>(L, 1);
            string ret = obj.DebugString();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
