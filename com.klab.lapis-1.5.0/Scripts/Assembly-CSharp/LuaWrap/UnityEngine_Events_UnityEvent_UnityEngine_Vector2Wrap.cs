// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24B42C8
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine;
using UnityEngine.Events;

public class UnityEngine_Events_UnityEvent_UnityEngine_Vector2Wrap
{
    // RVA: 0x24B40F4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UnityEvent<Vector2>), typeof(UnityEventBase), "UnityEvent_UnityEngine_Vector2");
        L.RegFunction("AddListener", AddListener);
        L.RegFunction("RemoveListener", RemoveListener);
        L.RegFunction("Invoke", Invoke);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x24B3B70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent<Vector2> obj = (UnityEvent<Vector2>)ToLua.CheckObject<UnityEvent<Vector2>>(L, 1);
            UnityAction<Vector2> arg0 = (UnityAction<Vector2>)ToLua.CheckDelegate<UnityAction<Vector2>>(L, 2);
            obj.AddListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B3D58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent<Vector2> obj = (UnityEvent<Vector2>)ToLua.CheckObject<UnityEvent<Vector2>>(L, 1);
            UnityAction<Vector2> arg0 = (UnityAction<Vector2>)ToLua.CheckDelegate<UnityAction<Vector2>>(L, 2);
            obj.RemoveListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B3F40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Invoke(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent<Vector2> obj = (UnityEvent<Vector2>)ToLua.CheckObject<UnityEvent<Vector2>>(L, 1);
            Vector2 arg0 = ToLua.ToVector2(L, 2);
            obj.Invoke(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
