// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x2393F50
using System;
using LuaInterface;
using Oz.ActorModule;
using UnityEngine;

public class Oz_ActorModule_SkinningAvatarPartWrap
{
    // RVA: 0x2393D44
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SkinningAvatarPart), typeof(AvatarPart), null);
        L.RegFunction("Equip", Equip);
        L.RegFunction("Unequip", Unequip);
        L.RegFunction("SetVisible", SetVisible);
        L.RegFunction("New", _CreateOz_ActorModule_SkinningAvatarPart);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x239310C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_ActorModule_SkinningAvatarPart(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
                GameObject arg1 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
                SpringSetting arg2 = (SpringSetting)ToLua.CheckObject<SpringSetting>(L, 3);
                HeelSetting arg3 = (HeelSetting)ToLua.CheckObject<HeelSetting>(L, 4);
                bool arg4 = LuaDLL.luaL_checkboolean(L, 5);
                ToLua.PushObject(L, new SkinningAvatarPart(arg0, arg1, arg2, arg3, arg4));
                return 1;
            }
            else if (count == 6)
            {
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
                GameObject arg1 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
                SpringSetting arg2 = (SpringSetting)ToLua.CheckObject<SpringSetting>(L, 3);
                HeelSetting arg3 = (HeelSetting)ToLua.CheckObject<HeelSetting>(L, 4);
                bool arg4 = LuaDLL.luaL_checkboolean(L, 5);
                bool arg5 = LuaDLL.luaL_checkboolean(L, 6);
                ToLua.PushObject(L, new SkinningAvatarPart(arg0, arg1, arg2, arg3, arg4, arg5));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.ActorModule.SkinningAvatarPart.New");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23936AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Equip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SkinningAvatarPart obj = (SkinningAvatarPart)ToLua.CheckObject<SkinningAvatarPart>(L, 1);
            SkeletonSystem arg0 = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 2);
            bool ret = obj.Equip(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2393914
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Unequip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SkinningAvatarPart obj = (SkinningAvatarPart)ToLua.CheckObject<SkinningAvatarPart>(L, 1);
            SkeletonSystem arg0 = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 2);
            obj.Unequip(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2393B40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetVisible(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SkinningAvatarPart obj = (SkinningAvatarPart)ToLua.CheckObject<SkinningAvatarPart>(L, 1);
            bool arg0 = LuaDLL.luaL_checkboolean(L, 2);
            obj.SetVisible(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
