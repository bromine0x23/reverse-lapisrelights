using System;
using System.Collections.Generic;
using Jackpot.Billing;
using LuaInterface;

public class OzBillingJackPotWrap
{
    // RVA: 0x207E918
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("OzBillingJackPot");
        L.RegFunction("Initialize", Initialize);
        L.RegFunction("GenerateAssetStateLog", GenerateAssetStateLog);
        L.RegFunction("GetResemaraDetectionIdentifier", GetResemaraDetectionIdentifier);
        L.RegFunction("IsBillingSupported", IsBillingSupported);
        L.RegFunction("Resume", Resume);
        L.RegFunction("GetProductList", GetProductList);
        L.RegFunction("Purchase", Purchase);
        L.RegFunction("OnGamePrePaysucceedLua", OnGamePrePaysucceedLua);
        L.RegFunction("OnGamePrePayFailedLua", OnGamePrePayFailedLua);
        L.RegFunction("OnGamePaysucceedLua", OnGamePaysucceedLua);
        L.RegFunction("OnGamePayFailedLua", OnGamePayFailedLua);
        L.RegFunction("OnGamePayFailedDebugLua", OnGamePayFailedDebugLua);
        L.RegVar("IsBillingRequested", get_IsBillingRequested, set_IsBillingRequested);
        L.EndStaticLibs();
    }

    // RVA: 0x207D0A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Initialize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            OzBillingJackPot.Initialize();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207D1F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GenerateAssetStateLog(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            byte[] arg1 = ToLua.CheckByteBuffer(L, 1);
            LuaDLL.lua_pushstring(L, OzBillingJackPot.GenerateAssetStateLog(arg1));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207D394
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetResemaraDetectionIdentifier(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Action<string> arg1 = (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 1);
            OzBillingJackPot.GetResemaraDetectionIdentifier(arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207D528
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsBillingSupported(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushboolean(L, OzBillingJackPot.IsBillingSupported());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207D6B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Resume(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
                OzBillingJackPot.Resume((Action)ToLua.CheckDelegate<Action>(L, 1));
            else if (count == 0)
                OzBillingJackPot.Resume(null);
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: OzBillingJackPot.Resume");
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207D8E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetProductList(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            string[] arg1 = ToLua.CheckStringArray(L, 1);
            Action<Dictionary<string, string>> arg2 = (Action<Dictionary<string, string>>)ToLua.CheckDelegate<Action<Dictionary<string, string>>>(L, 2);
            Action<QueryError> arg3 = (Action<QueryError>)ToLua.CheckDelegate<Action<QueryError>>(L, 3);
            OzBillingJackPot.GetProductList(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207DAE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Purchase(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            string arg1 = ToLua.CheckString(L, 1);
            Action<string, string, string, string, Action, Action<string, int>> arg2 = (Action<string, string, string, string, Action, Action<string, int>>)ToLua.CheckDelegate<Action<string, string, string, string, Action, Action<string, int>>>(L, 2);
            Action<PurchaseSuccessTypes> arg3 = (Action<PurchaseSuccessTypes>)ToLua.CheckDelegate<Action<PurchaseSuccessTypes>>(L, 3);
            Action<PurchaseError> arg4 = (Action<PurchaseError>)ToLua.CheckDelegate<Action<PurchaseError>>(L, 4);
            OzBillingJackPot.Purchase(arg1, arg2, arg3, arg4);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207DD30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnGamePrePaysucceedLua(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Action<PrePurchaseProduct> arg1 = (Action<PrePurchaseProduct>)ToLua.CheckDelegate<Action<PrePurchaseProduct>>(L, 1);
            PrePurchaseProduct arg2 = (PrePurchaseProduct)ToLua.CheckObject<PrePurchaseProduct>(L, 2);
            string arg3 = ToLua.CheckString(L, 3);
            OzBillingJackPot.OnGamePrePaysucceedLua(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207DF48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnGamePrePayFailedLua(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Action<PurchaseError> arg1 = (Action<PurchaseError>)ToLua.CheckDelegate<Action<PurchaseError>>(L, 1);
            string arg2 = ToLua.CheckString(L, 2);
            string arg3 = ToLua.CheckString(L, 3);
            OzBillingJackPot.OnGamePrePayFailedLua(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207E118
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnGamePaysucceedLua(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Action arg1 = (Action)ToLua.CheckDelegate<Action>(L, 1);
            OzBillingJackPot.OnGamePaysucceedLua(arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207E2AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnGamePayFailedLua(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Action<string, int> arg1 = (Action<string, int>)ToLua.CheckDelegate<Action<string, int>>(L, 1);
            string arg2 = ToLua.CheckString(L, 2);
            int arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
            OzBillingJackPot.OnGamePayFailedLua(arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207E4AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnGamePayFailedDebugLua(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Action<string> arg1 = (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 1);
            string arg2 = ToLua.CheckString(L, 2);
            OzBillingJackPot.OnGamePayFailedDebugLua(arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207E660
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsBillingRequested(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, OzBillingJackPot.IsBillingRequested);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207E7BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_IsBillingRequested(IntPtr L)
    {
        try
        {
            OzBillingJackPot.IsBillingRequested = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207ECF8
    public OzBillingJackPotWrap() { }
}
