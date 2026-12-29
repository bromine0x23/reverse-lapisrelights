// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19D0C30
using System;
using LuaInterface;

public class UIControllsWrap
{
    // RVA: 0x19D09E4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIControlls), typeof(UIView), null);
        L.RegFunction("AutoPlay", AutoPlay);
        L.RegFunction("Skip", Skip);
        L.RegFunction("SkipAll", SkipAll);
        L.RegFunction("ToEnd", ToEnd);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x19D0144
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AutoPlay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIControlls obj = (UIControlls)ToLua.CheckObject<UIControlls>(L, 1);
            obj.AutoPlay(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19D0314
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Skip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIControlls obj = (UIControlls)ToLua.CheckObject<UIControlls>(L, 1);
            obj.Skip();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19D0498
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SkipAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIControlls obj = (UIControlls)ToLua.CheckObject<UIControlls>(L, 1);
            obj.SkipAll();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19D061C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToEnd(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIControlls obj = (UIControlls)ToLua.CheckObject<UIControlls>(L, 1);
            obj.ToEnd();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19D07A0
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
}
