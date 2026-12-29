// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x16C1B50
using System;
using Jackpot.Billing;
using LuaInterface;

public class Jackpot_Billing_PrePurchaseProductWrap
{
    // RVA: 0x16C1794
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(PrePurchaseProduct), typeof(object), null);
        L.RegFunction("New", _CreateJackpot_Billing_PrePurchaseProduct);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Id", get_Id, set_Id);
        L.RegVar("Type", get_Type, set_Type);
        L.RegVar("SkuToReplace", get_SkuToReplace, set_SkuToReplace);
        L.RegVar("ProrationMode", get_ProrationMode, set_ProrationMode);
        L.RegVar("AccountId", get_AccountId, set_AccountId);
        L.RegVar("ProfileId", get_ProfileId, set_ProfileId);
        L.EndClass();
    }

    // RVA: 0x16C00FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateJackpot_Billing_PrePurchaseProduct(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Jackpot.Billing.PrePurchaseProduct.New");
            ToLua.PushObject(L, new PrePurchaseProduct());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C02B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Id(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((PrePurchaseProduct)o).Id;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Id on a nil value"); }
    }

    // RVA: 0x16C0478
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Type(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((PrePurchaseProduct)o).Type;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Type on a nil value"); }
    }

    // RVA: 0x16C063C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SkuToReplace(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((PrePurchaseProduct)o).SkuToReplace;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index SkuToReplace on a nil value"); }
    }

    // RVA: 0x16C0800
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ProrationMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((PrePurchaseProduct)o).ProrationMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ProrationMode on a nil value"); }
    }

    // RVA: 0x16C09BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AccountId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((PrePurchaseProduct)o).AccountId;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index AccountId on a nil value"); }
    }

    // RVA: 0x16C0B80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ProfileId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((PrePurchaseProduct)o).ProfileId;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ProfileId on a nil value"); }
    }

    // RVA: 0x16C0D44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Id(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PrePurchaseProduct)o).Id = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Id on a nil value"); }
    }

    // RVA: 0x16C0EE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Type(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PrePurchaseProduct)o).Type = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Type on a nil value"); }
    }

    // RVA: 0x16C108C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_SkuToReplace(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PrePurchaseProduct)o).SkuToReplace = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index SkuToReplace on a nil value"); }
    }

    // RVA: 0x16C1230
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ProrationMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PrePurchaseProduct)o).ProrationMode = (GoogleIabProrationMode)ToLua.CheckObject(L, 2, typeof(GoogleIabProrationMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ProrationMode on a nil value"); }
    }

    // RVA: 0x16C144C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_AccountId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PrePurchaseProduct)o).AccountId = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index AccountId on a nil value"); }
    }

    // RVA: 0x16C15F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ProfileId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PrePurchaseProduct)o).ProfileId = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ProfileId on a nil value"); }
    }
}
