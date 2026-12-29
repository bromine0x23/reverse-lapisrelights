// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x208D900
using System;
using LuaInterface;
using Oz.ActorModule;
using UnityEngine;

public class Oz_ActorModule_AvatarPartWrap
{
    // RVA: 0x208D41C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AvatarPart), typeof(object), null);
        L.RegFunction("Build", Build);
        L.RegFunction("FindRenderer", FindRenderer);
        L.RegFunction("Equip", Equip);
        L.RegFunction("Unequip", Unequip);
        L.RegFunction("SetVisible", SetVisible);
        L.RegFunction("GetBone", GetBone);
        L.RegFunction("SetMaterialProperty", SetMaterialProperty);
        L.RegFunction("ClearMaterialPropertyBlock", ClearMaterialPropertyBlock);
        L.RegFunction("New", _CreateOz_ActorModule_AvatarPart);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Prefab", get_Prefab, null);
        L.RegVar("SpringSetting", get_SpringSetting, null);
        L.RegVar("HeelSetting", get_HeelSetting, null);
        L.RegVar("Slot", get_Slot, null);
        L.RegVar("Model", get_Model, null);
        L.RegVar("MaterialPropertyBlock", get_MaterialPropertyBlock, null);
        L.EndClass();
    }

    // RVA: 0x208B320
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_ActorModule_AvatarPart(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 4)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.ActorModule.AvatarPart.New");
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            SpringSetting arg2 = (SpringSetting)ToLua.CheckObject<SpringSetting>(L, 3);
            HeelSetting arg3 = (HeelSetting)ToLua.CheckObject<HeelSetting>(L, 4);
            ToLua.PushObject(L, new AvatarPart(arg0, arg1, arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208B670
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Build(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                AvatarSetting arg0 = (AvatarSetting)ToLua.CheckObject<AvatarSetting>(L, 1);
                AvatarPart ret = AvatarPart.Build(arg0);
                ToLua.PushObject(L, ret);
                return 1;
            }
            else if (count == 2)
            {
                AvatarSetting arg0 = (AvatarSetting)ToLua.CheckObject<AvatarSetting>(L, 1);
                bool arg1 = LuaDLL.luaL_checkboolean(L, 2);
                AvatarPart ret = AvatarPart.Build(arg0, arg1);
                ToLua.PushObject(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.ActorModule.AvatarPart.Build");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208B960
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindRenderer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AvatarPart obj = (AvatarPart)ToLua.CheckObject<AvatarPart>(L, 1);
            Predicate<Renderer> arg0 = (Predicate<Renderer>)ToLua.CheckDelegate<Predicate<Renderer>>(L, 2);
            Renderer arg1 = obj.FindRenderer(arg0);
            ToLua.Push(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208BB58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Equip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AvatarPart obj = (AvatarPart)ToLua.CheckObject<AvatarPart>(L, 1);
            SkeletonSystem arg0 = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 2);
            bool ret = obj.Equip(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208BDC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Unequip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AvatarPart obj = (AvatarPart)ToLua.CheckObject<AvatarPart>(L, 1);
            SkeletonSystem arg0 = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 2);
            obj.Unequip(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208BFEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetVisible(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AvatarPart obj = (AvatarPart)ToLua.CheckObject<AvatarPart>(L, 1);
            bool arg0 = LuaDLL.luaL_checkboolean(L, 2);
            obj.SetVisible(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208C1F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetBone(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AvatarPart obj = (AvatarPart)ToLua.CheckObject<AvatarPart>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            Transform arg1 = obj.GetBone(arg0);
            ToLua.Push(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208C3EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetMaterialProperty(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                AvatarPart obj = (AvatarPart)ToLua.CheckObject<AvatarPart>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                float arg1 = (float)LuaDLL.lua_tonumber(L, 3);
                obj.SetMaterialProperty(arg0, arg1);
                return 0;
            }
            else if (count == 3 && TypeChecker.CheckTypes<Vector4>(L, 3))
            {
                AvatarPart obj = (AvatarPart)ToLua.CheckObject<AvatarPart>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                Vector4 arg1 = ToLua.ToVector4(L, 3);
                obj.SetMaterialProperty(arg0, arg1);
                return 0;
            }
            else if (count == 3 && TypeChecker.CheckTypes<Color>(L, 3))
            {
                AvatarPart obj = (AvatarPart)ToLua.CheckObject<AvatarPart>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                Color arg1 = ToLua.ToColor(L, 3);
                obj.SetMaterialProperty(arg0, arg1);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.ActorModule.AvatarPart.SetMaterialProperty");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208C888
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearMaterialPropertyBlock(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AvatarPart obj = (AvatarPart)ToLua.CheckObject<AvatarPart>(L, 1);
            obj.ClearMaterialPropertyBlock();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208CA10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Prefab(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((AvatarPart)o).Prefab);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Prefab on a nil value"); }
    }

    // RVA: 0x208CBB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SpringSetting(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((AvatarPart)o).SpringSetting);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index SpringSetting on a nil value"); }
    }

    // RVA: 0x208CD58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_HeelSetting(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((AvatarPart)o).HeelSetting);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index HeelSetting on a nil value"); }
    }

    // RVA: 0x208CEF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Slot(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int arg0 = ((AvatarPart)o).Slot;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Slot on a nil value"); }
    }

    // RVA: 0x208D0BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Model(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((AvatarPart)o).Model);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Model on a nil value"); }
    }

    // RVA: 0x208D264
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MaterialPropertyBlock(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((AvatarPart)o).MaterialPropertyBlock);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MaterialPropertyBlock on a nil value"); }
    }
}
