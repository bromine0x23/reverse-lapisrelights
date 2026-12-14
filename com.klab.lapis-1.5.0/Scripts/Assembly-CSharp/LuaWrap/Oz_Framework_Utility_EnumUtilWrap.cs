// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x25C5618
using System;
using LuaInterface;
using Oz.Framework.Utility;

public class Oz_Framework_Utility_EnumUtilWrap
{
    // RVA: 0x25C54A0
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("EnumUtil");
        L.RegFunction("ToInt", ToInt);
        L.RegFunction("ToString", ToString);
        L.RegFunction("ToEnum", ToEnum);
        L.RegFunction("GetEnumCount", GetEnumCount);
        L.EndStaticLibs();
    }

    // RVA: 0x25C4E74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToInt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            int arg2 = EnumUtil.ToInt(arg0, arg1);
            LuaDLL.lua_pushinteger(L, arg2);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C5010
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
            string arg2 = EnumUtil.ToString(arg0, arg1);
            LuaDLL.lua_pushstring(L, arg2);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C51AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToEnum(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            object arg2 = EnumUtil.ToEnum(arg0, arg1);
            ToLua.Push(L, arg2);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C5324
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEnumCount(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            int arg1 = EnumUtil.GetEnumCount(arg0);
            LuaDLL.lua_pushinteger(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
