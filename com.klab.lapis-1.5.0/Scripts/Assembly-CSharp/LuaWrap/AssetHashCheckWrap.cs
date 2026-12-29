// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AssetHashCheckWrap
//  来源：dump_model.json + IDA ARM64（0x198C1C0 / 0x198BBB4 / 0x198BE54）
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class AssetHashCheckWrap
{
    // RVA: 0x198C1C0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AssetHashCheck), typeof(MonoBehaviour), null);
        L.RegFunction("CheckAssetHash", CheckAssetHash);
        L.RegFunction("DelectAll", DelectAll);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x198BBB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CheckAssetHash(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            AssetHashCheck obj = (AssetHashCheck)ToLua.CheckObject(L, 1, typeof(AssetHashCheck));
            Image arg0 = (Image)ToLua.CheckObject(L, 2, typeof(Image));
            Text arg1 = (Text)ToLua.CheckObject(L, 3, typeof(Text));
            Action<bool> arg2 = (Action<bool>)ToLua.CheckDelegate<Action<bool>>(L, 4);
            obj.CheckAssetHash(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x198BE54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DelectAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            AssetHashCheck.DelectAll();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x198BF7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object arg0 = (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object arg1 = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x198C38C
    public AssetHashCheckWrap() { }
}
