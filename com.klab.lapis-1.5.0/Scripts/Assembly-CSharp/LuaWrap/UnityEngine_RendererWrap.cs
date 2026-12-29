using System;
using LuaInterface;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.Experimental.Rendering;

public class UnityEngine_RendererWrap
{
    // RVA: 0x2402DB4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Renderer), typeof(Component), null);
        L.RegFunction("HasPropertyBlock", HasPropertyBlock);
        L.RegFunction("SetPropertyBlock", SetPropertyBlock);
        L.RegFunction("GetPropertyBlock", GetPropertyBlock);
        L.RegFunction("GetMaterials", GetMaterials);
        L.RegFunction("GetSharedMaterials", GetSharedMaterials);
        L.RegFunction("GetClosestReflectionProbes", GetClosestReflectionProbes);
        L.RegFunction("New", _CreateUnityEngine_Renderer);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("bounds", get_bounds, null);
        L.RegVar("enabled", get_enabled, set_enabled);
        L.RegVar("isVisible", get_isVisible, null);
        L.RegVar("shadowCastingMode", get_shadowCastingMode, set_shadowCastingMode);
        L.RegVar("receiveShadows", get_receiveShadows, set_receiveShadows);
        L.RegVar("forceRenderingOff", get_forceRenderingOff, set_forceRenderingOff);
        L.RegVar("motionVectorGenerationMode", get_motionVectorGenerationMode, set_motionVectorGenerationMode);
        L.RegVar("lightProbeUsage", get_lightProbeUsage, set_lightProbeUsage);
        L.RegVar("reflectionProbeUsage", get_reflectionProbeUsage, set_reflectionProbeUsage);
        L.RegVar("renderingLayerMask", get_renderingLayerMask, set_renderingLayerMask);
        L.RegVar("rendererPriority", get_rendererPriority, set_rendererPriority);
        L.RegVar("rayTracingMode", get_rayTracingMode, set_rayTracingMode);
        L.RegVar("sortingLayerName", get_sortingLayerName, set_sortingLayerName);
        L.RegVar("sortingLayerID", get_sortingLayerID, set_sortingLayerID);
        L.RegVar("sortingOrder", get_sortingOrder, set_sortingOrder);
        L.RegVar("allowOcclusionWhenDynamic", get_allowOcclusionWhenDynamic, set_allowOcclusionWhenDynamic);
        L.RegVar("isPartOfStaticBatch", get_isPartOfStaticBatch, null);
        L.RegVar("worldToLocalMatrix", get_worldToLocalMatrix, null);
        L.RegVar("localToWorldMatrix", get_localToWorldMatrix, null);
        L.RegVar("lightProbeProxyVolumeOverride", get_lightProbeProxyVolumeOverride, set_lightProbeProxyVolumeOverride);
        L.RegVar("probeAnchor", get_probeAnchor, set_probeAnchor);
        L.RegVar("lightmapIndex", get_lightmapIndex, set_lightmapIndex);
        L.RegVar("realtimeLightmapIndex", get_realtimeLightmapIndex, set_realtimeLightmapIndex);
        L.RegVar("lightmapScaleOffset", get_lightmapScaleOffset, set_lightmapScaleOffset);
        L.RegVar("realtimeLightmapScaleOffset", get_realtimeLightmapScaleOffset, set_realtimeLightmapScaleOffset);
        L.RegVar("materials", get_materials, set_materials);
        L.RegVar("material", get_material, set_material);
        L.RegVar("sharedMaterial", get_sharedMaterial, set_sharedMaterial);
        L.RegVar("sharedMaterials", get_sharedMaterials, set_sharedMaterials);
        L.EndClass();
    }

    // RVA: 0x23FB860
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Renderer(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.Renderer.New");
            ToLua.Push(L, new Renderer());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23FBA18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int HasPropertyBlock(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Renderer target = (Renderer)ToLua.CheckObject<Renderer>(L, 1);
            LuaDLL.lua_pushboolean(L, target.HasPropertyBlock());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23FBBDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetPropertyBlock(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Renderer target = (Renderer)ToLua.CheckObject<Renderer>(L, 1);
                target.SetPropertyBlock((MaterialPropertyBlock)ToLua.CheckObject(L, 2, typeof(MaterialPropertyBlock)), (int)LuaDLL.luaL_checknumber(L, 3));
                return 0;
            }
            if (count == 2)
            {
                Renderer target = (Renderer)ToLua.CheckObject<Renderer>(L, 1);
                target.SetPropertyBlock((MaterialPropertyBlock)ToLua.CheckObject(L, 2, typeof(MaterialPropertyBlock)));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Renderer.SetPropertyBlock");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23FBFB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPropertyBlock(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Renderer target = (Renderer)ToLua.CheckObject<Renderer>(L, 1);
                target.GetPropertyBlock((MaterialPropertyBlock)ToLua.CheckObject(L, 2, typeof(MaterialPropertyBlock)), (int)LuaDLL.luaL_checknumber(L, 3));
                return 0;
            }
            if (count == 2)
            {
                Renderer target = (Renderer)ToLua.CheckObject<Renderer>(L, 1);
                target.GetPropertyBlock((MaterialPropertyBlock)ToLua.CheckObject(L, 2, typeof(MaterialPropertyBlock)));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Renderer.GetPropertyBlock");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23FC38C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetMaterials(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Renderer target = (Renderer)ToLua.CheckObject<Renderer>(L, 1);
            target.GetMaterials((List<Material>)ToLua.CheckObject(L, 2, typeof(List<Material>)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23FC5C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetSharedMaterials(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Renderer target = (Renderer)ToLua.CheckObject<Renderer>(L, 1);
            target.GetSharedMaterials((List<Material>)ToLua.CheckObject(L, 2, typeof(List<Material>)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23FC7FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetClosestReflectionProbes(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Renderer target = (Renderer)ToLua.CheckObject<Renderer>(L, 1);
            target.GetClosestReflectionProbes((List<ReflectionProbeBlendInfo>)ToLua.CheckObject(L, 2, typeof(List<ReflectionProbeBlendInfo>)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23FCA34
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

    // RVA: 0x23FCC78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_bounds(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Renderer)obj).bounds);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index bounds on a nil value"); }
    }

    // RVA: 0x23FCE3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_enabled(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Renderer)obj).enabled);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index enabled on a nil value"); }
    }

    // RVA: 0x23FD010
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isVisible(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Renderer)obj).isVisible);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isVisible on a nil value"); }
    }

    // RVA: 0x23FD1E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shadowCastingMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Renderer)obj).shadowCastingMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shadowCastingMode on a nil value"); }
    }

    // RVA: 0x23FD3B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_receiveShadows(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Renderer)obj).receiveShadows);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index receiveShadows on a nil value"); }
    }

    // RVA: 0x23FD584
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_forceRenderingOff(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Renderer)obj).forceRenderingOff);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index forceRenderingOff on a nil value"); }
    }

    // RVA: 0x23FD758
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_motionVectorGenerationMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Renderer)obj).motionVectorGenerationMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index motionVectorGenerationMode on a nil value"); }
    }

    // RVA: 0x23FD924
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_lightProbeUsage(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Renderer)obj).lightProbeUsage);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lightProbeUsage on a nil value"); }
    }

    // RVA: 0x23FDAF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_reflectionProbeUsage(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Renderer)obj).reflectionProbeUsage);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index reflectionProbeUsage on a nil value"); }
    }

    // RVA: 0x23FDCBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_renderingLayerMask(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Renderer)obj).renderingLayerMask);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index renderingLayerMask on a nil value"); }
    }

    // RVA: 0x23FDE90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rendererPriority(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Renderer)obj).rendererPriority);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rendererPriority on a nil value"); }
    }

    // RVA: 0x23FE064
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rayTracingMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Renderer)obj).rayTracingMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rayTracingMode on a nil value"); }
    }

    // RVA: 0x23FE230
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sortingLayerName(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Renderer)obj).sortingLayerName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sortingLayerName on a nil value"); }
    }

    // RVA: 0x23FE404
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sortingLayerID(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Renderer)obj).sortingLayerID);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sortingLayerID on a nil value"); }
    }

    // RVA: 0x23FE5D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sortingOrder(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Renderer)obj).sortingOrder);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sortingOrder on a nil value"); }
    }

    // RVA: 0x23FE7AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_allowOcclusionWhenDynamic(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Renderer)obj).allowOcclusionWhenDynamic);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index allowOcclusionWhenDynamic on a nil value"); }
    }

    // RVA: 0x23FE980
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isPartOfStaticBatch(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Renderer)obj).isPartOfStaticBatch);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isPartOfStaticBatch on a nil value"); }
    }

    // RVA: 0x23FEB54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_worldToLocalMatrix(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((Renderer)obj).worldToLocalMatrix);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index worldToLocalMatrix on a nil value"); }
    }

    // RVA: 0x23FED20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_localToWorldMatrix(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((Renderer)obj).localToWorldMatrix);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index localToWorldMatrix on a nil value"); }
    }

    // RVA: 0x23FEEEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_lightProbeProxyVolumeOverride(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((Renderer)obj).lightProbeProxyVolumeOverride);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lightProbeProxyVolumeOverride on a nil value"); }
    }

    // RVA: 0x23FF0A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_probeAnchor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Renderer)obj).probeAnchor);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index probeAnchor on a nil value"); }
    }

    // RVA: 0x23FF254
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_lightmapIndex(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Renderer)obj).lightmapIndex);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lightmapIndex on a nil value"); }
    }

    // RVA: 0x23FF428
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_realtimeLightmapIndex(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Renderer)obj).realtimeLightmapIndex);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index realtimeLightmapIndex on a nil value"); }
    }

    // RVA: 0x23FF5FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_lightmapScaleOffset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Renderer)obj).lightmapScaleOffset);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lightmapScaleOffset on a nil value"); }
    }

    // RVA: 0x23FF7A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_realtimeLightmapScaleOffset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Renderer)obj).realtimeLightmapScaleOffset);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index realtimeLightmapScaleOffset on a nil value"); }
    }

    // RVA: 0x23FF954
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_materials(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Renderer)obj).materials);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index materials on a nil value"); }
    }

    // RVA: 0x23FFB04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_material(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Renderer)obj).material);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index material on a nil value"); }
    }

    // RVA: 0x23FFCB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sharedMaterial(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Renderer)obj).sharedMaterial);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sharedMaterial on a nil value"); }
    }

    // RVA: 0x23FFE64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sharedMaterials(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Renderer)obj).sharedMaterials);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sharedMaterials on a nil value"); }
    }

    // RVA: 0x2400014
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_enabled(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).enabled = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index enabled on a nil value"); }
    }

    // RVA: 0x24001E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shadowCastingMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).shadowCastingMode = (ShadowCastingMode)ToLua.CheckObject(L, 2, typeof(ShadowCastingMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shadowCastingMode on a nil value"); }
    }

    // RVA: 0x240040C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_receiveShadows(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).receiveShadows = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index receiveShadows on a nil value"); }
    }

    // RVA: 0x24005E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_forceRenderingOff(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).forceRenderingOff = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index forceRenderingOff on a nil value"); }
    }

    // RVA: 0x24007B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_motionVectorGenerationMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).motionVectorGenerationMode = (MotionVectorGenerationMode)ToLua.CheckObject(L, 2, typeof(MotionVectorGenerationMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index motionVectorGenerationMode on a nil value"); }
    }

    // RVA: 0x24009D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_lightProbeUsage(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).lightProbeUsage = (LightProbeUsage)ToLua.CheckObject(L, 2, typeof(LightProbeUsage));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lightProbeUsage on a nil value"); }
    }

    // RVA: 0x2400BFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_reflectionProbeUsage(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).reflectionProbeUsage = (ReflectionProbeUsage)ToLua.CheckObject(L, 2, typeof(ReflectionProbeUsage));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index reflectionProbeUsage on a nil value"); }
    }

    // RVA: 0x2400E20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_renderingLayerMask(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).renderingLayerMask = (uint)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index renderingLayerMask on a nil value"); }
    }

    // RVA: 0x2401004
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_rendererPriority(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).rendererPriority = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rendererPriority on a nil value"); }
    }

    // RVA: 0x24011D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_rayTracingMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).rayTracingMode = (RayTracingMode)ToLua.CheckObject(L, 2, typeof(RayTracingMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rayTracingMode on a nil value"); }
    }

    // RVA: 0x24013FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sortingLayerName(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).sortingLayerName = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sortingLayerName on a nil value"); }
    }

    // RVA: 0x24015B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sortingLayerID(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).sortingLayerID = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sortingLayerID on a nil value"); }
    }

    // RVA: 0x2401784
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sortingOrder(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).sortingOrder = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sortingOrder on a nil value"); }
    }

    // RVA: 0x2401958
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_allowOcclusionWhenDynamic(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).allowOcclusionWhenDynamic = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index allowOcclusionWhenDynamic on a nil value"); }
    }

    // RVA: 0x2401B2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_lightProbeProxyVolumeOverride(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).lightProbeProxyVolumeOverride = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lightProbeProxyVolumeOverride on a nil value"); }
    }

    // RVA: 0x2401D48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_probeAnchor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).probeAnchor = (Transform)ToLua.CheckObject<Transform>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index probeAnchor on a nil value"); }
    }

    // RVA: 0x2401F44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_lightmapIndex(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).lightmapIndex = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lightmapIndex on a nil value"); }
    }

    // RVA: 0x2402118
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_realtimeLightmapIndex(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).realtimeLightmapIndex = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index realtimeLightmapIndex on a nil value"); }
    }

    // RVA: 0x24022EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_lightmapScaleOffset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).lightmapScaleOffset = ToLua.ToVector4(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lightmapScaleOffset on a nil value"); }
    }

    // RVA: 0x2402498
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_realtimeLightmapScaleOffset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).realtimeLightmapScaleOffset = ToLua.ToVector4(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index realtimeLightmapScaleOffset on a nil value"); }
    }

    // RVA: 0x2402644
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_materials(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).materials = ToLua.CheckObjectArray<Material>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index materials on a nil value"); }
    }

    // RVA: 0x2402800
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_material(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).material = (Material)ToLua.CheckObject<Material>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index material on a nil value"); }
    }

    // RVA: 0x24029FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sharedMaterial(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).sharedMaterial = (Material)ToLua.CheckObject<Material>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sharedMaterial on a nil value"); }
    }

    // RVA: 0x2402BF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sharedMaterials(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Renderer)obj).sharedMaterials = ToLua.CheckObjectArray<Material>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sharedMaterials on a nil value"); }
    }

    // RVA: 0x2403BD4
    public UnityEngine_RendererWrap() { }
}
