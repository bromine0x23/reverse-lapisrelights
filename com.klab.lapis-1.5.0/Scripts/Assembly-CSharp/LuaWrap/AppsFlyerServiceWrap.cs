// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AppsFlyerServiceWrap
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;

public class AppsFlyerServiceWrap
{
    // RVA: 0x1CC9C18
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AppsFlyerService), typeof(object), null);
        L.RegFunction("Initialize", Initialize);
        L.RegFunction("TrackPurchaseEvent", TrackPurchaseEvent);
        L.RegFunction("TrackStartUpComplete", TrackStartUpComplete);
        L.RegFunction("TrackTutorialEvent", TrackTutorialEvent);
        L.RegFunction("TrackEvtRegist", TrackEvtRegist);
        L.RegFunction("SetCustomerUserID", SetCustomerUserID);
        L.RegFunction("TrackEvtlogin", TrackEvtlogin);
        L.RegFunction("TrackEvtAppOpen", TrackEvtAppOpen);
        L.RegFunction("SendStoryFirstTimeClear", SendStoryFirstTimeClear);
        L.RegFunction("SendGachaFinished", SendGachaFinished);
        L.RegFunction("SendJoinClub", SendJoinClub);
        L.RegFunction("New", _CreateAppsFlyerService);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1CC89B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateAppsFlyerService(IntPtr L)
    {
        if (LuaDLL.lua_gettop(L) != 0)
        {
            return LuaDLL.luaL_throw(
                L, "invalid arguments to ctor method: AppsFlyerService.New");
        }
        ToLua.PushObject(L, new AppsFlyerService());
        return 1;
    }

    // RVA: 0x1CC8B68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Initialize(IntPtr L)
    {
        int count = LuaDLL.lua_gettop(L);
        if (count == 0)
        {
            AppsFlyerService.Initialize(null);
            return 0;
        }
        if (count == 1)
        {
            MonoBehaviour obj = (MonoBehaviour)ToLua.CheckObject<MonoBehaviour>(L, 1);
            AppsFlyerService.Initialize(obj);
            return 0;
        }
        return LuaDLL.luaL_throw(
            L, "invalid arguments to method: AppsFlyerService.Initialize");
    }

    // RVA: 0x1CC8DA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrackPurchaseEvent(IntPtr L)
    {
        ToLua.CheckArgsCount(L, 4);
        string revenue = ToLua.CheckString(L, 1);
        string content_type = ToLua.CheckString(L, 2);
        string content_id = ToLua.CheckString(L, 3);
        string currency = ToLua.CheckString(L, 4);
        AppsFlyerService.TrackPurchaseEvent(revenue, content_type, content_id, currency);
        return 0;
    }

    // RVA: 0x1CC8F70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrackStartUpComplete(IntPtr L)
    {
        ToLua.CheckArgsCount(L, 0);
        AppsFlyerService.TrackStartUpComplete();
        return 0;
    }

    // RVA: 0x1CC90B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrackTutorialEvent(IntPtr L)
    {
        ToLua.CheckArgsCount(L, 0);
        AppsFlyerService.TrackTutorialEvent();
        return 0;
    }

    // RVA: 0x1CC9200
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrackEvtRegist(IntPtr L)
    {
        ToLua.CheckArgsCount(L, 0);
        AppsFlyerService.TrackEvtRegist();
        return 0;
    }

    // RVA: 0x1CC9348
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetCustomerUserID(IntPtr L)
    {
        ToLua.CheckArgsCount(L, 1);
        long user_id = LuaDLL.tolua_checkint64(L, 1);
        AppsFlyerService.SetCustomerUserID(user_id);
        return 0;
    }

    // RVA: 0x1CC94D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrackEvtlogin(IntPtr L)
    {
        ToLua.CheckArgsCount(L, 1);
        double user_id = LuaDLL.luaL_checknumber(L, 1);
        AppsFlyerService.TrackEvtlogin((int)user_id);
        return 0;
    }

    // RVA: 0x1CC9664
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrackEvtAppOpen(IntPtr L)
    {
        ToLua.CheckArgsCount(L, 0);
        AppsFlyerService.TrackEvtAppOpen();
        return 0;
    }

    // RVA: 0x1CC97AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SendStoryFirstTimeClear(IntPtr L)
    {
        ToLua.CheckArgsCount(L, 2);
        string chapterId = ToLua.CheckString(L, 1);
        string number = ToLua.CheckString(L, 2);
        AppsFlyerService.SendStoryFirstTimeClear(chapterId, number);
        return 0;
    }

    // RVA: 0x1CC9930
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SendGachaFinished(IntPtr L)
    {
        ToLua.CheckArgsCount(L, 1);
        string id = ToLua.CheckString(L, 1);
        AppsFlyerService.SendGachaFinished(id);
        return 0;
    }

    // RVA: 0x1CC9A94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SendJoinClub(IntPtr L)
    {
        ToLua.CheckArgsCount(L, 2);
        string jionedSts = ToLua.CheckString(L, 1);
        string charactorId = ToLua.CheckString(L, 2);
        AppsFlyerService.SendJoinClub(jionedSts, charactorId);
        return 0;
    }

    // RVA: 0x1CCA024
    public AppsFlyerServiceWrap()
    {
    }
}
