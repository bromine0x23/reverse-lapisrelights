// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x174EDA0
using System;
using System.Collections.Generic;
using LuaInterface;
using Oz.ActorModule;
using Oz.GameFramework.Runtime.Resource;

public class EnemyFactoryWrap
{
    // RVA: 0x174EA20
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(EnemyFactory), null, null);
        L.RegFunction("ApplyOverride", ApplyOverride);
        L.RegFunction("CacheSync", CacheSync);
        L.RegFunction("Cache", Cache);
        L.RegFunction("Build", Build);
        L.RegFunction("Purge", Purge);
        L.RegFunction("New", _CreateEnemyFactory);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("ModelPrefab", get_ModelPrefab, null);
        L.RegVar("ScaleSettings", get_ScaleSettings, null);
        L.RegVar("RuntimeAnimatorController", get_RuntimeAnimatorController, null);
        L.RegVar("OverrideClips", get_OverrideClips, null);
        L.EndClass();
    }

    // RVA: 0x174D968
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateEnemyFactory(IntPtr L)
    {
        if (LuaDLL.lua_gettop(L) != 4)
            return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: EnemyFactory.New");
        string arg0 = ToLua.CheckString(L, 1);
        string arg1 = ToLua.CheckString(L, 2);
        string arg2 = ToLua.CheckString(L, 3);
        string arg3 = ToLua.CheckString(L, 4);
        EnemyFactory o = new EnemyFactory(arg0, arg1, arg2, arg3);
        ToLua.PushObject(L, o);
        return 1;
    }

    // RVA: 0x174DBA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyOverride(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            EnemyFactory obj = (EnemyFactory)ToLua.CheckObject<EnemyFactory>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            string arg1 = ToLua.CheckString(L, 3);
            obj.ApplyOverride(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x174DD6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CacheSync(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            EnemyFactory obj = (EnemyFactory)ToLua.CheckObject<EnemyFactory>(L, 1);
            obj.CacheSync();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x174DEF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Cache(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            EnemyFactory obj = (EnemyFactory)ToLua.CheckObject<EnemyFactory>(L, 1);
            obj.Cache();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x174E074
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Build(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            EnemyFactory obj = (EnemyFactory)ToLua.CheckObject<EnemyFactory>(L, 1);
            Enemy o = obj.Build();
            ToLua.Push(L, o);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x174E210
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Purge(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            EnemyFactory obj = (EnemyFactory)ToLua.CheckObject<EnemyFactory>(L, 1);
            obj.Purge();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x174E398
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ModelPrefab(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((EnemyFactory)o).ModelPrefab);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ModelPrefab on a nil value"); }
    }

    // RVA: 0x174E538
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ScaleSettings(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((EnemyFactory)o).ScaleSettings);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ScaleSettings on a nil value"); }
    }

    // RVA: 0x174E6D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RuntimeAnimatorController(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((EnemyFactory)o).RuntimeAnimatorController);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index RuntimeAnimatorController on a nil value"); }
    }

    // RVA: 0x174E878
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OverrideClips(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((EnemyFactory)o).OverrideClips);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OverrideClips on a nil value"); }
    }

    // RVA: 0x174EDA0
    public EnemyFactoryWrap() { }
}
