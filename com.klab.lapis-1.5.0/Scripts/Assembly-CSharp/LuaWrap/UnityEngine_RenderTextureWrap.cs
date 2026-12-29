using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Experimental.Rendering;

public class UnityEngine_RenderTextureWrap
{
    // RVA: 0x23CA190
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(RenderTexture), typeof(Texture), null);
        L.RegFunction("GetNativeDepthBufferPtr", GetNativeDepthBufferPtr);
        L.RegFunction("DiscardContents", DiscardContents);
        L.RegFunction("MarkRestoreExpected", MarkRestoreExpected);
        L.RegFunction("ResolveAntiAliasedSurface", ResolveAntiAliasedSurface);
        L.RegFunction("SetGlobalShaderProperty", SetGlobalShaderProperty);
        L.RegFunction("Create", Create);
        L.RegFunction("Release", Release);
        L.RegFunction("IsCreated", IsCreated);
        L.RegFunction("GenerateMips", GenerateMips);
        L.RegFunction("ConvertToEquirect", ConvertToEquirect);
        L.RegFunction("SupportsStencil", SupportsStencil);
        L.RegFunction("ReleaseTemporary", ReleaseTemporary);
        L.RegFunction("GetTemporary", GetTemporary);
        L.RegFunction("New", _CreateUnityEngine_RenderTexture);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("width", get_width, set_width);
        L.RegVar("height", get_height, set_height);
        L.RegVar("dimension", get_dimension, set_dimension);
        L.RegVar("graphicsFormat", get_graphicsFormat, set_graphicsFormat);
        L.RegVar("useMipMap", get_useMipMap, set_useMipMap);
        L.RegVar("sRGB", get_sRGB, null);
        L.RegVar("vrUsage", get_vrUsage, set_vrUsage);
        L.RegVar("memorylessMode", get_memorylessMode, set_memorylessMode);
        L.RegVar("format", get_format, set_format);
        L.RegVar("stencilFormat", get_stencilFormat, set_stencilFormat);
        L.RegVar("autoGenerateMips", get_autoGenerateMips, set_autoGenerateMips);
        L.RegVar("volumeDepth", get_volumeDepth, set_volumeDepth);
        L.RegVar("antiAliasing", get_antiAliasing, set_antiAliasing);
        L.RegVar("bindTextureMS", get_bindTextureMS, set_bindTextureMS);
        L.RegVar("enableRandomWrite", get_enableRandomWrite, set_enableRandomWrite);
        L.RegVar("useDynamicScale", get_useDynamicScale, set_useDynamicScale);
        L.RegVar("isPowerOfTwo", get_isPowerOfTwo, set_isPowerOfTwo);
        L.RegVar("active", get_active, set_active);
        L.RegVar("colorBuffer", get_colorBuffer, null);
        L.RegVar("depthBuffer", get_depthBuffer, null);
        L.RegVar("depth", get_depth, set_depth);
        L.RegVar("descriptor", get_descriptor, set_descriptor);
        L.EndClass();
    }

    // RVA: 0x23C1590
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_RenderTexture(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1 && TypeChecker.CheckTypes<RenderTextureDescriptor>(L, 1))
            {
                ToLua.Push(L, new RenderTexture(StackTraits<RenderTextureDescriptor>.To(L, 1)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<DefaultFormat>(L, 4))
            {
                ToLua.Push(L, new RenderTexture((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (DefaultFormat)ToLua.ToObject(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                ToLua.Push(L, new RenderTexture((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<GraphicsFormat, int>(L, 4))
            {
                ToLua.Push(L, new RenderTexture((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (GraphicsFormat)ToLua.ToObject(L, 4), (int)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<GraphicsFormat>(L, 4))
            {
                ToLua.Push(L, new RenderTexture((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (GraphicsFormat)ToLua.ToObject(L, 4)));
                return 1;
            }
            if (count == 1 && TypeChecker.CheckTypes<RenderTexture>(L, 1))
            {
                ToLua.Push(L, new RenderTexture((RenderTexture)ToLua.ToObject(L, 1)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<RenderTextureFormat, int>(L, 4))
            {
                ToLua.Push(L, new RenderTexture((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (RenderTextureFormat)ToLua.ToObject(L, 4), (int)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<RenderTextureFormat>(L, 4))
            {
                ToLua.Push(L, new RenderTexture((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (RenderTextureFormat)ToLua.ToObject(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<RenderTextureFormat, RenderTextureReadWrite>(L, 4))
            {
                ToLua.Push(L, new RenderTexture((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (RenderTextureFormat)ToLua.ToObject(L, 4), (RenderTextureReadWrite)ToLua.ToObject(L, 5)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.RenderTexture.New");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23C2278
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetNativeDepthBufferPtr(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RenderTexture target = (RenderTexture)ToLua.CheckObject<RenderTexture>(L, 1);
            LuaDLL.lua_pushlightuserdata(L, target.GetNativeDepthBufferPtr());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23C243C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DiscardContents(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                RenderTexture target = (RenderTexture)ToLua.CheckObject<RenderTexture>(L, 1);
                target.DiscardContents(LuaDLL.luaL_checkboolean(L, 2), LuaDLL.luaL_checkboolean(L, 3));
                return 0;
            }
            if (count == 1)
            {
                RenderTexture target = (RenderTexture)ToLua.CheckObject<RenderTexture>(L, 1);
                target.DiscardContents();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.RenderTexture.DiscardContents");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23C2718
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MarkRestoreExpected(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RenderTexture target = (RenderTexture)ToLua.CheckObject<RenderTexture>(L, 1);
            target.MarkRestoreExpected();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23C28A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResolveAntiAliasedSurface(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                RenderTexture target = (RenderTexture)ToLua.CheckObject<RenderTexture>(L, 1);
                target.ResolveAntiAliasedSurface((RenderTexture)ToLua.CheckObject<RenderTexture>(L, 2));
                return 0;
            }
            if (count == 1)
            {
                RenderTexture target = (RenderTexture)ToLua.CheckObject<RenderTexture>(L, 1);
                target.ResolveAntiAliasedSurface();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.RenderTexture.ResolveAntiAliasedSurface");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23C2B84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGlobalShaderProperty(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            RenderTexture target = (RenderTexture)ToLua.CheckObject<RenderTexture>(L, 1);
            target.SetGlobalShaderProperty(ToLua.CheckString(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23C2D38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Create(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RenderTexture target = (RenderTexture)ToLua.CheckObject<RenderTexture>(L, 1);
            LuaDLL.lua_pushboolean(L, target.Create());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23C2EFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Release(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RenderTexture target = (RenderTexture)ToLua.CheckObject<RenderTexture>(L, 1);
            target.Release();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23C3084
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsCreated(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RenderTexture target = (RenderTexture)ToLua.CheckObject<RenderTexture>(L, 1);
            LuaDLL.lua_pushboolean(L, target.IsCreated());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23C3248
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GenerateMips(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RenderTexture target = (RenderTexture)ToLua.CheckObject<RenderTexture>(L, 1);
            target.GenerateMips();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23C33D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ConvertToEquirect(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                RenderTexture target = (RenderTexture)ToLua.CheckObject<RenderTexture>(L, 1);
                target.ConvertToEquirect((RenderTexture)ToLua.CheckObject<RenderTexture>(L, 2), (Camera.MonoOrStereoscopicEye)ToLua.CheckObject(L, 3, typeof(Camera.MonoOrStereoscopicEye)));
                return 0;
            }
            if (count == 2)
            {
                RenderTexture target = (RenderTexture)ToLua.CheckObject<RenderTexture>(L, 1);
                target.ConvertToEquirect((RenderTexture)ToLua.CheckObject<RenderTexture>(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.RenderTexture.ConvertToEquirect");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23C37AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SupportsStencil(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushboolean(L, RenderTexture.SupportsStencil((RenderTexture)ToLua.CheckObject<RenderTexture>(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23C396C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ReleaseTemporary(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RenderTexture.ReleaseTemporary((RenderTexture)ToLua.CheckObject<RenderTexture>(L, 1));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23C3AF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTemporary(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                ToLua.Push(L, RenderTexture.GetTemporary(StackTraits<RenderTextureDescriptor>.Check(L, 1)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<GraphicsFormat, int>(L, 4))
            {
                ToLua.Push(L, RenderTexture.GetTemporary((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (GraphicsFormat)ToLua.ToObject(L, 4), (int)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 3)
            {
                ToLua.Push(L, RenderTexture.GetTemporary((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<GraphicsFormat>(L, 4))
            {
                ToLua.Push(L, RenderTexture.GetTemporary((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (GraphicsFormat)ToLua.ToObject(L, 4)));
                return 1;
            }
            if (count == 8 && TypeChecker.CheckTypes<GraphicsFormat, int, RenderTextureMemoryless, VRTextureUsage, bool>(L, 4))
            {
                ToLua.Push(L, RenderTexture.GetTemporary((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (GraphicsFormat)ToLua.ToObject(L, 4), (int)LuaDLL.lua_tonumber(L, 5), (RenderTextureMemoryless)ToLua.ToObject(L, 6), (VRTextureUsage)ToLua.ToObject(L, 7), LuaDLL.lua_toboolean(L, 8)));
                return 1;
            }
            if (count == 2)
            {
                ToLua.Push(L, RenderTexture.GetTemporary((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<GraphicsFormat, int, RenderTextureMemoryless>(L, 4))
            {
                ToLua.Push(L, RenderTexture.GetTemporary((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (GraphicsFormat)ToLua.ToObject(L, 4), (int)LuaDLL.lua_tonumber(L, 5), (RenderTextureMemoryless)ToLua.ToObject(L, 6)));
                return 1;
            }
            if (count == 7 && TypeChecker.CheckTypes<GraphicsFormat, int, RenderTextureMemoryless, VRTextureUsage>(L, 4))
            {
                ToLua.Push(L, RenderTexture.GetTemporary((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (GraphicsFormat)ToLua.ToObject(L, 4), (int)LuaDLL.lua_tonumber(L, 5), (RenderTextureMemoryless)ToLua.ToObject(L, 6), (VRTextureUsage)ToLua.ToObject(L, 7)));
                return 1;
            }
            if (count == 9)
            {
                ToLua.Push(L, RenderTexture.GetTemporary((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (RenderTextureFormat)ToLua.CheckObject(L, 4, typeof(RenderTextureFormat)), (RenderTextureReadWrite)ToLua.CheckObject(L, 5, typeof(RenderTextureReadWrite)), (int)LuaDLL.luaL_checknumber(L, 6), (RenderTextureMemoryless)ToLua.CheckObject(L, 7, typeof(RenderTextureMemoryless)), (VRTextureUsage)ToLua.CheckObject(L, 8, typeof(VRTextureUsage)), LuaDLL.luaL_checkboolean(L, 9)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<RenderTextureFormat, RenderTextureReadWrite>(L, 4))
            {
                ToLua.Push(L, RenderTexture.GetTemporary((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (RenderTextureFormat)ToLua.ToObject(L, 4), (RenderTextureReadWrite)ToLua.ToObject(L, 5)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<RenderTextureFormat>(L, 4))
            {
                ToLua.Push(L, RenderTexture.GetTemporary((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (RenderTextureFormat)ToLua.ToObject(L, 4)));
                return 1;
            }
            if (count == 8 && TypeChecker.CheckTypes<RenderTextureFormat, RenderTextureReadWrite, int, RenderTextureMemoryless, VRTextureUsage>(L, 4))
            {
                ToLua.Push(L, RenderTexture.GetTemporary((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (RenderTextureFormat)ToLua.ToObject(L, 4), (RenderTextureReadWrite)ToLua.ToObject(L, 5), (int)LuaDLL.lua_tonumber(L, 6), (RenderTextureMemoryless)ToLua.ToObject(L, 7), (VRTextureUsage)ToLua.ToObject(L, 8)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<RenderTextureFormat, RenderTextureReadWrite, int>(L, 4))
            {
                ToLua.Push(L, RenderTexture.GetTemporary((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (RenderTextureFormat)ToLua.ToObject(L, 4), (RenderTextureReadWrite)ToLua.ToObject(L, 5), (int)LuaDLL.lua_tonumber(L, 6)));
                return 1;
            }
            if (count == 7 && TypeChecker.CheckTypes<RenderTextureFormat, RenderTextureReadWrite, int, RenderTextureMemoryless>(L, 4))
            {
                ToLua.Push(L, RenderTexture.GetTemporary((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (RenderTextureFormat)ToLua.ToObject(L, 4), (RenderTextureReadWrite)ToLua.ToObject(L, 5), (int)LuaDLL.lua_tonumber(L, 6), (RenderTextureMemoryless)ToLua.ToObject(L, 7)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.RenderTexture.GetTemporary");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23C5250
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

    // RVA: 0x23C5494
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_width(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((RenderTexture)obj).width);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index width on a nil value"); }
    }

    // RVA: 0x23C5698
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_height(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((RenderTexture)obj).height);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index height on a nil value"); }
    }

    // RVA: 0x23C589C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_dimension(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((RenderTexture)obj).dimension);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index dimension on a nil value"); }
    }

    // RVA: 0x23C5A98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_graphicsFormat(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((RenderTexture)obj).graphicsFormat);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index graphicsFormat on a nil value"); }
    }

    // RVA: 0x23C5C64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_useMipMap(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((RenderTexture)obj).useMipMap);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useMipMap on a nil value"); }
    }

    // RVA: 0x23C5E38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sRGB(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((RenderTexture)obj).sRGB);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sRGB on a nil value"); }
    }

    // RVA: 0x23C600C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_vrUsage(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((RenderTexture)obj).vrUsage);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index vrUsage on a nil value"); }
    }

    // RVA: 0x23C61D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_memorylessMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((RenderTexture)obj).memorylessMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index memorylessMode on a nil value"); }
    }

    // RVA: 0x23C63A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_format(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((RenderTexture)obj).format);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index format on a nil value"); }
    }

    // RVA: 0x23C6570
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_stencilFormat(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((RenderTexture)obj).stencilFormat);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index stencilFormat on a nil value"); }
    }

    // RVA: 0x23C673C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_autoGenerateMips(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((RenderTexture)obj).autoGenerateMips);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index autoGenerateMips on a nil value"); }
    }

    // RVA: 0x23C6910
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_volumeDepth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((RenderTexture)obj).volumeDepth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index volumeDepth on a nil value"); }
    }

    // RVA: 0x23C6AE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_antiAliasing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((RenderTexture)obj).antiAliasing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index antiAliasing on a nil value"); }
    }

    // RVA: 0x23C6CB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_bindTextureMS(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((RenderTexture)obj).bindTextureMS);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index bindTextureMS on a nil value"); }
    }

    // RVA: 0x23C6E8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_enableRandomWrite(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((RenderTexture)obj).enableRandomWrite);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index enableRandomWrite on a nil value"); }
    }

    // RVA: 0x23C7060
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_useDynamicScale(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((RenderTexture)obj).useDynamicScale);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useDynamicScale on a nil value"); }
    }

    // RVA: 0x23C7234
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isPowerOfTwo(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((RenderTexture)obj).isPowerOfTwo);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isPowerOfTwo on a nil value"); }
    }

    // RVA: 0x23C7408
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_active(IntPtr L)
    {
        try
        {
            ToLua.Push(L, RenderTexture.active);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23C7538
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_colorBuffer(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((RenderTexture)obj).colorBuffer);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index colorBuffer on a nil value"); }
    }

    // RVA: 0x23C76FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_depthBuffer(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((RenderTexture)obj).depthBuffer);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index depthBuffer on a nil value"); }
    }

    // RVA: 0x23C78C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_depth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((RenderTexture)obj).depth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index depth on a nil value"); }
    }

    // RVA: 0x23C7A94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_descriptor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((RenderTexture)obj).descriptor);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index descriptor on a nil value"); }
    }

    // RVA: 0x23C7C6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_width(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((RenderTexture)obj).width = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index width on a nil value"); }
    }

    // RVA: 0x23C7E70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_height(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((RenderTexture)obj).height = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index height on a nil value"); }
    }

    // RVA: 0x23C8074
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_dimension(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((RenderTexture)obj).dimension = (TextureDimension)ToLua.CheckObject(L, 2, typeof(TextureDimension));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index dimension on a nil value"); }
    }

    // RVA: 0x23C82C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_graphicsFormat(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((RenderTexture)obj).graphicsFormat = (GraphicsFormat)ToLua.CheckObject(L, 2, typeof(GraphicsFormat));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index graphicsFormat on a nil value"); }
    }

    // RVA: 0x23C84EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_useMipMap(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((RenderTexture)obj).useMipMap = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useMipMap on a nil value"); }
    }

    // RVA: 0x23C86C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_vrUsage(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((RenderTexture)obj).vrUsage = (VRTextureUsage)ToLua.CheckObject(L, 2, typeof(VRTextureUsage));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index vrUsage on a nil value"); }
    }

    // RVA: 0x23C88E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_memorylessMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((RenderTexture)obj).memorylessMode = (RenderTextureMemoryless)ToLua.CheckObject(L, 2, typeof(RenderTextureMemoryless));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index memorylessMode on a nil value"); }
    }

    // RVA: 0x23C8B08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_format(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((RenderTexture)obj).format = (RenderTextureFormat)ToLua.CheckObject(L, 2, typeof(RenderTextureFormat));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index format on a nil value"); }
    }

    // RVA: 0x23C8D2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_stencilFormat(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((RenderTexture)obj).stencilFormat = (GraphicsFormat)ToLua.CheckObject(L, 2, typeof(GraphicsFormat));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index stencilFormat on a nil value"); }
    }

    // RVA: 0x23C8F50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_autoGenerateMips(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((RenderTexture)obj).autoGenerateMips = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index autoGenerateMips on a nil value"); }
    }

    // RVA: 0x23C9124
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_volumeDepth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((RenderTexture)obj).volumeDepth = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index volumeDepth on a nil value"); }
    }

    // RVA: 0x23C92F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_antiAliasing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((RenderTexture)obj).antiAliasing = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index antiAliasing on a nil value"); }
    }

    // RVA: 0x23C94CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_bindTextureMS(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((RenderTexture)obj).bindTextureMS = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index bindTextureMS on a nil value"); }
    }

    // RVA: 0x23C96A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_enableRandomWrite(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((RenderTexture)obj).enableRandomWrite = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index enableRandomWrite on a nil value"); }
    }

    // RVA: 0x23C9874
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_useDynamicScale(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((RenderTexture)obj).useDynamicScale = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useDynamicScale on a nil value"); }
    }

    // RVA: 0x23C9A48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isPowerOfTwo(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((RenderTexture)obj).isPowerOfTwo = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isPowerOfTwo on a nil value"); }
    }

    // RVA: 0x23C9C1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_active(IntPtr L)
    {
        try
        {
            RenderTexture.active = (RenderTexture)ToLua.CheckObject<RenderTexture>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23C9D90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_depth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((RenderTexture)obj).depth = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index depth on a nil value"); }
    }

    // RVA: 0x23C9F64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_descriptor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((RenderTexture)obj).descriptor = StackTraits<RenderTextureDescriptor>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index descriptor on a nil value"); }
    }

    // RVA: 0x23CAEE0
    public UnityEngine_RenderTextureWrap() { }
}
