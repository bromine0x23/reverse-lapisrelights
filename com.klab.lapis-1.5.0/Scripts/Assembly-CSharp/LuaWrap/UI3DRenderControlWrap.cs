// =============================================================================
//  Lapis Re:Lights 1.5.0 → Assembly-CSharp.dll
//  UI3DRenderControlWrap
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;

public class UI3DRenderControlWrap
{
    // RVA: 0x19CC60C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UI3DRenderControl), typeof(MonoBehaviour), null);
        L.RegFunction("GetRTCameraTransform", GetRTCameraTransform);
        L.RegFunction("BindMainCameraRenderTexture", BindMainCameraRenderTexture);
        L.RegFunction("Reset", Reset);
        L.RegFunction("SetCameraPosition", SetCameraPosition);
        L.RegFunction("SetCameraRotation", SetCameraRotation);
        L.RegFunction("SetCullingMask", SetCullingMask);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x19CB8B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetRTCameraTransform(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UI3DRenderControl obj =
                (UI3DRenderControl)ToLua.CheckObject<UI3DRenderControl>(L, 1);
            Transform ret = obj.GetRTCameraTransform();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19CBA5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BindMainCameraRenderTexture(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UI3DRenderControl obj =
                (UI3DRenderControl)ToLua.CheckObject<UI3DRenderControl>(L, 1);
            obj.BindMainCameraRenderTexture();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19CBBE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reset(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            UI3DRenderControl obj =
                (UI3DRenderControl)ToLua.CheckObject<UI3DRenderControl>(L, 1);
            int width = (int)LuaDLL.luaL_checknumber(L, 2);
            int height = (int)LuaDLL.luaL_checknumber(L, 3);
            obj.Reset(width, height);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19CBDE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetCameraPosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            UI3DRenderControl obj =
                (UI3DRenderControl)ToLua.CheckObject<UI3DRenderControl>(L, 1);
            float x = (float)LuaDLL.luaL_checknumber(L, 2);
            float y = (float)LuaDLL.luaL_checknumber(L, 3);
            float z = (float)LuaDLL.luaL_checknumber(L, 4);
            obj.SetCameraPosition(x, y, z);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19CC000
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetCameraRotation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            UI3DRenderControl obj =
                (UI3DRenderControl)ToLua.CheckObject<UI3DRenderControl>(L, 1);
            float x = (float)LuaDLL.luaL_checknumber(L, 2);
            float y = (float)LuaDLL.luaL_checknumber(L, 3);
            float z = (float)LuaDLL.luaL_checknumber(L, 4);
            obj.SetCameraRotation(x, y, z);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19CC218
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetCullingMask(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UI3DRenderControl obj =
                (UI3DRenderControl)ToLua.CheckObject<UI3DRenderControl>(L, 1);
            string layer = ToLua.CheckString(L, 2);
            obj.SetCullingMask(layer);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19CC3C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object arg0 =
                (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object arg1 =
                (UnityEngine.Object)ToLua.ToObject(L, 2);
            bool ret = arg0 == arg1;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19CC8D8
    public UI3DRenderControlWrap()
    {
    }
}
