// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x2405B9C
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_ResourcesWrap
{
    // RVA: 0x2405964
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("Resources");
        L.RegFunction("FindObjectsOfTypeAll", FindObjectsOfTypeAll);
        L.RegFunction("Load", Load);
        L.RegFunction("LoadAsync", LoadAsync);
        L.RegFunction("LoadAll", LoadAll);
        L.RegFunction("GetBuiltinResource", GetBuiltinResource);
        L.RegFunction("UnloadAsset", UnloadAsset);
        L.RegFunction("UnloadUnusedAssets", UnloadUnusedAssets);
        L.EndStaticLibs();
    }

    // RVA: 0x2404D00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindObjectsOfTypeAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Type arg0 = ToLua.CheckMonoType(L, 1);
            UnityEngine.Object[] ret = Resources.FindObjectsOfTypeAll(arg0);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2404E58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Load(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                string arg0 = ToLua.CheckString(L, 1);
                Type arg1 = ToLua.CheckMonoType(L, 2);
                UnityEngine.Object ret = Resources.Load(arg0, arg1);
                ToLua.Push(L, ret);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 1)
            {
                string arg0 = ToLua.CheckString(L, 1);
                UnityEngine.Object ret = Resources.Load(arg0);
                ToLua.Push(L, ret);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Resources.Load");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x240509C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadAsync(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                string arg0 = ToLua.CheckString(L, 1);
                Type arg1 = ToLua.CheckMonoType(L, 2);
                ResourceRequest ret = Resources.LoadAsync(arg0, arg1);
                ToLua.PushObject(L, ret);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 1)
            {
                string arg0 = ToLua.CheckString(L, 1);
                ResourceRequest ret = Resources.LoadAsync(arg0);
                ToLua.PushObject(L, ret);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Resources.LoadAsync");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24052E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadAll(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                string arg0 = ToLua.CheckString(L, 1);
                Type arg1 = ToLua.CheckMonoType(L, 2);
                UnityEngine.Object[] ret = Resources.LoadAll(arg0, arg1);
                ToLua.Push(L, ret);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 1)
            {
                string arg0 = ToLua.CheckString(L, 1);
                UnityEngine.Object[] ret = Resources.LoadAll(arg0);
                ToLua.Push(L, ret);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Resources.LoadAll");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2405524
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetBuiltinResource(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Type arg0 = ToLua.CheckMonoType(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            UnityEngine.Object ret = Resources.GetBuiltinResource(arg0, arg1);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x240569C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnloadAsset(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UnityEngine.Object arg0 = (UnityEngine.Object)ToLua.CheckObject<UnityEngine.Object>(L, 1);
            Resources.UnloadAsset(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2405820
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnloadUnusedAssets(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            AsyncOperation ret = Resources.UnloadUnusedAssets();
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
