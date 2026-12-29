// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x27C2ADC
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_PlayerPrefsWrap
{
    // RVA: 0x27C2710
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(PlayerPrefs), typeof(object), null);
        L.RegFunction("New", _CreateUnityEngine_PlayerPrefs);
        L.RegFunction("SetInt", SetInt);
        L.RegFunction("GetInt", GetInt);
        L.RegFunction("SetFloat", SetFloat);
        L.RegFunction("GetFloat", GetFloat);
        L.RegFunction("SetString", SetString);
        L.RegFunction("GetString", GetString);
        L.RegFunction("HasKey", HasKey);
        L.RegFunction("DeleteKey", DeleteKey);
        L.RegFunction("DeleteAll", DeleteAll);
        L.RegFunction("Save", Save);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x27C1450
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_PlayerPrefs(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.PlayerPrefs.New");
            ToLua.PushObject(L, new PlayerPrefs());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C1608
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetInt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
            PlayerPrefs.SetInt(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C1790
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetInt(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                string arg0 = ToLua.CheckString(L, 1);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
                int ret = PlayerPrefs.GetInt(arg0, arg1);
                LuaDLL.lua_pushinteger(L, ret);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 1)
            {
                string arg0 = ToLua.CheckString(L, 1);
                int ret = PlayerPrefs.GetInt(arg0);
                LuaDLL.lua_pushinteger(L, ret);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.PlayerPrefs.GetInt");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C1A0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetFloat(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 2);
            PlayerPrefs.SetFloat(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C1B94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetFloat(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                string arg0 = ToLua.CheckString(L, 1);
                float arg1 = (float)LuaDLL.luaL_checknumber(L, 2);
                float ret = PlayerPrefs.GetFloat(arg0, arg1);
                LuaDLL.lua_pushnumber(L, ret);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 1)
            {
                string arg0 = ToLua.CheckString(L, 1);
                float ret = PlayerPrefs.GetFloat(arg0);
                LuaDLL.lua_pushnumber(L, ret);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.PlayerPrefs.GetFloat");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C1E1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            PlayerPrefs.SetString(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C1F80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetString(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                string arg0 = ToLua.CheckString(L, 1);
                string arg1 = ToLua.CheckString(L, 2);
                string ret = PlayerPrefs.GetString(arg0, arg1);
                LuaDLL.lua_pushstring(L, ret);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 1)
            {
                string arg0 = ToLua.CheckString(L, 1);
                string ret = PlayerPrefs.GetString(arg0);
                LuaDLL.lua_pushstring(L, ret);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.PlayerPrefs.GetString");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C21FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int HasKey(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            bool ret = PlayerPrefs.HasKey(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C2378
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DeleteKey(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            PlayerPrefs.DeleteKey(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C24B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DeleteAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            PlayerPrefs.DeleteAll();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C25E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Save(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            PlayerPrefs.Save();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
