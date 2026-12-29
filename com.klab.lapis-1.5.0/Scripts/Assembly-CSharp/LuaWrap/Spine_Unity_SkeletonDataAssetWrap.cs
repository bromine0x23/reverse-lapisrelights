using System;
using LuaInterface;
using UnityEngine;
using Spine;
using Spine.Unity;
using System.Collections.Generic;
using UnityEngine.UI;

public class Spine_Unity_SkeletonDataAssetWrap
{
    // RVA: 0x1D62BAC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SkeletonDataAsset), typeof(ScriptableObject), null);
        L.RegFunction("CreateRuntimeInstance", CreateRuntimeInstance);
        L.RegFunction("Clear", Clear);
        L.RegFunction("GetAnimationStateData", GetAnimationStateData);
        L.RegFunction("GetSkeletonData", GetSkeletonData);
        L.RegFunction("FillStateData", FillStateData);
        L.RegFunction("New", _CreateSpine_Unity_SkeletonDataAsset);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("atlasAssets", get_atlasAssets, set_atlasAssets);
        L.RegVar("scale", get_scale, set_scale);
        L.RegVar("skeletonJSON", get_skeletonJSON, set_skeletonJSON);
        L.RegVar("isUpgradingBlendModeMaterials", get_isUpgradingBlendModeMaterials, set_isUpgradingBlendModeMaterials);
        L.RegVar("blendModeMaterials", get_blendModeMaterials, set_blendModeMaterials);
        L.RegVar("skeletonDataModifiers", get_skeletonDataModifiers, set_skeletonDataModifiers);
        L.RegVar("fromAnimation", get_fromAnimation, set_fromAnimation);
        L.RegVar("toAnimation", get_toAnimation, set_toAnimation);
        L.RegVar("duration", get_duration, set_duration);
        L.RegVar("defaultMix", get_defaultMix, set_defaultMix);
        L.RegVar("controller", get_controller, set_controller);
        L.RegVar("IsLoaded", get_IsLoaded, null);
        L.EndClass();
    }

    // RVA: 0x1D5F1B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSpine_Unity_SkeletonDataAsset(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Spine.Unity.SkeletonDataAsset.New");
            ToLua.Push(L, new SkeletonDataAsset());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D5F370
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CreateRuntimeInstance(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4 && TypeChecker.CheckTypes<AtlasAssetBase, bool, float>(L, 2))
            {
                ToLua.Push(L, SkeletonDataAsset.CreateRuntimeInstance((TextAsset)ToLua.CheckObject<TextAsset>(L, 1), (AtlasAssetBase)ToLua.ToObject(L, 2), LuaDLL.lua_toboolean(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<AtlasAssetBase, bool>(L, 2))
            {
                ToLua.Push(L, SkeletonDataAsset.CreateRuntimeInstance((TextAsset)ToLua.CheckObject<TextAsset>(L, 1), (AtlasAssetBase)ToLua.ToObject(L, 2), LuaDLL.lua_toboolean(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<AtlasAssetBase[], bool, float>(L, 2))
            {
                ToLua.Push(L, SkeletonDataAsset.CreateRuntimeInstance((TextAsset)ToLua.CheckObject<TextAsset>(L, 1), ToLua.ToObjectArray<AtlasAssetBase>(L, 2), LuaDLL.lua_toboolean(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<AtlasAssetBase[], bool>(L, 2))
            {
                ToLua.Push(L, SkeletonDataAsset.CreateRuntimeInstance((TextAsset)ToLua.CheckObject<TextAsset>(L, 1), ToLua.ToObjectArray<AtlasAssetBase>(L, 2), LuaDLL.lua_toboolean(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Spine.Unity.SkeletonDataAsset.CreateRuntimeInstance");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D5FAA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SkeletonDataAsset target = (SkeletonDataAsset)ToLua.CheckObject<SkeletonDataAsset>(L, 1);
            target.Clear();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D5FC30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAnimationStateData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SkeletonDataAsset target = (SkeletonDataAsset)ToLua.CheckObject<SkeletonDataAsset>(L, 1);
            ToLua.PushObject(L, target.GetAnimationStateData());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D5FDD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetSkeletonData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SkeletonDataAsset target = (SkeletonDataAsset)ToLua.CheckObject<SkeletonDataAsset>(L, 1);
            ToLua.PushObject(L, target.GetSkeletonData(LuaDLL.luaL_checkboolean(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D5FFBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FillStateData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SkeletonDataAsset target = (SkeletonDataAsset)ToLua.CheckObject<SkeletonDataAsset>(L, 1);
            target.FillStateData();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D60144
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushboolean(L, (UnityEngine.Object)ToLua.ToObject(L, 1) == (UnityEngine.Object)ToLua.ToObject(L, 2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D60388
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_atlasAssets(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SkeletonDataAsset)obj).atlasAssets);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index atlasAssets on a nil value"); }
    }

    // RVA: 0x1D60528
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_scale(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((SkeletonDataAsset)obj).scale);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index scale on a nil value"); }
    }

    // RVA: 0x1D606F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_skeletonJSON(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SkeletonDataAsset)obj).skeletonJSON);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index skeletonJSON on a nil value"); }
    }

    // RVA: 0x1D60898
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isUpgradingBlendModeMaterials(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((SkeletonDataAsset)obj).isUpgradingBlendModeMaterials);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isUpgradingBlendModeMaterials on a nil value"); }
    }

    // RVA: 0x1D60A60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_blendModeMaterials(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SkeletonDataAsset)obj).blendModeMaterials);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index blendModeMaterials on a nil value"); }
    }

    // RVA: 0x1D60C00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_skeletonDataModifiers(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((SkeletonDataAsset)obj).skeletonDataModifiers);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index skeletonDataModifiers on a nil value"); }
    }

    // RVA: 0x1D60DA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fromAnimation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SkeletonDataAsset)obj).fromAnimation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fromAnimation on a nil value"); }
    }

    // RVA: 0x1D60F48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_toAnimation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SkeletonDataAsset)obj).toAnimation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index toAnimation on a nil value"); }
    }

    // RVA: 0x1D610E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_duration(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SkeletonDataAsset)obj).duration);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index duration on a nil value"); }
    }

    // RVA: 0x1D61288
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultMix(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((SkeletonDataAsset)obj).defaultMix);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index defaultMix on a nil value"); }
    }

    // RVA: 0x1D61458
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_controller(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SkeletonDataAsset)obj).controller);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index controller on a nil value"); }
    }

    // RVA: 0x1D615F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsLoaded(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((SkeletonDataAsset)obj).IsLoaded);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsLoaded on a nil value"); }
    }

    // RVA: 0x1D617CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_atlasAssets(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonDataAsset)obj).atlasAssets = ToLua.CheckObjectArray<AtlasAssetBase>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index atlasAssets on a nil value"); }
    }

    // RVA: 0x1D61978
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_scale(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonDataAsset)obj).scale = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index scale on a nil value"); }
    }

    // RVA: 0x1D61B44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_skeletonJSON(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonDataAsset)obj).skeletonJSON = (TextAsset)ToLua.CheckObject<TextAsset>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index skeletonJSON on a nil value"); }
    }

    // RVA: 0x1D61D2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isUpgradingBlendModeMaterials(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonDataAsset)obj).isUpgradingBlendModeMaterials = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isUpgradingBlendModeMaterials on a nil value"); }
    }

    // RVA: 0x1D61EF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_blendModeMaterials(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonDataAsset)obj).blendModeMaterials = (BlendModeMaterials)ToLua.CheckObject<BlendModeMaterials>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index blendModeMaterials on a nil value"); }
    }

    // RVA: 0x1D620E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_skeletonDataModifiers(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonDataAsset)obj).skeletonDataModifiers = (List<SkeletonDataModifierAsset>)ToLua.CheckObject(L, 2, typeof(List<SkeletonDataModifierAsset>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index skeletonDataModifiers on a nil value"); }
    }

    // RVA: 0x1D62304
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fromAnimation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonDataAsset)obj).fromAnimation = ToLua.CheckStringArray(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fromAnimation on a nil value"); }
    }

    // RVA: 0x1D624A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_toAnimation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonDataAsset)obj).toAnimation = ToLua.CheckStringArray(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index toAnimation on a nil value"); }
    }

    // RVA: 0x1D6264C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_duration(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonDataAsset)obj).duration = ToLua.CheckNumberArray<float>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index duration on a nil value"); }
    }

    // RVA: 0x1D627F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_defaultMix(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonDataAsset)obj).defaultMix = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index defaultMix on a nil value"); }
    }

    // RVA: 0x1D629C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_controller(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonDataAsset)obj).controller = (RuntimeAnimatorController)ToLua.CheckObject<RuntimeAnimatorController>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index controller on a nil value"); }
    }

    // RVA: 0x1D63334
    public Spine_Unity_SkeletonDataAssetWrap() { }
}
