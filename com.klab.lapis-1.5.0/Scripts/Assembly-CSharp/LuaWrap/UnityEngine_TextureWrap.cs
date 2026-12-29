// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x16ED2E8
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Experimental.Rendering;

public class UnityEngine_TextureWrap
{
    // RVA: 0x16EC600
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Texture), typeof(UnityEngine.Object), null);
        L.RegFunction("SetGlobalAnisotropicFilteringLimits", SetGlobalAnisotropicFilteringLimits);
        L.RegFunction("GetNativeTexturePtr", GetNativeTexturePtr);
        L.RegFunction("IncrementUpdateCount", IncrementUpdateCount);
        L.RegFunction("SetStreamingTextureMaterialDebugProperties", SetStreamingTextureMaterialDebugProperties);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("GenerateAllMips", get_GenerateAllMips, null);
        L.RegVar("masterTextureLimit", get_masterTextureLimit, set_masterTextureLimit);
        L.RegVar("mipmapCount", get_mipmapCount, null);
        L.RegVar("anisotropicFiltering", get_anisotropicFiltering, set_anisotropicFiltering);
        L.RegVar("graphicsFormat", get_graphicsFormat, null);
        L.RegVar("width", get_width, set_width);
        L.RegVar("height", get_height, set_height);
        L.RegVar("dimension", get_dimension, set_dimension);
        L.RegVar("isReadable", get_isReadable, null);
        L.RegVar("wrapMode", get_wrapMode, set_wrapMode);
        L.RegVar("wrapModeU", get_wrapModeU, set_wrapModeU);
        L.RegVar("wrapModeV", get_wrapModeV, set_wrapModeV);
        L.RegVar("wrapModeW", get_wrapModeW, set_wrapModeW);
        L.RegVar("filterMode", get_filterMode, set_filterMode);
        L.RegVar("anisoLevel", get_anisoLevel, set_anisoLevel);
        L.RegVar("mipMapBias", get_mipMapBias, set_mipMapBias);
        L.RegVar("texelSize", get_texelSize, null);
        L.RegVar("updateCount", get_updateCount, null);
        L.RegVar("totalTextureMemory", get_totalTextureMemory, null);
        L.RegVar("desiredTextureMemory", get_desiredTextureMemory, null);
        L.RegVar("targetTextureMemory", get_targetTextureMemory, null);
        L.RegVar("currentTextureMemory", get_currentTextureMemory, null);
        L.RegVar("nonStreamingTextureMemory", get_nonStreamingTextureMemory, null);
        L.RegVar("streamingMipmapUploadCount", get_streamingMipmapUploadCount, null);
        L.RegVar("streamingRendererCount", get_streamingRendererCount, null);
        L.RegVar("streamingTextureCount", get_streamingTextureCount, null);
        L.RegVar("nonStreamingTextureCount", get_nonStreamingTextureCount, null);
        L.RegVar("streamingTexturePendingLoadCount", get_streamingTexturePendingLoadCount, null);
        L.RegVar("streamingTextureLoadingCount", get_streamingTextureLoadingCount, null);
        L.RegVar("streamingTextureForceLoadAll", get_streamingTextureForceLoadAll, set_streamingTextureForceLoadAll);
        L.RegVar("streamingTextureDiscardUnusedMips", get_streamingTextureDiscardUnusedMips, set_streamingTextureDiscardUnusedMips);
        L.RegVar("allowThreadedTextureCreation", get_allowThreadedTextureCreation, set_allowThreadedTextureCreation);
        L.EndClass();
    }

    // RVA: 0x16E6EBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGlobalAnisotropicFilteringLimits(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
            int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
            Texture.SetGlobalAnisotropicFilteringLimits(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E7074
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetNativeTexturePtr(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Texture obj = (Texture)ToLua.CheckObject<Texture>(L, 1);
            IntPtr ret = obj.GetNativeTexturePtr();
            LuaDLL.lua_pushlightuserdata(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E7238
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IncrementUpdateCount(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Texture obj = (Texture)ToLua.CheckObject<Texture>(L, 1);
            obj.IncrementUpdateCount();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E73C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetStreamingTextureMaterialDebugProperties(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            Texture.SetStreamingTextureMaterialDebugProperties();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E750C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object arg0 = (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object arg1 = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E7750
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_GenerateAllMips(IntPtr L)
    {
        int ret = Texture.GenerateAllMips;
        LuaDLL.lua_pushinteger(L, ret);
        return 1;
    }

    // RVA: 0x16E78A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_masterTextureLimit(IntPtr L)
    {
        int ret = Texture.masterTextureLimit;
        LuaDLL.lua_pushinteger(L, ret);
        return 1;
    }

    // RVA: 0x16EAA08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_masterTextureLimit(IntPtr L)
    {
        Texture.masterTextureLimit = (int)LuaDLL.luaL_checknumber(L, 2);
        return 0;
    }

    // RVA: 0x16E7BD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_anisotropicFiltering(IntPtr L)
    {
        AnisotropicFiltering ret = Texture.anisotropicFiltering;
        ToLua.Push(L, ret);
        return 1;
    }

    // RVA: 0x16EAB6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_anisotropicFiltering(IntPtr L)
    {
        Texture.anisotropicFiltering = (AnisotropicFiltering)ToLua.CheckObject(L, 2, typeof(AnisotropicFiltering));
        return 0;
    }

    // RVA: 0x16E79FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mipmapCount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Texture)o).mipmapCount;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index mipmapCount on a nil value"); }
    }

    // RVA: 0x16E7D3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_graphicsFormat(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            GraphicsFormat ret = ((Texture)o).graphicsFormat;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index graphicsFormat on a nil value"); }
    }

    // RVA: 0x16E7F38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_width(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Texture)o).width;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index width on a nil value"); }
    }

    // RVA: 0x16EAD40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_width(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Texture)o).width = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index width on a nil value"); }
    }

    // RVA: 0x16E813C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_height(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Texture)o).height;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index height on a nil value"); }
    }

    // RVA: 0x16EAF44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_height(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Texture)o).height = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index height on a nil value"); }
    }

    // RVA: 0x16E8340
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_dimension(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            TextureDimension ret = ((Texture)o).dimension;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index dimension on a nil value"); }
    }

    // RVA: 0x16EB148
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_dimension(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Texture)o).dimension = (TextureDimension)ToLua.CheckObject(L, 2, typeof(TextureDimension));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index dimension on a nil value"); }
    }

    // RVA: 0x16E853C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isReadable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Texture)o).isReadable;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isReadable on a nil value"); }
    }

    // RVA: 0x16E8740
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_wrapMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            TextureWrapMode ret = ((Texture)o).wrapMode;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index wrapMode on a nil value"); }
    }

    // RVA: 0x16EB39C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_wrapMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Texture)o).wrapMode = (TextureWrapMode)ToLua.CheckObject(L, 2, typeof(TextureWrapMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index wrapMode on a nil value"); }
    }

    // RVA: 0x16E890C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_wrapModeU(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            TextureWrapMode ret = ((Texture)o).wrapModeU;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index wrapModeU on a nil value"); }
    }

    // RVA: 0x16EB5C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_wrapModeU(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Texture)o).wrapModeU = (TextureWrapMode)ToLua.CheckObject(L, 2, typeof(TextureWrapMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index wrapModeU on a nil value"); }
    }

    // RVA: 0x16E8AD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_wrapModeV(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            TextureWrapMode ret = ((Texture)o).wrapModeV;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index wrapModeV on a nil value"); }
    }

    // RVA: 0x16EB7E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_wrapModeV(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Texture)o).wrapModeV = (TextureWrapMode)ToLua.CheckObject(L, 2, typeof(TextureWrapMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index wrapModeV on a nil value"); }
    }

    // RVA: 0x16E8CA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_wrapModeW(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            TextureWrapMode ret = ((Texture)o).wrapModeW;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index wrapModeW on a nil value"); }
    }

    // RVA: 0x16EBA08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_wrapModeW(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Texture)o).wrapModeW = (TextureWrapMode)ToLua.CheckObject(L, 2, typeof(TextureWrapMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index wrapModeW on a nil value"); }
    }

    // RVA: 0x16E8E70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_filterMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            FilterMode ret = ((Texture)o).filterMode;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index filterMode on a nil value"); }
    }

    // RVA: 0x16EBC2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_filterMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Texture)o).filterMode = (FilterMode)ToLua.CheckObject(L, 2, typeof(FilterMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index filterMode on a nil value"); }
    }

    // RVA: 0x16E903C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_anisoLevel(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Texture)o).anisoLevel;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index anisoLevel on a nil value"); }
    }

    // RVA: 0x16EBE50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_anisoLevel(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Texture)o).anisoLevel = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index anisoLevel on a nil value"); }
    }

    // RVA: 0x16E9210
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mipMapBias(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Texture)o).mipMapBias;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index mipMapBias on a nil value"); }
    }

    // RVA: 0x16EC024
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_mipMapBias(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Texture)o).mipMapBias = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index mipMapBias on a nil value"); }
    }

    // RVA: 0x16E93F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_texelSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((Texture)o).texelSize;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index texelSize on a nil value"); }
    }

    // RVA: 0x16E959C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_updateCount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            uint ret = ((Texture)o).updateCount;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index updateCount on a nil value"); }
    }

    // RVA: 0x16E9770
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_totalTextureMemory(IntPtr L)
    {
        ulong ret = Texture.totalTextureMemory;
        LuaDLL.tolua_pushuint64(L, ret);
        return 1;
    }

    // RVA: 0x16E98C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_desiredTextureMemory(IntPtr L)
    {
        ulong ret = Texture.desiredTextureMemory;
        LuaDLL.tolua_pushuint64(L, ret);
        return 1;
    }

    // RVA: 0x16E9A18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_targetTextureMemory(IntPtr L)
    {
        ulong ret = Texture.targetTextureMemory;
        LuaDLL.tolua_pushuint64(L, ret);
        return 1;
    }

    // RVA: 0x16E9B6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_currentTextureMemory(IntPtr L)
    {
        ulong ret = Texture.currentTextureMemory;
        LuaDLL.tolua_pushuint64(L, ret);
        return 1;
    }

    // RVA: 0x16E9CC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_nonStreamingTextureMemory(IntPtr L)
    {
        ulong ret = Texture.nonStreamingTextureMemory;
        LuaDLL.tolua_pushuint64(L, ret);
        return 1;
    }

    // RVA: 0x16E9E14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_streamingMipmapUploadCount(IntPtr L)
    {
        ulong ret = Texture.streamingMipmapUploadCount;
        LuaDLL.tolua_pushuint64(L, ret);
        return 1;
    }

    // RVA: 0x16E9F68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_streamingRendererCount(IntPtr L)
    {
        ulong ret = Texture.streamingRendererCount;
        LuaDLL.tolua_pushuint64(L, ret);
        return 1;
    }

    // RVA: 0x16EA0BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_streamingTextureCount(IntPtr L)
    {
        ulong ret = Texture.streamingTextureCount;
        LuaDLL.tolua_pushuint64(L, ret);
        return 1;
    }

    // RVA: 0x16EA210
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_nonStreamingTextureCount(IntPtr L)
    {
        ulong ret = Texture.nonStreamingTextureCount;
        LuaDLL.tolua_pushuint64(L, ret);
        return 1;
    }

    // RVA: 0x16EA364
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_streamingTexturePendingLoadCount(IntPtr L)
    {
        ulong ret = Texture.streamingTexturePendingLoadCount;
        LuaDLL.tolua_pushuint64(L, ret);
        return 1;
    }

    // RVA: 0x16EA4B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_streamingTextureLoadingCount(IntPtr L)
    {
        ulong ret = Texture.streamingTextureLoadingCount;
        LuaDLL.tolua_pushuint64(L, ret);
        return 1;
    }

    // RVA: 0x16EA60C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_streamingTextureForceLoadAll(IntPtr L)
    {
        bool ret = Texture.streamingTextureForceLoadAll;
        LuaDLL.lua_pushboolean(L, ret);
        return 1;
    }

    // RVA: 0x16EC1F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_streamingTextureForceLoadAll(IntPtr L)
    {
        Texture.streamingTextureForceLoadAll = LuaDLL.luaL_checkboolean(L, 2);
        return 0;
    }

    // RVA: 0x16EA760
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_streamingTextureDiscardUnusedMips(IntPtr L)
    {
        bool ret = Texture.streamingTextureDiscardUnusedMips;
        LuaDLL.lua_pushboolean(L, ret);
        return 1;
    }

    // RVA: 0x16EC350
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_streamingTextureDiscardUnusedMips(IntPtr L)
    {
        Texture.streamingTextureDiscardUnusedMips = LuaDLL.luaL_checkboolean(L, 2);
        return 0;
    }

    // RVA: 0x16EA8B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_allowThreadedTextureCreation(IntPtr L)
    {
        bool ret = Texture.allowThreadedTextureCreation;
        LuaDLL.lua_pushboolean(L, ret);
        return 1;
    }

    // RVA: 0x16EC4A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_allowThreadedTextureCreation(IntPtr L)
    {
        Texture.allowThreadedTextureCreation = LuaDLL.luaL_checkboolean(L, 2);
        return 0;
    }

}
