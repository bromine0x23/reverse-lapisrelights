// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x20A01C0
using System;
using System.Collections.Generic;
using LuaInterface;
using Oz.GameFramework.Runtime;

public class Oz_GameFramework_Runtime_AppConstWrap
{
    // RVA: 0x209FB58
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AppConst), typeof(UnityEngine.ScriptableObject), null);
        L.RegFunction("New", _CreateOz_GameFramework_Runtime_AppConst);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("APP_CONST_PATH", get_APP_CONST_PATH, null);
        L.RegVar("rgbKey", get_rgbKey, null);
        L.RegVar("rgbIV", get_rgbIV, null);
        L.RegVar("CompressLuaData", get_CompressLuaData, set_CompressLuaData);
        L.RegVar("Language", get_Language, set_Language);
        L.RegVar("Platform", get_Platform, set_Platform);
        L.RegVar("BootInfoUri", get_BootInfoUri, set_BootInfoUri);
        L.RegVar("LRUEnable", get_LRUEnable, set_LRUEnable);
        L.RegVar("AssetBundleMode", get_AssetBundleMode, set_AssetBundleMode);
        L.RegVar("SDKMode", get_SDKMode, set_SDKMode);
        L.RegVar("ExtractMode", get_ExtractMode, set_ExtractMode);
        L.RegVar("CdnDomains", get_CdnDomains, set_CdnDomains);
        L.RegVar("ServerListURLs", get_ServerListURLs, set_ServerListURLs);
        L.EndClass();
    }

    // RVA: 0x209DA64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_GameFramework_Runtime_AppConst(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.GameFramework.Runtime.AppConst.New");
            AppConst ret = new AppConst();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209DC1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var left = (UnityEngine.Object)ToLua.ToObject(L, 1);
            var right = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, left == right);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209DE60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_APP_CONST_PATH(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, AppConst.APP_CONST_PATH);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209DF8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rgbKey(IntPtr L)
    {
        try
        {
            ToLua.Push(L, AppConst.rgbKey);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209E0BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rgbIV(IntPtr L)
    {
        try
        {
            ToLua.Push(L, AppConst.rgbIV);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209E1EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CompressLuaData(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, AppConst.CompressLuaData);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209E31C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Language(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, AppConst.Language);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209E44C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Platform(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, AppConst.Platform);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209E57C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_BootInfoUri(IntPtr L)
    {
        try
        {
            ToLua.PushSealed(L, AppConst.BootInfoUri);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209E6B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LRUEnable(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, AppConst.LRUEnable);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209E7E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AssetBundleMode(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, AppConst.AssetBundleMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209E914
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SDKMode(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, AppConst.SDKMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209EA44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ExtractMode(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, AppConst.ExtractMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209EB74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CdnDomains(IntPtr L)
    {
        try
        {
            ToLua.PushSealed(L, AppConst.CdnDomains);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209ECAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ServerListURLs(IntPtr L)
    {
        try
        {
            ToLua.PushSealed(L, AppConst.ServerListURLs);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209EDE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_CompressLuaData(IntPtr L)
    {
        try
        {
            AppConst.CompressLuaData = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209EF18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Language(IntPtr L)
    {
        try
        {
            AppConst.Language = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209F048
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Platform(IntPtr L)
    {
        try
        {
            AppConst.Platform = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209F178
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_BootInfoUri(IntPtr L)
    {
        try
        {
            AppConst.BootInfoUri = (List<string>)ToLua.CheckObject(L, 2, typeof(List<string>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209F328
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_LRUEnable(IntPtr L)
    {
        try
        {
            AppConst.LRUEnable = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209F45C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_AssetBundleMode(IntPtr L)
    {
        try
        {
            AppConst.AssetBundleMode = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209F590
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_SDKMode(IntPtr L)
    {
        try
        {
            AppConst.SDKMode = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209F6C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ExtractMode(IntPtr L)
    {
        try
        {
            AppConst.ExtractMode = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209F7F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_CdnDomains(IntPtr L)
    {
        try
        {
            AppConst.CdnDomains = (List<string>)ToLua.CheckObject(L, 2, typeof(List<string>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209F9A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ServerListURLs(IntPtr L)
    {
        try
        {
            AppConst.ServerListURLs = (List<string>)ToLua.CheckObject(L, 2, typeof(List<string>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
