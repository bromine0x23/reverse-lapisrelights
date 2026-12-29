using System;
using LuaInterface;
using UnityEngine;
using Kc.Config;

public class Kc_Config_KcAppSettingWrap
{
    // RVA: 0x132BC10
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(KcAppSetting), typeof(ScriptableObject), null);
        L.RegFunction("GetCurrentLang", GetCurrentLang);
        L.RegFunction("GetSqlClientKey", GetSqlClientKey);
        L.RegFunction("New", _CreateKc_Config_KcAppSetting);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("KC_APP_CONST_PATH", get_KC_APP_CONST_PATH, null);
        L.RegVar("ApiEndPoint", get_ApiEndPoint, set_ApiEndPoint);
        L.RegVar("ApiEndPointHttpOneSlug", get_ApiEndPointHttpOneSlug, set_ApiEndPointHttpOneSlug);
        L.RegVar("ApiPort", get_ApiPort, set_ApiPort);
        L.RegVar("KlabIdEndpointUrl", get_KlabIdEndpointUrl, set_KlabIdEndpointUrl);
        L.RegVar("KlabIdClientId", get_KlabIdClientId, set_KlabIdClientId);
        L.RegVar("KLabIdUrlScheme", get_KLabIdUrlScheme, set_KLabIdUrlScheme);
        L.RegVar("StartUpKey", get_StartUpKey, set_StartUpKey);
        L.RegVar("RsaPublicKey", get_RsaPublicKey, set_RsaPublicKey);
        L.RegVar("SessionKey", get_SessionKey, set_SessionKey);
        L.RegVar("EnablePlatformGameService", get_EnablePlatformGameService, set_EnablePlatformGameService);
        L.RegVar("EnableSqlLiteEncrypt", get_EnableSqlLiteEncrypt, set_EnableSqlLiteEncrypt);
        L.RegVar("EnableProtocolEncrypt", get_EnableProtocolEncrypt, set_EnableProtocolEncrypt);
        L.RegVar("SqliteKey1", get_SqliteKey1, set_SqliteKey1);
        L.RegVar("SqliteKey2", get_SqliteKey2, set_SqliteKey2);
        L.RegVar("SqliteKey3", get_SqliteKey3, set_SqliteKey3);
        L.RegVar("CurrentLang", get_CurrentLang, set_CurrentLang);
        L.RegVar("CDNURL", get_CDNURL, null);
        L.RegVar("AndroidCdnURL", null, set_AndroidCdnURL);
        L.RegVar("IosCdnURL", null, set_IosCdnURL);
        L.RegVar("EditorCdnURL", null, set_EditorCdnURL);
        L.RegVar("UseSecrityAsset", get_UseSecrityAsset, set_UseSecrityAsset);
        L.RegVar("UseUrlCompress", get_UseUrlCompress, set_UseUrlCompress);
        L.RegVar("LuaEncrypt", get_LuaEncrypt, set_LuaEncrypt);
        L.RegVar("GoogleStoreUrl", get_GoogleStoreUrl, null);
        L.RegVar("IosStoreUrl", get_IosStoreUrl, null);
        L.RegVar("EnabledDebugMenu", get_EnabledDebugMenu, set_EnabledDebugMenu);
        L.RegVar("L10nCode", get_L10nCode, set_L10nCode);
        L.RegVar("DevelopBuild", get_DevelopBuild, set_DevelopBuild);
        L.RegVar("L10nPath", get_L10nPath, set_L10nPath);
        L.RegVar("AssetBundleOutputPath", get_AssetBundleOutputPath, set_AssetBundleOutputPath);
        L.RegVar("NoticeEndPoint", get_NoticeEndPoint, null);
        L.RegVar("HttpOneEndPoint", get_HttpOneEndPoint, null);
        L.RegVar("MaintainUrl", get_MaintainUrl, null);
        L.RegVar("UpdateURL", get_UpdateURL, null);
        L.RegVar("IsAutoGPGSSignIn", get_IsAutoGPGSSignIn, set_IsAutoGPGSSignIn);
        L.EndClass();
    }

    // RVA: 0x13261FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateKc_Config_KcAppSetting(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Kc.Config.KcAppSetting.New");
            ToLua.Push(L, new KcAppSetting());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13263B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetCurrentLang(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            ToLua.Push(L, KcAppSetting.GetCurrentLang());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132652C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetSqlClientKey(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                LuaDLL.lua_pushstring(L, KcAppSetting.GetSqlClientKey(LuaDLL.luaL_checkboolean(L, 1)));
                return 1;
            }
            if (count == 0)
            {
                LuaDLL.lua_pushstring(L, KcAppSetting.GetSqlClientKey());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Kc.Config.KcAppSetting.GetSqlClientKey");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1326778
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushboolean(L, (UnityEngine.Object)ToLua.ToObject(L, 1) == (UnityEngine.Object)ToLua.ToObject(L, 2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13269BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_KC_APP_CONST_PATH(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, KcAppSetting.KC_APP_CONST_PATH);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1326AE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ApiEndPoint(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, KcAppSetting.ApiEndPoint);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1326C40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ApiEndPointHttpOneSlug(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, KcAppSetting.ApiEndPointHttpOneSlug);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1326D98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ApiPort(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, KcAppSetting.ApiPort);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1326EF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_KlabIdEndpointUrl(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, KcAppSetting.KlabIdEndpointUrl);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1327048
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_KlabIdClientId(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, KcAppSetting.KlabIdClientId);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13271A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_KLabIdUrlScheme(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, KcAppSetting.KLabIdUrlScheme);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13272F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_StartUpKey(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KcAppSetting.StartUpKey);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1327450
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RsaPublicKey(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, KcAppSetting.RsaPublicKey);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13275A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SessionKey(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KcAppSetting.SessionKey);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1327700
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EnablePlatformGameService(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, KcAppSetting.EnablePlatformGameService);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132785C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EnableSqlLiteEncrypt(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, KcAppSetting.EnableSqlLiteEncrypt);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13279B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EnableProtocolEncrypt(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, KcAppSetting.EnableProtocolEncrypt);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1327B14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SqliteKey1(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, KcAppSetting.SqliteKey1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1327C6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SqliteKey2(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, KcAppSetting.SqliteKey2);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1327DC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SqliteKey3(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, KcAppSetting.SqliteKey3);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1327F1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CurrentLang(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, KcAppSetting.CurrentLang);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1328070
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CDNURL(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, KcAppSetting.CDNURL);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13281C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UseSecrityAsset(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, KcAppSetting.UseSecrityAsset);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1328318
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UseUrlCompress(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, KcAppSetting.UseUrlCompress);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132846C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LuaEncrypt(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, KcAppSetting.LuaEncrypt);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13285C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_GoogleStoreUrl(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, KcAppSetting.GoogleStoreUrl);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1328714
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IosStoreUrl(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, KcAppSetting.IosStoreUrl);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1328868
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EnabledDebugMenu(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, KcAppSetting.EnabledDebugMenu);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13289BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_L10nCode(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, KcAppSetting.L10nCode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1328B10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DevelopBuild(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, KcAppSetting.DevelopBuild);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1328C64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_L10nPath(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, KcAppSetting.L10nPath);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1328DB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AssetBundleOutputPath(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, KcAppSetting.AssetBundleOutputPath);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1328F0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_NoticeEndPoint(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, KcAppSetting.NoticeEndPoint);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13290A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_HttpOneEndPoint(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, KcAppSetting.HttpOneEndPoint);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13291F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MaintainUrl(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, KcAppSetting.MaintainUrl);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1329348
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UpdateURL(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, KcAppSetting.UpdateURL);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132949C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsAutoGPGSSignIn(IntPtr L)
    {
        try
        {
            ToLua.PusNullable<bool>(L, KcAppSetting.IsAutoGPGSSignIn);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13295F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ApiEndPoint(IntPtr L)
    {
        try
        {
            KcAppSetting.ApiEndPoint = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1329750
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ApiEndPointHttpOneSlug(IntPtr L)
    {
        try
        {
            KcAppSetting.ApiEndPointHttpOneSlug = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x13298A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ApiPort(IntPtr L)
    {
        try
        {
            KcAppSetting.ApiPort = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1329A10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_KlabIdEndpointUrl(IntPtr L)
    {
        try
        {
            KcAppSetting.KlabIdEndpointUrl = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1329B68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_KlabIdClientId(IntPtr L)
    {
        try
        {
            KcAppSetting.KlabIdClientId = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1329CC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_KLabIdUrlScheme(IntPtr L)
    {
        try
        {
            KcAppSetting.KLabIdUrlScheme = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1329E18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_StartUpKey(IntPtr L)
    {
        try
        {
            KcAppSetting.StartUpKey = ToLua.CheckByteBuffer(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1329F70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_RsaPublicKey(IntPtr L)
    {
        try
        {
            KcAppSetting.RsaPublicKey = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132A0C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_SessionKey(IntPtr L)
    {
        try
        {
            KcAppSetting.SessionKey = ToLua.CheckByteBuffer(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132A220
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_EnablePlatformGameService(IntPtr L)
    {
        try
        {
            KcAppSetting.EnablePlatformGameService = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132A37C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_EnableSqlLiteEncrypt(IntPtr L)
    {
        try
        {
            KcAppSetting.EnableSqlLiteEncrypt = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132A4D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_EnableProtocolEncrypt(IntPtr L)
    {
        try
        {
            KcAppSetting.EnableProtocolEncrypt = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132A634
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_SqliteKey1(IntPtr L)
    {
        try
        {
            KcAppSetting.SqliteKey1 = (uint)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132A7A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_SqliteKey2(IntPtr L)
    {
        try
        {
            KcAppSetting.SqliteKey2 = (uint)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132A91C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_SqliteKey3(IntPtr L)
    {
        try
        {
            KcAppSetting.SqliteKey3 = (uint)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132AA90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_CurrentLang(IntPtr L)
    {
        try
        {
            KcAppSetting.CurrentLang = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132ABE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_AndroidCdnURL(IntPtr L)
    {
        try
        {
            KcAppSetting.AndroidCdnURL = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132AD40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_IosCdnURL(IntPtr L)
    {
        try
        {
            KcAppSetting.IosCdnURL = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132AE98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_EditorCdnURL(IntPtr L)
    {
        try
        {
            KcAppSetting.EditorCdnURL = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132AFF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_UseSecrityAsset(IntPtr L)
    {
        try
        {
            KcAppSetting.UseSecrityAsset = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132B148
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_UseUrlCompress(IntPtr L)
    {
        try
        {
            KcAppSetting.UseUrlCompress = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132B2A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_LuaEncrypt(IntPtr L)
    {
        try
        {
            KcAppSetting.LuaEncrypt = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132B3F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_EnabledDebugMenu(IntPtr L)
    {
        try
        {
            KcAppSetting.EnabledDebugMenu = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132B550
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_L10nCode(IntPtr L)
    {
        try
        {
            KcAppSetting.L10nCode = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132B6A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_DevelopBuild(IntPtr L)
    {
        try
        {
            KcAppSetting.DevelopBuild = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132B800
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_L10nPath(IntPtr L)
    {
        try
        {
            KcAppSetting.L10nPath = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132B958
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_AssetBundleOutputPath(IntPtr L)
    {
        try
        {
            KcAppSetting.AssetBundleOutputPath = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132BAB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_IsAutoGPGSSignIn(IntPtr L)
    {
        try
        {
            KcAppSetting.IsAutoGPGSSignIn = ToLua.CheckNullable<bool>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132CB30
    public Kc_Config_KcAppSettingWrap() { }
}
