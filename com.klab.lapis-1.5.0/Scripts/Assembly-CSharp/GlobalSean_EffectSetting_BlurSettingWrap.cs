using System;
using System.Collections.Generic;
using LuaInterface;
using SeanLib.PostProcessV2;

public class EffectSetting_BlurSettingWrap
{
    // RVA: 0x174A838
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(EffectSetting<BlurSetting>), typeof(EffectSetting), "EffectSetting_BlurSetting");
        L.RegFunction("Clone", Clone);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x174A668
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clone(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (EffectSetting<BlurSetting>)ToLua.CheckObject<EffectSetting<BlurSetting>>(L, 1);
            ToLua.PushObject(L, obj.Clone());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x174A98C
    public EffectSetting_BlurSettingWrap() { }
}
