using System;
using System.Collections.Generic;
using LuaInterface;
using SeanLib.PostProcessV2;

public class SeanPostProcessSettingWrap
{
    // RVA: 0x17D0E50
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SeanPostProcessSetting), typeof(object), null);
        L.RegFunction("Clone", Clone);
        L.RegFunction("Interp", Interp);
        L.RegFunction("New", _CreateSeanPostProcessSetting);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("DataSource", get_DataSource, set_DataSource);
        L.RegVar("Bloom", get_Bloom, set_Bloom);
        L.RegVar("Blur", get_Blur, set_Blur);
        L.RegVar("Color", get_Color, set_Color);
        L.RegVar("Vignette", get_Vignette, set_Vignette);
        L.RegVar("Glow", get_Glow, set_Glow);
        L.RegVar("ToneMapping", get_ToneMapping, set_ToneMapping);
        L.RegVar("PostEffectSettings", get_PostEffectSettings, set_PostEffectSettings);
        L.RegVar("MarkAllSettingChanged", get_MarkAllSettingChanged, set_MarkAllSettingChanged);
        L.EndClass();
    }

    // RVA: 0x17CE860
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSeanPostProcessSetting(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: SeanPostProcessSetting.New");
            ToLua.PushObject(L, new SeanPostProcessSetting());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CEA14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clone(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (SeanPostProcessSetting)ToLua.CheckObject<SeanPostProcessSetting>(L, 1);
            ToLua.PushObject(L, obj.Clone());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CEBB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Interp(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            var obj = (SeanPostProcessSetting)ToLua.CheckObject<SeanPostProcessSetting>(L, 1);
            var from = (SeanPostProcessSetting)ToLua.CheckObject<SeanPostProcessSetting>(L, 2);
            var to = (SeanPostProcessSetting)ToLua.CheckObject<SeanPostProcessSetting>(L, 3);
            obj.Interp(from, to, (float)LuaDLL.luaL_checknumber(L, 4));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CEE34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DataSource(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SeanPostProcessSetting)o).DataSource);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DataSource on a nil value"); }
    }

    // RVA: 0x17CEFD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Bloom(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SeanPostProcessSetting)o).Bloom);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Bloom on a nil value"); }
    }

    // RVA: 0x17CF174
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Blur(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SeanPostProcessSetting)o).Blur);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Blur on a nil value"); }
    }

    // RVA: 0x17CF314
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Color(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SeanPostProcessSetting)o).Color);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Color on a nil value"); }
    }

    // RVA: 0x17CF4B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Vignette(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SeanPostProcessSetting)o).Vignette);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Vignette on a nil value"); }
    }

    // RVA: 0x17CF654
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Glow(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SeanPostProcessSetting)o).Glow);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Glow on a nil value"); }
    }

    // RVA: 0x17CF7F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ToneMapping(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SeanPostProcessSetting)o).ToneMapping);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ToneMapping on a nil value"); }
    }

    // RVA: 0x17CF994
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_PostEffectSettings(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((SeanPostProcessSetting)o).PostEffectSettings);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index PostEffectSettings on a nil value"); }
    }

    // RVA: 0x17CFB3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MarkAllSettingChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((SeanPostProcessSetting)o).MarkAllSettingChanged);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MarkAllSettingChanged on a nil value"); }
    }

    // RVA: 0x17CFD04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_DataSource(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (PiplineSetting)ToLua.CheckObject<PiplineSetting>(L, 2);
            ((SeanPostProcessSetting)o).DataSource = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DataSource on a nil value"); }
    }

    // RVA: 0x17CFEEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Bloom(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (BloomSetting)ToLua.CheckObject<BloomSetting>(L, 2);
            ((SeanPostProcessSetting)o).Bloom = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Bloom on a nil value"); }
    }

    // RVA: 0x17D00D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Blur(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (BlurSetting)ToLua.CheckObject<BlurSetting>(L, 2);
            ((SeanPostProcessSetting)o).Blur = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Blur on a nil value"); }
    }

    // RVA: 0x17D02BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Color(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (ColorSetting)ToLua.CheckObject<ColorSetting>(L, 2);
            ((SeanPostProcessSetting)o).Color = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Color on a nil value"); }
    }

    // RVA: 0x17D04A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Vignette(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (VignetteSetting)ToLua.CheckObject<VignetteSetting>(L, 2);
            ((SeanPostProcessSetting)o).Vignette = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Vignette on a nil value"); }
    }

    // RVA: 0x17D068C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Glow(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (GlowSetting)ToLua.CheckObject<GlowSetting>(L, 2);
            ((SeanPostProcessSetting)o).Glow = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Glow on a nil value"); }
    }

    // RVA: 0x17D0874
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ToneMapping(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (ToneMappingSetting)ToLua.CheckObject<ToneMappingSetting>(L, 2);
            ((SeanPostProcessSetting)o).ToneMapping = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ToneMapping on a nil value"); }
    }

    // RVA: 0x17D0A5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_PostEffectSettings(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (List<PostEffectSetting>)ToLua.CheckObject(L, 2, typeof(List<PostEffectSetting>));
            ((SeanPostProcessSetting)o).PostEffectSettings = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index PostEffectSettings on a nil value"); }
    }

    // RVA: 0x17D0C80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_MarkAllSettingChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = LuaDLL.luaL_checkboolean(L, 2);
            ((SeanPostProcessSetting)o).MarkAllSettingChanged = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MarkAllSettingChanged on a nil value"); }
    }

    // RVA: 0x17D13C4
    public SeanPostProcessSettingWrap() { }
}
