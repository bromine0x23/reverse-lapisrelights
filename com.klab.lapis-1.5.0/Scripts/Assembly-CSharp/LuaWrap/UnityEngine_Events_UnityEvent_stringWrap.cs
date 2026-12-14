// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24B60C8
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;

public class UnityEngine_Events_UnityEvent_stringWrap
{
    // RVA: 0x24B5EF4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UnityEvent<string>), typeof(UnityEventBase), "UnityEvent_string");
        L.RegFunction("AddListener", AddListener);
        L.RegFunction("RemoveListener", RemoveListener);
        L.RegFunction("Invoke", Invoke);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x24B5968
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent<string> obj = (UnityEvent<string>)ToLua.CheckObject<UnityEvent<string>>(L, 1);
            UnityAction<string> arg0 = (UnityAction<string>)ToLua.CheckDelegate<UnityAction<string>>(L, 2);
            obj.AddListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B5B50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent<string> obj = (UnityEvent<string>)ToLua.CheckObject<UnityEvent<string>>(L, 1);
            UnityAction<string> arg0 = (UnityAction<string>)ToLua.CheckDelegate<UnityAction<string>>(L, 2);
            obj.RemoveListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B5D38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Invoke(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent<string> obj = (UnityEvent<string>)ToLua.CheckObject<UnityEvent<string>>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            obj.Invoke(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
