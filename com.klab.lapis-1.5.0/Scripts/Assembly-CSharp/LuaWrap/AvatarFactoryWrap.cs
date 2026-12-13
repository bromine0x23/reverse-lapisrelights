// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x198DB00
using System;
using LuaInterface;

public class AvatarFactoryWrap
{
    // RVA: 0x198D88C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AvatarFactory), null, null);
        L.RegFunction("CacheSync", CacheSync);
        L.RegFunction("Cache", Cache);
        L.RegFunction("Build", Build);
        L.RegFunction("Purge", Purge);
        L.RegFunction("New", _CreateAvatarFactory);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("AvatarSetting", get_AvatarSetting, null);
        L.EndClass();
    }

    // RVA: 0x198CD98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateAvatarFactory(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 1)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: AvatarFactory.New");
            ToLua.PushObject(L, new AvatarFactory(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x198CF6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CacheSync(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (AvatarFactory)ToLua.CheckObject<AvatarFactory>(L, 1);
            obj.CacheSync();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x198D0F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Cache(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (AvatarFactory)ToLua.CheckObject<AvatarFactory>(L, 1);
            obj.Cache();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x198D274
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Build(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count != 1 && count != 2)
                return LuaDLL.luaL_throw(L, "invalid arguments to method: AvatarFactory.Build");
            var factory = (AvatarFactory)ToLua.CheckObject<AvatarFactory>(L, 1);
            bool needBoneAdjust = count == 2 && LuaDLL.luaL_checkboolean(L, 2);
            ToLua.PushObject(L, factory.Build(needBoneAdjust));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x198D568
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Purge(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (AvatarFactory)ToLua.CheckObject<AvatarFactory>(L, 1);
            obj.Purge();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x198D6EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AvatarSetting(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((AvatarFactory)o).AvatarSetting);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index AvatarSetting on a nil value"); }
    }
}
