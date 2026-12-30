using System;
using System.Collections.Generic;
using LuaInterface;
using SeanLib.PostProcessV2;

public class EffectSetting_PiplineSettingWrap
{
    // RVA: 0x174AB64
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(EffectSetting<PiplineSetting>), typeof(EffectSetting), "EffectSetting_PiplineSetting");
        L.RegFunction("Clone", Clone);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x174A994
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clone(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (EffectSetting<PiplineSetting>)ToLua.CheckObject<EffectSetting<PiplineSetting>>(L, 1);
            ToLua.PushObject(L, obj.Clone());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x174ACB8
    public EffectSetting_PiplineSettingWrap() { }
}
