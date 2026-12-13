// =============================================================================
//  Lapis Re:Lights 1.5.0 — Oz.GameFramework.Runtime.Resource
//  Oz_GameFramework_Runtime_Resource_AssetRefWrap
//  来源：dump_model.json + IDA ARM64（0x20A22BC / 0x20A211C）
// =============================================================================

using System;
using LuaInterface;
using Oz.GameFramework.Runtime.Resource;

public class Oz_GameFramework_Runtime_Resource_AssetRefWrap
{
    // RVA: 0x20A22BC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AssetRef), typeof(ObjectRef), null);
        L.RegVar("Info", get_Info, null);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x20A211C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Info(IntPtr L)
    {
        try
        {
            AssetRef obj = (AssetRef)ToLua.ToObject(L, 1);
            ToLua.PushObject(L, obj.Info);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20A240C
    public Oz_GameFramework_Runtime_Resource_AssetRefWrap() { }
}
