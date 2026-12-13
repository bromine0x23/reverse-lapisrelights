// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x163855C
using System;
using LuaInterface;

public class ActorFactoryWrap
{
    // RVA: 0x163808C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ActorFactory), null, null);
        L.RegFunction("ApplyOverride", ApplyOverride);
        L.RegFunction("CacheSync", CacheSync);
        L.RegFunction("Cache", Cache);
        L.RegFunction("Build", Build);
        L.RegFunction("Purge", Purge);
        L.RegFunction("GetInteractSetting", GetInteractSetting);
        L.RegFunction("New", _CreateActorFactory);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Product", get_Product, null);
        L.RegVar("SkeletonPrefab", get_SkeletonPrefab, null);
        L.RegVar("ScaleSettings", get_ScaleSettings, null);
        L.RegVar("FacialSettings", get_FacialSettings, null);
        L.RegVar("EyeSettings", get_EyeSettings, null);
        L.RegVar("VowelSetting", get_VowelSetting, null);
        L.RegVar("ExpressionEffectSettings", get_ExpressionEffectSettings, null);
        L.RegVar("InteractSetting", get_InteractSetting, null);
        L.EndClass();
    }

    // RVA: 0x16365E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateActorFactory(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 10)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: ActorFactory.New");
            var factory = new ActorFactory(
                ToLua.CheckString(L, 1), ToLua.CheckString(L, 2), ToLua.CheckString(L, 3),
                ToLua.CheckStringArray(L, 4), ToLua.CheckString(L, 5), ToLua.CheckString(L, 6),
                ToLua.CheckString(L, 7), ToLua.CheckString(L, 8), ToLua.CheckString(L, 9),
                ToLua.CheckString(L, 10));
            ToLua.PushObject(L, factory);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16368E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyOverride(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (ActorFactory)ToLua.CheckObject<ActorFactory>(L, 1);
            obj.ApplyOverride(ToLua.CheckString(L, 2), ToLua.CheckString(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1636AB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CacheSync(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (ActorFactory)ToLua.CheckObject<ActorFactory>(L, 1);
            obj.CacheSync();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1636C3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Cache(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (ActorFactory)ToLua.CheckObject<ActorFactory>(L, 1);
            obj.Cache();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1636DC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Build(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count != 1 && count != 2)
                return LuaDLL.luaL_throw(L, "invalid arguments to method: ActorFactory.Build");
            var factory = (ActorFactory)ToLua.CheckObject<ActorFactory>(L, 1);
            bool needBoneAdjust = count == 2 && LuaDLL.luaL_checkboolean(L, 2);
            ToLua.Push(L, factory.Build(needBoneAdjust));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16370B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Purge(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (ActorFactory)ToLua.CheckObject<ActorFactory>(L, 1);
            obj.Purge();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1637238
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetInteractSetting(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToLua.Push(L, ActorFactory.GetInteractSetting(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x163738C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Product(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ActorFactory)o).Product);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Product on a nil value"); }
    }

    // RVA: 0x163752C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SkeletonPrefab(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ActorFactory)o).SkeletonPrefab);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index SkeletonPrefab on a nil value"); }
    }

    // RVA: 0x16376CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ScaleSettings(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ActorFactory)o).ScaleSettings);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ScaleSettings on a nil value"); }
    }

    // RVA: 0x163786C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_FacialSettings(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ActorFactory)o).FacialSettings);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index FacialSettings on a nil value"); }
    }

    // RVA: 0x1637A0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EyeSettings(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ActorFactory)o).EyeSettings);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index EyeSettings on a nil value"); }
    }

    // RVA: 0x1637BAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_VowelSetting(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ActorFactory)o).VowelSetting);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index VowelSetting on a nil value"); }
    }

    // RVA: 0x1637D4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ExpressionEffectSettings(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ActorFactory)o).ExpressionEffectSettings);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ExpressionEffectSettings on a nil value"); }
    }

    // RVA: 0x1637EEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_InteractSetting(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ActorFactory)o).InteractSetting);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index InteractSetting on a nil value"); }
    }
}
