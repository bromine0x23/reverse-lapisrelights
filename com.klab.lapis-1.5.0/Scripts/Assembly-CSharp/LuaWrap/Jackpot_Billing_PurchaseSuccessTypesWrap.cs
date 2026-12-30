// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x16C6574
using System;
using Jackpot.Billing;
using LuaInterface;

public class Jackpot_Billing_PurchaseSuccessTypesWrap
{
    // RVA: 0x16C61A4
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(PurchaseSuccessTypes));
        L.RegVar("Normal", get_Normal, null);
        L.RegVar("Pending", get_Pending, null);
        L.RegVar("NoPurchases", get_NoPurchases, null);
        L.RegFunction("IntToEnum", IntToEnum);
        L.EndEnum();
        TypeTraits<PurchaseSuccessTypes>.Check = CheckType;
        StackTraits<PurchaseSuccessTypes>.Push = Push;
    }

    // RVA: 0x16C641C
    private static void Push(IntPtr L, PurchaseSuccessTypes arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x16C64B8
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(PurchaseSuccessTypes), L, pos);
    }

    // RVA: 0x16C5EF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Normal(IntPtr L)
    {
        ToLua.Push(L, PurchaseSuccessTypes.Normal);
        return 1;
    }

    // RVA: 0x16C5F94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Pending(IntPtr L)
    {
        ToLua.Push(L, PurchaseSuccessTypes.Pending);
        return 1;
    }

    // RVA: 0x16C6034
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_NoPurchases(IntPtr L)
    {
        ToLua.Push(L, PurchaseSuccessTypes.NoPurchases);
        return 1;
    }

    // RVA: 0x16C60D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IntToEnum(IntPtr L)
    {
        PurchaseSuccessTypes e = (PurchaseSuccessTypes)(int)LuaDLL.lua_tonumber(L, 1);
        ToLua.Push(L, e);
        return 1;
    }
}
