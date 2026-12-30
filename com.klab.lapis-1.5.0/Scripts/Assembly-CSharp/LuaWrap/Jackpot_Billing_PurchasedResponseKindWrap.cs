// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x16C7234
using System;
using Jackpot.Billing;
using LuaInterface;

public class Jackpot_Billing_PurchasedResponseKindWrap
{
    // RVA: 0x16C6C88
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(PurchasedResponseKind));
        L.RegVar("Unknown", get_Unknown, null);
        L.RegVar("ProcessedSuccessfully", get_ProcessedSuccessfully, null);
        L.RegVar("AlreadyProcessed", get_AlreadyProcessed, null);
        L.RegVar("InvalidParam", get_InvalidParam, null);
        L.RegVar("InvalidReceipt", get_InvalidReceipt, null);
        L.RegVar("FailedToConnectToAppStore", get_FailedToConnectToAppStore, null);
        L.RegVar("InvalidProductId", get_InvalidProductId, null);
        L.RegVar("ReceiptOutOfDate", get_ReceiptOutOfDate, null);
        L.RegVar("UnexpectedValidastionError", get_UnexpectedValidastionError, null);
        L.RegVar("ContentDeliverFailed", get_ContentDeliverFailed, null);
        L.RegFunction("IntToEnum", IntToEnum);
        L.EndEnum();
        TypeTraits<PurchasedResponseKind>.Check = CheckType;
        StackTraits<PurchasedResponseKind>.Push = Push;
    }

    // RVA: 0x16C70DC
    private static void Push(IntPtr L, PurchasedResponseKind arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x16C7178
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(PurchasedResponseKind), L, pos);
    }

    // RVA: 0x16C657C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Unknown(IntPtr L)
    {
        ToLua.Push(L, PurchasedResponseKind.Unknown);
        return 1;
    }

    // RVA: 0x16C661C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ProcessedSuccessfully(IntPtr L)
    {
        ToLua.Push(L, PurchasedResponseKind.ProcessedSuccessfully);
        return 1;
    }

    // RVA: 0x16C66B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AlreadyProcessed(IntPtr L)
    {
        ToLua.Push(L, PurchasedResponseKind.AlreadyProcessed);
        return 1;
    }

    // RVA: 0x16C6758
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_InvalidParam(IntPtr L)
    {
        ToLua.Push(L, PurchasedResponseKind.InvalidParam);
        return 1;
    }

    // RVA: 0x16C67F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_InvalidReceipt(IntPtr L)
    {
        ToLua.Push(L, PurchasedResponseKind.InvalidReceipt);
        return 1;
    }

    // RVA: 0x16C6898
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_FailedToConnectToAppStore(IntPtr L)
    {
        ToLua.Push(L, PurchasedResponseKind.FailedToConnectToAppStore);
        return 1;
    }

    // RVA: 0x16C6938
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_InvalidProductId(IntPtr L)
    {
        ToLua.Push(L, PurchasedResponseKind.InvalidProductId);
        return 1;
    }

    // RVA: 0x16C69D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ReceiptOutOfDate(IntPtr L)
    {
        ToLua.Push(L, PurchasedResponseKind.ReceiptOutOfDate);
        return 1;
    }

    // RVA: 0x16C6A78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UnexpectedValidastionError(IntPtr L)
    {
        ToLua.Push(L, PurchasedResponseKind.UnexpectedValidastionError);
        return 1;
    }

    // RVA: 0x16C6B18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ContentDeliverFailed(IntPtr L)
    {
        ToLua.Push(L, PurchasedResponseKind.ContentDeliverFailed);
        return 1;
    }

    // RVA: 0x16C6BB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IntToEnum(IntPtr L)
    {
        PurchasedResponseKind e = (PurchasedResponseKind)(int)LuaDLL.lua_tonumber(L, 1);
        ToLua.Push(L, e);
        return 1;
    }
}
