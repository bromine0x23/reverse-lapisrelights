// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaInterface_DebuggerWrap
//  来源：dump_model.json + IDA ARM64（0x1F7FB60 等）
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;

public class LuaInterface_DebuggerWrap
{
    // RVA: 0x1F7FB60
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("Debugger");
        L.RegFunction("Log", Log);
        L.RegFunction("LogWarning", LogWarning);
        L.RegFunction("LogError", LogError);
        L.RegFunction("LogException", LogException);
        L.RegVar("useLog", get_useLog, set_useLog);
        L.RegVar("threadStack", get_threadStack, set_threadStack);
        L.RegVar("logger", get_logger, set_logger);
        L.EndStaticLibs();
    }

    // RVA: 0x1F7DCBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Log(IntPtr L)
    {
        try
        {
            switch (LuaDLL.lua_gettop(L))
            {
                case 1:
                    if (TypeChecker.CheckTypes<string>(L, 1))
                    {
                        Debugger.Log(ToLua.ToString(L, 1));
                        break;
                    }
                    break;
                case 2:
                    if (TypeChecker.CheckTypes<string, object>(L, 1))
                    {
                        Debugger.Log(ToLua.ToString(L, 1), ToLua.ToObject(L, 2));
                        break;
                    }
                    break;
                case 3:
                    if (TypeChecker.CheckTypes<string, object, object>(L, 1))
                    {
                        Debugger.Log(ToLua.ToString(L, 1), ToLua.ToObject(L, 2), ToLua.ToObject(L, 3));
                        break;
                    }
                    break;
                case 4:
                    if (TypeChecker.CheckTypes<string, object, object, object>(L, 1))
                    {
                        Debugger.Log(ToLua.ToString(L, 1), ToLua.ToObject(L, 2), ToLua.ToObject(L, 3),
                            ToLua.ToObject(L, 4));
                        break;
                    }
                    break;
            }

            LuaDLL.luaL_throw(L, "invalid arguments to method: Debugger.Log");
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F7E338
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LogWarning(IntPtr L)
    {
        try
        {
            switch (LuaDLL.lua_gettop(L))
            {
                case 1:
                    if (TypeChecker.CheckTypes<string>(L, 1))
                    {
                        Debugger.LogWarning(ToLua.ToString(L, 1));
                        break;
                    }
                    break;
                case 2:
                    if (TypeChecker.CheckTypes<string, object>(L, 1))
                    {
                        Debugger.LogWarning(ToLua.ToString(L, 1), ToLua.ToObject(L, 2));
                        break;
                    }
                    break;
                case 3:
                    if (TypeChecker.CheckTypes<string, object, object>(L, 1))
                    {
                        Debugger.LogWarning(ToLua.ToString(L, 1), ToLua.ToObject(L, 2), ToLua.ToObject(L, 3));
                        break;
                    }
                    break;
                case 4:
                    if (TypeChecker.CheckTypes<string, object, object, object>(L, 1))
                    {
                        Debugger.LogWarning(ToLua.ToString(L, 1), ToLua.ToObject(L, 2), ToLua.ToObject(L, 3),
                            ToLua.ToObject(L, 4));
                        break;
                    }
                    break;
            }

            LuaDLL.luaL_throw(L, "invalid arguments to method: Debugger.LogWarning");
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F7E9B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LogError(IntPtr L)
    {
        try
        {
            switch (LuaDLL.lua_gettop(L))
            {
                case 1:
                    if (TypeChecker.CheckTypes<string>(L, 1))
                    {
                        Debugger.LogError(ToLua.ToString(L, 1));
                        break;
                    }
                    break;
                case 2:
                    if (TypeChecker.CheckTypes<string, object>(L, 1))
                    {
                        Debugger.LogError(ToLua.ToString(L, 1), ToLua.ToObject(L, 2));
                        break;
                    }
                    break;
                case 3:
                    if (TypeChecker.CheckTypes<string, object, object>(L, 1))
                    {
                        Debugger.LogError(ToLua.ToString(L, 1), ToLua.ToObject(L, 2), ToLua.ToObject(L, 3));
                        break;
                    }
                    break;
                case 4:
                    if (TypeChecker.CheckTypes<string, object, object, object>(L, 1))
                    {
                        Debugger.LogError(ToLua.ToString(L, 1), ToLua.ToObject(L, 2), ToLua.ToObject(L, 3),
                            ToLua.ToObject(L, 4));
                        break;
                    }
                    break;
            }

            LuaDLL.luaL_throw(L, "invalid arguments to method: Debugger.LogError");
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F7F030
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LogException(IntPtr L)
    {
        try
        {
            switch (LuaDLL.lua_gettop(L))
            {
                case 1:
                    if (TypeChecker.CheckTypes<Exception>(L, 1))
                    {
                        Debugger.LogException((Exception)ToLua.ToObject(L, 1));
                        break;
                    }
                    break;
                case 2:
                    if (TypeChecker.CheckTypes<string, Exception>(L, 1))
                    {
                        Debugger.LogException(ToLua.ToString(L, 1), (Exception)ToLua.ToObject(L, 2));
                        break;
                    }
                    break;
            }

            LuaDLL.luaL_throw(L, "invalid arguments to method: Debugger.LogException");
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F7F318
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_useLog(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Debugger.useLog);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F7F474
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_threadStack(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Debugger.threadStack);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F7F5CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_logger(IntPtr L)
    {
        try
        {
            ToLua.PushObject(L, Debugger.logger);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F7F720
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_useLog(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Debugger.useLog = LuaDLL.luaL_checkboolean(L, 1);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F7F87C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_threadStack(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Debugger.threadStack = ToLua.CheckString(L, 1);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F7F9D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_logger(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaInterface.ILogger logger = (LuaInterface.ILogger)ToLua.CheckObject(L, 1, typeof(LuaInterface.ILogger));
            Debugger.logger = logger;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F7FE10
    public LuaInterface_DebuggerWrap() { }
}
