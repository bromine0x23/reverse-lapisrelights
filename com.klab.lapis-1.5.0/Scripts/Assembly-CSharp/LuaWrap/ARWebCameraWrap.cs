// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1631298
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class ARWebCameraWrap
{
    // RVA: 0x1630F94
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ARWebCamera), typeof(MonoBehaviour), null);
        L.RegFunction("InitCameraCor", InitCameraCor);
        L.RegFunction("ChangeCameraFacing", ChangeCameraFacing);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("FrontFacing", get_FrontFacing, set_FrontFacing);
        L.RegVar("background", get_background, set_background);
        L.RegVar("fit", get_fit, set_fit);
        L.EndClass();
    }

    // RVA: 0x162FF40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InitCameraCor(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var camera = (ARWebCamera)ToLua.CheckObject<ARWebCamera>(L, 1);
            ToLua.Push(L, camera.InitCameraCor());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16300DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeCameraFacing(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var camera = (ARWebCamera)ToLua.CheckObject<ARWebCamera>(L, 1);
            camera.ChangeCameraFacing(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16302AC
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

    // RVA: 0x16304F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_FrontFacing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((ARWebCamera)o).FrontFacing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index FrontFacing on a nil value"); }
    }

    // RVA: 0x16306B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_background(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ARWebCamera)o).background);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index background on a nil value"); }
    }

    // RVA: 0x1630858
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ARWebCamera)o).fit);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fit on a nil value"); }
    }

    // RVA: 0x16309F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_FrontFacing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ARWebCamera)o).FrontFacing = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index FrontFacing on a nil value"); }
    }

    // RVA: 0x1630BC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_background(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ARWebCamera)o).background = (RawImage)ToLua.CheckObject<RawImage>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index background on a nil value"); }
    }

    // RVA: 0x1630DAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ARWebCamera)o).fit = (AspectRatioFitter)ToLua.CheckObject<AspectRatioFitter>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fit on a nil value"); }
    }
}
