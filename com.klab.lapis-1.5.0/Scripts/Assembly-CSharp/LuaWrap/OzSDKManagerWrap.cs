// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x2087620
using System;
using LuaInterface;
using UnityEngine;

public class OzSDKManagerWrap
{
    // RVA: 0x2086858
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(OzSDKManager), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("GetSdkAntiData", GetSdkAntiData);
        L.RegFunction("Init", Init);
        L.RegFunction("InitSDK", InitSDK);
        L.RegFunction("LoginSDK", LoginSDK);
        L.RegFunction("LoginOutSDK", LoginOutSDK);
        L.RegFunction("Pay", Pay);
        L.RegFunction("Tp2UserLogin", Tp2UserLogin);
        L.RegFunction("DoExtend", DoExtend);
        L.RegFunction("CopyTextToClipboard", CopyTextToClipboard);
        L.RegFunction("SaveToAlbum", SaveToAlbum);
        L.RegFunction("ShareSDK", ShareSDK);
        L.RegFunction("GetUserInfo", GetUserInfo);
        L.RegFunction("LoginArea", LoginArea);
        L.RegFunction("ShowFloatIcon", ShowFloatIcon);
        L.RegFunction("KickOff", KickOff);
        L.RegFunction("GetDeviceId", GetDeviceId);
        L.RegFunction("GetAppId", GetAppId);
        L.RegFunction("GetSuperChannelId", GetSuperChannelId);
        L.RegFunction("GetChannelId", GetChannelId);
        L.RegFunction("GetMemeryInfo", GetMemeryInfo);
        L.RegFunction("GetIsInit", GetIsInit);
        L.RegFunction("GoToComment", GoToComment);
        L.RegFunction("CheckNotifySetting", CheckNotifySetting);
        L.RegFunction("GoToSetNotify", GoToSetNotify);
        L.RegFunction("Quit", Quit);
        L.RegFunction("HasPermissionForPhotoGallery", HasPermissionForPhotoGallery);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("extendData", get_extendData, set_extendData);
        L.RegVar("uid", get_uid, set_uid);
        L.RegVar("username", get_username, set_username);
        L.RegVar("role", get_role, set_role);
        L.RegVar("serverId", get_serverId, set_serverId);
        L.RegVar("total_fee", get_total_fee, set_total_fee);
        L.RegVar("game_money", get_game_money, set_game_money);
        L.RegVar("out_trade_no", get_out_trade_no, set_out_trade_no);
        L.RegVar("subject", get_subject, set_subject);
        L.RegVar("body", get_body, set_body);
        L.RegVar("extension_info", get_extension_info, set_extension_info);
        L.RegVar("notify_url", get_notify_url, set_notify_url);
        L.RegVar("order_sign", get_order_sign, set_order_sign);
        L.RegVar("productId", get_productId, set_productId);
        L.RegVar("Instance", get_Instance, set_Instance);
        L.EndClass();
    }

    // RVA: 0x2080420
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetSdkAntiData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            LuaDLL.lua_pushstring(L, obj.GetSdkAntiData());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2080608
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            obj.Init();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2080788
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InitSDK(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            Action<string> arg0 = (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 2);
            obj.InitSDK(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2080950
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoginSDK(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            Action<string> arg0 = (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 2);
            obj.LoginSDK(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2080B2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoginOutSDK(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            Action<string> arg0 = (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 2);
            obj.LoginOutSDK(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2080D08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Pay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            Action<string> arg0 = (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 2);
            obj.Pay(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2080EE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Tp2UserLogin(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            string arg1 = ToLua.CheckString(L, 3);
            string arg2 = ToLua.CheckString(L, 4);
            obj.Tp2UserLogin(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20810D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DoExtend(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            int arg1 = (int)LuaDLL.luaL_checknumber(L, 3);
            obj.DoExtend(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20812C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CopyTextToClipboard(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            obj.CopyTextToClipboard(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208146C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SaveToAlbum(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            Texture2D arg0 = (Texture2D)ToLua.CheckObject(L, 2, typeof(Texture2D));
            string arg1 = ToLua.CheckString(L, 3);
            LuaDLL.lua_pushboolean(L, obj.SaveToAlbum(arg0, arg1));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20816D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ShareSDK(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            Action<string> arg0 = (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 2);
            Texture2D arg1 = (Texture2D)ToLua.CheckObject(L, 3, typeof(Texture2D));
            string arg2 = ToLua.CheckString(L, 4);
            obj.ShareSDK(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2081944
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetUserInfo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            Action<string> arg0 = (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 2);
            obj.GetUserInfo(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2081B20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoginArea(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            obj.LoginArea(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2081CC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ShowFloatIcon(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            bool arg0 = LuaDLL.luaL_checkboolean(L, 2);
            obj.ShowFloatIcon(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2081E90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int KickOff(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            obj.KickOff();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2082A7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GoToComment(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            obj.GoToComment();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2082DB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GoToSetNotify(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            obj.GoToSetNotify();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2082F30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Quit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            obj.Quit();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2082014
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetDeviceId(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            LuaDLL.lua_pushstring(L, obj.GetDeviceId());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20821D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAppId(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            LuaDLL.lua_pushstring(L, obj.GetAppId());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20823BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetSuperChannelId(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            LuaDLL.lua_pushstring(L, obj.GetSuperChannelId());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208257C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetChannelId(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            LuaDLL.lua_pushstring(L, obj.GetChannelId());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208273C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetMemeryInfo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushinteger(L, OzSDKManager.GetMemeryInfo());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20828C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetIsInit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            LuaDLL.lua_pushboolean(L, obj.GetIsInit());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2082BFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CheckNotifySetting(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            LuaDLL.lua_pushboolean(L, obj.CheckNotifySetting());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20830B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int HasPermissionForPhotoGallery(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            OzSDKManager obj = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 1);
            LuaDLL.lua_pushboolean(L, obj.HasPermissionForPhotoGallery());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2083278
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

    // RVA: 0x20834BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_extendData(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((OzSDKManager)o).extendData);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index extendData on a nil value"); }
    }

    // RVA: 0x2084EE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_extendData(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((OzSDKManager)o).extendData = (OzExtendData)ToLua.CheckObject<OzExtendData>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index extendData on a nil value"); }
    }

    // RVA: 0x208365C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_uid(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((OzSDKManager)o).uid);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index uid on a nil value"); }
    }

    // RVA: 0x20850CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_uid(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((OzSDKManager)o).uid = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index uid on a nil value"); }
    }

    // RVA: 0x2083820
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_username(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((OzSDKManager)o).username);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index username on a nil value"); }
    }

    // RVA: 0x2085270
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_username(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((OzSDKManager)o).username = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index username on a nil value"); }
    }

    // RVA: 0x20839E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_role(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((OzSDKManager)o).role);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index role on a nil value"); }
    }

    // RVA: 0x2085414
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_role(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((OzSDKManager)o).role = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index role on a nil value"); }
    }

    // RVA: 0x2083BA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_serverId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((OzSDKManager)o).serverId);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index serverId on a nil value"); }
    }

    // RVA: 0x20855B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_serverId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((OzSDKManager)o).serverId = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index serverId on a nil value"); }
    }

    // RVA: 0x2083D6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_total_fee(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((OzSDKManager)o).total_fee);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index total_fee on a nil value"); }
    }

    // RVA: 0x208575C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_total_fee(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((OzSDKManager)o).total_fee = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index total_fee on a nil value"); }
    }

    // RVA: 0x2083F30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_game_money(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((OzSDKManager)o).game_money);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index game_money on a nil value"); }
    }

    // RVA: 0x2085928
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_game_money(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((OzSDKManager)o).game_money = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index game_money on a nil value"); }
    }

    // RVA: 0x20840F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_out_trade_no(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((OzSDKManager)o).out_trade_no);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index out_trade_no on a nil value"); }
    }

    // RVA: 0x2085AF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_out_trade_no(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((OzSDKManager)o).out_trade_no = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index out_trade_no on a nil value"); }
    }

    // RVA: 0x20842B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_subject(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((OzSDKManager)o).subject);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index subject on a nil value"); }
    }

    // RVA: 0x2085C98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_subject(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((OzSDKManager)o).subject = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index subject on a nil value"); }
    }

    // RVA: 0x208447C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_body(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((OzSDKManager)o).body);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index body on a nil value"); }
    }

    // RVA: 0x2085E3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_body(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((OzSDKManager)o).body = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index body on a nil value"); }
    }

    // RVA: 0x2084640
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_extension_info(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((OzSDKManager)o).extension_info);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index extension_info on a nil value"); }
    }

    // RVA: 0x2085FE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_extension_info(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((OzSDKManager)o).extension_info = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index extension_info on a nil value"); }
    }

    // RVA: 0x2084804
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_notify_url(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((OzSDKManager)o).notify_url);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index notify_url on a nil value"); }
    }

    // RVA: 0x2086184
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_notify_url(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((OzSDKManager)o).notify_url = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index notify_url on a nil value"); }
    }

    // RVA: 0x20849C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_order_sign(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((OzSDKManager)o).order_sign);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index order_sign on a nil value"); }
    }

    // RVA: 0x2086328
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_order_sign(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((OzSDKManager)o).order_sign = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index order_sign on a nil value"); }
    }

    // RVA: 0x2084B8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_productId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((OzSDKManager)o).productId);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index productId on a nil value"); }
    }

    // RVA: 0x20864CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_productId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((OzSDKManager)o).productId = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index productId on a nil value"); }
    }

    // RVA: 0x2084D50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Instance(IntPtr L)
    {
        try
        {
            ToLua.Push(L, OzSDKManager.Instance);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2086670
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Instance(IntPtr L)
    {
        try
        {
            OzSDKManager.Instance = (OzSDKManager)ToLua.CheckObject<OzSDKManager>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
