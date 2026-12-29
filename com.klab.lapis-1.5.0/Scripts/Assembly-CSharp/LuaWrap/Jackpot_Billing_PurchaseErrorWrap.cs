// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x16C5EF0
using System;
using Jackpot.Billing;
using LuaInterface;

public class Jackpot_Billing_PurchaseErrorWrap
{
    // RVA: 0x16C5598
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(PurchaseError), typeof(object), null);
        L.RegFunction("BillingNotSupported", BillingNotSupported);
        L.RegFunction("FailedOnPrePurchase", FailedOnPrePurchase);
        L.RegFunction("DeferredOnPlatformPurchase", DeferredOnPlatformPurchase);
        L.RegFunction("FailedOnPlatformPurchase", FailedOnPlatformPurchase);
        L.RegFunction("FailedOnPurchasedRequest", FailedOnPurchasedRequest);
        L.RegFunction("FailedOnPlatformFinishPurchase", FailedOnPlatformFinishPurchase);
        L.RegFunction("FailedOnReQuery", FailedOnReQuery);
        L.RegFunction("Cancelled", Cancelled);
        L.RegFunction("InvalidOperation", InvalidOperation);
        L.RegFunction("MaintenaceAppServer", MaintenaceAppServer);
        L.RegFunction("FailedOnRefreshReceipt", FailedOnRefreshReceipt);
        L.RegFunction("CanceledByAppPausing", CanceledByAppPausing);
        L.RegFunction("FailedIAPPromoProduct", FailedIAPPromoProduct);
        L.RegFunction("ToString", ToString);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("IsBillingNotSupported", get_IsBillingNotSupported, null);
        L.RegVar("IsFailedOnPrePurchase", get_IsFailedOnPrePurchase, null);
        L.RegVar("IsDeferredOnPlatformPurchase", get_IsDeferredOnPlatformPurchase, null);
        L.RegVar("IsFailedOnPlatformPurchase", get_IsFailedOnPlatformPurchase, null);
        L.RegVar("IsFailedOnPurchasedRequest", get_IsFailedOnPurchasedRequest, null);
        L.RegVar("IsFailedOnPlatformFinishPurchase", get_IsFailedOnPlatformFinishPurchase, null);
        L.RegVar("IsFailedOnReQuery", get_IsFailedOnReQuery, null);
        L.RegVar("IsCancelled", get_IsCancelled, null);
        L.RegVar("IsInvalidOperation", get_IsInvalidOperation, null);
        L.RegVar("IsMaintenanceAppServer", get_IsMaintenanceAppServer, null);
        L.RegVar("IsFailedOnRefreshReceipt", get_IsFailedOnRefreshReceipt, null);
        L.RegVar("IsCanceledByAppPausing", get_IsCanceledByAppPausing, null);
        L.RegVar("IsFailedIAPPromoProduct", get_IsFailedIAPPromoProduct, null);
        L.RegVar("ProductId", get_ProductId, null);
        L.RegVar("Message", get_Message, null);
        L.RegVar("PurchasedResponseKind", get_PurchasedResponseKind, set_PurchasedResponseKind);
        L.RegVar("QueryError", get_QueryError, set_QueryError);
        L.EndClass();
    }

    // RVA: 0x16C1B58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BillingNotSupported(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            PurchaseError ret = PurchaseError.BillingNotSupported(arg0, arg1);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C1CD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FailedOnPrePurchase(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            PurchaseError ret = PurchaseError.FailedOnPrePurchase(arg0, arg1);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C1E48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DeferredOnPlatformPurchase(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            PurchaseError ret = PurchaseError.DeferredOnPlatformPurchase(arg0, arg1);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C1FC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FailedOnPlatformPurchase(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            PurchaseError ret = PurchaseError.FailedOnPlatformPurchase(arg0, arg1);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C2138
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FailedOnPurchasedRequest(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                string arg0 = ToLua.CheckString(L, 1);
                string arg1 = ToLua.CheckString(L, 2);
                PurchaseError ret = PurchaseError.FailedOnPurchasedRequest(arg0, arg1);
                ToLua.PushObject(L, ret);
                return 1;
            }
            else if (count == 3)
            {
                string arg0 = ToLua.CheckString(L, 1);
                string arg1 = ToLua.CheckString(L, 2);
                PurchasedResponseKind arg2 = (PurchasedResponseKind)ToLua.CheckObject(L, 3, typeof(PurchasedResponseKind));
                PurchaseError ret = PurchaseError.FailedOnPurchasedRequest(arg0, arg1, arg2);
                ToLua.PushObject(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Jackpot.Billing.PurchaseError.FailedOnPurchasedRequest");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C2430
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FailedOnPlatformFinishPurchase(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            PurchaseError ret = PurchaseError.FailedOnPlatformFinishPurchase(arg0, arg1);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C25A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FailedOnReQuery(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                string arg0 = ToLua.CheckString(L, 1);
                string arg1 = ToLua.ToString(L, 2);
                PurchaseError ret = PurchaseError.FailedOnReQuery(arg0, arg1);
                ToLua.PushObject(L, ret);
                return 1;
            }
            else if (count == 2 && TypeChecker.CheckTypes<QueryError>(L, 2))
            {
                string arg0 = ToLua.CheckString(L, 1);
                QueryError arg1 = (QueryError)ToLua.ToObject(L, 2);
                PurchaseError ret = PurchaseError.FailedOnReQuery(arg0, arg1);
                ToLua.PushObject(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Jackpot.Billing.PurchaseError.FailedOnReQuery");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C28C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Cancelled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            PurchaseError ret = PurchaseError.Cancelled(arg0, arg1);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C2A40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InvalidOperation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            PurchaseError ret = PurchaseError.InvalidOperation(arg0, arg1);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C2BB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MaintenaceAppServer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            PurchaseError ret = PurchaseError.MaintenaceAppServer(arg0, arg1);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C2D30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FailedOnRefreshReceipt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            PurchaseError ret = PurchaseError.FailedOnRefreshReceipt(arg0, arg1);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C2EA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CanceledByAppPausing(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            PurchaseError ret = PurchaseError.CanceledByAppPausing(arg0, arg1);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C3020
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FailedIAPPromoProduct(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            PurchaseError ret = PurchaseError.FailedIAPPromoProduct(arg0, arg1);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C3198
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            PurchaseError obj = (PurchaseError)ToLua.CheckObject<PurchaseError>(L, 1);
            string ret = obj.ToString();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C3388
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsBillingNotSupported(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((PurchaseError)o).IsBillingNotSupported;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsBillingNotSupported on a nil value"); }
    }

    // RVA: 0x16C3550
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsFailedOnPrePurchase(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((PurchaseError)o).IsFailedOnPrePurchase;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsFailedOnPrePurchase on a nil value"); }
    }

    // RVA: 0x16C3718
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsDeferredOnPlatformPurchase(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((PurchaseError)o).IsDeferredOnPlatformPurchase;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsDeferredOnPlatformPurchase on a nil value"); }
    }

    // RVA: 0x16C38E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsFailedOnPlatformPurchase(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((PurchaseError)o).IsFailedOnPlatformPurchase;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsFailedOnPlatformPurchase on a nil value"); }
    }

    // RVA: 0x16C3AA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsFailedOnPurchasedRequest(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((PurchaseError)o).IsFailedOnPurchasedRequest;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsFailedOnPurchasedRequest on a nil value"); }
    }

    // RVA: 0x16C3C70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsFailedOnPlatformFinishPurchase(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((PurchaseError)o).IsFailedOnPlatformFinishPurchase;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsFailedOnPlatformFinishPurchase on a nil value"); }
    }

    // RVA: 0x16C3E38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsFailedOnReQuery(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((PurchaseError)o).IsFailedOnReQuery;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsFailedOnReQuery on a nil value"); }
    }

    // RVA: 0x16C4000
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsCancelled(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((PurchaseError)o).IsCancelled;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsCancelled on a nil value"); }
    }

    // RVA: 0x16C41C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsInvalidOperation(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((PurchaseError)o).IsInvalidOperation;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsInvalidOperation on a nil value"); }
    }

    // RVA: 0x16C4390
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsMaintenanceAppServer(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((PurchaseError)o).IsMaintenanceAppServer;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsMaintenanceAppServer on a nil value"); }
    }

    // RVA: 0x16C4558
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsFailedOnRefreshReceipt(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((PurchaseError)o).IsFailedOnRefreshReceipt;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsFailedOnRefreshReceipt on a nil value"); }
    }

    // RVA: 0x16C4720
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsCanceledByAppPausing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((PurchaseError)o).IsCanceledByAppPausing;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsCanceledByAppPausing on a nil value"); }
    }

    // RVA: 0x16C48E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsFailedIAPPromoProduct(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((PurchaseError)o).IsFailedIAPPromoProduct;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsFailedIAPPromoProduct on a nil value"); }
    }

    // RVA: 0x16C4AB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ProductId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((PurchaseError)o).ProductId;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ProductId on a nil value"); }
    }

    // RVA: 0x16C4C74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Message(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((PurchaseError)o).Message;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Message on a nil value"); }
    }

    // RVA: 0x16C4E38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_PurchasedResponseKind(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((PurchaseError)o).PurchasedResponseKind);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index PurchasedResponseKind on a nil value"); }
    }

    // RVA: 0x16C4FF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_QueryError(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((PurchaseError)o).QueryError);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index QueryError on a nil value"); }
    }

    // RVA: 0x16C5194
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_PurchasedResponseKind(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PurchaseError)o).PurchasedResponseKind = (PurchasedResponseKind)ToLua.CheckObject(L, 2, typeof(PurchasedResponseKind));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index PurchasedResponseKind on a nil value"); }
    }

    // RVA: 0x16C53B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_QueryError(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PurchaseError)o).QueryError = (QueryError)ToLua.CheckObject<QueryError>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index QueryError on a nil value"); }
    }
}
