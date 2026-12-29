// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x25C2CC8
using System;
using LuaInterface;
using Oz.Framework.TimerModule;

public class Oz_Framework_TimerModule_TimerManagerWrap
{
    // RVA: 0x25C2B18
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(TimerManager), null, null);
        L.RegFunction("AddTimer", AddTimer);
        L.RegFunction("RemoveTimer", RemoveTimer);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x25C2438
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddTimer(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
                float arg1 = (float)LuaDLL.luaL_checknumber(L, 2);
                LuaFunction arg2 = ToLua.CheckLuaFunction(L, 3);
                LuaTable arg3 = ToLua.CheckLuaTable(L, 4);
                int ret = TimerManager.AddTimer(arg0, arg1, arg2, arg3);
                LuaDLL.lua_pushinteger(L, ret);
                return 1;
            }
            else if (count == 5)
            {
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
                float arg1 = (float)LuaDLL.luaL_checknumber(L, 2);
                LuaFunction arg2 = ToLua.CheckLuaFunction(L, 3);
                LuaTable arg3 = ToLua.CheckLuaTable(L, 4);
                int arg4 = (int)LuaDLL.luaL_checknumber(L, 5);
                int ret = TimerManager.AddTimer(arg0, arg1, arg2, arg3, arg4);
                LuaDLL.lua_pushinteger(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Framework.TimerModule.TimerManager.AddTimer");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C276C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveTimer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
            TimerManager.RemoveTimer(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C28D4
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
