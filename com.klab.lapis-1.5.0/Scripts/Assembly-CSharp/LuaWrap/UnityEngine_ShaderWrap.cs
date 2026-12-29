using System;
using LuaInterface;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

public class UnityEngine_ShaderWrap
{
    // RVA: 0x241E034
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Shader), typeof(Object), null);
        L.RegFunction("Find", Find);
        L.RegFunction("EnableKeyword", EnableKeyword);
        L.RegFunction("DisableKeyword", DisableKeyword);
        L.RegFunction("IsKeywordEnabled", IsKeywordEnabled);
        L.RegFunction("WarmupAllShaders", WarmupAllShaders);
        L.RegFunction("PropertyToID", PropertyToID);
        L.RegFunction("GetDependency", GetDependency);
        L.RegFunction("FindPassTagValue", FindPassTagValue);
        L.RegFunction("SetGlobalFloat", SetGlobalFloat);
        L.RegFunction("SetGlobalInt", SetGlobalInt);
        L.RegFunction("SetGlobalVector", SetGlobalVector);
        L.RegFunction("SetGlobalColor", SetGlobalColor);
        L.RegFunction("SetGlobalMatrix", SetGlobalMatrix);
        L.RegFunction("SetGlobalTexture", SetGlobalTexture);
        L.RegFunction("SetGlobalBuffer", SetGlobalBuffer);
        L.RegFunction("SetGlobalConstantBuffer", SetGlobalConstantBuffer);
        L.RegFunction("SetGlobalFloatArray", SetGlobalFloatArray);
        L.RegFunction("SetGlobalVectorArray", SetGlobalVectorArray);
        L.RegFunction("SetGlobalMatrixArray", SetGlobalMatrixArray);
        L.RegFunction("GetGlobalFloat", GetGlobalFloat);
        L.RegFunction("GetGlobalInt", GetGlobalInt);
        L.RegFunction("GetGlobalVector", GetGlobalVector);
        L.RegFunction("GetGlobalColor", GetGlobalColor);
        L.RegFunction("GetGlobalMatrix", GetGlobalMatrix);
        L.RegFunction("GetGlobalTexture", GetGlobalTexture);
        L.RegFunction("GetGlobalFloatArray", GetGlobalFloatArray);
        L.RegFunction("GetGlobalVectorArray", GetGlobalVectorArray);
        L.RegFunction("GetGlobalMatrixArray", GetGlobalMatrixArray);
        L.RegFunction("GetPropertyCount", GetPropertyCount);
        L.RegFunction("FindPropertyIndex", FindPropertyIndex);
        L.RegFunction("GetPropertyName", GetPropertyName);
        L.RegFunction("GetPropertyNameId", GetPropertyNameId);
        L.RegFunction("GetPropertyType", GetPropertyType);
        L.RegFunction("GetPropertyDescription", GetPropertyDescription);
        L.RegFunction("GetPropertyFlags", GetPropertyFlags);
        L.RegFunction("GetPropertyAttributes", GetPropertyAttributes);
        L.RegFunction("GetPropertyDefaultFloatValue", GetPropertyDefaultFloatValue);
        L.RegFunction("GetPropertyDefaultVectorValue", GetPropertyDefaultVectorValue);
        L.RegFunction("GetPropertyRangeLimits", GetPropertyRangeLimits);
        L.RegFunction("GetPropertyTextureDimension", GetPropertyTextureDimension);
        L.RegFunction("GetPropertyTextureDefaultName", GetPropertyTextureDefaultName);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("maximumLOD", get_maximumLOD, set_maximumLOD);
        L.RegVar("globalMaximumLOD", get_globalMaximumLOD, set_globalMaximumLOD);
        L.RegVar("isSupported", get_isSupported, null);
        L.RegVar("globalRenderPipeline", get_globalRenderPipeline, set_globalRenderPipeline);
        L.RegVar("renderQueue", get_renderQueue, null);
        L.RegVar("passCount", get_passCount, null);
        L.EndClass();
    }

    // RVA: 0x24161A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Find(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToLua.PushSealed(L, Shader.Find(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2416300
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EnableKeyword(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Shader.EnableKeyword(ToLua.CheckString(L, 1));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2416440
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DisableKeyword(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Shader.DisableKeyword(ToLua.CheckString(L, 1));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2416580
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsKeywordEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushboolean(L, Shader.IsKeywordEnabled(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24166FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int WarmupAllShaders(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            Shader.WarmupAllShaders();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2416828
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PropertyToID(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushinteger(L, Shader.PropertyToID(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24169A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetDependency(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Shader target = (Shader)ToLua.CheckObject(L, 1, typeof(Shader));
            ToLua.PushSealed(L, target.GetDependency(ToLua.CheckString(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2416B98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindPassTagValue(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Shader target = (Shader)ToLua.CheckObject(L, 1, typeof(Shader));
            ToLua.PushValue(L, target.FindPassTagValue((int)LuaDLL.luaL_checknumber(L, 2), StackTraits<ShaderTagId>.Check(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2416E14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGlobalFloat(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int, float>(L, 1))
            {
                Shader.SetGlobalFloat((int)LuaDLL.lua_tonumber(L, 1), (float)LuaDLL.lua_tonumber(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, float>(L, 1))
            {
                Shader.SetGlobalFloat(ToLua.ToString(L, 1), (float)LuaDLL.lua_tonumber(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.SetGlobalFloat");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24170E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGlobalInt(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int, int>(L, 1))
            {
                Shader.SetGlobalInt((int)LuaDLL.lua_tonumber(L, 1), (int)LuaDLL.lua_tonumber(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, int>(L, 1))
            {
                Shader.SetGlobalInt(ToLua.ToString(L, 1), (int)LuaDLL.lua_tonumber(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.SetGlobalInt");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24173BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGlobalVector(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int, Vector4>(L, 1))
            {
                Shader.SetGlobalVector((int)LuaDLL.lua_tonumber(L, 1), ToLua.ToVector4(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, Vector4>(L, 1))
            {
                Shader.SetGlobalVector(ToLua.ToString(L, 1), ToLua.ToVector4(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.SetGlobalVector");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2417690
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGlobalColor(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int, Color>(L, 1))
            {
                Shader.SetGlobalColor((int)LuaDLL.lua_tonumber(L, 1), ToLua.ToColor(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, Color>(L, 1))
            {
                Shader.SetGlobalColor(ToLua.ToString(L, 1), ToLua.ToColor(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.SetGlobalColor");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2417964
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGlobalMatrix(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int, Matrix4x4>(L, 1))
            {
                Shader.SetGlobalMatrix((int)LuaDLL.lua_tonumber(L, 1), StackTraits<Matrix4x4>.To(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, Matrix4x4>(L, 1))
            {
                Shader.SetGlobalMatrix(ToLua.ToString(L, 1), StackTraits<Matrix4x4>.To(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.SetGlobalMatrix");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2417CC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGlobalTexture(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, RenderTexture, RenderTextureSubElement>(L, 1))
            {
                Shader.SetGlobalTexture((int)LuaDLL.lua_tonumber(L, 1), (RenderTexture)ToLua.ToObject(L, 2), (RenderTextureSubElement)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<int, Texture>(L, 1))
            {
                Shader.SetGlobalTexture((int)LuaDLL.lua_tonumber(L, 1), (Texture)ToLua.ToObject(L, 2));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, RenderTexture, RenderTextureSubElement>(L, 1))
            {
                Shader.SetGlobalTexture(ToLua.ToString(L, 1), (RenderTexture)ToLua.ToObject(L, 2), (RenderTextureSubElement)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, Texture>(L, 1))
            {
                Shader.SetGlobalTexture(ToLua.ToString(L, 1), (Texture)ToLua.ToObject(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.SetGlobalTexture");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24182A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGlobalBuffer(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int, ComputeBuffer>(L, 1))
            {
                Shader.SetGlobalBuffer((int)LuaDLL.lua_tonumber(L, 1), (ComputeBuffer)ToLua.ToObject(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, ComputeBuffer>(L, 1))
            {
                Shader.SetGlobalBuffer(ToLua.ToString(L, 1), (ComputeBuffer)ToLua.ToObject(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.SetGlobalBuffer");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24185D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGlobalConstantBuffer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            Shader.SetGlobalConstantBuffer((int)LuaDLL.luaL_checknumber(L, 1), (ComputeBuffer)ToLua.CheckObject(L, 2, typeof(ComputeBuffer)), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2418808
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGlobalFloatArray(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int, List<float>>(L, 1))
            {
                Shader.SetGlobalFloatArray((int)LuaDLL.lua_tonumber(L, 1), (List<float>)ToLua.ToObject(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<int, float[]>(L, 1))
            {
                Shader.SetGlobalFloatArray((int)LuaDLL.lua_tonumber(L, 1), ToLua.ToNumberArray<float>(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, List<float>>(L, 1))
            {
                Shader.SetGlobalFloatArray(ToLua.ToString(L, 1), (List<float>)ToLua.ToObject(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, float[]>(L, 1))
            {
                Shader.SetGlobalFloatArray(ToLua.ToString(L, 1), ToLua.ToNumberArray<float>(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.SetGlobalFloatArray");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2418CE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGlobalVectorArray(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int, List<Vector4>>(L, 1))
            {
                Shader.SetGlobalVectorArray((int)LuaDLL.lua_tonumber(L, 1), (List<Vector4>)ToLua.ToObject(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<int, Vector4[]>(L, 1))
            {
                Shader.SetGlobalVectorArray((int)LuaDLL.lua_tonumber(L, 1), ToLua.ToStructArray<Vector4>(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, List<Vector4>>(L, 1))
            {
                Shader.SetGlobalVectorArray(ToLua.ToString(L, 1), (List<Vector4>)ToLua.ToObject(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, Vector4[]>(L, 1))
            {
                Shader.SetGlobalVectorArray(ToLua.ToString(L, 1), ToLua.ToStructArray<Vector4>(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.SetGlobalVectorArray");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24191B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGlobalMatrixArray(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int, List<Matrix4x4>>(L, 1))
            {
                Shader.SetGlobalMatrixArray((int)LuaDLL.lua_tonumber(L, 1), (List<Matrix4x4>)ToLua.ToObject(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<int, Matrix4x4[]>(L, 1))
            {
                Shader.SetGlobalMatrixArray((int)LuaDLL.lua_tonumber(L, 1), ToLua.ToStructArray<Matrix4x4>(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, List<Matrix4x4>>(L, 1))
            {
                Shader.SetGlobalMatrixArray(ToLua.ToString(L, 1), (List<Matrix4x4>)ToLua.ToObject(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, Matrix4x4[]>(L, 1))
            {
                Shader.SetGlobalMatrixArray(ToLua.ToString(L, 1), ToLua.ToStructArray<Matrix4x4>(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.SetGlobalMatrixArray");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2419690
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGlobalFloat(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1 && TypeChecker.CheckTypes<int>(L, 1))
            {
                LuaDLL.lua_pushnumber(L, Shader.GetGlobalFloat((int)LuaDLL.lua_tonumber(L, 1)));
                return 1;
            }
            if (count == 1 && TypeChecker.CheckTypes<string>(L, 1))
            {
                LuaDLL.lua_pushnumber(L, Shader.GetGlobalFloat(ToLua.ToString(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.GetGlobalFloat");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2419950
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGlobalInt(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1 && TypeChecker.CheckTypes<int>(L, 1))
            {
                LuaDLL.lua_pushinteger(L, Shader.GetGlobalInt((int)LuaDLL.lua_tonumber(L, 1)));
                return 1;
            }
            if (count == 1 && TypeChecker.CheckTypes<string>(L, 1))
            {
                LuaDLL.lua_pushinteger(L, Shader.GetGlobalInt(ToLua.ToString(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.GetGlobalInt");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2419C04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGlobalVector(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1 && TypeChecker.CheckTypes<int>(L, 1))
            {
                ToLua.Push(L, Shader.GetGlobalVector((int)LuaDLL.lua_tonumber(L, 1)));
                return 1;
            }
            if (count == 1 && TypeChecker.CheckTypes<string>(L, 1))
            {
                ToLua.Push(L, Shader.GetGlobalVector(ToLua.ToString(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.GetGlobalVector");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2419EEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGlobalColor(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1 && TypeChecker.CheckTypes<int>(L, 1))
            {
                ToLua.Push(L, Shader.GetGlobalColor((int)LuaDLL.lua_tonumber(L, 1)));
                return 1;
            }
            if (count == 1 && TypeChecker.CheckTypes<string>(L, 1))
            {
                ToLua.Push(L, Shader.GetGlobalColor(ToLua.ToString(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.GetGlobalColor");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241A1D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGlobalMatrix(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1 && TypeChecker.CheckTypes<int>(L, 1))
            {
                ToLua.PushValue(L, Shader.GetGlobalMatrix((int)LuaDLL.lua_tonumber(L, 1)));
                return 1;
            }
            if (count == 1 && TypeChecker.CheckTypes<string>(L, 1))
            {
                ToLua.PushValue(L, Shader.GetGlobalMatrix(ToLua.ToString(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.GetGlobalMatrix");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241A4D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGlobalTexture(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1 && TypeChecker.CheckTypes<int>(L, 1))
            {
                ToLua.Push(L, Shader.GetGlobalTexture((int)LuaDLL.lua_tonumber(L, 1)));
                return 1;
            }
            if (count == 1 && TypeChecker.CheckTypes<string>(L, 1))
            {
                ToLua.Push(L, Shader.GetGlobalTexture(ToLua.ToString(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.GetGlobalTexture");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241A790
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGlobalFloatArray(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int, List<float>>(L, 1))
            {
                Shader.GetGlobalFloatArray((int)LuaDLL.lua_tonumber(L, 1), (List<float>)ToLua.ToObject(L, 2));
                return 0;
            }
            if (count == 1 && TypeChecker.CheckTypes<int>(L, 1))
            {
                ToLua.Push(L, Shader.GetGlobalFloatArray((int)LuaDLL.lua_tonumber(L, 1)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, List<float>>(L, 1))
            {
                Shader.GetGlobalFloatArray(ToLua.ToString(L, 1), (List<float>)ToLua.ToObject(L, 2));
                return 0;
            }
            if (count == 1 && TypeChecker.CheckTypes<string>(L, 1))
            {
                ToLua.Push(L, Shader.GetGlobalFloatArray(ToLua.ToString(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.GetGlobalFloatArray");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241AC58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGlobalVectorArray(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int, List<Vector4>>(L, 1))
            {
                Shader.GetGlobalVectorArray((int)LuaDLL.lua_tonumber(L, 1), (List<Vector4>)ToLua.ToObject(L, 2));
                return 0;
            }
            if (count == 1 && TypeChecker.CheckTypes<int>(L, 1))
            {
                ToLua.Push(L, Shader.GetGlobalVectorArray((int)LuaDLL.lua_tonumber(L, 1)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, List<Vector4>>(L, 1))
            {
                Shader.GetGlobalVectorArray(ToLua.ToString(L, 1), (List<Vector4>)ToLua.ToObject(L, 2));
                return 0;
            }
            if (count == 1 && TypeChecker.CheckTypes<string>(L, 1))
            {
                ToLua.Push(L, Shader.GetGlobalVectorArray(ToLua.ToString(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.GetGlobalVectorArray");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241B120
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGlobalMatrixArray(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int, List<Matrix4x4>>(L, 1))
            {
                Shader.GetGlobalMatrixArray((int)LuaDLL.lua_tonumber(L, 1), (List<Matrix4x4>)ToLua.ToObject(L, 2));
                return 0;
            }
            if (count == 1 && TypeChecker.CheckTypes<int>(L, 1))
            {
                ToLua.Push(L, Shader.GetGlobalMatrixArray((int)LuaDLL.lua_tonumber(L, 1)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, List<Matrix4x4>>(L, 1))
            {
                Shader.GetGlobalMatrixArray(ToLua.ToString(L, 1), (List<Matrix4x4>)ToLua.ToObject(L, 2));
                return 0;
            }
            if (count == 1 && TypeChecker.CheckTypes<string>(L, 1))
            {
                ToLua.Push(L, Shader.GetGlobalMatrixArray(ToLua.ToString(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Shader.GetGlobalMatrixArray");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241B5E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPropertyCount(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Shader target = (Shader)ToLua.CheckObject(L, 1, typeof(Shader));
            LuaDLL.lua_pushinteger(L, target.GetPropertyCount());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241B7CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindPropertyIndex(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Shader target = (Shader)ToLua.CheckObject(L, 1, typeof(Shader));
            LuaDLL.lua_pushinteger(L, target.FindPropertyIndex(ToLua.CheckString(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241B9DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPropertyName(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Shader target = (Shader)ToLua.CheckObject(L, 1, typeof(Shader));
            LuaDLL.lua_pushstring(L, target.GetPropertyName((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241BBE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPropertyNameId(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Shader target = (Shader)ToLua.CheckObject(L, 1, typeof(Shader));
            LuaDLL.lua_pushinteger(L, target.GetPropertyNameId((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241BDF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPropertyType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Shader target = (Shader)ToLua.CheckObject(L, 1, typeof(Shader));
            ToLua.Push(L, target.GetPropertyType((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241C014
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPropertyDescription(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Shader target = (Shader)ToLua.CheckObject(L, 1, typeof(Shader));
            LuaDLL.lua_pushstring(L, target.GetPropertyDescription((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241C220
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPropertyFlags(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Shader target = (Shader)ToLua.CheckObject(L, 1, typeof(Shader));
            ToLua.Push(L, target.GetPropertyFlags((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241C440
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPropertyAttributes(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Shader target = (Shader)ToLua.CheckObject(L, 1, typeof(Shader));
            ToLua.Push(L, target.GetPropertyAttributes((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241C64C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPropertyDefaultFloatValue(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Shader target = (Shader)ToLua.CheckObject(L, 1, typeof(Shader));
            LuaDLL.lua_pushnumber(L, target.GetPropertyDefaultFloatValue((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241C858
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPropertyDefaultVectorValue(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Shader target = (Shader)ToLua.CheckObject(L, 1, typeof(Shader));
            ToLua.Push(L, target.GetPropertyDefaultVectorValue((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241CA60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPropertyRangeLimits(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Shader target = (Shader)ToLua.CheckObject(L, 1, typeof(Shader));
            ToLua.Push(L, target.GetPropertyRangeLimits((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241CC68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPropertyTextureDimension(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Shader target = (Shader)ToLua.CheckObject(L, 1, typeof(Shader));
            ToLua.Push(L, target.GetPropertyTextureDimension((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241CE88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPropertyTextureDefaultName(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Shader target = (Shader)ToLua.CheckObject(L, 1, typeof(Shader));
            LuaDLL.lua_pushstring(L, target.GetPropertyTextureDefaultName((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241D094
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

    // RVA: 0x241D2D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maximumLOD(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Shader)obj).maximumLOD);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index maximumLOD on a nil value"); }
    }

    // RVA: 0x241D490
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_globalMaximumLOD(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, Shader.globalMaximumLOD);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241D5C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isSupported(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Shader)obj).isSupported);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isSupported on a nil value"); }
    }

    // RVA: 0x241D778
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_globalRenderPipeline(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, Shader.globalRenderPipeline);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241D8A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_renderQueue(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Shader)obj).renderQueue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index renderQueue on a nil value"); }
    }

    // RVA: 0x241DA60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_passCount(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Shader)obj).passCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index passCount on a nil value"); }
    }

    // RVA: 0x241DC18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_maximumLOD(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Shader)obj).maximumLOD = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index maximumLOD on a nil value"); }
    }

    // RVA: 0x241DDD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_globalMaximumLOD(IntPtr L)
    {
        try
        {
            Shader.globalMaximumLOD = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241DF04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_globalRenderPipeline(IntPtr L)
    {
        try
        {
            Shader.globalRenderPipeline = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x241EDC4
    public UnityEngine_ShaderWrap() { }
}
