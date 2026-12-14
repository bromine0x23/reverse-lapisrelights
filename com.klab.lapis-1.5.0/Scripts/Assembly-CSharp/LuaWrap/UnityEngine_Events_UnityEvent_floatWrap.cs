// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24B51D8
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;

public class UnityEngine_Events_UnityEvent_floatWrap
{
    // RVA: 0x24B5004
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UnityEvent<float>), typeof(UnityEventBase), "UnityEvent_float");
        L.RegFunction("AddListener", AddListener);
        L.RegFunction("RemoveListener", RemoveListener);
        L.RegFunction("Invoke", Invoke);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x24B4A58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent<float> obj = (UnityEvent<float>)ToLua.CheckObject<UnityEvent<float>>(L, 1);
            UnityAction<float> arg0 = (UnityAction<float>)ToLua.CheckDelegate<UnityAction<float>>(L, 2);
            obj.AddListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B4C40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent<float> obj = (UnityEvent<float>)ToLua.CheckObject<UnityEvent<float>>(L, 1);
            UnityAction<float> arg0 = (UnityAction<float>)ToLua.CheckDelegate<UnityAction<float>>(L, 2);
            obj.RemoveListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B4E28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Invoke(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent<float> obj = (UnityEvent<float>)ToLua.CheckObject<UnityEvent<float>>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            obj.Invoke(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
