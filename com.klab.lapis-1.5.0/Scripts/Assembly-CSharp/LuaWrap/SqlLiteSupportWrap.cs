// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1D766F8
using System;
using System.Collections.Generic;
using LuaInterface;

public class SqlLiteSupportWrap
{
    // RVA: 0x1D7635C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SqlLiteSupport), typeof(object), null);
        L.RegFunction("OpenDB", OpenDB);
        L.RegFunction("LazyCacheData", LazyCacheData);
        L.RegFunction("GetCacheData", GetCacheData);
        L.RegFunction("ExecuteQueryOne", ExecuteQueryOne);
        L.RegFunction("ExecuteQuery", ExecuteQuery);
        L.RegFunction("CloseAll", CloseAll);
        L.RegFunction("New", _CreateSqlLiteSupport);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("MasterTableName", get_MasterTableName, set_MasterTableName);
        L.RegVar("MasterTableLangName", get_MasterTableLangName, set_MasterTableLangName);
        L.EndClass();
    }

    // RVA: 0x1D75284
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSqlLiteSupport(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: SqlLiteSupport.New");
            ToLua.PushObject(L, new SqlLiteSupport());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D7543C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OpenDB(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            bool arg2 = LuaDLL.luaL_checkboolean(L, 3);
            SqlLiteSupport.OpenDB(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D75600
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LazyCacheData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            Action arg2 = (Action)ToLua.CheckDelegate<Action>(L, 3);
            SqlLiteSupport.LazyCacheData(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D757CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetCacheData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            List<string> o = SqlLiteSupport.GetCacheData(arg0);
            ToLua.PushSealed(L, o);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D75950
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ExecuteQueryOne(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            LuaDLL.lua_pushstring(L, SqlLiteSupport.ExecuteQueryOne(arg0, arg1));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D75B10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ExecuteQuery(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            List<string> o = SqlLiteSupport.ExecuteQuery(arg0, arg1);
            ToLua.PushSealed(L, o);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D75CB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CloseAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            SqlLiteSupport.CloseAll();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D75DFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MasterTableName(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, SqlLiteSupport.MasterTableName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D75F54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MasterTableLangName(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, SqlLiteSupport.MasterTableLangName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D760AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_MasterTableName(IntPtr L)
    {
        try
        {
            SqlLiteSupport.MasterTableName = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D76204
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_MasterTableLangName(IntPtr L)
    {
        try
        {
            SqlLiteSupport.MasterTableLangName = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
