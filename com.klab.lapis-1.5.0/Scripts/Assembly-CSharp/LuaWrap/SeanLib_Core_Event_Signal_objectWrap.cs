// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x17CA350
using System;
using LuaInterface;
using SeanLib.Core.Event;

public class SeanLib_Core_Event_Signal_objectWrap
{
    // RVA: 0x17CA0BC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Signal<object>), null, "Signal_object");
        L.RegFunction("AddEventListener", AddEventListener);
        L.RegFunction("RemoveEventListener", RemoveEventListener);
        L.RegFunction("Clear", Clear);
        L.RegFunction("Dispatch", Dispatch);
        L.RegFunction("DebugString", DebugString);
        L.RegFunction("New", _CreateSeanLib_Core_Event_Signal_object);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x17C9614
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSeanLib_Core_Event_Signal_object(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: SeanLib.Core.Event.Signal<object>.New");
            ToLua.PushObject(L, new Signal<object>());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17C97D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddEventListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Signal<object> obj = (Signal<object>)ToLua.CheckObject<Signal<object>>(L, 1);
            Action<object> arg0 = (Action<object>)ToLua.CheckDelegate<Action<object>>(L, 2);
            obj.AddEventListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17C99BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveEventListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Signal<object> obj = (Signal<object>)ToLua.CheckObject<Signal<object>>(L, 1);
            Action<object> arg0 = (Action<object>)ToLua.CheckDelegate<Action<object>>(L, 2);
            obj.RemoveEventListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17C9BA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Signal<object> obj = (Signal<object>)ToLua.CheckObject<Signal<object>>(L, 1);
            obj.Clear();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17C9D34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Dispatch(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Signal<object> obj = (Signal<object>)ToLua.CheckObject<Signal<object>>(L, 1);
            object arg0 = ToLua.ToVarObject(L, 2);
            obj.Dispatch(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17C9EF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DebugString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Signal<object> obj = (Signal<object>)ToLua.CheckObject<Signal<object>>(L, 1);
            string ret = obj.DebugString();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
