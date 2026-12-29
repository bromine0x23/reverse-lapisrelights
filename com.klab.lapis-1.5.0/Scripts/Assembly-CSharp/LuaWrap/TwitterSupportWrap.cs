// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TwitterSupportWrap
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;

public class TwitterSupportWrap
{
    // RVA: 0x19CA748
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(TwitterSupport), typeof(BasePlatformSupport<TwitterSupport>), null);
        L.RegFunction("Initialize", Initialize);
        L.RegFunction("Logout", Logout);
        L.RegFunction("GetState", GetState);
        L.RegFunction("Reset", Reset);
        L.RegFunction("ShareGameScreenShot", ShareGameScreenShot);
        L.RegFunction("New", _CreateTwitterSupport);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("EncryptedTwitterId", get_EncryptedTwitterId, null);
        L.RegVar("EncryptedTwitterSecret", get_EncryptedTwitterSecret, null);
        L.EndClass();
    }

    // RVA: 0x19C9680
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateTwitterSupport(IntPtr L)
    {
        if (LuaDLL.lua_gettop(L) == 0)
        {
            TwitterSupport obj = new TwitterSupport();
            ToLua.PushObject(L, obj);
            return 1;
        }

        return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: TwitterSupport.New");
    }

    // RVA: 0x19C9834
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Initialize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TwitterSupport obj = (TwitterSupport)ToLua.CheckObject<TwitterSupport>(L, 1);
            obj.Initialize();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19C99E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Logout(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TwitterSupport obj = (TwitterSupport)ToLua.CheckObject<TwitterSupport>(L, 1);
            obj.Logout();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19C9B9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            TwitterSupport obj = (TwitterSupport)ToLua.CheckObject<TwitterSupport>(L, 1);
            Action<PlatfromLinkState> callback =
                (Action<PlatfromLinkState>)ToLua.CheckDelegate<Action<PlatfromLinkState>>(L, 2);
            obj.GetState(callback);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19C9D78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reset(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TwitterSupport obj = (TwitterSupport)ToLua.CheckObject<TwitterSupport>(L, 1);
            obj.Reset();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19C9F2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ShareGameScreenShot(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                TwitterSupport obj = (TwitterSupport)ToLua.CheckObject<TwitterSupport>(L, 1);
                Action<string> callback =
                    (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 2);
                string arg0 = ToLua.CheckString(L, 3);
                string arg1 = ToLua.CheckString(L, 4);
                obj.ShareGameScreenShot(callback, arg0, arg1, null);
                return 0;
            }
            else if (count == 5)
            {
                TwitterSupport obj = (TwitterSupport)ToLua.CheckObject<TwitterSupport>(L, 1);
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
                    "invalid arguments to method: TwitterSupport.ShareGameScreenShot");
            }
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19CA3C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EncryptedTwitterId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((TwitterSupport)o).EncryptedTwitterId;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index EncryptedTwitterId on a nil value");
        }
    }

    // RVA: 0x19CA584
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EncryptedTwitterSecret(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((TwitterSupport)o).EncryptedTwitterSecret;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index EncryptedTwitterSecret on a nil value");
        }
    }

    // RVA: 0x19CAA5C
    public TwitterSupportWrap()
    {
    }
}
