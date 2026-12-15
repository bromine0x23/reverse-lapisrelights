// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  BasePlatformSupport_TwitterSupportWrap
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;

public class BasePlatformSupport_TwitterSupportWrap
{
    // RVA: 0x1995258
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(BasePlatformSupport<TwitterSupport>), typeof(object), "BasePlatformSupport_TwitterSupport");
        L.RegFunction("GetInstance", GetInstance);
        L.RegFunction("Initialize", Initialize);
        L.RegFunction("CallCSharpFromLua", CallCSharpFromLua);
        L.RegFunction("Abort", Abort);
        L.RegFunction("Logout", Logout);
        L.RegFunction("Reset", Reset);
        L.RegFunction("ShareGameScreenShot", ShareGameScreenShot);
        L.RegFunction("New", _CreateBasePlatformSupport_TwitterSupport);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("AccessToken", get_AccessToken, set_AccessToken);
        L.EndClass();
    }

    // RVA: 0x1993E98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateBasePlatformSupport_TwitterSupport(IntPtr L)
    {
        if (LuaDLL.lua_gettop(L) == 0)
        {
            BasePlatformSupport<TwitterSupport> obj = new BasePlatformSupport<TwitterSupport>();
            ToLua.PushObject(L, obj);
            return 1;
        }

        return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: BasePlatformSupport<TwitterSupport>.New");
    }

    // RVA: 0x1994058
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetInstance(IntPtr L)
    {
        ToLua.CheckArgsCount(L, 0);
        TwitterSupport ret = BasePlatformSupport<TwitterSupport>.GetInstance();
        ToLua.PushObject(L, ret);
        return 1;
    }

    // RVA: 0x19941A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Initialize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            BasePlatformSupport<TwitterSupport> obj =
                (BasePlatformSupport<TwitterSupport>)ToLua.CheckObject<BasePlatformSupport<TwitterSupport>>(L, 1);
            obj.Initialize();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1994358
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CallCSharpFromLua(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            BasePlatformSupport<TwitterSupport> obj =
                (BasePlatformSupport<TwitterSupport>)ToLua.CheckObject<BasePlatformSupport<TwitterSupport>>(L, 1);
            Action arg0 = (Action)ToLua.CheckDelegate<Action>(L, 2);
            obj.CallCSharpFromLua(arg0);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1994540
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Abort(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            BasePlatformSupport<TwitterSupport> obj =
                (BasePlatformSupport<TwitterSupport>)ToLua.CheckObject<BasePlatformSupport<TwitterSupport>>(L, 1);
            obj.Abort();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19946F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Logout(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            BasePlatformSupport<TwitterSupport> obj =
                (BasePlatformSupport<TwitterSupport>)ToLua.CheckObject<BasePlatformSupport<TwitterSupport>>(L, 1);
            obj.Logout();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19948A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reset(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            BasePlatformSupport<TwitterSupport> obj =
                (BasePlatformSupport<TwitterSupport>)ToLua.CheckObject<BasePlatformSupport<TwitterSupport>>(L, 1);
            obj.Reset();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1994A5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ShareGameScreenShot(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                BasePlatformSupport<TwitterSupport> obj =
                    (BasePlatformSupport<TwitterSupport>)ToLua.CheckObject<BasePlatformSupport<TwitterSupport>>(L, 1);
                Action<string> callback =
                    (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 2);
                string arg0 = ToLua.CheckString(L, 3);
                string arg1 = ToLua.CheckString(L, 4);
                obj.ShareGameScreenShot(callback, arg0, arg1, null);
                return 0;
            }
            else if (count == 5)
            {
                BasePlatformSupport<TwitterSupport> obj =
                    (BasePlatformSupport<TwitterSupport>)ToLua.CheckObject<BasePlatformSupport<TwitterSupport>>(L, 1);
                Action<string> callback =
                    (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 2);
                string arg0 = ToLua.CheckString(L, 3);
                string arg1 = ToLua.CheckString(L, 4);
                Texture2D arg2 = (Texture2D)ToLua.CheckObject(L, 5, typeof(Texture2D));
                obj.ShareGameScreenShot(callback, arg0, arg1, arg2);
                return 0;
            }
            else
            {
                return LuaDLL.luaL_throw(L,
                    "invalid arguments to method: BasePlatformSupport<TwitterSupport>.ShareGameScreenShot");
            }
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1994EF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AccessToken(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((BasePlatformSupport<TwitterSupport>)o).AccessToken;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index AccessToken on a nil value");
        }
    }

    // RVA: 0x19950B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_AccessToken(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            ((BasePlatformSupport<TwitterSupport>)o).AccessToken = arg0;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index AccessToken on a nil value");
        }
    }

    // RVA: 0x19955D4
    public BasePlatformSupport_TwitterSupportWrap()
    {
    }
}
