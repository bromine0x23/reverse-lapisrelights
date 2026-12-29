// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1534FDC
using System;
using LuaInterface;

public class PiplineSettingWrap
{
    // RVA: 0x1534A20
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(PiplineSetting), typeof(EffectSetting<PiplineSetting>), null);
        L.RegFunction("Clone", Clone);
        L.RegFunction("New", _CreatePiplineSetting);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("ratio", get_ratio, set_ratio);
        L.RegVar("resolutionScale", get_resolutionScale, set_resolutionScale);
        L.RegVar("CameraClipping", get_CameraClipping, set_CameraClipping);
        L.RegVar("AllowHDR", get_AllowHDR, set_AllowHDR);
        L.RegVar("AllowMSAA", get_AllowMSAA, set_AllowMSAA);
        L.RegVar("depthTextureMode", get_depthTextureMode, set_depthTextureMode);
        L.RegVar("MRTTexture", get_MRTTexture, set_MRTTexture);
        L.RegVar("piplineType", get_piplineType, set_piplineType);
        L.RegVar("AntiAilas", get_AntiAilas, set_AntiAilas);
        L.RegVar("DebugStepCount", get_DebugStepCount, null);
        L.RegVar("EffectName", get_EffectName, null);
        L.EndClass();
    }

    // RVA: 0x15320D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreatePiplineSetting(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: PiplineSetting.New");
            ToLua.PushObject(L, new PiplineSetting());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1532284
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clone(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            PiplineSetting obj = (PiplineSetting)ToLua.CheckObject<PiplineSetting>(L, 1);
            ToLua.PushObject(L, obj.Clone());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1532454
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ratio(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((PiplineSetting)o).ratio);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ratio on a nil value"); }
    }

    // RVA: 0x15337C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ratio(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PiplineSetting)o).ratio = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ratio on a nil value"); }
    }

    // RVA: 0x1532624
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_resolutionScale(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((PiplineSetting)o).resolutionScale);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index resolutionScale on a nil value"); }
    }

    // RVA: 0x1533990
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_resolutionScale(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PiplineSetting)o).resolutionScale = (InterpFloat)ToLua.CheckObject(L, 2, typeof(InterpFloat));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index resolutionScale on a nil value"); }
    }

    // RVA: 0x15327CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CameraClipping(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((PiplineSetting)o).CameraClipping);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index CameraClipping on a nil value"); }
    }

    // RVA: 0x1533B98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_CameraClipping(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PiplineSetting)o).CameraClipping = (InterpVector2)ToLua.CheckObject(L, 2, typeof(InterpVector2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index CameraClipping on a nil value"); }
    }

    // RVA: 0x1532974
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AllowHDR(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((PiplineSetting)o).AllowHDR);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index AllowHDR on a nil value"); }
    }

    // RVA: 0x1533DA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_AllowHDR(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PiplineSetting)o).AllowHDR = (InterpBool)ToLua.CheckObject(L, 2, typeof(InterpBool));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index AllowHDR on a nil value"); }
    }

    // RVA: 0x1532B1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AllowMSAA(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((PiplineSetting)o).AllowMSAA);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index AllowMSAA on a nil value"); }
    }

    // RVA: 0x1533FA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_AllowMSAA(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PiplineSetting)o).AllowMSAA = (InterpBool)ToLua.CheckObject(L, 2, typeof(InterpBool));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index AllowMSAA on a nil value"); }
    }

    // RVA: 0x1532CC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_depthTextureMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((PiplineSetting)o).depthTextureMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index depthTextureMode on a nil value"); }
    }

    // RVA: 0x15341B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_depthTextureMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PiplineSetting)o).depthTextureMode = (UnityEngine.DepthTextureMode)ToLua.CheckObject(L, 2, typeof(UnityEngine.DepthTextureMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index depthTextureMode on a nil value"); }
    }

    // RVA: 0x1532E80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MRTTexture(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((PiplineSetting)o).MRTTexture);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MRTTexture on a nil value"); }
    }

    // RVA: 0x15343CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_MRTTexture(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PiplineSetting)o).MRTTexture = (MRTDataTexture)ToLua.CheckObject(L, 2, typeof(MRTDataTexture));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MRTTexture on a nil value"); }
    }

    // RVA: 0x153303C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_piplineType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((PiplineSetting)o).piplineType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index piplineType on a nil value"); }
    }

    // RVA: 0x15345E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_piplineType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PiplineSetting)o).piplineType = (PiplineType)ToLua.CheckObject(L, 2, typeof(PiplineType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index piplineType on a nil value"); }
    }

    // RVA: 0x15331F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AntiAilas(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((PiplineSetting)o).AntiAilas);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index AntiAilas on a nil value"); }
    }

    // RVA: 0x1534804
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_AntiAilas(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((PiplineSetting)o).AntiAilas = (AntiAilasing)ToLua.CheckObject(L, 2, typeof(AntiAilasing));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index AntiAilas on a nil value"); }
    }

    // RVA: 0x15333B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DebugStepCount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((PiplineSetting)o).DebugStepCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DebugStepCount on a nil value"); }
    }

    // RVA: 0x15335BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EffectName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((PiplineSetting)o).EffectName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index EffectName on a nil value"); }
    }
}
