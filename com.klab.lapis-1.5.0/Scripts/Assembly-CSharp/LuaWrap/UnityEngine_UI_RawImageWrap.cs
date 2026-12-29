// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x21A8974
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class UnityEngine_UI_RawImageWrap
{
    // RVA: 0x21A86D4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(RawImage), typeof(MaskableGraphic), null);
        L.RegFunction("SetNativeSize", SetNativeSize);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("mainTexture", get_mainTexture, null);
        L.RegVar("texture", get_texture, set_texture);
        L.RegVar("uvRect", get_uvRect, set_uvRect);
        L.EndClass();
    }

    // RVA: 0x21A79BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetNativeSize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RawImage obj = (RawImage)ToLua.CheckObject<RawImage>(L, 1);
            obj.SetNativeSize();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A7B74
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
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A7DB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mainTexture(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Texture ret = ((RawImage)o).mainTexture;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index mainTexture on a nil value"); }
    }

    // RVA: 0x21A7F9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_texture(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Texture ret = ((RawImage)o).texture;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index texture on a nil value"); }
    }

    // RVA: 0x21A813C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_uvRect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rect ret = ((RawImage)o).uvRect;
            ToLua.PushValue(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index uvRect on a nil value"); }
    }

    // RVA: 0x21A82E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_texture(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((RawImage)o).texture = (Texture)ToLua.CheckObject<Texture>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index texture on a nil value"); }
    }

    // RVA: 0x21A84E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_uvRect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((RawImage)o).uvRect = StackTraits<Rect>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index uvRect on a nil value"); }
    }

}
