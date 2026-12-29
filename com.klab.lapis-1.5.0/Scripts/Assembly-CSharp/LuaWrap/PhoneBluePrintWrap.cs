// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19B70BC
using System;
using LuaInterface;

public class PhoneBluePrintWrap
{
    // RVA: 0x19B6EF0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(PhoneBluePrint), typeof(Blueprint), null);
        L.RegFunction("RegistEvent", RegistEvent);
        L.RegFunction("UnRegistEvent", UnRegistEvent);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x19B6944
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RegistEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            PhoneBluePrint obj = (PhoneBluePrint)ToLua.CheckObject<PhoneBluePrint>(L, 1);
            obj.RegistEvent();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B6AF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnRegistEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            PhoneBluePrint obj = (PhoneBluePrint)ToLua.CheckObject<PhoneBluePrint>(L, 1);
            obj.UnRegistEvent();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19B6CAC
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
