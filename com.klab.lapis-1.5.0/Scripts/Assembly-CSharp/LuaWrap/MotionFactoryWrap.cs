// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x169E5A0
using System;
using LuaInterface;
using Oz.ActorModule;

public class MotionFactoryWrap
{
    // RVA: 0x169E28C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(MotionFactory), typeof(object), null);
        L.RegFunction("ApplyOverride", ApplyOverride);
        L.RegFunction("CacheSync", CacheSync);
        L.RegFunction("Cache", Cache);
        L.RegFunction("Build", Build);
        L.RegFunction("Purge", Purge);
        L.RegFunction("New", _CreateMotionFactory);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("RuntimeAnimatorController", get_RuntimeAnimatorController, null);
        L.RegVar("OverrideClips", get_OverrideClips, null);
        L.EndClass();
    }

    // RVA: 0x169D584
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateMotionFactory(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 1)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: MotionFactory.New");
            string arg0 = ToLua.CheckString(L, 1);
            MotionFactory o = new MotionFactory(arg0);
            ToLua.PushObject(L, o);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169D754
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyOverride(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            MotionFactory obj = (MotionFactory)ToLua.CheckObject<MotionFactory>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            string arg1 = ToLua.CheckString(L, 3);
            obj.ApplyOverride(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169D91C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CacheSync(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MotionFactory obj = (MotionFactory)ToLua.CheckObject<MotionFactory>(L, 1);
            obj.CacheSync();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169DAA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Cache(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MotionFactory obj = (MotionFactory)ToLua.CheckObject<MotionFactory>(L, 1);
            obj.Cache();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169DC24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Build(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MotionFactory obj = (MotionFactory)ToLua.CheckObject<MotionFactory>(L, 1);
            MotionController o = obj.Build();
            ToLua.PushObject(L, o);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169DDC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Purge(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MotionFactory obj = (MotionFactory)ToLua.CheckObject<MotionFactory>(L, 1);
            obj.Purge();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x169DF44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RuntimeAnimatorController(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((MotionFactory)o).RuntimeAnimatorController);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index RuntimeAnimatorController on a nil value"); }
    }

    // RVA: 0x169E0E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OverrideClips(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((MotionFactory)o).OverrideClips);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OverrideClips on a nil value"); }
    }
}
