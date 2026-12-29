// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x20A8D48
using System;
using LuaInterface;
using Oz.Graphics;

public class Oz_Graphics_ShadowSettingsWrap
{
    // RVA: 0x20A87A0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ShadowSettings), typeof(object), null);
        L.RegFunction("ApplyToScene", ApplyToScene);
        L.RegFunction("Reset", Reset);
        L.RegFunction("New", _CreateOz_Graphics_ShadowSettings);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("ShadowDistance", get_ShadowDistance, set_ShadowDistance);
        L.RegVar("UseGeometryShadow", get_UseGeometryShadow, null);
        L.RegVar("ForceGeometryShadow", get_ForceGeometryShadow, null);
        L.RegVar("ShadowMesh", get_ShadowMesh, null);
        L.RegVar("ShadowMaterial", get_ShadowMaterial, null);
        L.RegVar("UseRaycast", get_UseRaycast, null);
        L.RegVar("RaycastOrigin", get_RaycastOrigin, null);
        L.RegVar("CullingMask", get_CullingMask, null);
        L.RegVar("WorldHeight", get_WorldHeight, null);
        L.RegVar("MaxHeight", get_MaxHeight, null);
        L.RegVar("Rotation", get_Rotation, null);
        L.RegVar("ScaleCurve", get_ScaleCurve, null);
        L.RegVar("OffsetCurve", get_OffsetCurve, null);
        L.RegVar("AlphaCurve", get_AlphaCurve, null);
        L.EndClass();
    }

    // RVA: 0x20A6938
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_Graphics_ShadowSettings(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.Graphics.ShadowSettings.New");
            ToLua.PushObject(L, new ShadowSettings());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A6AF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyToScene(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ShadowSettings obj = (ShadowSettings)ToLua.CheckObject<ShadowSettings>(L, 1);
            obj.ApplyToScene();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A6C78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reset(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ShadowSettings obj = (ShadowSettings)ToLua.CheckObject<ShadowSettings>(L, 1);
            obj.Reset();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A6E00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ShadowDistance(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ShadowSettings)o).ShadowDistance);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ShadowDistance on a nil value"); }
    }

    // RVA: 0x20A6FD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UseGeometryShadow(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((ShadowSettings)o).UseGeometryShadow);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index UseGeometryShadow on a nil value"); }
    }

    // RVA: 0x20A7198
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ForceGeometryShadow(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((ShadowSettings)o).ForceGeometryShadow);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ForceGeometryShadow on a nil value"); }
    }

    // RVA: 0x20A7360
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ShadowMesh(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((ShadowSettings)o).ShadowMesh);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ShadowMesh on a nil value"); }
    }

    // RVA: 0x20A7508
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ShadowMaterial(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ShadowSettings)o).ShadowMaterial);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ShadowMaterial on a nil value"); }
    }

    // RVA: 0x20A76A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UseRaycast(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((ShadowSettings)o).UseRaycast);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index UseRaycast on a nil value"); }
    }

    // RVA: 0x20A7870
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RaycastOrigin(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ShadowSettings)o).RaycastOrigin);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index RaycastOrigin on a nil value"); }
    }

    // RVA: 0x20A7A10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CullingMask(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushLayerMask(L, ((ShadowSettings)o).CullingMask);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index CullingMask on a nil value"); }
    }

    // RVA: 0x20A7BB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_WorldHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ShadowSettings)o).WorldHeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index WorldHeight on a nil value"); }
    }

    // RVA: 0x20A7D80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MaxHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ShadowSettings)o).MaxHeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MaxHeight on a nil value"); }
    }

    // RVA: 0x20A7F50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Rotation(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ShadowSettings)o).Rotation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Rotation on a nil value"); }
    }

    // RVA: 0x20A80F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ScaleCurve(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ShadowSettings)o).ScaleCurve);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ScaleCurve on a nil value"); }
    }

    // RVA: 0x20A8294
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OffsetCurve(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ShadowSettings)o).OffsetCurve);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OffsetCurve on a nil value"); }
    }

    // RVA: 0x20A8434
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AlphaCurve(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ShadowSettings)o).AlphaCurve);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index AlphaCurve on a nil value"); }
    }

    // RVA: 0x20A85D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ShadowDistance(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ShadowSettings)o).ShadowDistance = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ShadowDistance on a nil value"); }
    }
}
