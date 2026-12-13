// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaInterface_LuaInjectionStationWrap
//  来源：dump_model.json + IDA ARM64（0x1F81AF8 / 0x1F81628 / 0x1F817DC / 0x1F819B0）
// =============================================================================

using System;
using LuaInterface;

public class LuaInterface_LuaInjectionStationWrap
{
    // RVA: 0x1F81AF8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(LuaInjectionStation), typeof(object), null);
        L.RegFunction("CacheInjectFunction", CacheInjectFunction);
        L.RegFunction("Clear", Clear);
        L.RegFunction("New", _CreateLuaInterface_LuaInjectionStation);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1F81628
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateLuaInterface_LuaInjectionStation(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                LuaDLL.luaL_throw(L, "invalid arguments to ctor method: LuaInterface.LuaInjectionStation.New");
                return 0;
            }

            LuaInjectionStation obj = new LuaInjectionStation();
            ToLua.PushObject(L, obj);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F817DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CacheInjectFunction(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            int index = (int)LuaDLL.luaL_checknumber(L, 1);
            byte injectFlag = (byte)(int)LuaDLL.luaL_checknumber(L, 2);
            LuaFunction func = ToLua.CheckLuaFunction(L, 3);
            LuaInjectionStation.CacheInjectFunction(index, injectFlag, func);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F819B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaInjectionStation.Clear();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1F81D00
    public LuaInterface_LuaInjectionStationWrap() { }
}
