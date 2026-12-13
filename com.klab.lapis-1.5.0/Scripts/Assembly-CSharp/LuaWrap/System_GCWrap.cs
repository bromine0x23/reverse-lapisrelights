// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  System_GCWrap
//  来源：dump_model.json + IDA ARM64（0x1E74C34 / 0x1E72E20 等）
// =============================================================================

using System;
using LuaInterface;

public class System_GCWrap
{
    // RVA: 0x1E74C34
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("GC");
        L.RegFunction("AddMemoryPressure", AddMemoryPressure);
        L.RegFunction("RemoveMemoryPressure", RemoveMemoryPressure);
        L.RegFunction("GetGeneration", GetGeneration);
        L.RegFunction("Collect", Collect);
        L.RegFunction("CollectionCount", CollectionCount);
        L.RegFunction("KeepAlive", KeepAlive);
        L.RegFunction("WaitForPendingFinalizers", WaitForPendingFinalizers);
        L.RegFunction("SuppressFinalize", SuppressFinalize);
        L.RegFunction("ReRegisterForFinalize", ReRegisterForFinalize);
        L.RegFunction("GetTotalMemory", GetTotalMemory);
        L.RegFunction("RegisterForFullGCNotification", RegisterForFullGCNotification);
        L.RegFunction("CancelFullGCNotification", CancelFullGCNotification);
        L.RegFunction("WaitForFullGCApproach", WaitForFullGCApproach);
        L.RegFunction("WaitForFullGCComplete", WaitForFullGCComplete);
        L.RegFunction("TryStartNoGCRegion", TryStartNoGCRegion);
        L.RegFunction("EndNoGCRegion", EndNoGCRegion);
        L.RegVar("MaxGeneration", get_MaxGeneration, null);
        L.EndStaticLibs();
    }

    // RVA: 0x1E727A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddMemoryPressure(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GC.AddMemoryPressure(LuaDLL.tolua_checkint64(L, 1));
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E72930
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveMemoryPressure(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GC.RemoveMemoryPressure(LuaDLL.tolua_checkint64(L, 1));
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E72ABC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGeneration(IntPtr L)
    {
        try
        {
            switch (LuaDLL.lua_gettop(L))
            {
                case 1:
                    if (TypeChecker.CheckTypes<WeakReference>(L, 1))
                    {
                        LuaDLL.lua_pushinteger(L,
                            GC.GetGeneration((WeakReference)ToLua.ToObject(L, 1)));
                        return 1;
                    }
                    if (TypeChecker.CheckTypes<object>(L, 1))
                    {
                        LuaDLL.lua_pushinteger(L, GC.GetGeneration(ToLua.ToObject(L, 1)));
                        return 1;
                    }
                    break;
            }

            LuaDLL.luaL_throw(L, "invalid arguments to method: GC.GetGeneration");
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E72E20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Collect(IntPtr L)
    {
        try
        {
            switch (LuaDLL.lua_gettop(L))
            {
                case 0:
                    GC.Collect();
                    return 0;
                case 1:
                    GC.Collect((int)LuaDLL.luaL_checknumber(L, 1));
                    return 0;
                case 2:
                    GC.Collect((int)LuaDLL.luaL_checknumber(L, 1),
                        (GCCollectionMode)(int)LuaDLL.luaL_checknumber(L, 2));
                    return 0;
                case 3:
                    GC.Collect((int)LuaDLL.luaL_checknumber(L, 1),
                        (GCCollectionMode)(int)LuaDLL.luaL_checknumber(L, 2),
                        LuaDLL.luaL_checkboolean(L, 3));
                    return 0;
                case 4:
                    GC.Collect((int)LuaDLL.luaL_checknumber(L, 1),
                        (GCCollectionMode)(int)LuaDLL.luaL_checknumber(L, 2),
                        LuaDLL.luaL_checkboolean(L, 3), LuaDLL.luaL_checkboolean(L, 4));
                    return 0;
            }

            LuaDLL.luaL_throw(L, "invalid arguments to method: GC.Collect");
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E733EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CollectionCount(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushinteger(L, GC.CollectionCount((int)LuaDLL.luaL_checknumber(L, 1)));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E7359C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int KeepAlive(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GC.KeepAlive(ToLua.ToObject(L, 1));
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E73704
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int WaitForPendingFinalizers(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            GC.WaitForPendingFinalizers();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E73850
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SuppressFinalize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GC.SuppressFinalize(ToLua.ToObject(L, 1));
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E739B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ReRegisterForFinalize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GC.ReRegisterForFinalize(ToLua.ToObject(L, 1));
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E73B20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTotalMemory(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.tolua_pushint64(L, GC.GetTotalMemory(LuaDLL.luaL_checkboolean(L, 1)));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E73CC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RegisterForFullGCNotification(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GC.RegisterForFullGCNotification((int)LuaDLL.luaL_checknumber(L, 1),
                (int)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E73E7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CancelFullGCNotification(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            GC.CancelFullGCNotification();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E73FC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int WaitForFullGCApproach(IntPtr L)
    {
        try
        {
            switch (LuaDLL.lua_gettop(L))
            {
                case 0:
                    ToLua.Push(L, GC.WaitForFullGCApproach());
                    return 1;
                case 1:
                    ToLua.Push(L, GC.WaitForFullGCApproach((int)LuaDLL.luaL_checknumber(L, 1)));
                    return 1;
            }

            LuaDLL.luaL_throw(L, "invalid arguments to method: GC.WaitForFullGCApproach");
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E7427C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int WaitForFullGCComplete(IntPtr L)
    {
        try
        {
            switch (LuaDLL.lua_gettop(L))
            {
                case 0:
                    ToLua.Push(L, GC.WaitForFullGCComplete());
                    return 1;
                case 1:
                    ToLua.Push(L, GC.WaitForFullGCComplete((int)LuaDLL.luaL_checknumber(L, 1)));
                    return 1;
            }

            LuaDLL.luaL_throw(L, "invalid arguments to method: GC.WaitForFullGCComplete");
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E74530
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TryStartNoGCRegion(IntPtr L)
    {
        try
        {
            switch (LuaDLL.lua_gettop(L))
            {
                case 1:
                    LuaDLL.lua_pushboolean(L, GC.TryStartNoGCRegion(LuaDLL.tolua_checkint64(L, 1)));
                    return 1;
                case 2:
                    if (TypeChecker.CheckTypes<bool>(L, 2))
                    {
                        LuaDLL.lua_pushboolean(L, GC.TryStartNoGCRegion(
                            LuaDLL.tolua_checkint64(L, 1), LuaDLL.lua_toboolean(L, 2)));
                        return 1;
                    }
                    LuaDLL.lua_pushboolean(L, GC.TryStartNoGCRegion(
                        LuaDLL.tolua_checkint64(L, 1), LuaDLL.tolua_checkint64(L, 2)));
                    return 1;
            }

            LuaDLL.luaL_throw(L, "invalid arguments to method: GC.TryStartNoGCRegion");
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E74994
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EndNoGCRegion(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            GC.EndNoGCRegion();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E74AE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MaxGeneration(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, GC.MaxGeneration);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E750F0
    public System_GCWrap() { }
}
