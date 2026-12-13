// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaInterface_LuaMethodWrap / LuaFieldWrap / LuaPropertyWrap / LuaConstructorWrap
//  来源：dump_model.json + IDA ARM64
//        LuaMethodWrap:      0x1F82050 / 0x1F81D08 / 0x1F81EB4
//        LuaFieldWrap:       0x1F81494 / 0x1F8115C / 0x1F812F8
//        LuaPropertyWrap:    0x1F82820 / 0x1F824E8 / 0x1F82684
//        LuaConstructorWrap: 0x1F80FC8 / 0x1F80C80 / 0x1F80E1C
// =============================================================================

using System;
using LuaInterface;

public class LuaInterface_LuaMethodWrap
{
    // RVA: 0x1F82050
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(LuaMethod), typeof(object), null);
        L.RegFunction("Destroy", Destroy);
        L.RegFunction("Call", Call);
        L.EndClass();
    }

    // RVA: 0x1F81D08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Destroy(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaMethod obj = (LuaMethod)ToLua.CheckObject(L, 1, typeof(LuaMethod));
            obj.Destroy();
            ToLua.Destroy(L);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F81EB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Call(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaMethod obj = (LuaMethod)ToLua.CheckObject(L, 1, typeof(LuaMethod));
            return obj.Call(L);
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F821DC
    public LuaInterface_LuaMethodWrap() { }
}

public class LuaInterface_LuaFieldWrap
{
    // RVA: 0x1F81494
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(LuaField), typeof(object), null);
        L.RegFunction("Get", Get);
        L.RegFunction("Set", Set);
        L.EndClass();
    }

    // RVA: 0x1F8115C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Get(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaField obj = (LuaField)ToLua.CheckObject(L, 1, typeof(LuaField));
            return obj.Get(L);
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F812F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Set(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaField obj = (LuaField)ToLua.CheckObject(L, 1, typeof(LuaField));
            return obj.Set(L);
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F81620
    public LuaInterface_LuaFieldWrap() { }
}

public class LuaInterface_LuaPropertyWrap
{
    // RVA: 0x1F82820
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(LuaProperty), typeof(object), null);
        L.RegFunction("Get", Get);
        L.RegFunction("Set", Set);
        L.EndClass();
    }

    // RVA: 0x1F824E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Get(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaProperty obj = (LuaProperty)ToLua.CheckObject(L, 1, typeof(LuaProperty));
            return obj.Get(L);
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F82684
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Set(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaProperty obj = (LuaProperty)ToLua.CheckObject(L, 1, typeof(LuaProperty));
            return obj.Set(L);
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F829AC
    public LuaInterface_LuaPropertyWrap() { }
}

public class LuaInterface_LuaConstructorWrap
{
    // RVA: 0x1F80FC8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(LuaConstructor), typeof(object), null);
        L.RegFunction("Destroy", Destroy);
        L.RegFunction("Call", Call);
        L.EndClass();
    }

    // RVA: 0x1F80E1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Destroy(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaConstructor obj = (LuaConstructor)ToLua.CheckObject(L, 1, typeof(LuaConstructor));
            obj.Destroy();
            ToLua.Destroy(L);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F80C80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Call(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaConstructor obj = (LuaConstructor)ToLua.CheckObject(L, 1, typeof(LuaConstructor));
            return obj.Call(L);
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F81154
    public LuaInterface_LuaConstructorWrap() { }
}
