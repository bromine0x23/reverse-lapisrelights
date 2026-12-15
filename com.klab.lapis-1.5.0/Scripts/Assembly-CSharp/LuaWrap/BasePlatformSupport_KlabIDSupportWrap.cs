// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  BasePlatformSupport_KlabIDSupportWrap
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;

public class BasePlatformSupport_KlabIDSupportWrap
{
    // RVA: 0x19923D0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(BasePlatformSupport<KlabIDSupport>), typeof(object), "BasePlatformSupport_KlabIDSupport");
        L.RegFunction("GetInstance", GetInstance);
        L.RegFunction("Initialize", Initialize);
        L.RegFunction("CallCSharpFromLua", CallCSharpFromLua);
        L.RegFunction("Abort", Abort);
        L.RegFunction("Logout", Logout);
        L.RegFunction("Reset", Reset);
        L.RegFunction("ShareGameScreenShot", ShareGameScreenShot);
        L.RegFunction("New", _CreateBasePlatformSupport_KlabIDSupport);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("AccessToken", get_AccessToken, set_AccessToken);
        L.EndClass();
    }

    // RVA: 0x1991010
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateBasePlatformSupport_KlabIDSupport(IntPtr L)
    {
        if (LuaDLL.lua_gettop(L) == 0)
        {
            BasePlatformSupport<KlabIDSupport> obj = new BasePlatformSupport<KlabIDSupport>();
            ToLua.PushObject(L, obj);
            return 1;
        }

        return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: BasePlatformSupport<KlabIDSupport>.New");
    }

    // RVA: 0x19911D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetInstance(IntPtr L)
    {
        ToLua.CheckArgsCount(L, 0);
        KlabIDSupport ret = BasePlatformSupport<KlabIDSupport>.GetInstance();
        ToLua.PushObject(L, ret);
        return 1;
    }

    // RVA: 0x199131C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Initialize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            BasePlatformSupport<KlabIDSupport> obj =
                (BasePlatformSupport<KlabIDSupport>)ToLua.CheckObject<BasePlatformSupport<KlabIDSupport>>(L, 1);
            obj.Initialize();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19914D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CallCSharpFromLua(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            BasePlatformSupport<KlabIDSupport> obj =
                (BasePlatformSupport<KlabIDSupport>)ToLua.CheckObject<BasePlatformSupport<KlabIDSupport>>(L, 1);
            Action arg0 = (Action)ToLua.CheckDelegate<Action>(L, 2);
            obj.CallCSharpFromLua(arg0);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19916B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Abort(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            BasePlatformSupport<KlabIDSupport> obj =
                (BasePlatformSupport<KlabIDSupport>)ToLua.CheckObject<BasePlatformSupport<KlabIDSupport>>(L, 1);
            obj.Abort();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x199186C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Logout(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            BasePlatformSupport<KlabIDSupport> obj =
                (BasePlatformSupport<KlabIDSupport>)ToLua.CheckObject<BasePlatformSupport<KlabIDSupport>>(L, 1);
            obj.Logout();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1991A20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reset(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            BasePlatformSupport<KlabIDSupport> obj =
                (BasePlatformSupport<KlabIDSupport>)ToLua.CheckObject<BasePlatformSupport<KlabIDSupport>>(L, 1);
            obj.Reset();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1991BD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ShareGameScreenShot(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                BasePlatformSupport<KlabIDSupport> obj =
                    (BasePlatformSupport<KlabIDSupport>)ToLua.CheckObject<BasePlatformSupport<KlabIDSupport>>(L, 1);
                Action<string> callback =
                    (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 2);
                string arg0 = ToLua.CheckString(L, 3);
                string arg1 = ToLua.CheckString(L, 4);
                obj.ShareGameScreenShot(callback, arg0, arg1, null);
                return 0;
            }
            else if (count == 5)
            {
                BasePlatformSupport<KlabIDSupport> obj =
                    (BasePlatformSupport<KlabIDSupport>)ToLua.CheckObject<BasePlatformSupport<KlabIDSupport>>(L, 1);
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
                    "invalid arguments to method: BasePlatformSupport<KlabIDSupport>.ShareGameScreenShot");
            }
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1992068
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AccessToken(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((BasePlatformSupport<KlabIDSupport>)o).AccessToken;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index AccessToken on a nil value");
        }
    }

    // RVA: 0x199222C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_AccessToken(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            ((BasePlatformSupport<KlabIDSupport>)o).AccessToken = arg0;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index AccessToken on a nil value");
        }
    }

    // RVA: 0x199274C
    public BasePlatformSupport_KlabIDSupportWrap()
    {
    }
}
