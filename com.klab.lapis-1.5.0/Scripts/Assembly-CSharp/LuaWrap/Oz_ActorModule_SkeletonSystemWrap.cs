// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x2393104
using System;
using System.Collections.Generic;
using LuaInterface;
using Oz.ActorModule;
using Physical.RuntimeOpt;
using UnityEngine;

public class Oz_ActorModule_SkeletonSystemWrap
{
    // RVA: 0x2392BB4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SkeletonSystem), typeof(ModelSystem), null);
        L.RegFunction("New", _CreateOz_ActorModule_SkeletonSystem);
        L.RegFunction("Create", Create);
        L.RegFunction("Destroy", Destroy);
        L.RegFunction("DestroyExtraBone", DestroyExtraBone);
        L.RegFunction("Merge", Merge);
        L.RegFunction("GetBone", GetBone);
        L.RegFunction("SetupSkinningMeshRenderer", SetupSkinningMeshRenderer);
        L.RegFunction("LateUpdate", LateUpdate);
        L.RegFunction("ApplyBreastScale", ApplyBreastScale);
        L.RegFunction("ApplyHeelSetting", ApplyHeelSetting);
        L.RegFunction("SetSpringBoneDestory", SetSpringBoneDestory);
        L.RegFunction("SetSpringPreventRefresh", SetSpringPreventRefresh);
        L.RegFunction("SetSrpingBoneEnabled", SetSrpingBoneEnabled);
        L.RegFunction("SetSrpingBoneZlimit", SetSrpingBoneZlimit);
        L.RegFunction("SetupSpringParameter", SetupSpringParameter);
        L.RegFunction("ClearSpringParameter", ClearSpringParameter);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("ScaleSettings", get_ScaleSettings, null);
        L.EndClass();
    }

    // RVA: 0x2390584
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_ActorModule_SkeletonSystem(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 3)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.ActorModule.SkeletonSystem.New");
            Transform arg0 = (Transform)ToLua.CheckObject<Transform>(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            ScaleSettings arg2 = (ScaleSettings)ToLua.CheckObject<ScaleSettings>(L, 3);
            ToLua.PushObject(L, new SkeletonSystem(arg0, arg1, arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2390898
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Create(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SkeletonSystem obj = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
            obj.Create();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2390A4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Destroy(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SkeletonSystem obj = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
            obj.Destroy();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2390C00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DestroyExtraBone(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SkeletonSystem obj = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            obj.DestroyExtraBone(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2390DB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Merge(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            SkeletonSystem obj = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            Dictionary<string, Transform> arg1 = (Dictionary<string, Transform>)ToLua.CheckObject(L, 3, typeof(Dictionary<string, Transform>));
            List<Renderer> arg2 = (List<Renderer>)ToLua.CheckObject(L, 4, typeof(List<Renderer>));
            bool arg3 = LuaDLL.luaL_checkboolean(L, 5);
            obj.Merge(arg0, arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2391108
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetBone(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                SkeletonSystem obj = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
                int arg0 = (int)LuaDLL.lua_tonumber(L, 2);
                Transform ret = obj.GetBone(arg0);
                ToLua.Push(L, ret);
                return 1;
            }
            else if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                SkeletonSystem obj = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
                string arg0 = ToLua.ToString(L, 2);
                Transform ret = obj.GetBone(arg0);
                ToLua.Push(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.ActorModule.SkeletonSystem.GetBone");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23914D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetupSkinningMeshRenderer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SkeletonSystem obj = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
            SkinnedMeshRenderer arg0 = (SkinnedMeshRenderer)ToLua.CheckObject<SkinnedMeshRenderer>(L, 2);
            obj.SetupSkinningMeshRenderer(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23916D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LateUpdate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SkeletonSystem obj = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
            obj.LateUpdate();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2391858
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyBreastScale(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SkeletonSystem obj = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
            SkinnedMeshRenderer arg0 = (SkinnedMeshRenderer)ToLua.CheckObject<SkinnedMeshRenderer>(L, 2);
            obj.ApplyBreastScale(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2391A54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyHeelSetting(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            SkeletonSystem obj = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
            obj.ApplyHeelSetting(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2391C54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSpringBoneDestory(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SkeletonSystem obj = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
            obj.SetSpringBoneDestory();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2391DDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSpringPreventRefresh(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SkeletonSystem obj = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
            bool arg0 = LuaDLL.luaL_checkboolean(L, 2);
            obj.SetSpringPreventRefresh(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2391FB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSrpingBoneEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SkeletonSystem obj = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
            bool arg0 = LuaDLL.luaL_checkboolean(L, 2);
            obj.SetSrpingBoneEnabled(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2392184
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSrpingBoneZlimit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SkeletonSystem obj = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
            bool arg0 = LuaDLL.luaL_checkboolean(L, 2);
            obj.SetSrpingBoneZlimit(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2392358
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetupSpringParameter(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                SkeletonSystem obj = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
                SpringSetting arg0 = (SpringSetting)ToLua.CheckObject<SpringSetting>(L, 2);
                StringSpringBoneDictionary arg1;
                StringSpringColliderDictionary arg2;
                obj.SetupSpringParameter(arg0, out arg1, out arg2);
                ToLua.PushObject(L, arg1);
                ToLua.PushObject(L, arg2);
                return 2;
            }
            else if (count == 5)
            {
                SkeletonSystem obj = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
                SpringSetting arg0 = (SpringSetting)ToLua.CheckObject<SpringSetting>(L, 2);
                bool arg1 = LuaDLL.luaL_checkboolean(L, 5);
                StringSpringBoneDictionary arg2;
                StringSpringColliderDictionary arg3;
                obj.SetupSpringParameter(arg0, out arg2, out arg3, arg1);
                ToLua.PushObject(L, arg2);
                ToLua.PushObject(L, arg3);
                return 2;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.ActorModule.SkeletonSystem.SetupSpringParameter");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2392768
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearSpringParameter(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            SkeletonSystem obj = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
            Dictionary<string, SpringBone> arg0 = (Dictionary<string, SpringBone>)ToLua.CheckObject(L, 2, typeof(Dictionary<string, SpringBone>));
            Dictionary<string, SpringCollider> arg1 = (Dictionary<string, SpringCollider>)ToLua.CheckObject(L, 3, typeof(Dictionary<string, SpringCollider>));
            obj.ClearSpringParameter(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2392A14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ScaleSettings(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SkeletonSystem)o).ScaleSettings);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ScaleSettings on a nil value"); }
    }
}
