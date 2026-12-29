using System;
using LuaInterface;
using UnityEngine;
using Spine;
using Spine.Unity;
using System.Collections.Generic;
using UnityEngine.UI;

public class Spine_Unity_SkeletonGraphicWrap
{
    // RVA: 0x1D6C1B0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SkeletonGraphic), typeof(MaskableGraphic), null);
        L.RegFunction("NewSkeletonGraphicGameObject", NewSkeletonGraphicGameObject);
        L.RegFunction("AddSkeletonGraphicComponent", AddSkeletonGraphicComponent);
        L.RegFunction("Rebuild", Rebuild);
        L.RegFunction("Update", Update);
        L.RegFunction("LateUpdate", LateUpdate);
        L.RegFunction("OnBecameVisible", OnBecameVisible);
        L.RegFunction("OnBecameInvisible", OnBecameInvisible);
        L.RegFunction("ReapplySeparatorSlotNames", ReapplySeparatorSlotNames);
        L.RegFunction("GetLastMesh", GetLastMesh);
        L.RegFunction("MatchRectTransformWithBounds", MatchRectTransformWithBounds);
        L.RegFunction("Clear", Clear);
        L.RegFunction("TrimRenderers", TrimRenderers);
        L.RegFunction("Initialize", Initialize);
        L.RegFunction("UpdateMesh", UpdateMesh);
        L.RegFunction("HasMultipleSubmeshInstructions", HasMultipleSubmeshInstructions);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("skeletonDataAsset", get_skeletonDataAsset, set_skeletonDataAsset);
        L.RegVar("initialSkinName", get_initialSkinName, set_initialSkinName);
        L.RegVar("initialFlipX", get_initialFlipX, set_initialFlipX);
        L.RegVar("initialFlipY", get_initialFlipY, set_initialFlipY);
        L.RegVar("startingAnimation", get_startingAnimation, set_startingAnimation);
        L.RegVar("startingLoop", get_startingLoop, set_startingLoop);
        L.RegVar("timeScale", get_timeScale, set_timeScale);
        L.RegVar("freeze", get_freeze, set_freeze);
        L.RegVar("updateWhenInvisible", get_updateWhenInvisible, set_updateWhenInvisible);
        L.RegVar("unscaledTime", get_unscaledTime, set_unscaledTime);
        L.RegVar("allowMultipleCanvasRenderers", get_allowMultipleCanvasRenderers, set_allowMultipleCanvasRenderers);
        L.RegVar("canvasRenderers", get_canvasRenderers, set_canvasRenderers);
        L.RegVar("SeparatorPartGameObjectName", get_SeparatorPartGameObjectName, null);
        L.RegVar("separatorSlots", get_separatorSlots, null);
        L.RegVar("enableSeparatorSlots", get_enableSeparatorSlots, set_enableSeparatorSlots);
        L.RegVar("updateSeparatorPartLocation", get_updateSeparatorPartLocation, set_updateSeparatorPartLocation);
        L.RegVar("SkeletonDataAsset", get_SkeletonDataAsset, null);
        L.RegVar("UpdateMode", get_UpdateMode, set_UpdateMode);
        L.RegVar("SeparatorParts", get_SeparatorParts, null);
        L.RegVar("CustomTextureOverride", get_CustomTextureOverride, null);
        L.RegVar("CustomMaterialOverride", get_CustomMaterialOverride, null);
        L.RegVar("OverrideTexture", get_OverrideTexture, set_OverrideTexture);
        L.RegVar("mainTexture", get_mainTexture, null);
        L.RegVar("Skeleton", get_Skeleton, set_Skeleton);
        L.RegVar("SkeletonData", get_SkeletonData, null);
        L.RegVar("IsValid", get_IsValid, null);
        L.RegVar("AnimationState", get_AnimationState, null);
        L.RegVar("MeshGenerator", get_MeshGenerator, null);
        L.RegVar("OnRebuild", get_OnRebuild, set_OnRebuild);
        L.RegVar("OnMeshAndMaterialsUpdated", get_OnMeshAndMaterialsUpdated, set_OnMeshAndMaterialsUpdated);
        L.RegVar("BeforeApply", get_BeforeApply, set_BeforeApply);
        L.RegVar("UpdateLocal", get_UpdateLocal, set_UpdateLocal);
        L.RegVar("UpdateWorld", get_UpdateWorld, set_UpdateWorld);
        L.RegVar("UpdateComplete", get_UpdateComplete, set_UpdateComplete);
        L.RegVar("OnPostProcessVertices", get_OnPostProcessVertices, set_OnPostProcessVertices);
        L.RegFunction("SkeletonRendererDelegate", Spine_Unity_SkeletonGraphic_SkeletonRendererDelegate);
        L.EndClass();
    }

    // RVA: 0x1D6333C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int NewSkeletonGraphicGameObject(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ToLua.Push(L, SkeletonGraphic.NewSkeletonGraphicGameObject((SkeletonDataAsset)ToLua.CheckObject<SkeletonDataAsset>(L, 1), (Transform)ToLua.CheckObject<Transform>(L, 2), (Material)ToLua.CheckObject<Material>(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D635A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddSkeletonGraphicComponent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ToLua.Push(L, SkeletonGraphic.AddSkeletonGraphicComponent((GameObject)ToLua.CheckObject(L, 1, typeof(GameObject)), (SkeletonDataAsset)ToLua.CheckObject<SkeletonDataAsset>(L, 2), (Material)ToLua.CheckObject<Material>(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D63834
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Rebuild(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject<SkeletonGraphic>(L, 1);
            target.Rebuild((CanvasUpdate)ToLua.CheckObject(L, 2, typeof(CanvasUpdate)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D63A8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Update(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject<SkeletonGraphic>(L, 1);
                target.Update((float)LuaDLL.luaL_checknumber(L, 2));
                return 0;
            }
            if (count == 1)
            {
                SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject<SkeletonGraphic>(L, 1);
                target.Update();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Spine.Unity.SkeletonGraphic.Update");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D63DB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LateUpdate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject<SkeletonGraphic>(L, 1);
            target.LateUpdate();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D63F40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnBecameVisible(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject<SkeletonGraphic>(L, 1);
            target.OnBecameVisible();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D640C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnBecameInvisible(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject<SkeletonGraphic>(L, 1);
            target.OnBecameInvisible();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D64250
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ReapplySeparatorSlotNames(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject<SkeletonGraphic>(L, 1);
            target.ReapplySeparatorSlotNames();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D643D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetLastMesh(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject<SkeletonGraphic>(L, 1);
            ToLua.PushSealed(L, target.GetLastMesh());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D64580
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MatchRectTransformWithBounds(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject<SkeletonGraphic>(L, 1);
            LuaDLL.lua_pushboolean(L, target.MatchRectTransformWithBounds());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D64744
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject<SkeletonGraphic>(L, 1);
            target.Clear();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D648CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrimRenderers(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject<SkeletonGraphic>(L, 1);
            target.TrimRenderers();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D64A54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Initialize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject<SkeletonGraphic>(L, 1);
            target.Initialize(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D64C28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateMesh(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject<SkeletonGraphic>(L, 1);
                target.UpdateMesh(LuaDLL.luaL_checkboolean(L, 2));
                return 0;
            }
            if (count == 1)
            {
                SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject<SkeletonGraphic>(L, 1);
                target.UpdateMesh();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Spine.Unity.SkeletonGraphic.UpdateMesh");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D64EF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int HasMultipleSubmeshInstructions(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject<SkeletonGraphic>(L, 1);
            LuaDLL.lua_pushboolean(L, target.HasMultipleSubmeshInstructions());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D650BC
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

    // RVA: 0x1D65300
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_skeletonDataAsset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SkeletonGraphic)obj).skeletonDataAsset);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index skeletonDataAsset on a nil value"); }
    }

    // RVA: 0x1D654A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_initialSkinName(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((SkeletonGraphic)obj).initialSkinName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index initialSkinName on a nil value"); }
    }

    // RVA: 0x1D65664
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_initialFlipX(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((SkeletonGraphic)obj).initialFlipX);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index initialFlipX on a nil value"); }
    }

    // RVA: 0x1D6582C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_initialFlipY(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((SkeletonGraphic)obj).initialFlipY);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index initialFlipY on a nil value"); }
    }

    // RVA: 0x1D659F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_startingAnimation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((SkeletonGraphic)obj).startingAnimation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index startingAnimation on a nil value"); }
    }

    // RVA: 0x1D65BB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_startingLoop(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((SkeletonGraphic)obj).startingLoop);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index startingLoop on a nil value"); }
    }

    // RVA: 0x1D65D80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_timeScale(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((SkeletonGraphic)obj).timeScale);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index timeScale on a nil value"); }
    }

    // RVA: 0x1D65F50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_freeze(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((SkeletonGraphic)obj).freeze);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index freeze on a nil value"); }
    }

    // RVA: 0x1D66118
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_updateWhenInvisible(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SkeletonGraphic)obj).updateWhenInvisible);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index updateWhenInvisible on a nil value"); }
    }

    // RVA: 0x1D662D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_unscaledTime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((SkeletonGraphic)obj).unscaledTime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index unscaledTime on a nil value"); }
    }

    // RVA: 0x1D6649C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_allowMultipleCanvasRenderers(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((SkeletonGraphic)obj).allowMultipleCanvasRenderers);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index allowMultipleCanvasRenderers on a nil value"); }
    }

    // RVA: 0x1D66664
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_canvasRenderers(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((SkeletonGraphic)obj).canvasRenderers);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index canvasRenderers on a nil value"); }
    }

    // RVA: 0x1D6680C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SeparatorPartGameObjectName(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, SkeletonGraphic.SeparatorPartGameObjectName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D66938
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_separatorSlots(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((SkeletonGraphic)obj).separatorSlots);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index separatorSlots on a nil value"); }
    }

    // RVA: 0x1D66AE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_enableSeparatorSlots(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((SkeletonGraphic)obj).enableSeparatorSlots);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index enableSeparatorSlots on a nil value"); }
    }

    // RVA: 0x1D66CA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_updateSeparatorPartLocation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((SkeletonGraphic)obj).updateSeparatorPartLocation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index updateSeparatorPartLocation on a nil value"); }
    }

    // RVA: 0x1D66E70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SkeletonDataAsset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SkeletonGraphic)obj).SkeletonDataAsset);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index SkeletonDataAsset on a nil value"); }
    }

    // RVA: 0x1D67010
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UpdateMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SkeletonGraphic)obj).UpdateMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index UpdateMode on a nil value"); }
    }

    // RVA: 0x1D671CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SeparatorParts(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((SkeletonGraphic)obj).SeparatorParts);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index SeparatorParts on a nil value"); }
    }

    // RVA: 0x1D67374
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CustomTextureOverride(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((SkeletonGraphic)obj).CustomTextureOverride);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index CustomTextureOverride on a nil value"); }
    }

    // RVA: 0x1D6751C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CustomMaterialOverride(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((SkeletonGraphic)obj).CustomMaterialOverride);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index CustomMaterialOverride on a nil value"); }
    }

    // RVA: 0x1D676C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OverrideTexture(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SkeletonGraphic)obj).OverrideTexture);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index OverrideTexture on a nil value"); }
    }

    // RVA: 0x1D67864
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mainTexture(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SkeletonGraphic)obj).mainTexture);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index mainTexture on a nil value"); }
    }

    // RVA: 0x1D67A48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Skeleton(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SkeletonGraphic)obj).Skeleton);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Skeleton on a nil value"); }
    }

    // RVA: 0x1D67BF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SkeletonData(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SkeletonGraphic)obj).SkeletonData);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index SkeletonData on a nil value"); }
    }

    // RVA: 0x1D67DA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsValid(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((SkeletonGraphic)obj).IsValid);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsValid on a nil value"); }
    }

    // RVA: 0x1D67F7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AnimationState(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SkeletonGraphic)obj).AnimationState);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index AnimationState on a nil value"); }
    }

    // RVA: 0x1D6812C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MeshGenerator(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SkeletonGraphic)obj).MeshGenerator);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index MeshGenerator on a nil value"); }
    }

    // RVA: 0x1D682CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnRebuild(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(SkeletonGraphic.SkeletonRendererDelegate)));
        return 1;
    }

    // RVA: 0x1D683A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnMeshAndMaterialsUpdated(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(SkeletonGraphic.SkeletonRendererDelegate)));
        return 1;
    }

    // RVA: 0x1D68484
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_BeforeApply(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(UpdateBonesDelegate)));
        return 1;
    }

    // RVA: 0x1D68560
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UpdateLocal(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(UpdateBonesDelegate)));
        return 1;
    }

    // RVA: 0x1D6863C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UpdateWorld(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(UpdateBonesDelegate)));
        return 1;
    }

    // RVA: 0x1D68718
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UpdateComplete(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(UpdateBonesDelegate)));
        return 1;
    }

    // RVA: 0x1D687F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnPostProcessVertices(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(MeshGeneratorDelegate)));
        return 1;
    }

    // RVA: 0x1D688D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_skeletonDataAsset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonGraphic)obj).skeletonDataAsset = (SkeletonDataAsset)ToLua.CheckObject<SkeletonDataAsset>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index skeletonDataAsset on a nil value"); }
    }

    // RVA: 0x1D68AB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_initialSkinName(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonGraphic)obj).initialSkinName = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index initialSkinName on a nil value"); }
    }

    // RVA: 0x1D68C5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_initialFlipX(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonGraphic)obj).initialFlipX = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index initialFlipX on a nil value"); }
    }

    // RVA: 0x1D68E28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_initialFlipY(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonGraphic)obj).initialFlipY = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index initialFlipY on a nil value"); }
    }

    // RVA: 0x1D68FF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_startingAnimation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonGraphic)obj).startingAnimation = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index startingAnimation on a nil value"); }
    }

    // RVA: 0x1D69198
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_startingLoop(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonGraphic)obj).startingLoop = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index startingLoop on a nil value"); }
    }

    // RVA: 0x1D69364
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_timeScale(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonGraphic)obj).timeScale = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index timeScale on a nil value"); }
    }

    // RVA: 0x1D69530
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_freeze(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonGraphic)obj).freeze = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index freeze on a nil value"); }
    }

    // RVA: 0x1D696FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_updateWhenInvisible(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonGraphic)obj).updateWhenInvisible = (UpdateMode)ToLua.CheckObject(L, 2, typeof(UpdateMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index updateWhenInvisible on a nil value"); }
    }

    // RVA: 0x1D69918
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_unscaledTime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonGraphic)obj).unscaledTime = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index unscaledTime on a nil value"); }
    }

    // RVA: 0x1D69AE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_allowMultipleCanvasRenderers(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonGraphic)obj).allowMultipleCanvasRenderers = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index allowMultipleCanvasRenderers on a nil value"); }
    }

    // RVA: 0x1D69CB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_canvasRenderers(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonGraphic)obj).canvasRenderers = (List<CanvasRenderer>)ToLua.CheckObject(L, 2, typeof(List<CanvasRenderer>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index canvasRenderers on a nil value"); }
    }

    // RVA: 0x1D69ED4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_enableSeparatorSlots(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonGraphic)obj).enableSeparatorSlots = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index enableSeparatorSlots on a nil value"); }
    }

    // RVA: 0x1D6A0A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_updateSeparatorPartLocation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonGraphic)obj).updateSeparatorPartLocation = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index updateSeparatorPartLocation on a nil value"); }
    }

    // RVA: 0x1D6A26C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_UpdateMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonGraphic)obj).UpdateMode = (UpdateMode)ToLua.CheckObject(L, 2, typeof(UpdateMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index UpdateMode on a nil value"); }
    }

    // RVA: 0x1D6A488
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OverrideTexture(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonGraphic)obj).OverrideTexture = (Texture)ToLua.CheckObject<Texture>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index OverrideTexture on a nil value"); }
    }

    // RVA: 0x1D6A684
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Skeleton(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((SkeletonGraphic)obj).Skeleton = (Skeleton)ToLua.CheckObject<Skeleton>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Skeleton on a nil value"); }
    }

    // RVA: 0x1D6A86C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnRebuild(IntPtr L)
    {
        try
        {
            SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject(L, 1, typeof(SkeletonGraphic));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'Spine.Unity.SkeletonGraphic.OnRebuild' can only appear on the left hand side of += or -= when used outside of the type 'Spine.Unity.SkeletonGraphic'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.OnRebuild += (SkeletonGraphic.SkeletonRendererDelegate)ev.func;
            else if (ev.op == EventOp.Sub)
                target.OnRebuild -= (SkeletonGraphic.SkeletonRendererDelegate)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D6ABB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnMeshAndMaterialsUpdated(IntPtr L)
    {
        try
        {
            SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject(L, 1, typeof(SkeletonGraphic));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'Spine.Unity.SkeletonGraphic.OnMeshAndMaterialsUpdated' can only appear on the left hand side of += or -= when used outside of the type 'Spine.Unity.SkeletonGraphic'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.OnMeshAndMaterialsUpdated += (SkeletonGraphic.SkeletonRendererDelegate)ev.func;
            else if (ev.op == EventOp.Sub)
                target.OnMeshAndMaterialsUpdated -= (SkeletonGraphic.SkeletonRendererDelegate)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D6AEF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_BeforeApply(IntPtr L)
    {
        try
        {
            SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject(L, 1, typeof(SkeletonGraphic));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'Spine.Unity.SkeletonGraphic.BeforeApply' can only appear on the left hand side of += or -= when used outside of the type 'Spine.Unity.SkeletonGraphic'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.BeforeApply += (UpdateBonesDelegate)ev.func;
            else if (ev.op == EventOp.Sub)
                target.BeforeApply -= (UpdateBonesDelegate)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D6B238
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_UpdateLocal(IntPtr L)
    {
        try
        {
            SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject(L, 1, typeof(SkeletonGraphic));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'Spine.Unity.SkeletonGraphic.UpdateLocal' can only appear on the left hand side of += or -= when used outside of the type 'Spine.Unity.SkeletonGraphic'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.UpdateLocal += (UpdateBonesDelegate)ev.func;
            else if (ev.op == EventOp.Sub)
                target.UpdateLocal -= (UpdateBonesDelegate)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D6B57C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_UpdateWorld(IntPtr L)
    {
        try
        {
            SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject(L, 1, typeof(SkeletonGraphic));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'Spine.Unity.SkeletonGraphic.UpdateWorld' can only appear on the left hand side of += or -= when used outside of the type 'Spine.Unity.SkeletonGraphic'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.UpdateWorld += (UpdateBonesDelegate)ev.func;
            else if (ev.op == EventOp.Sub)
                target.UpdateWorld -= (UpdateBonesDelegate)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D6B8C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_UpdateComplete(IntPtr L)
    {
        try
        {
            SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject(L, 1, typeof(SkeletonGraphic));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'Spine.Unity.SkeletonGraphic.UpdateComplete' can only appear on the left hand side of += or -= when used outside of the type 'Spine.Unity.SkeletonGraphic'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.UpdateComplete += (UpdateBonesDelegate)ev.func;
            else if (ev.op == EventOp.Sub)
                target.UpdateComplete -= (UpdateBonesDelegate)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D6BC04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnPostProcessVertices(IntPtr L)
    {
        try
        {
            SkeletonGraphic target = (SkeletonGraphic)ToLua.CheckObject(L, 1, typeof(SkeletonGraphic));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'Spine.Unity.SkeletonGraphic.OnPostProcessVertices' can only appear on the left hand side of += or -= when used outside of the type 'Spine.Unity.SkeletonGraphic'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.OnPostProcessVertices += (MeshGeneratorDelegate)ev.func;
            else if (ev.op == EventOp.Sub)
                target.OnPostProcessVertices -= (MeshGeneratorDelegate)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D6BF48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Spine_Unity_SkeletonGraphic_SkeletonRendererDelegate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ToLua.Push(L, DelegateTraits<SkeletonGraphic.SkeletonRendererDelegate>.Create(func));
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ToLua.Push(L, DelegateTraits<SkeletonGraphic.SkeletonRendererDelegate>.Create(func, table));
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D6D3A8
    public Spine_Unity_SkeletonGraphicWrap() { }
}
