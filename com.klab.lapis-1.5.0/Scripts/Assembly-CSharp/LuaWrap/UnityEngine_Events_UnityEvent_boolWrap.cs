// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24B4A50
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;

public class UnityEngine_Events_UnityEvent_boolWrap
{
    // RVA: 0x24B487C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UnityEvent<bool>), typeof(UnityEventBase), "UnityEvent_bool");
        L.RegFunction("AddListener", AddListener);
        L.RegFunction("RemoveListener", RemoveListener);
        L.RegFunction("Invoke", Invoke);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x24B42D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent<bool> obj = (UnityEvent<bool>)ToLua.CheckObject<UnityEvent<bool>>(L, 1);
            UnityAction<bool> arg0 = (UnityAction<bool>)ToLua.CheckDelegate<UnityAction<bool>>(L, 2);
            obj.AddListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B44B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent<bool> obj = (UnityEvent<bool>)ToLua.CheckObject<UnityEvent<bool>>(L, 1);
            UnityAction<bool> arg0 = (UnityAction<bool>)ToLua.CheckDelegate<UnityAction<bool>>(L, 2);
            obj.RemoveListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B46A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Invoke(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent<bool> obj = (UnityEvent<bool>)ToLua.CheckObject<UnityEvent<bool>>(L, 1);
            bool arg0 = LuaDLL.luaL_checkboolean(L, 2);
            obj.Invoke(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
