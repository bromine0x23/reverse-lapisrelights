using System;
using LuaInterface;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;
using DG.Tweening;
using Object = UnityEngine.Object;

public class UnityEngine_MaterialWrap
{
    // RVA: 0x23217C8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Material), typeof(Object), null);
        L.RegFunction("HasProperty", HasProperty);
        L.RegFunction("EnableKeyword", EnableKeyword);
        L.RegFunction("DisableKeyword", DisableKeyword);
        L.RegFunction("IsKeywordEnabled", IsKeywordEnabled);
        L.RegFunction("SetShaderPassEnabled", SetShaderPassEnabled);
        L.RegFunction("GetShaderPassEnabled", GetShaderPassEnabled);
        L.RegFunction("GetPassName", GetPassName);
        L.RegFunction("FindPass", FindPass);
        L.RegFunction("SetOverrideTag", SetOverrideTag);
        L.RegFunction("GetTag", GetTag);
        L.RegFunction("Lerp", Lerp);
        L.RegFunction("SetPass", SetPass);
        L.RegFunction("CopyPropertiesFromMaterial", CopyPropertiesFromMaterial);
        L.RegFunction("ComputeCRC", ComputeCRC);
        L.RegFunction("GetTexturePropertyNames", GetTexturePropertyNames);
        L.RegFunction("GetTexturePropertyNameIDs", GetTexturePropertyNameIDs);
        L.RegFunction("SetFloat", SetFloat);
        L.RegFunction("SetInt", SetInt);
        L.RegFunction("SetColor", SetColor);
        L.RegFunction("SetVector", SetVector);
        L.RegFunction("SetMatrix", SetMatrix);
        L.RegFunction("SetTexture", SetTexture);
        L.RegFunction("SetBuffer", SetBuffer);
        L.RegFunction("SetConstantBuffer", SetConstantBuffer);
        L.RegFunction("SetFloatArray", SetFloatArray);
        L.RegFunction("SetColorArray", SetColorArray);
        L.RegFunction("SetVectorArray", SetVectorArray);
        L.RegFunction("SetMatrixArray", SetMatrixArray);
        L.RegFunction("GetFloat", GetFloat);
        L.RegFunction("GetInt", GetInt);
        L.RegFunction("GetColor", GetColor);
        L.RegFunction("GetVector", GetVector);
        L.RegFunction("GetMatrix", GetMatrix);
        L.RegFunction("GetTexture", GetTexture);
        L.RegFunction("GetFloatArray", GetFloatArray);
        L.RegFunction("GetColorArray", GetColorArray);
        L.RegFunction("GetVectorArray", GetVectorArray);
        L.RegFunction("GetMatrixArray", GetMatrixArray);
        L.RegFunction("SetTextureOffset", SetTextureOffset);
        L.RegFunction("SetTextureScale", SetTextureScale);
        L.RegFunction("GetTextureOffset", GetTextureOffset);
        L.RegFunction("GetTextureScale", GetTextureScale);
        L.RegFunction("DOTogglePause", DOTogglePause);
        L.RegFunction("DOSmoothRewind", DOSmoothRewind);
        L.RegFunction("DORewind", DORewind);
        L.RegFunction("DORestart", DORestart);
        L.RegFunction("DOPlayForward", DOPlayForward);
        L.RegFunction("DOPlayBackwards", DOPlayBackwards);
        L.RegFunction("DOPlay", DOPlay);
        L.RegFunction("DOPause", DOPause);
        L.RegFunction("DOGoto", DOGoto);
        L.RegFunction("DOFlip", DOFlip);
        L.RegFunction("DOKill", DOKill);
        L.RegFunction("DOComplete", DOComplete);
        L.RegFunction("DOBlendableColor", DOBlendableColor);
        L.RegFunction("DOVector", DOVector);
        L.RegFunction("DOTiling", DOTiling);
        L.RegFunction("DOOffset", DOOffset);
        L.RegFunction("DOFloat", DOFloat);
        L.RegFunction("DOFade", DOFade);
        L.RegFunction("DOColor", DOColor);
        L.RegFunction("New", _CreateUnityEngine_Material);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("shader", get_shader, set_shader);
        L.RegVar("color", get_color, set_color);
        L.RegVar("mainTexture", get_mainTexture, set_mainTexture);
        L.RegVar("mainTextureOffset", get_mainTextureOffset, set_mainTextureOffset);
        L.RegVar("mainTextureScale", get_mainTextureScale, set_mainTextureScale);
        L.RegVar("renderQueue", get_renderQueue, set_renderQueue);
        L.RegVar("globalIlluminationFlags", get_globalIlluminationFlags, set_globalIlluminationFlags);
        L.RegVar("doubleSidedGI", get_doubleSidedGI, set_doubleSidedGI);
        L.RegVar("enableInstancing", get_enableInstancing, set_enableInstancing);
        L.RegVar("passCount", get_passCount, null);
        L.RegVar("shaderKeywords", get_shaderKeywords, set_shaderKeywords);
        L.EndClass();
    }

    // RVA: 0x2311A78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Material(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1 && TypeChecker.CheckTypes<Shader>(L, 1))
            {
                ToLua.Push(L, new Material((Shader)ToLua.ToObject(L, 1)));
                return 1;
            }
            if (count == 1 && TypeChecker.CheckTypes<Material>(L, 1))
            {
                ToLua.Push(L, new Material((Material)ToLua.ToObject(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.Material.New");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2311DB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int HasProperty(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                LuaDLL.lua_pushboolean(L, target.HasProperty((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                LuaDLL.lua_pushboolean(L, target.HasProperty(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.HasProperty");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231216C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EnableKeyword(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            target.EnableKeyword(ToLua.CheckString(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2312320
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DisableKeyword(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            target.DisableKeyword(ToLua.CheckString(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23124D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsKeywordEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            LuaDLL.lua_pushboolean(L, target.IsKeywordEnabled(ToLua.CheckString(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23126C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetShaderPassEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            target.SetShaderPassEnabled(ToLua.CheckString(L, 2), LuaDLL.luaL_checkboolean(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23128B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetShaderPassEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            LuaDLL.lua_pushboolean(L, target.GetShaderPassEnabled(ToLua.CheckString(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2312AA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPassName(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            LuaDLL.lua_pushstring(L, target.GetPassName((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2312C90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindPass(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            LuaDLL.lua_pushinteger(L, target.FindPass(ToLua.CheckString(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2312E80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetOverrideTag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            target.SetOverrideTag(ToLua.CheckString(L, 2), ToLua.CheckString(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231304C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTag(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                LuaDLL.lua_pushstring(L, target.GetTag(ToLua.CheckString(L, 2), LuaDLL.luaL_checkboolean(L, 3), ToLua.CheckString(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                LuaDLL.lua_pushstring(L, target.GetTag(ToLua.CheckString(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.GetTag");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23133E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Lerp(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            target.Lerp((Material)ToLua.CheckObject<Material>(L, 2), (Material)ToLua.CheckObject<Material>(L, 3), (float)LuaDLL.luaL_checknumber(L, 4));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2313668
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetPass(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            LuaDLL.lua_pushboolean(L, target.SetPass((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2313854
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CopyPropertiesFromMaterial(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            target.CopyPropertiesFromMaterial((Material)ToLua.CheckObject<Material>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2313A3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ComputeCRC(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            LuaDLL.lua_pushinteger(L, target.ComputeCRC());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2313C00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTexturePropertyNames(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.GetTexturePropertyNames((List<string>)ToLua.CheckObject(L, 2, typeof(List<string>)));
                return 0;
            }
            if (count == 1)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetTexturePropertyNames());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.GetTexturePropertyNames");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2313F48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTexturePropertyNameIDs(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.GetTexturePropertyNameIDs((List<int>)ToLua.CheckObject(L, 2, typeof(List<int>)));
                return 0;
            }
            if (count == 1)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetTexturePropertyNameIDs());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.GetTexturePropertyNameIDs");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2314290
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetFloat(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, float>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetFloat((int)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, float>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetFloat(ToLua.ToString(L, 2), (float)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.SetFloat");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2314650
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetInt(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, int>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetInt((int)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, int>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetInt(ToLua.ToString(L, 2), (int)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.SetInt");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2314A10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetColor(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, Color>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetColor((int)LuaDLL.lua_tonumber(L, 2), ToLua.ToColor(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, Color>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetColor(ToLua.ToString(L, 2), ToLua.ToColor(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.SetColor");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2314DAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetVector(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, Vector4>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetVector((int)LuaDLL.lua_tonumber(L, 2), ToLua.ToVector4(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, Vector4>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetVector(ToLua.ToString(L, 2), ToLua.ToVector4(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.SetVector");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2315148
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetMatrix(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, Matrix4x4>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetMatrix((int)LuaDLL.lua_tonumber(L, 2), StackTraits<Matrix4x4>.To(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, Matrix4x4>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetMatrix(ToLua.ToString(L, 2), StackTraits<Matrix4x4>.To(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.SetMatrix");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23155B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTexture(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4 && TypeChecker.CheckTypes<int, RenderTexture, RenderTextureSubElement>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetTexture((int)LuaDLL.lua_tonumber(L, 2), (RenderTexture)ToLua.ToObject(L, 3), (RenderTextureSubElement)ToLua.ToObject(L, 4));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<int, Texture>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetTexture((int)LuaDLL.lua_tonumber(L, 2), (Texture)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 4 && TypeChecker.CheckTypes<string, RenderTexture, RenderTextureSubElement>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetTexture(ToLua.ToString(L, 2), (RenderTexture)ToLua.ToObject(L, 3), (RenderTextureSubElement)ToLua.ToObject(L, 4));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, Texture>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetTexture(ToLua.ToString(L, 2), (Texture)ToLua.ToObject(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.SetTexture");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2315D44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetBuffer(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, ComputeBuffer>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetBuffer((int)LuaDLL.lua_tonumber(L, 2), (ComputeBuffer)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, ComputeBuffer>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetBuffer(ToLua.ToString(L, 2), (ComputeBuffer)ToLua.ToObject(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.SetBuffer");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2316130
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetConstantBuffer(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5 && TypeChecker.CheckTypes<int, ComputeBuffer, int, int>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetConstantBuffer((int)LuaDLL.lua_tonumber(L, 2), (ComputeBuffer)ToLua.ToObject(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (int)LuaDLL.lua_tonumber(L, 5));
                return 0;
            }
            if (count == 5 && TypeChecker.CheckTypes<string, ComputeBuffer, int, int>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetConstantBuffer(ToLua.ToString(L, 2), (ComputeBuffer)ToLua.ToObject(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (int)LuaDLL.lua_tonumber(L, 5));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.SetConstantBuffer");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23165B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetFloatArray(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, List<float>>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetFloatArray((int)LuaDLL.lua_tonumber(L, 2), (List<float>)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<int, float[]>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetFloatArray((int)LuaDLL.lua_tonumber(L, 2), ToLua.ToNumberArray<float>(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, List<float>>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetFloatArray(ToLua.ToString(L, 2), (List<float>)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, float[]>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetFloatArray(ToLua.ToString(L, 2), ToLua.ToNumberArray<float>(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.SetFloatArray");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2316C1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetColorArray(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, List<Color>>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetColorArray((int)LuaDLL.lua_tonumber(L, 2), (List<Color>)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<int, Color[]>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetColorArray((int)LuaDLL.lua_tonumber(L, 2), ToLua.ToStructArray<Color>(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, List<Color>>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetColorArray(ToLua.ToString(L, 2), (List<Color>)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, Color[]>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetColorArray(ToLua.ToString(L, 2), ToLua.ToStructArray<Color>(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.SetColorArray");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2317284
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetVectorArray(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, List<Vector4>>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetVectorArray((int)LuaDLL.lua_tonumber(L, 2), (List<Vector4>)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<int, Vector4[]>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetVectorArray((int)LuaDLL.lua_tonumber(L, 2), ToLua.ToStructArray<Vector4>(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, List<Vector4>>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetVectorArray(ToLua.ToString(L, 2), (List<Vector4>)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, Vector4[]>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetVectorArray(ToLua.ToString(L, 2), ToLua.ToStructArray<Vector4>(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.SetVectorArray");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23178EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetMatrixArray(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, List<Matrix4x4>>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetMatrixArray((int)LuaDLL.lua_tonumber(L, 2), (List<Matrix4x4>)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<int, Matrix4x4[]>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetMatrixArray((int)LuaDLL.lua_tonumber(L, 2), ToLua.ToStructArray<Matrix4x4>(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, List<Matrix4x4>>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetMatrixArray(ToLua.ToString(L, 2), (List<Matrix4x4>)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, Matrix4x4[]>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetMatrixArray(ToLua.ToString(L, 2), ToLua.ToStructArray<Matrix4x4>(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.SetMatrixArray");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2317F54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetFloat(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                LuaDLL.lua_pushnumber(L, target.GetFloat((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                LuaDLL.lua_pushnumber(L, target.GetFloat(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.GetFloat");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2318318
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetInt(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                LuaDLL.lua_pushinteger(L, target.GetInt((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                LuaDLL.lua_pushinteger(L, target.GetInt(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.GetInt");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23186D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetColor(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetColor((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetColor(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.GetColor");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2318A64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetVector(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetVector((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetVector(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.GetVector");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2318DF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetMatrix(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.PushValue(L, target.GetMatrix((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.PushValue(L, target.GetMatrix(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.GetMatrix");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23191CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTexture(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetTexture((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetTexture(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.GetTexture");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2319568
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetFloatArray(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, List<float>>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.GetFloatArray((int)LuaDLL.lua_tonumber(L, 2), (List<float>)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetFloatArray((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, List<float>>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.GetFloatArray(ToLua.ToString(L, 2), (List<float>)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetFloatArray(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.GetFloatArray");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2319BD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetColorArray(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, List<Color>>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.GetColorArray((int)LuaDLL.lua_tonumber(L, 2), (List<Color>)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetColorArray((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, List<Color>>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.GetColorArray(ToLua.ToString(L, 2), (List<Color>)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetColorArray(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.GetColorArray");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231A238
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetVectorArray(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, List<Vector4>>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.GetVectorArray((int)LuaDLL.lua_tonumber(L, 2), (List<Vector4>)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetVectorArray((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, List<Vector4>>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.GetVectorArray(ToLua.ToString(L, 2), (List<Vector4>)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetVectorArray(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.GetVectorArray");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231A8A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetMatrixArray(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, List<Matrix4x4>>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.GetMatrixArray((int)LuaDLL.lua_tonumber(L, 2), (List<Matrix4x4>)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetMatrixArray((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, List<Matrix4x4>>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.GetMatrixArray(ToLua.ToString(L, 2), (List<Matrix4x4>)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetMatrixArray(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.GetMatrixArray");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231AF08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTextureOffset(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, Vector2>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetTextureOffset((int)LuaDLL.lua_tonumber(L, 2), ToLua.ToVector2(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, Vector2>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetTextureOffset(ToLua.ToString(L, 2), ToLua.ToVector2(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.SetTextureOffset");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231B2A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTextureScale(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, Vector2>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetTextureScale((int)LuaDLL.lua_tonumber(L, 2), ToLua.ToVector2(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, Vector2>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                target.SetTextureScale(ToLua.ToString(L, 2), ToLua.ToVector2(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.SetTextureScale");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231B640
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTextureOffset(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetTextureOffset((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetTextureOffset(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.GetTextureOffset");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231B9D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTextureScale(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetTextureScale((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.Push(L, target.GetTextureScale(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.GetTextureScale");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231BD68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOTogglePause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOTogglePause());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231BF28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOSmoothRewind(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOSmoothRewind());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231C0E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DORewind(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DORewind(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DORewind());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.DORewind");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231C3F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DORestart(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DORestart(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DORestart());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.DORestart");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231C700
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlayForward(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOPlayForward());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231C8C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlayBackwards(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOPlayBackwards());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231CA80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOPlay());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231CC40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOPause());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231CE00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOGoto(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DOGoto((float)LuaDLL.luaL_checknumber(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DOGoto((float)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.DOGoto");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231D158
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOFlip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOFlip());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231D318
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOKill(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DOKill(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DOKill());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.DOKill");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231D624
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOComplete(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DOComplete(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DOComplete());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.DOComplete");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231D930
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOBlendableColor(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.PushObject(L, target.DOBlendableColor(ToLua.ToColor(L, 2), ToLua.CheckString(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.PushObject(L, target.DOBlendableColor(ToLua.ToColor(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.DOBlendableColor");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231DCF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOVector(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            ToLua.PushObject(L, target.DOVector(ToLua.ToVector4(L, 2), ToLua.CheckString(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231DF3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOTiling(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.PushObject(L, target.DOTiling(ToLua.ToVector2(L, 2), ToLua.CheckString(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.PushObject(L, target.DOTiling(ToLua.ToVector2(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.DOTiling");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231E2D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOOffset(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.PushObject(L, target.DOOffset(ToLua.ToVector2(L, 2), ToLua.CheckString(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.PushObject(L, target.DOOffset(ToLua.ToVector2(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.DOOffset");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231E664
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOFloat(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            Material target = (Material)ToLua.CheckObject<Material>(L, 1);
            ToLua.PushObject(L, target.DOFloat((float)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckString(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231E890
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOFade(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.PushObject(L, target.DOFade((float)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckString(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.PushObject(L, target.DOFade((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.DOFade");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231EC1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOColor(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.PushObject(L, target.DOColor(ToLua.ToColor(L, 2), ToLua.CheckString(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Material target = (Material)ToLua.CheckObject<Material>(L, 1);
                ToLua.PushObject(L, target.DOColor(ToLua.ToColor(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Material.DOColor");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x231EFDC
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

    // RVA: 0x231F220
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shader(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((Material)obj).shader);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shader on a nil value"); }
    }

    // RVA: 0x231F3D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_color(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Material)obj).color);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index color on a nil value"); }
    }

    // RVA: 0x231F584
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mainTexture(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Material)obj).mainTexture);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index mainTexture on a nil value"); }
    }

    // RVA: 0x231F734
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mainTextureOffset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Material)obj).mainTextureOffset);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index mainTextureOffset on a nil value"); }
    }

    // RVA: 0x231F8E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mainTextureScale(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Material)obj).mainTextureScale);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index mainTextureScale on a nil value"); }
    }

    // RVA: 0x231FA8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_renderQueue(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Material)obj).renderQueue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index renderQueue on a nil value"); }
    }

    // RVA: 0x231FC60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_globalIlluminationFlags(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Material)obj).globalIlluminationFlags);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index globalIlluminationFlags on a nil value"); }
    }

    // RVA: 0x231FE2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_doubleSidedGI(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Material)obj).doubleSidedGI);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index doubleSidedGI on a nil value"); }
    }

    // RVA: 0x2320000
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_enableInstancing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Material)obj).enableInstancing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index enableInstancing on a nil value"); }
    }

    // RVA: 0x23201D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_passCount(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Material)obj).passCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index passCount on a nil value"); }
    }

    // RVA: 0x23203A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shaderKeywords(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Material)obj).shaderKeywords);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shaderKeywords on a nil value"); }
    }

    // RVA: 0x2320558
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shader(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Material)obj).shader = (Shader)ToLua.CheckObject(L, 2, typeof(Shader));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shader on a nil value"); }
    }

    // RVA: 0x2320774
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_color(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Material)obj).color = ToLua.ToColor(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index color on a nil value"); }
    }

    // RVA: 0x2320920
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_mainTexture(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Material)obj).mainTexture = (Texture)ToLua.CheckObject<Texture>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index mainTexture on a nil value"); }
    }

    // RVA: 0x2320B1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_mainTextureOffset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Material)obj).mainTextureOffset = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index mainTextureOffset on a nil value"); }
    }

    // RVA: 0x2320CC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_mainTextureScale(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Material)obj).mainTextureScale = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index mainTextureScale on a nil value"); }
    }

    // RVA: 0x2320E74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_renderQueue(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Material)obj).renderQueue = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index renderQueue on a nil value"); }
    }

    // RVA: 0x2321048
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_globalIlluminationFlags(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Material)obj).globalIlluminationFlags = (MaterialGlobalIlluminationFlags)ToLua.CheckObject(L, 2, typeof(MaterialGlobalIlluminationFlags));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index globalIlluminationFlags on a nil value"); }
    }

    // RVA: 0x232126C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_doubleSidedGI(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Material)obj).doubleSidedGI = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index doubleSidedGI on a nil value"); }
    }

    // RVA: 0x2321440
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_enableInstancing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Material)obj).enableInstancing = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index enableInstancing on a nil value"); }
    }

    // RVA: 0x2321614
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shaderKeywords(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Material)obj).shaderKeywords = ToLua.CheckStringArray(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shaderKeywords on a nil value"); }
    }

    // RVA: 0x2322CE8
    public UnityEngine_MaterialWrap() { }
}
