// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LineSupportWrap
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;

public class LineSupportWrap
{
    // RVA: 0x1337A10
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(LineSupport), typeof(BasePlatformSupport<LineSupport>), null);
        L.RegFunction("Initialize", Initialize);
        L.RegFunction("Logout", Logout);
        L.RegFunction("Reset", Reset);
        L.RegFunction("ShareGameScreenShot", ShareGameScreenShot);
        L.RegFunction("New", _CreateLineSupport);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1336EAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateLineSupport(IntPtr L)
    {
        if (LuaDLL.lua_gettop(L) == 0)
        {
            LineSupport obj = new LineSupport();
            ToLua.PushObject(L, obj);
            return 1;
        }

        return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: LineSupport.New");
    }

    // RVA: 0x1337060
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Initialize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LineSupport obj = (LineSupport)ToLua.CheckObject<LineSupport>(L, 1);
            obj.Initialize();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1337214
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Logout(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LineSupport obj = (LineSupport)ToLua.CheckObject<LineSupport>(L, 1);
            obj.Logout();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x13373C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reset(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LineSupport obj = (LineSupport)ToLua.CheckObject<LineSupport>(L, 1);
            obj.Reset();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x133757C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ShareGameScreenShot(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                LineSupport obj = (LineSupport)ToLua.CheckObject<LineSupport>(L, 1);
                Action<string> callback =
                    (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 2);
                string arg0 = ToLua.CheckString(L, 3);
                string arg1 = ToLua.CheckString(L, 4);
                obj.ShareGameScreenShot(callback, arg0, arg1, null);
                return 0;
            }
            else if (count == 5)
            {
                LineSupport obj = (LineSupport)ToLua.CheckObject<LineSupport>(L, 1);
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
                    "invalid arguments to method: LineSupport.ShareGameScreenShot");
            }
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1337C5C
    public LineSupportWrap()
    {
    }
}
