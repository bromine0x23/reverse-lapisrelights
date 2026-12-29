using System;
using LuaInterface;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Rendering;

public class UnityEngine_LightWrap
{
    // RVA: 0x270237C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Light), typeof(Behaviour), null);
        L.RegFunction("Reset", Reset);
        L.RegFunction("AddCommandBuffer", AddCommandBuffer);
        L.RegFunction("AddCommandBufferAsync", AddCommandBufferAsync);
        L.RegFunction("RemoveCommandBuffer", RemoveCommandBuffer);
        L.RegFunction("RemoveCommandBuffers", RemoveCommandBuffers);
        L.RegFunction("RemoveAllCommandBuffers", RemoveAllCommandBuffers);
        L.RegFunction("GetCommandBuffers", GetCommandBuffers);
        L.RegFunction("GetLights", GetLights);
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
        L.RegFunction("DOShadowStrength", DOShadowStrength);
        L.RegFunction("DOIntensity", DOIntensity);
        L.RegFunction("DOColor", DOColor);
        L.RegFunction("New", _CreateUnityEngine_Light);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("type", get_type, set_type);
        L.RegVar("shape", get_shape, set_shape);
        L.RegVar("spotAngle", get_spotAngle, set_spotAngle);
        L.RegVar("innerSpotAngle", get_innerSpotAngle, set_innerSpotAngle);
        L.RegVar("color", get_color, set_color);
        L.RegVar("colorTemperature", get_colorTemperature, set_colorTemperature);
        L.RegVar("useColorTemperature", get_useColorTemperature, set_useColorTemperature);
        L.RegVar("intensity", get_intensity, set_intensity);
        L.RegVar("bounceIntensity", get_bounceIntensity, set_bounceIntensity);
        L.RegVar("useBoundingSphereOverride", get_useBoundingSphereOverride, set_useBoundingSphereOverride);
        L.RegVar("boundingSphereOverride", get_boundingSphereOverride, set_boundingSphereOverride);
        L.RegVar("shadowCustomResolution", get_shadowCustomResolution, set_shadowCustomResolution);
        L.RegVar("shadowBias", get_shadowBias, set_shadowBias);
        L.RegVar("shadowNormalBias", get_shadowNormalBias, set_shadowNormalBias);
        L.RegVar("shadowNearPlane", get_shadowNearPlane, set_shadowNearPlane);
        L.RegVar("useShadowMatrixOverride", get_useShadowMatrixOverride, set_useShadowMatrixOverride);
        L.RegVar("shadowMatrixOverride", get_shadowMatrixOverride, set_shadowMatrixOverride);
        L.RegVar("range", get_range, set_range);
        L.RegVar("flare", get_flare, set_flare);
        L.RegVar("bakingOutput", get_bakingOutput, set_bakingOutput);
        L.RegVar("cullingMask", get_cullingMask, set_cullingMask);
        L.RegVar("renderingLayerMask", get_renderingLayerMask, set_renderingLayerMask);
        L.RegVar("lightShadowCasterMode", get_lightShadowCasterMode, set_lightShadowCasterMode);
        L.RegVar("shadows", get_shadows, set_shadows);
        L.RegVar("shadowStrength", get_shadowStrength, set_shadowStrength);
        L.RegVar("shadowResolution", get_shadowResolution, set_shadowResolution);
        L.RegVar("layerShadowCullDistances", get_layerShadowCullDistances, set_layerShadowCullDistances);
        L.RegVar("cookieSize", get_cookieSize, set_cookieSize);
        L.RegVar("cookie", get_cookie, set_cookie);
        L.RegVar("renderMode", get_renderMode, set_renderMode);
        L.RegVar("commandBufferCount", get_commandBufferCount, null);
        L.EndClass();
    }

    // RVA: 0x26F76E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Light(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.Light.New");
            ToLua.PushSealed(L, new Light());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26F78A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reset(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
            target.Reset();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26F7A48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddCommandBuffer(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
                target.AddCommandBuffer((LightEvent)ToLua.CheckObject(L, 2, typeof(LightEvent)), (CommandBuffer)ToLua.CheckObject<CommandBuffer>(L, 3), (ShadowMapPass)ToLua.CheckObject(L, 4, typeof(ShadowMapPass)));
                return 0;
            }
            if (count == 3)
            {
                Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
                target.AddCommandBuffer((LightEvent)ToLua.CheckObject(L, 2, typeof(LightEvent)), (CommandBuffer)ToLua.CheckObject<CommandBuffer>(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Light.AddCommandBuffer");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26F7F28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddCommandBufferAsync(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
                target.AddCommandBufferAsync((LightEvent)ToLua.CheckObject(L, 2, typeof(LightEvent)), (CommandBuffer)ToLua.CheckObject<CommandBuffer>(L, 3), (ShadowMapPass)ToLua.CheckObject(L, 4, typeof(ShadowMapPass)), (ComputeQueueType)ToLua.CheckObject(L, 5, typeof(ComputeQueueType)));
                return 0;
            }
            if (count == 4)
            {
                Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
                target.AddCommandBufferAsync((LightEvent)ToLua.CheckObject(L, 2, typeof(LightEvent)), (CommandBuffer)ToLua.CheckObject<CommandBuffer>(L, 3), (ComputeQueueType)ToLua.CheckObject(L, 4, typeof(ComputeQueueType)));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Light.AddCommandBufferAsync");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26F84D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveCommandBuffer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
            target.RemoveCommandBuffer((LightEvent)ToLua.CheckObject(L, 2, typeof(LightEvent)), (CommandBuffer)ToLua.CheckObject<CommandBuffer>(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26F8758
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveCommandBuffers(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
            target.RemoveCommandBuffers((LightEvent)ToLua.CheckObject(L, 2, typeof(LightEvent)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26F8974
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAllCommandBuffers(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
            target.RemoveAllCommandBuffers();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26F8B1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetCommandBuffers(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
            ToLua.Push(L, target.GetCommandBuffers((LightEvent)ToLua.CheckObject(L, 2, typeof(LightEvent))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26F8D50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetLights(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ToLua.Push(L, Light.GetLights((LightType)ToLua.CheckObject(L, 1, typeof(LightType)), (int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26F8F78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOTogglePause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
            LuaDLL.lua_pushinteger(L, target.DOTogglePause());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26F9158
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOSmoothRewind(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
            LuaDLL.lua_pushinteger(L, target.DOSmoothRewind());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26F9338
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DORewind(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
                LuaDLL.lua_pushinteger(L, target.DORewind(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
                LuaDLL.lua_pushinteger(L, target.DORewind());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Light.DORewind");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26F9684
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DORestart(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
                LuaDLL.lua_pushinteger(L, target.DORestart(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
                LuaDLL.lua_pushinteger(L, target.DORestart());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Light.DORestart");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26F99D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlayForward(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
            LuaDLL.lua_pushinteger(L, target.DOPlayForward());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26F9BB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlayBackwards(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
            LuaDLL.lua_pushinteger(L, target.DOPlayBackwards());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26F9D90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
            LuaDLL.lua_pushinteger(L, target.DOPlay());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26F9F70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
            LuaDLL.lua_pushinteger(L, target.DOPause());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26FA150
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOGoto(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
                LuaDLL.lua_pushinteger(L, target.DOGoto((float)LuaDLL.luaL_checknumber(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
                LuaDLL.lua_pushinteger(L, target.DOGoto((float)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Light.DOGoto");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26FA4E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOFlip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
            LuaDLL.lua_pushinteger(L, target.DOFlip());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26FA6C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOKill(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
                LuaDLL.lua_pushinteger(L, target.DOKill(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
                LuaDLL.lua_pushinteger(L, target.DOKill());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Light.DOKill");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26FAA14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOComplete(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
                LuaDLL.lua_pushinteger(L, target.DOComplete(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
                LuaDLL.lua_pushinteger(L, target.DOComplete());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Light.DOComplete");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26FAD60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOBlendableColor(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
            ToLua.PushObject(L, target.DOBlendableColor(ToLua.ToColor(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26FAFB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOShadowStrength(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
            ToLua.PushObject(L, target.DOShadowStrength((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26FB1E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOIntensity(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
            ToLua.PushObject(L, target.DOIntensity((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26FB410
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOColor(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Light target = (Light)ToLua.CheckObject(L, 1, typeof(Light));
            ToLua.PushObject(L, target.DOColor(ToLua.ToColor(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x26FB660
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

    // RVA: 0x26FB8A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_type(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Light)obj).type);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index type on a nil value"); }
    }

    // RVA: 0x26FBA54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shape(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Light)obj).shape);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shape on a nil value"); }
    }

    // RVA: 0x26FBC04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_spotAngle(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Light)obj).spotAngle);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index spotAngle on a nil value"); }
    }

    // RVA: 0x26FBDC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_innerSpotAngle(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Light)obj).innerSpotAngle);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index innerSpotAngle on a nil value"); }
    }

    // RVA: 0x26FBF8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_color(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Light)obj).color);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index color on a nil value"); }
    }

    // RVA: 0x26FC11C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_colorTemperature(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Light)obj).colorTemperature);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index colorTemperature on a nil value"); }
    }

    // RVA: 0x26FC2E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_useColorTemperature(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Light)obj).useColorTemperature);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useColorTemperature on a nil value"); }
    }

    // RVA: 0x26FC498
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_intensity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Light)obj).intensity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index intensity on a nil value"); }
    }

    // RVA: 0x26FC65C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_bounceIntensity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Light)obj).bounceIntensity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index bounceIntensity on a nil value"); }
    }

    // RVA: 0x26FC820
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_useBoundingSphereOverride(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Light)obj).useBoundingSphereOverride);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useBoundingSphereOverride on a nil value"); }
    }

    // RVA: 0x26FC9D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_boundingSphereOverride(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Light)obj).boundingSphereOverride);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index boundingSphereOverride on a nil value"); }
    }

    // RVA: 0x26FCB68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shadowCustomResolution(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Light)obj).shadowCustomResolution);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shadowCustomResolution on a nil value"); }
    }

    // RVA: 0x26FCD20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shadowBias(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Light)obj).shadowBias);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shadowBias on a nil value"); }
    }

    // RVA: 0x26FCEE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shadowNormalBias(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Light)obj).shadowNormalBias);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shadowNormalBias on a nil value"); }
    }

    // RVA: 0x26FD0A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shadowNearPlane(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Light)obj).shadowNearPlane);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shadowNearPlane on a nil value"); }
    }

    // RVA: 0x26FD26C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_useShadowMatrixOverride(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Light)obj).useShadowMatrixOverride);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useShadowMatrixOverride on a nil value"); }
    }

    // RVA: 0x26FD424
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shadowMatrixOverride(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((Light)obj).shadowMatrixOverride);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shadowMatrixOverride on a nil value"); }
    }

    // RVA: 0x26FD5D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_range(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Light)obj).range);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index range on a nil value"); }
    }

    // RVA: 0x26FD798
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_flare(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((Light)obj).flare);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index flare on a nil value"); }
    }

    // RVA: 0x26FD934
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_bakingOutput(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((Light)obj).bakingOutput);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index bakingOutput on a nil value"); }
    }

    // RVA: 0x26FDAE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cullingMask(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Light)obj).cullingMask);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index cullingMask on a nil value"); }
    }

    // RVA: 0x26FDC9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_renderingLayerMask(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Light)obj).renderingLayerMask);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index renderingLayerMask on a nil value"); }
    }

    // RVA: 0x26FDE54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_lightShadowCasterMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Light)obj).lightShadowCasterMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lightShadowCasterMode on a nil value"); }
    }

    // RVA: 0x26FE004
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shadows(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Light)obj).shadows);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shadows on a nil value"); }
    }

    // RVA: 0x26FE1B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shadowStrength(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Light)obj).shadowStrength);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shadowStrength on a nil value"); }
    }

    // RVA: 0x26FE378
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shadowResolution(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Light)obj).shadowResolution);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shadowResolution on a nil value"); }
    }

    // RVA: 0x26FE528
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_layerShadowCullDistances(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Light)obj).layerShadowCullDistances);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index layerShadowCullDistances on a nil value"); }
    }

    // RVA: 0x26FE6BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cookieSize(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Light)obj).cookieSize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index cookieSize on a nil value"); }
    }

    // RVA: 0x26FE880
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cookie(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Light)obj).cookie);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index cookie on a nil value"); }
    }

    // RVA: 0x26FEA14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_renderMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Light)obj).renderMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index renderMode on a nil value"); }
    }

    // RVA: 0x26FEBC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_commandBufferCount(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Light)obj).commandBufferCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index commandBufferCount on a nil value"); }
    }

    // RVA: 0x26FED7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_type(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).type = (LightType)ToLua.CheckObject(L, 2, typeof(LightType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index type on a nil value"); }
    }

    // RVA: 0x26FEF84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shape(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).shape = (LightShape)ToLua.CheckObject(L, 2, typeof(LightShape));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shape on a nil value"); }
    }

    // RVA: 0x26FF18C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_spotAngle(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).spotAngle = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index spotAngle on a nil value"); }
    }

    // RVA: 0x26FF344
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_innerSpotAngle(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).innerSpotAngle = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index innerSpotAngle on a nil value"); }
    }

    // RVA: 0x26FF4FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_color(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).color = ToLua.ToColor(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index color on a nil value"); }
    }

    // RVA: 0x26FF68C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_colorTemperature(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).colorTemperature = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index colorTemperature on a nil value"); }
    }

    // RVA: 0x26FF844
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_useColorTemperature(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).useColorTemperature = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useColorTemperature on a nil value"); }
    }

    // RVA: 0x26FF9FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_intensity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).intensity = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index intensity on a nil value"); }
    }

    // RVA: 0x26FFBB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_bounceIntensity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).bounceIntensity = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index bounceIntensity on a nil value"); }
    }

    // RVA: 0x26FFD6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_useBoundingSphereOverride(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).useBoundingSphereOverride = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useBoundingSphereOverride on a nil value"); }
    }

    // RVA: 0x26FFF24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_boundingSphereOverride(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).boundingSphereOverride = ToLua.ToVector4(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index boundingSphereOverride on a nil value"); }
    }

    // RVA: 0x27000B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shadowCustomResolution(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).shadowCustomResolution = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shadowCustomResolution on a nil value"); }
    }

    // RVA: 0x270026C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shadowBias(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).shadowBias = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shadowBias on a nil value"); }
    }

    // RVA: 0x2700424
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shadowNormalBias(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).shadowNormalBias = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shadowNormalBias on a nil value"); }
    }

    // RVA: 0x27005DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shadowNearPlane(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).shadowNearPlane = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shadowNearPlane on a nil value"); }
    }

    // RVA: 0x2700794
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_useShadowMatrixOverride(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).useShadowMatrixOverride = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useShadowMatrixOverride on a nil value"); }
    }

    // RVA: 0x270094C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shadowMatrixOverride(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).shadowMatrixOverride = StackTraits<Matrix4x4>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shadowMatrixOverride on a nil value"); }
    }

    // RVA: 0x2700B48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_range(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).range = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index range on a nil value"); }
    }

    // RVA: 0x2700D00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_flare(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).flare = (Flare)ToLua.CheckObject(L, 2, typeof(Flare));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index flare on a nil value"); }
    }

    // RVA: 0x2700F00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_bakingOutput(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).bakingOutput = StackTraits<LightBakingOutput>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index bakingOutput on a nil value"); }
    }

    // RVA: 0x27010FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_cullingMask(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).cullingMask = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index cullingMask on a nil value"); }
    }

    // RVA: 0x27012B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_renderingLayerMask(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).renderingLayerMask = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index renderingLayerMask on a nil value"); }
    }

    // RVA: 0x270146C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_lightShadowCasterMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).lightShadowCasterMode = (LightShadowCasterMode)ToLua.CheckObject(L, 2, typeof(LightShadowCasterMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lightShadowCasterMode on a nil value"); }
    }

    // RVA: 0x2701674
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shadows(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).shadows = (LightShadows)ToLua.CheckObject(L, 2, typeof(LightShadows));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shadows on a nil value"); }
    }

    // RVA: 0x270187C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shadowStrength(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).shadowStrength = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shadowStrength on a nil value"); }
    }

    // RVA: 0x2701A34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shadowResolution(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).shadowResolution = (LightShadowResolution)ToLua.CheckObject(L, 2, typeof(LightShadowResolution));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shadowResolution on a nil value"); }
    }

    // RVA: 0x2701C3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_layerShadowCullDistances(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).layerShadowCullDistances = ToLua.CheckNumberArray<float>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index layerShadowCullDistances on a nil value"); }
    }

    // RVA: 0x2701DDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_cookieSize(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).cookieSize = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index cookieSize on a nil value"); }
    }

    // RVA: 0x2701F94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_cookie(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).cookie = (Texture)ToLua.CheckObject<Texture>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index cookie on a nil value"); }
    }

    // RVA: 0x2702174
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_renderMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Light)obj).renderMode = (LightRenderMode)ToLua.CheckObject(L, 2, typeof(LightRenderMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index renderMode on a nil value"); }
    }

    // RVA: 0x270377C
    public UnityEngine_LightWrap() { }
}
