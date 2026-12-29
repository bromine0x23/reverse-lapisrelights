// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19A3C14
using System;
using LuaInterface;

public class CMDInjectWrap
{
    // RVA: 0x19A3A20
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(CMDInject), typeof(object), null);
        L.RegFunction("HotFixFolder", HotFixFolder);
        L.RegFunction("New", _CreateCMDInject);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("NotifyGMCmd", get_NotifyGMCmd, set_NotifyGMCmd);
        L.EndClass();
    }

    // RVA: 0x19A3490
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateCMDInject(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: CMDInject.New");
            ToLua.PushObject(L, new CMDInject());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19A3648
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int HotFixFolder(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            CMDInject.HotFixFolder(ToLua.CheckString(L, 1));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19A3784
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_NotifyGMCmd(IntPtr L)
    {
        try
        {
            ToLua.Push(L, CMDInject.NotifyGMCmd);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19A38BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_NotifyGMCmd(IntPtr L)
    {
        try
        {
            CMDInject.NotifyGMCmd = (Func<string, string, string, bool>)ToLua.CheckDelegate<Func<string, string, string, bool>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
