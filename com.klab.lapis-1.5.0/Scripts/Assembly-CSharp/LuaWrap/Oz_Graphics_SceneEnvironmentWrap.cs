// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x20A6930
using System;
using LuaInterface;
using Oz.Graphics;
using SeanLib.PostProcessV2;

public class Oz_Graphics_SceneEnvironmentWrap
{
    // RVA: 0x20A6498
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SceneEnvironment), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("Apply", Apply);
        L.RegFunction("ApplyPostProcess", ApplyPostProcess);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("ForbidApplyOnFirstEnable", get_ForbidApplyOnFirstEnable, set_ForbidApplyOnFirstEnable);
        L.RegVar("ApplyOnEnable", get_ApplyOnEnable, null);
        L.RegVar("ResetOnDisable", get_ResetOnDisable, null);
        L.RegVar("BatchSettings", get_BatchSettings, null);
        L.RegVar("RenderingSettings", get_RenderingSettings, null);
        L.RegVar("ShadowSettings", get_ShadowSettings, null);
        L.RegVar("ShaderSettings", get_ShaderSettings, null);
        L.RegVar("SettingsProfile", get_SettingsProfile, null);
        L.RegVar("PostProcessLayer", get_PostProcessLayer, null);
        L.RegVar("LightSettings", get_LightSettings, null);
        L.EndClass();
    }

    // RVA: 0x20A4D18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Apply(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SceneEnvironment obj = (SceneEnvironment)ToLua.CheckObject<SceneEnvironment>(L, 1);
            obj.Apply();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A4EA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyPostProcess(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SceneEnvironment obj = (SceneEnvironment)ToLua.CheckObject<SceneEnvironment>(L, 1);
            SettingsProfile arg0 = (SettingsProfile)ToLua.CheckObject<SettingsProfile>(L, 2);
            obj.ApplyPostProcess(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A509C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var left = (UnityEngine.Object)ToLua.ToObject(L, 1);
            var right = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, left == right);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A52E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ForbidApplyOnFirstEnable(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SceneEnvironment.ForbidApplyOnFirstEnable);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A543C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ApplyOnEnable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((SceneEnvironment)o).ApplyOnEnable);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ApplyOnEnable on a nil value"); }
    }

    // RVA: 0x20A5604
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ResetOnDisable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((SceneEnvironment)o).ResetOnDisable);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ResetOnDisable on a nil value"); }
    }

    // RVA: 0x20A57CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_BatchSettings(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SceneEnvironment)o).BatchSettings);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BatchSettings on a nil value"); }
    }

    // RVA: 0x20A596C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RenderingSettings(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SceneEnvironment)o).RenderingSettings);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index RenderingSettings on a nil value"); }
    }

    // RVA: 0x20A5B0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ShadowSettings(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SceneEnvironment)o).ShadowSettings);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ShadowSettings on a nil value"); }
    }

    // RVA: 0x20A5CAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ShaderSettings(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SceneEnvironment)o).ShaderSettings);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ShaderSettings on a nil value"); }
    }

    // RVA: 0x20A5E4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SettingsProfile(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SceneEnvironment)o).SettingsProfile);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index SettingsProfile on a nil value"); }
    }

    // RVA: 0x20A5FEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_PostProcessLayer(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SceneEnvironment)o).PostProcessLayer);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index PostProcessLayer on a nil value"); }
    }

    // RVA: 0x20A619C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LightSettings(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SceneEnvironment)o).LightSettings);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LightSettings on a nil value"); }
    }

    // RVA: 0x20A633C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ForbidApplyOnFirstEnable(IntPtr L)
    {
        try
        {
            SceneEnvironment.ForbidApplyOnFirstEnable = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
