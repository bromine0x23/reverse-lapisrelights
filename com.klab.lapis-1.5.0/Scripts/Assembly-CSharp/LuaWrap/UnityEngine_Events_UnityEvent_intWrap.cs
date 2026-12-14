// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24B5960
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;

public class UnityEngine_Events_UnityEvent_intWrap
{
    // RVA: 0x24B578C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UnityEvent<int>), typeof(UnityEventBase), "UnityEvent_int");
        L.RegFunction("AddListener", AddListener);
        L.RegFunction("RemoveListener", RemoveListener);
        L.RegFunction("Invoke", Invoke);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x24B51E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent<int> obj = (UnityEvent<int>)ToLua.CheckObject<UnityEvent<int>>(L, 1);
            UnityAction<int> arg0 = (UnityAction<int>)ToLua.CheckDelegate<UnityAction<int>>(L, 2);
            obj.AddListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B53C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent<int> obj = (UnityEvent<int>)ToLua.CheckObject<UnityEvent<int>>(L, 1);
            UnityAction<int> arg0 = (UnityAction<int>)ToLua.CheckDelegate<UnityAction<int>>(L, 2);
            obj.RemoveListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B55B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Invoke(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent<int> obj = (UnityEvent<int>)ToLua.CheckObject<UnityEvent<int>>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.Invoke(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
