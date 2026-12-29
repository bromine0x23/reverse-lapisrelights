// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x208EFFC
using System;
using LuaInterface;
using Oz.ActorModule;
using UnityEngine;

public class Oz_ActorModule_AvatarSystemWrap
{
    // RVA: 0x208ECB0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AvatarSystem), typeof(object), null);
        L.RegFunction("Create", Create);
        L.RegFunction("Destroy", Destroy);
        L.RegFunction("PutOn", PutOn);
        L.RegFunction("TakeOff", TakeOff);
        L.RegFunction("GetAvatarPart", GetAvatarPart);
        L.RegFunction("IsEquiped", IsEquiped);
        L.RegFunction("SetMaterialProperty", SetMaterialProperty);
        L.RegFunction("ClearMaterialPropertyBlock", ClearMaterialPropertyBlock);
        L.RegFunction("New", _CreateOz_ActorModule_AvatarSystem);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x208D908
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_ActorModule_AvatarSystem(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 2)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.ActorModule.AvatarSystem.New");
            SkeletonSystem arg0 = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
            AvatarPart[] arg1 = ToLua.CheckObjectArray<AvatarPart>(L, 2);
            ToLua.PushObject(L, new AvatarSystem(arg0, arg1));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208DB58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Create(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AvatarSystem obj = (AvatarSystem)ToLua.CheckObject<AvatarSystem>(L, 1);
            obj.Create();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208DCE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Destroy(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AvatarSystem obj = (AvatarSystem)ToLua.CheckObject<AvatarSystem>(L, 1);
            obj.Destroy();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208DE68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PutOn(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AvatarSystem obj = (AvatarSystem)ToLua.CheckObject<AvatarSystem>(L, 1);
            AvatarPart arg0 = (AvatarPart)ToLua.CheckObject<AvatarPart>(L, 2);
            AvatarPart[] arg1 = obj.PutOn(arg0);
            ToLua.Push(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208E07C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TakeOff(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AvatarSystem obj = (AvatarSystem)ToLua.CheckObject<AvatarSystem>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            AvatarPart[] arg1 = obj.TakeOff(arg0);
            ToLua.Push(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208E268
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAvatarPart(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AvatarSystem obj = (AvatarSystem)ToLua.CheckObject<AvatarSystem>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            AvatarPart arg1 = obj.GetAvatarPart(arg0);
            ToLua.PushObject(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208E454
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsEquiped(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AvatarSystem obj = (AvatarSystem)ToLua.CheckObject<AvatarSystem>(L, 1);
            AvatarPart arg0 = (AvatarPart)ToLua.CheckObject<AvatarPart>(L, 2);
            bool arg1 = obj.IsEquiped(arg0);
            LuaDLL.lua_pushboolean(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208E68C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetMaterialProperty(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                AvatarSystem obj = (AvatarSystem)ToLua.CheckObject<AvatarSystem>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                float arg1 = (float)LuaDLL.lua_tonumber(L, 3);
                obj.SetMaterialProperty(arg0, arg1);
                return 0;
            }
            else if (count == 3 && TypeChecker.CheckTypes<Vector4>(L, 3))
            {
                AvatarSystem obj = (AvatarSystem)ToLua.CheckObject<AvatarSystem>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                Vector4 arg1 = ToLua.ToVector4(L, 3);
                obj.SetMaterialProperty(arg0, arg1);
                return 0;
            }
            else if (count == 3 && TypeChecker.CheckTypes<Color>(L, 3))
            {
                AvatarSystem obj = (AvatarSystem)ToLua.CheckObject<AvatarSystem>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                Color arg1 = ToLua.ToColor(L, 3);
                obj.SetMaterialProperty(arg0, arg1);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.ActorModule.AvatarSystem.SetMaterialProperty");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208EB28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearMaterialPropertyBlock(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AvatarSystem obj = (AvatarSystem)ToLua.CheckObject<AvatarSystem>(L, 1);
            obj.ClearMaterialPropertyBlock();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
