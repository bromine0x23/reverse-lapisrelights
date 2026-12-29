// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24B1A38
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnityEngine_EventSystems_UIBehaviourWrap
{
    // RVA: 0x24B186C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIBehaviour), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("IsActive", IsActive);
        L.RegFunction("IsDestroyed", IsDestroyed);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x24B1274
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsActive(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIBehaviour obj = (UIBehaviour)ToLua.CheckObject<UIBehaviour>(L, 1);
            bool ret = obj.IsActive();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B1464
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsDestroyed(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIBehaviour obj = (UIBehaviour)ToLua.CheckObject<UIBehaviour>(L, 1);
            bool ret = obj.IsDestroyed();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B1628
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

}
