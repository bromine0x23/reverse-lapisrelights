// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24B2A2C
using System;
using System.Reflection;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;

public class UnityEngine_Events_UnityEventBaseWrap
{
    // RVA: 0x24B2760
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UnityEventBase), typeof(object), null);
        L.RegFunction("GetPersistentEventCount", GetPersistentEventCount);
        L.RegFunction("GetPersistentTarget", GetPersistentTarget);
        L.RegFunction("GetPersistentMethodName", GetPersistentMethodName);
        L.RegFunction("SetPersistentListenerState", SetPersistentListenerState);
        L.RegFunction("RemoveAllListeners", RemoveAllListeners);
        L.RegFunction("ToString", ToString);
        L.RegFunction("GetValidMethodInfo", GetValidMethodInfo);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x24B1A40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPersistentEventCount(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UnityEventBase obj = (UnityEventBase)ToLua.CheckObject<UnityEventBase>(L, 1);
            int ret = obj.GetPersistentEventCount();
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B1C04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPersistentTarget(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEventBase obj = (UnityEventBase)ToLua.CheckObject<UnityEventBase>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            UnityEngine.Object ret = obj.GetPersistentTarget(arg0);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B1DF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPersistentMethodName(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEventBase obj = (UnityEventBase)ToLua.CheckObject<UnityEventBase>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            string ret = obj.GetPersistentMethodName(arg0);
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B1FDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetPersistentListenerState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            UnityEventBase obj = (UnityEventBase)ToLua.CheckObject<UnityEventBase>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            UnityEventCallState arg1 = (UnityEventCallState)ToLua.CheckObject(L, 3, typeof(UnityEventCallState));
            obj.SetPersistentListenerState(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B224C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAllListeners(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UnityEventBase obj = (UnityEventBase)ToLua.CheckObject<UnityEventBase>(L, 1);
            obj.RemoveAllListeners();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B23D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UnityEventBase obj = (UnityEventBase)ToLua.CheckObject<UnityEventBase>(L, 1);
            string ret = obj.ToString();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B25C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetValidMethodInfo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            object arg0 = ToLua.ToVarObject(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            Type[] arg2 = (Type[])ToLua.CheckObjectArray<Type>(L, 3);
            MethodInfo ret = UnityEventBase.GetValidMethodInfo(arg0, arg1, arg2);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
