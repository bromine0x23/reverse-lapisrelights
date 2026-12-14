// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24B3B68
using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;

public class UnityEngine_Events_UnityEvent_System_Collections_Generic_List_int_boolWrap
{
    // RVA: 0x24B3994
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UnityEvent<List<int>, bool>), typeof(UnityEventBase), "UnityEvent_System_Collections_Generic_List_int_bool");
        L.RegFunction("AddListener", AddListener);
        L.RegFunction("RemoveListener", RemoveListener);
        L.RegFunction("Invoke", Invoke);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x24B3348
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent<List<int>, bool> obj = (UnityEvent<List<int>, bool>)ToLua.CheckObject<UnityEvent<List<int>, bool>>(L, 1);
            UnityAction<List<int>, bool> arg0 = (UnityAction<List<int>, bool>)ToLua.CheckDelegate<UnityAction<List<int>, bool>>(L, 2);
            obj.AddListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B3530
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent<List<int>, bool> obj = (UnityEvent<List<int>, bool>)ToLua.CheckObject<UnityEvent<List<int>, bool>>(L, 1);
            UnityAction<List<int>, bool> arg0 = (UnityAction<List<int>, bool>)ToLua.CheckDelegate<UnityAction<List<int>, bool>>(L, 2);
            obj.RemoveListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B3718
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Invoke(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            UnityEvent<List<int>, bool> obj = (UnityEvent<List<int>, bool>)ToLua.CheckObject<UnityEvent<List<int>, bool>>(L, 1);
            List<int> arg0 = (List<int>)ToLua.CheckObject(L, 2, typeof(List<int>));
            bool arg1 = LuaDLL.luaL_checkboolean(L, 3);
            obj.Invoke(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
