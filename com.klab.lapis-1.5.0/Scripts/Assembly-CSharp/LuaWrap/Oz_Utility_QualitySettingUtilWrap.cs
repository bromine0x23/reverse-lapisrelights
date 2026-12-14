// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19AA80C
using System;
using LuaInterface;
using Oz.Utility;

public class Oz_Utility_QualitySettingUtilWrap
{
    // RVA: 0x19AA654
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("QualitySettingUtil");
        L.RegFunction("SetSkinWeights", SetSkinWeights);
        L.RegFunction("SetQualityLevel", SetQualityLevel);
        L.RegFunction("SetShadows", SetShadows);
        L.RegFunction("GetShadows", GetShadows);
        L.RegFunction("SetMasterTextureLimit", SetMasterTextureLimit);
        L.EndStaticLibs();
    }

    // RVA: 0x19A9F4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSkinWeights(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
            QualitySettingUtil.SetSkinWeights(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AA0B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetQualityLevel(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
            QualitySettingUtil.SetQualityLevel(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AA21C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetShadows(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            bool arg0 = LuaDLL.luaL_checkboolean(L, 1);
            QualitySettingUtil.SetShadows(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AA384
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetShadows(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            bool arg0 = QualitySettingUtil.GetShadows();
            LuaDLL.lua_pushboolean(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AA4EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetMasterTextureLimit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
            QualitySettingUtil.SetMasterTextureLimit(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
