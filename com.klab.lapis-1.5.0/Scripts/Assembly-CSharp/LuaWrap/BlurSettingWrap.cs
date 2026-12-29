// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19A26D8
using System;
using LuaInterface;

public class BlurSettingWrap
{
    // RVA: 0x19A2184
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(BlurSetting), typeof(EffectSetting<BlurSetting>), null);
        L.RegFunction("Clone", Clone);
        L.RegFunction("New", _CreateBlurSetting);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("blurType", get_blurType, set_blurType);
        L.RegVar("BlurSize", get_BlurSize, set_BlurSize);
        L.RegVar("BlurLevel", get_BlurLevel, set_BlurLevel);
        L.RegVar("BlurDistance", get_BlurDistance, set_BlurDistance);
        L.RegVar("focalLength", get_focalLength, set_focalLength);
        L.RegVar("DofFocal", get_DofFocal, set_DofFocal);
        L.RegVar("focalSize", get_focalSize, set_focalSize);
        L.RegVar("aperture", get_aperture, set_aperture);
        L.RegVar("DebugStepCount", get_DebugStepCount, null);
        L.RegVar("EffectName", get_EffectName, null);
        L.EndClass();
    }

    // RVA: 0x199FC70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateBlurSetting(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: BlurSetting.New");
            ToLua.PushObject(L, new BlurSetting());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x199FE24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clone(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            BlurSetting obj = (BlurSetting)ToLua.CheckObject<BlurSetting>(L, 1);
            ToLua.PushObject(L, obj.Clone());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x199FFF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_blurType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((BlurSetting)o).blurType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index blurType on a nil value"); }
    }

    // RVA: 0x19A1150
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_blurType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((BlurSetting)o).blurType = (BlurSetting.BlurType)ToLua.CheckObject(L, 2, typeof(BlurSetting.BlurType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index blurType on a nil value"); }
    }

    // RVA: 0x19A01B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_BlurSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((BlurSetting)o).BlurSize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BlurSize on a nil value"); }
    }

    // RVA: 0x19A136C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_BlurSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((BlurSetting)o).BlurSize = (InterpFloat)ToLua.CheckObject(L, 2, typeof(InterpFloat));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BlurSize on a nil value"); }
    }

    // RVA: 0x19A0358
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_BlurLevel(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((BlurSetting)o).BlurLevel);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BlurLevel on a nil value"); }
    }

    // RVA: 0x19A1574
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_BlurLevel(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((BlurSetting)o).BlurLevel = (InterpFloat)ToLua.CheckObject(L, 2, typeof(InterpFloat));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BlurLevel on a nil value"); }
    }

    // RVA: 0x19A0500
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_BlurDistance(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((BlurSetting)o).BlurDistance);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BlurDistance on a nil value"); }
    }

    // RVA: 0x19A177C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_BlurDistance(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((BlurSetting)o).BlurDistance = (InterpFloat)ToLua.CheckObject(L, 2, typeof(InterpFloat));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BlurDistance on a nil value"); }
    }

    // RVA: 0x19A06A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_focalLength(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((BlurSetting)o).focalLength);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index focalLength on a nil value"); }
    }

    // RVA: 0x19A1984
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_focalLength(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((BlurSetting)o).focalLength = (InterpFloat)ToLua.CheckObject(L, 2, typeof(InterpFloat));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index focalLength on a nil value"); }
    }

    // RVA: 0x19A0850
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DofFocal(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((BlurSetting)o).DofFocal);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DofFocal on a nil value"); }
    }

    // RVA: 0x19A1B8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_DofFocal(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((BlurSetting)o).DofFocal = (SceneReference)ToLua.CheckObject<SceneReference>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DofFocal on a nil value"); }
    }

    // RVA: 0x19A09F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_focalSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((BlurSetting)o).focalSize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index focalSize on a nil value"); }
    }

    // RVA: 0x19A1D74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_focalSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((BlurSetting)o).focalSize = (InterpFloat)ToLua.CheckObject(L, 2, typeof(InterpFloat));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index focalSize on a nil value"); }
    }

    // RVA: 0x19A0B98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_aperture(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((BlurSetting)o).aperture);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index aperture on a nil value"); }
    }

    // RVA: 0x19A1F7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_aperture(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((BlurSetting)o).aperture = (InterpFloat)ToLua.CheckObject(L, 2, typeof(InterpFloat));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index aperture on a nil value"); }
    }

    // RVA: 0x19A0D40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DebugStepCount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((BlurSetting)o).DebugStepCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DebugStepCount on a nil value"); }
    }

    // RVA: 0x19A0F48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EffectName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((BlurSetting)o).EffectName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index EffectName on a nil value"); }
    }
}
