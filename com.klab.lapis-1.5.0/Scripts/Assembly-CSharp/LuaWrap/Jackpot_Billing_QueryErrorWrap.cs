// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x16C8C20
using System;
using System.Collections.Generic;
using Jackpot.Billing;
using LuaInterface;

public class Jackpot_Billing_QueryErrorWrap
{
    // RVA: 0x16C87B8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(QueryError), typeof(object), null);
        L.RegFunction("FailedOnQueryRequest", FailedOnQueryRequest);
        L.RegFunction("MaintenanceAppServer", MaintenanceAppServer);
        L.RegFunction("StillPurchasing", StillPurchasing);
        L.RegFunction("FailedOnPlatformRequest", FailedOnPlatformRequest);
        L.RegFunction("InvalidOperation", InvalidOperation);
        L.RegFunction("ToString", ToString);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("IsFailedOnQueryRequest", get_IsFailedOnQueryRequest, null);
        L.RegVar("IsMaintenanceAppServer", get_IsMaintenanceAppServer, null);
        L.RegVar("IsStillPurchasing", get_IsStillPurchasing, null);
        L.RegVar("IsFailedOnPlatformRequest", get_IsFailedOnPlatformRequest, null);
        L.RegVar("IsInvalidOperation", get_IsInvalidOperation, null);
        L.RegVar("Message", get_Message, null);
        L.RegVar("FailureProductIdList", get_FailureProductIdList, null);
        L.EndClass();
    }

    // RVA: 0x16C723C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FailedOnQueryRequest(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            QueryError ret = QueryError.FailedOnQueryRequest(arg0);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C7394
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MaintenanceAppServer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            QueryError ret = QueryError.MaintenanceAppServer(arg0);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C74EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StillPurchasing(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            List<string> arg0 = (List<string>)ToLua.CheckObject(L, 1, typeof(List<string>));
            QueryError ret = QueryError.StillPurchasing(arg0);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C76C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FailedOnPlatformRequest(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            QueryError ret = QueryError.FailedOnPlatformRequest(arg0);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C781C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InvalidOperation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            QueryError ret = QueryError.InvalidOperation(arg0);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C7974
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            QueryError obj = (QueryError)ToLua.CheckObject<QueryError>(L, 1);
            string ret = obj.ToString();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C7B64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsFailedOnQueryRequest(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((QueryError)o).IsFailedOnQueryRequest);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsFailedOnQueryRequest on a nil value"); }
    }

    // RVA: 0x16C7D2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsMaintenanceAppServer(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((QueryError)o).IsMaintenanceAppServer);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsMaintenanceAppServer on a nil value"); }
    }

    // RVA: 0x16C7EF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsStillPurchasing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((QueryError)o).IsStillPurchasing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsStillPurchasing on a nil value"); }
    }

    // RVA: 0x16C80BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsFailedOnPlatformRequest(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((QueryError)o).IsFailedOnPlatformRequest);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsFailedOnPlatformRequest on a nil value"); }
    }

    // RVA: 0x16C8284
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsInvalidOperation(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((QueryError)o).IsInvalidOperation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsInvalidOperation on a nil value"); }
    }

    // RVA: 0x16C844C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Message(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((QueryError)o).Message;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Message on a nil value"); }
    }

    // RVA: 0x16C8610
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_FailureProductIdList(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((QueryError)o).FailureProductIdList);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index FailureProductIdList on a nil value"); }
    }
}
