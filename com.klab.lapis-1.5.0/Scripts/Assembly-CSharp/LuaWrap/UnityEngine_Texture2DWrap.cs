using System;
using LuaInterface;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.Experimental.Rendering;

public class UnityEngine_Texture2DWrap
{
    // RVA: 0x16E63A0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Texture2D), typeof(Texture), null);
        L.RegFunction("Compress", Compress);
        L.RegFunction("ClearRequestedMipmapLevel", ClearRequestedMipmapLevel);
        L.RegFunction("IsRequestedMipmapLevelLoaded", IsRequestedMipmapLevelLoaded);
        L.RegFunction("ClearMinimumMipmapLevel", ClearMinimumMipmapLevel);
        L.RegFunction("UpdateExternalTexture", UpdateExternalTexture);
        L.RegFunction("GetRawTextureData", GetRawTextureData);
        L.RegFunction("GetPixels", GetPixels);
        L.RegFunction("GetPixels32", GetPixels32);
        L.RegFunction("PackTextures", PackTextures);
        L.RegFunction("CreateExternalTexture", CreateExternalTexture);
        L.RegFunction("SetPixel", SetPixel);
        L.RegFunction("SetPixels", SetPixels);
        L.RegFunction("GetPixel", GetPixel);
        L.RegFunction("GetPixelBilinear", GetPixelBilinear);
        L.RegFunction("LoadRawTextureData", LoadRawTextureData);
        L.RegFunction("Apply", Apply);
        L.RegFunction("Resize", Resize);
        L.RegFunction("ReadPixels", ReadPixels);
        L.RegFunction("GenerateAtlas", GenerateAtlas);
        L.RegFunction("SetPixels32", SetPixels32);
        L.RegFunction("New", _CreateUnityEngine_Texture2D);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("format", get_format, null);
        L.RegVar("whiteTexture", get_whiteTexture, null);
        L.RegVar("blackTexture", get_blackTexture, null);
        L.RegVar("redTexture", get_redTexture, null);
        L.RegVar("grayTexture", get_grayTexture, null);
        L.RegVar("linearGrayTexture", get_linearGrayTexture, null);
        L.RegVar("normalTexture", get_normalTexture, null);
        L.RegVar("isReadable", get_isReadable, null);
        L.RegVar("streamingMipmaps", get_streamingMipmaps, null);
        L.RegVar("streamingMipmapsPriority", get_streamingMipmapsPriority, null);
        L.RegVar("requestedMipmapLevel", get_requestedMipmapLevel, set_requestedMipmapLevel);
        L.RegVar("minimumMipmapLevel", get_minimumMipmapLevel, set_minimumMipmapLevel);
        L.RegVar("calculatedMipmapLevel", get_calculatedMipmapLevel, null);
        L.RegVar("desiredMipmapLevel", get_desiredMipmapLevel, null);
        L.RegVar("loadingMipmapLevel", get_loadingMipmapLevel, null);
        L.RegVar("loadedMipmapLevel", get_loadedMipmapLevel, null);
        L.EndClass();
    }

    // RVA: 0x16DF2AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Texture2D(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5 && TypeChecker.CheckTypes<TextureFormat, int, bool>(L, 3))
            {
                ToLua.PushSealed(L, new Texture2D((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (TextureFormat)ToLua.ToObject(L, 3), (int)LuaDLL.lua_tonumber(L, 4), LuaDLL.lua_toboolean(L, 5)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<TextureFormat, bool>(L, 3))
            {
                ToLua.PushSealed(L, new Texture2D((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (TextureFormat)ToLua.ToObject(L, 3), LuaDLL.lua_toboolean(L, 4)));
                return 1;
            }
            if (count == 2)
            {
                ToLua.PushSealed(L, new Texture2D((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<DefaultFormat, TextureCreationFlags>(L, 3))
            {
                ToLua.PushSealed(L, new Texture2D((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (DefaultFormat)ToLua.ToObject(L, 3), (TextureCreationFlags)ToLua.ToObject(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<TextureFormat, bool, bool>(L, 3))
            {
                ToLua.PushSealed(L, new Texture2D((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (TextureFormat)ToLua.ToObject(L, 3), LuaDLL.lua_toboolean(L, 4), LuaDLL.lua_toboolean(L, 5)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<GraphicsFormat, TextureCreationFlags>(L, 3))
            {
                ToLua.PushSealed(L, new Texture2D((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (GraphicsFormat)ToLua.ToObject(L, 3), (TextureCreationFlags)ToLua.ToObject(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<GraphicsFormat, int, TextureCreationFlags>(L, 3))
            {
                ToLua.PushSealed(L, new Texture2D((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (GraphicsFormat)ToLua.ToObject(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (TextureCreationFlags)ToLua.ToObject(L, 5)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.Texture2D.New");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16DFE0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Compress(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
            target.Compress(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E0000
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearRequestedMipmapLevel(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
            target.ClearRequestedMipmapLevel();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E01A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsRequestedMipmapLevelLoaded(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
            LuaDLL.lua_pushboolean(L, target.IsRequestedMipmapLevelLoaded());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E038C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearMinimumMipmapLevel(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
            target.ClearMinimumMipmapLevel();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E0534
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateExternalTexture(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
            target.UpdateExternalTexture(ToLua.CheckIntPtr(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E0708
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetRawTextureData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
            ToLua.Push(L, target.GetRawTextureData());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E08C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPixels(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                ToLua.Push(L, target.GetPixels());
                return 1;
            }
            if (count == 5)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                ToLua.Push(L, target.GetPixels((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5)));
                return 1;
            }
            if (count == 2)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                ToLua.Push(L, target.GetPixels((int)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 6)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                ToLua.Push(L, target.GetPixels((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5), (int)LuaDLL.luaL_checknumber(L, 6)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Texture2D.GetPixels");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E0EFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPixels32(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                ToLua.Push(L, target.GetPixels32((int)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                ToLua.Push(L, target.GetPixels32());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Texture2D.GetPixels32");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E1234
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PackTextures(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                ToLua.Push(L, target.PackTextures(ToLua.CheckObjectArray<Texture2D>(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), LuaDLL.luaL_checkboolean(L, 5)));
                return 1;
            }
            if (count == 4)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                ToLua.Push(L, target.PackTextures(ToLua.CheckObjectArray<Texture2D>(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                ToLua.Push(L, target.PackTextures(ToLua.CheckObjectArray<Texture2D>(L, 2), (int)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Texture2D.PackTextures");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E1784
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CreateExternalTexture(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 6);
            ToLua.PushSealed(L, Texture2D.CreateExternalTexture((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (TextureFormat)ToLua.CheckObject(L, 3, typeof(TextureFormat)), LuaDLL.luaL_checkboolean(L, 4), LuaDLL.luaL_checkboolean(L, 5), ToLua.CheckIntPtr(L, 6)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E1A18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetPixel(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                target.SetPixel((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), ToLua.ToColor(L, 4), (int)LuaDLL.luaL_checknumber(L, 5));
                return 0;
            }
            if (count == 4)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                target.SetPixel((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), ToLua.ToColor(L, 4));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Texture2D.SetPixel");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E1E28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetPixels(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                target.SetPixels(ToLua.CheckStructArray<Color>(L, 2));
                return 0;
            }
            if (count == 6)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                target.SetPixels((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5), ToLua.CheckStructArray<Color>(L, 6));
                return 0;
            }
            if (count == 3)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                target.SetPixels(ToLua.CheckStructArray<Color>(L, 2), (int)LuaDLL.luaL_checknumber(L, 3));
                return 0;
            }
            if (count == 7)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                target.SetPixels((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5), ToLua.CheckStructArray<Color>(L, 6), (int)LuaDLL.luaL_checknumber(L, 7));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Texture2D.SetPixels");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E2494
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPixel(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                ToLua.Push(L, target.GetPixel((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                ToLua.Push(L, target.GetPixel((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Texture2D.GetPixel");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E2868
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPixelBilinear(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                ToLua.Push(L, target.GetPixelBilinear((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                ToLua.Push(L, target.GetPixelBilinear((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Texture2D.GetPixelBilinear");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E2C44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadRawTextureData(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                target.LoadRawTextureData(ToLua.CheckIntPtr(L, 2), (int)LuaDLL.luaL_checknumber(L, 3));
                return 0;
            }
            if (count == 2)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                target.LoadRawTextureData(ToLua.CheckByteBuffer(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Texture2D.LoadRawTextureData");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E2F8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Apply(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                target.Apply(LuaDLL.luaL_checkboolean(L, 2), LuaDLL.luaL_checkboolean(L, 3));
                return 0;
            }
            if (count == 2)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                target.Apply(LuaDLL.luaL_checkboolean(L, 2));
                return 0;
            }
            if (count == 1)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                target.Apply();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Texture2D.Apply");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E33A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Resize(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                LuaDLL.lua_pushboolean(L, target.Resize((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (TextureFormat)ToLua.CheckObject(L, 4, typeof(TextureFormat)), LuaDLL.luaL_checkboolean(L, 5)));
                return 1;
            }
            if (count == 3)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                LuaDLL.lua_pushboolean(L, target.Resize((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Texture2D.Resize");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E37DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ReadPixels(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                target.ReadPixels(StackTraits<Rect>.Check(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), LuaDLL.luaL_checkboolean(L, 5));
                return 0;
            }
            if (count == 4)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                target.ReadPixels(StackTraits<Rect>.Check(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Texture2D.ReadPixels");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E3C88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GenerateAtlas(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            LuaDLL.lua_pushboolean(L, Texture2D.GenerateAtlas(ToLua.CheckStructArray<Vector2>(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (List<Rect>)ToLua.CheckObject(L, 4, typeof(List<Rect>))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E3EF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetPixels32(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                target.SetPixels32(ToLua.CheckStructArray<Color32>(L, 2));
                return 0;
            }
            if (count == 6)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                target.SetPixels32((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5), ToLua.CheckStructArray<Color32>(L, 6));
                return 0;
            }
            if (count == 3)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                target.SetPixels32(ToLua.CheckStructArray<Color32>(L, 2), (int)LuaDLL.luaL_checknumber(L, 3));
                return 0;
            }
            if (count == 7)
            {
                Texture2D target = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
                target.SetPixels32((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5), ToLua.CheckStructArray<Color32>(L, 6), (int)LuaDLL.luaL_checknumber(L, 7));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Texture2D.SetPixels32");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E4560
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

    // RVA: 0x16E47A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_format(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Texture2D)obj).format);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index format on a nil value"); }
    }

    // RVA: 0x16E4954
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_whiteTexture(IntPtr L)
    {
        try
        {
            ToLua.PushSealed(L, Texture2D.whiteTexture);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E4A8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_blackTexture(IntPtr L)
    {
        try
        {
            ToLua.PushSealed(L, Texture2D.blackTexture);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E4BC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_redTexture(IntPtr L)
    {
        try
        {
            ToLua.PushSealed(L, Texture2D.redTexture);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E4CFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_grayTexture(IntPtr L)
    {
        try
        {
            ToLua.PushSealed(L, Texture2D.grayTexture);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E4E34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_linearGrayTexture(IntPtr L)
    {
        try
        {
            ToLua.PushSealed(L, Texture2D.linearGrayTexture);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E4F6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_normalTexture(IntPtr L)
    {
        try
        {
            ToLua.PushSealed(L, Texture2D.normalTexture);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16E50A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isReadable(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Texture2D)obj).isReadable);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isReadable on a nil value"); }
    }

    // RVA: 0x16E5270
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_streamingMipmaps(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Texture2D)obj).streamingMipmaps);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index streamingMipmaps on a nil value"); }
    }

    // RVA: 0x16E5428
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_streamingMipmapsPriority(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Texture2D)obj).streamingMipmapsPriority);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index streamingMipmapsPriority on a nil value"); }
    }

    // RVA: 0x16E55E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_requestedMipmapLevel(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Texture2D)obj).requestedMipmapLevel);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index requestedMipmapLevel on a nil value"); }
    }

    // RVA: 0x16E5798
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_minimumMipmapLevel(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Texture2D)obj).minimumMipmapLevel);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index minimumMipmapLevel on a nil value"); }
    }

    // RVA: 0x16E5950
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_calculatedMipmapLevel(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Texture2D)obj).calculatedMipmapLevel);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index calculatedMipmapLevel on a nil value"); }
    }

    // RVA: 0x16E5B08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_desiredMipmapLevel(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Texture2D)obj).desiredMipmapLevel);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index desiredMipmapLevel on a nil value"); }
    }

    // RVA: 0x16E5CC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_loadingMipmapLevel(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Texture2D)obj).loadingMipmapLevel);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index loadingMipmapLevel on a nil value"); }
    }

    // RVA: 0x16E5E78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_loadedMipmapLevel(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Texture2D)obj).loadedMipmapLevel);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index loadedMipmapLevel on a nil value"); }
    }

    // RVA: 0x16E6030
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_requestedMipmapLevel(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Texture2D)obj).requestedMipmapLevel = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index requestedMipmapLevel on a nil value"); }
    }

    // RVA: 0x16E61E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_minimumMipmapLevel(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Texture2D)obj).minimumMipmapLevel = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index minimumMipmapLevel on a nil value"); }
    }

    // RVA: 0x16E6EB4
    public UnityEngine_Texture2DWrap() { }
}
