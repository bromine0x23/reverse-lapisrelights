// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  CheckeARSupportWrap
//  来源：dump_model.json + IDA ARM64
//        Register 0x19A6A78 / StartCheck 0x19A4A7C / HasCameraPermission 0x19A4D54
//        op_Equality 0x19A4EB8；属性 get/set 0x19A50FC 起
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;

public class CheckeARSupportWrap
{
    // RVA: 0x19A6A78
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(CheckeARSupport), typeof(MonoBehaviour), null);
        L.RegFunction("StartCheck", StartCheck);
        L.RegFunction("HasCameraPermission", HasCameraPermission);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("FoundationSupport", get_FoundationSupport, set_FoundationSupport);
        L.RegVar("FreeSupport", get_FreeSupport, set_FreeSupport);
        L.RegVar("MarkSupport", get_MarkSupport, set_MarkSupport);
        L.RegVar("ModePannel", get_ModePannel, set_ModePannel);
        L.RegVar("FreeMode", get_FreeMode, set_FreeMode);
        L.RegVar("FoundationMode", get_FoundationMode, set_FoundationMode);
        L.RegVar("MarkMode", get_MarkMode, set_MarkMode);
        L.EndClass();
    }

    // RVA: 0x19A4A7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StartCheck(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);

            if (count == 1)
            {
                CheckeARSupport obj = (CheckeARSupport)ToLua.CheckObject(L, 1, typeof(CheckeARSupport));
                obj.StartCheck(null);
                return 0;
            }

            if (count == 2)
            {
                CheckeARSupport obj = (CheckeARSupport)ToLua.CheckObject(L, 1, typeof(CheckeARSupport));
                Action arg0 = (Action)ToLua.CheckDelegate<Action>(L, 2);
                obj.StartCheck(arg0);
                return 0;
            }

            LuaDLL.luaL_throw(L, "invalid arguments to method: CheckeARSupport.StartCheck");
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19A4D54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int HasCameraPermission(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushboolean(L, CheckeARSupport.HasCameraPermission());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19A4EB8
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

    // RVA: 0x19A50FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_FoundationSupport(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CheckeARSupport obj = (CheckeARSupport)o;
            LuaDLL.lua_pushboolean(L, obj.FoundationSupport);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index FoundationSupport on a nil value");
        }
    }

    // RVA: 0x19A52C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_FreeSupport(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CheckeARSupport obj = (CheckeARSupport)o;
            LuaDLL.lua_pushboolean(L, obj.FreeSupport);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index FreeSupport on a nil value");
        }
    }

    // RVA: 0x19A548C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MarkSupport(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CheckeARSupport obj = (CheckeARSupport)o;
            LuaDLL.lua_pushboolean(L, obj.MarkSupport);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index MarkSupport on a nil value");
        }
    }

    // RVA: 0x19A5654
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ModePannel(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CheckeARSupport obj = (CheckeARSupport)o;
            ToLua.PushSealed(L, obj.ModePannel);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index ModePannel on a nil value");
        }
    }

    // RVA: 0x19A57FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_FreeMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CheckeARSupport obj = (CheckeARSupport)o;
            ToLua.PushSealed(L, obj.FreeMode);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index FreeMode on a nil value");
        }
    }

    // RVA: 0x19A59A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_FoundationMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CheckeARSupport obj = (CheckeARSupport)o;
            ToLua.PushSealed(L, obj.FoundationMode);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index FoundationMode on a nil value");
        }
    }

    // RVA: 0x19A5B4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MarkMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CheckeARSupport obj = (CheckeARSupport)o;
            ToLua.PushSealed(L, obj.MarkMode);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index MarkMode on a nil value");
        }
    }

    // RVA: 0x19A5CF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_FoundationSupport(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CheckeARSupport obj = (CheckeARSupport)o;
            bool arg0 = LuaDLL.luaL_checkboolean(L, 2);
            obj.FoundationSupport = arg0;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index FoundationSupport on a nil value");
        }
    }

    // RVA: 0x19A5EC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_FreeSupport(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CheckeARSupport obj = (CheckeARSupport)o;
            bool arg0 = LuaDLL.luaL_checkboolean(L, 2);
            obj.FreeSupport = arg0;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index FreeSupport on a nil value");
        }
    }

    // RVA: 0x19A608C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_MarkSupport(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CheckeARSupport obj = (CheckeARSupport)o;
            bool arg0 = LuaDLL.luaL_checkboolean(L, 2);
            obj.MarkSupport = arg0;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index MarkSupport on a nil value");
        }
    }

    // RVA: 0x19A6258
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ModePannel(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CheckeARSupport obj = (CheckeARSupport)o;
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            obj.ModePannel = arg0;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index ModePannel on a nil value");
        }
    }

    // RVA: 0x19A6460
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_FreeMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CheckeARSupport obj = (CheckeARSupport)o;
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            obj.FreeMode = arg0;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index FreeMode on a nil value");
        }
    }

    // RVA: 0x19A6668
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_FoundationMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CheckeARSupport obj = (CheckeARSupport)o;
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            obj.FoundationMode = arg0;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index FoundationMode on a nil value");
        }
    }

    // RVA: 0x19A6870
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_MarkMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CheckeARSupport obj = (CheckeARSupport)o;
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            obj.MarkMode = arg0;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index MarkMode on a nil value");
        }
    }

    // RVA: 0x19A6F1C
    public CheckeARSupportWrap() { }
}
