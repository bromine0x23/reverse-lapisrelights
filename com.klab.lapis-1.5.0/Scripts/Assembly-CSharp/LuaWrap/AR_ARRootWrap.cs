// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1631B08
using System;
using AR;
using LuaInterface;

public class AR_ARRootWrap
{
    // RVA: 0x1631914
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ARRoot), typeof(ModuleManager), null);
        L.RegFunction("ARReset", ARReset);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Instance", get_Instance, set_Instance);
        L.EndClass();
    }

    // RVA: 0x16312A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ARReset(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var root = (ARRoot)ToLua.CheckObject<ARRoot>(L, 1);
            root.ARReset();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1631424
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object left = ToLua.ToObject(L, 1);
            object right = ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, (UnityEngine.Object)left == (UnityEngine.Object)right);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1631668
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Instance(IntPtr L)
    {
        try
        {
            ToLua.Push(L, ARRoot.Instance);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16317A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Instance(IntPtr L)
    {
        try
        {
            ARRoot.Instance = (ARRoot)ToLua.CheckObject<ARRoot>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
