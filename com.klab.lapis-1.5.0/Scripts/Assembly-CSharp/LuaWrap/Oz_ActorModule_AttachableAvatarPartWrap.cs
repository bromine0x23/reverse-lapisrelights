// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x208B318
using System;
using LuaInterface;
using Oz.ActorModule;
using UnityEngine;

public class Oz_ActorModule_AttachableAvatarPartWrap
{
    // RVA: 0x208B10C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AttachableAvatarPart), typeof(AvatarPart), null);
        L.RegFunction("Equip", Equip);
        L.RegFunction("Unequip", Unequip);
        L.RegFunction("SetVisible", SetVisible);
        L.RegFunction("New", _CreateOz_ActorModule_AttachableAvatarPart);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x208A7D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_ActorModule_AttachableAvatarPart(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 3)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.ActorModule.AttachableAvatarPart.New");
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            string arg2 = ToLua.CheckString(L, 3);
            ToLua.PushObject(L, new AttachableAvatarPart(arg0, arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208AA74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Equip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AttachableAvatarPart obj = (AttachableAvatarPart)ToLua.CheckObject<AttachableAvatarPart>(L, 1);
            SkeletonSystem arg0 = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 2);
            bool ret = obj.Equip(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208ACDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Unequip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AttachableAvatarPart obj = (AttachableAvatarPart)ToLua.CheckObject<AttachableAvatarPart>(L, 1);
            SkeletonSystem arg0 = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 2);
            obj.Unequip(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208AF08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetVisible(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AttachableAvatarPart obj = (AttachableAvatarPart)ToLua.CheckObject<AttachableAvatarPart>(L, 1);
            bool arg0 = LuaDLL.luaL_checkboolean(L, 2);
            obj.SetVisible(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
