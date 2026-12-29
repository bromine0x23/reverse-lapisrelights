using System;
using Backtrace.Unity;
using LuaInterface;
using Oz.Framework;
using Oz.Framework.LuaModule;

public class Oz_Framework_LauncherWrap
{
    // RVA: 0x239D3B4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Launcher), null, null);
        L.RegFunction("Awake", Awake);
        L.RegFunction("GetVer", GetVer);
        L.RegFunction("GetResVer", GetResVer);
        L.RegFunction("GetAppVer", GetAppVer);
        L.RegFunction("Restart", Restart);
        L.RegFunction("DataRepair", DataRepair);
        L.RegFunction("DataRepairLight", DataRepairLight);
        L.RegFunction("Quit", Quit);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("LuaMgr", get_LuaMgr, set_LuaMgr);
        L.RegVar("BKClient", get_BKClient, set_BKClient);
        L.RegVar("BackKeyProcess", get_BackKeyProcess, set_BackKeyProcess);
        L.RegVar("ClickEffect", get_ClickEffect, set_ClickEffect);
        L.RegVar("hasVerUpdate", get_hasVerUpdate, set_hasVerUpdate);
        L.RegVar("isUpdateComplete", get_isUpdateComplete, set_isUpdateComplete);
        L.RegVar("Instance", get_Instance, set_Instance);
        L.EndClass();
    }

    // RVA: 0x239AD70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Awake(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Launcher obj = (Launcher)ToLua.CheckObject<Launcher>(L, 1);
            obj.Awake();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239AEF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetVer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Launcher obj = (Launcher)ToLua.CheckObject<Launcher>(L, 1);
            LuaDLL.lua_pushstring(L, obj.GetVer());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239B0BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetResVer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Launcher obj = (Launcher)ToLua.CheckObject<Launcher>(L, 1);
            LuaDLL.lua_pushstring(L, obj.GetResVer());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239B280
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAppVer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Launcher obj = (Launcher)ToLua.CheckObject<Launcher>(L, 1);
            LuaDLL.lua_pushstring(L, obj.GetAppVer());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239B444
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Restart(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Launcher obj = (Launcher)ToLua.CheckObject<Launcher>(L, 1);
            obj.Restart();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239B5CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DataRepair(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Launcher obj = (Launcher)ToLua.CheckObject<Launcher>(L, 1);
            obj.DataRepair();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239B754
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DataRepairLight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Launcher obj = (Launcher)ToLua.CheckObject<Launcher>(L, 1);
            obj.DataRepairLight();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239B8DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Quit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Launcher obj = (Launcher)ToLua.CheckObject<Launcher>(L, 1);
            obj.Quit();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239BA64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object a = (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object b = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, a == b);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239BCA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LuaMgr(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Launcher)o).LuaMgr);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LuaMgr on a nil value"); }
    }

    // RVA: 0x239BE48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_BKClient(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Launcher)o).BKClient);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BKClient on a nil value"); }
    }

    // RVA: 0x239BFE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_BackKeyProcess(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Launcher)o).BackKeyProcess);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BackKeyProcess on a nil value"); }
    }

    // RVA: 0x239C188
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ClickEffect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Launcher)o).ClickEffect);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ClickEffect on a nil value"); }
    }

    // RVA: 0x239C328
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hasVerUpdate(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Launcher.hasVerUpdate);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239C484
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isUpdateComplete(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Launcher.isUpdateComplete);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239C5E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Instance(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Launcher.Instance);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239C774
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_LuaMgr(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Launcher)o).LuaMgr = (LuaManager)ToLua.CheckObject<LuaManager>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LuaMgr on a nil value"); }
    }

    // RVA: 0x239C95C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_BKClient(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Launcher)o).BKClient = (BacktraceClient)ToLua.CheckObject<BacktraceClient>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BKClient on a nil value"); }
    }

    // RVA: 0x239CB44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_BackKeyProcess(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Launcher)o).BackKeyProcess = (BackKeyListener)ToLua.CheckObject<BackKeyListener>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BackKeyProcess on a nil value"); }
    }

    // RVA: 0x239CD2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ClickEffect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Launcher)o).ClickEffect = (ClickEffect)ToLua.CheckObject<ClickEffect>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ClickEffect on a nil value"); }
    }

    // RVA: 0x239CF14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_hasVerUpdate(IntPtr L)
    {
        try
        {
            Launcher.hasVerUpdate = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239D070
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isUpdateComplete(IntPtr L)
    {
        try
        {
            Launcher.isUpdateComplete = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239D1CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Instance(IntPtr L)
    {
        try
        {
            Launcher.Instance = (Launcher)ToLua.CheckObject<Launcher>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239D9BC
    public Oz_Framework_LauncherWrap() { }
}
