// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x238A5F8
using System;
using LuaInterface;
using Oz.ActorModule;
using Oz.GameFramework.Runtime.Resource;
using UnityEngine;

public class Oz_ActorModule_ModelSystemWrap
{
    // RVA: 0x238A1DC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ModelSystem), typeof(object), null);
        L.RegFunction("Create", Create);
        L.RegFunction("Destroy", Destroy);
        L.RegFunction("ApplyBoneTransform", ApplyBoneTransform);
        L.RegFunction("SetScale", SetScale);
        L.RegFunction("GetBone", GetBone);
        L.RegFunction("SetMaterialProperty", SetMaterialProperty);
        L.RegFunction("ClearMaterialPropertyBlock", ClearMaterialPropertyBlock);
        L.RegFunction("New", _CreateOz_ActorModule_ModelSystem);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("ScaleSettings", get_ScaleSettings, null);
        L.RegVar("Prefab", get_Prefab, null);
        L.RegVar("Root", get_Root, null);
        L.RegVar("MaterialPropertyBlock", get_MaterialPropertyBlock, null);
        L.EndClass();
    }

    // RVA: 0x2388650
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_ActorModule_ModelSystem(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 3)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.ActorModule.ModelSystem.New");
            Transform arg0 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            ScaleSettings arg2 = (ScaleSettings)ToLua.CheckObject<ScaleSettings>(L, 3);
            ToLua.PushObject(L, new ModelSystem(arg0, arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2388964
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Create(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ModelSystem obj = (ModelSystem)ToLua.CheckObject<ModelSystem>(L, 1);
            obj.Create();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2388B18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Destroy(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ModelSystem obj = (ModelSystem)ToLua.CheckObject<ModelSystem>(L, 1);
            obj.Destroy();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2388CCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyBoneTransform(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ModelSystem obj = (ModelSystem)ToLua.CheckObject<ModelSystem>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 3);
            obj.ApplyBoneTransform(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2388EE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetScale(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<AssetRef>(L, 2))
            {
                ModelSystem obj = (ModelSystem)ToLua.CheckObject<ModelSystem>(L, 1);
                AssetRef arg0 = (AssetRef)ToLua.ToObject(L, 2);
                obj.SetScale(arg0);
                return 0;
            }
            else if (count == 2 && TypeChecker.CheckTypes<ScaleSettings>(L, 2))
            {
                ModelSystem obj = (ModelSystem)ToLua.CheckObject<ModelSystem>(L, 1);
                ScaleSettings arg0 = (ScaleSettings)ToLua.ToObject(L, 2);
                obj.SetScale(arg0);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.ActorModule.ModelSystem.SetScale");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2389314
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetBone(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ModelSystem obj = (ModelSystem)ToLua.CheckObject<ModelSystem>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            Transform arg1 = obj.GetBone(arg0);
            ToLua.Push(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2389510
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetMaterialProperty(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                ModelSystem obj = (ModelSystem)ToLua.CheckObject<ModelSystem>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                float arg1 = (float)LuaDLL.lua_tonumber(L, 3);
                obj.SetMaterialProperty(arg0, arg1);
                return 0;
            }
            else if (count == 3 && TypeChecker.CheckTypes<Vector4>(L, 3))
            {
                ModelSystem obj = (ModelSystem)ToLua.CheckObject<ModelSystem>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                Vector4 arg1 = ToLua.ToVector4(L, 3);
                obj.SetMaterialProperty(arg0, arg1);
                return 0;
            }
            else if (count == 3 && TypeChecker.CheckTypes<Color>(L, 3))
            {
                ModelSystem obj = (ModelSystem)ToLua.CheckObject<ModelSystem>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                Color arg1 = ToLua.ToColor(L, 3);
                obj.SetMaterialProperty(arg0, arg1);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.ActorModule.ModelSystem.SetMaterialProperty");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23899AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearMaterialPropertyBlock(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ModelSystem obj = (ModelSystem)ToLua.CheckObject<ModelSystem>(L, 1);
            obj.ClearMaterialPropertyBlock();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2389B34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ScaleSettings(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ScaleSettings arg0 = ((ModelSystem)o).ScaleSettings;
            ToLua.Push(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ScaleSettings on a nil value"); }
    }

    // RVA: 0x2389CD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Prefab(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((ModelSystem)o).Prefab);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Prefab on a nil value"); }
    }

    // RVA: 0x2389E7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Root(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((ModelSystem)o).Root);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Root on a nil value"); }
    }

    // RVA: 0x238A024
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MaterialPropertyBlock(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            MaterialPropertyBlock arg0 = ((ModelSystem)o).MaterialPropertyBlock;
            ToLua.PushSealed(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MaterialPropertyBlock on a nil value"); }
    }
}
