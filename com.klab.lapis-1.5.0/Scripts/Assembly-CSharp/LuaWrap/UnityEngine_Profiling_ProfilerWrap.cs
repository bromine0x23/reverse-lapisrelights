// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x27C5BDC
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.Profiling;

public class UnityEngine_Profiling_ProfilerWrap
{
    // RVA: 0x27C53BC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Profiler), typeof(object), null);
        L.RegFunction("SetAreaEnabled", SetAreaEnabled);
        L.RegFunction("GetAreaEnabled", GetAreaEnabled);
        L.RegFunction("AddFramesFromFile", AddFramesFromFile);
        L.RegFunction("BeginThreadProfiling", BeginThreadProfiling);
        L.RegFunction("EndThreadProfiling", EndThreadProfiling);
        L.RegFunction("BeginSample", BeginSample);
        L.RegFunction("EndSample", EndSample);
        L.RegFunction("GetRuntimeMemorySizeLong", GetRuntimeMemorySizeLong);
        L.RegFunction("GetMonoHeapSizeLong", GetMonoHeapSizeLong);
        L.RegFunction("GetMonoUsedSizeLong", GetMonoUsedSizeLong);
        L.RegFunction("SetTempAllocatorRequestedSize", SetTempAllocatorRequestedSize);
        L.RegFunction("GetTempAllocatorSize", GetTempAllocatorSize);
        L.RegFunction("GetTotalAllocatedMemoryLong", GetTotalAllocatedMemoryLong);
        L.RegFunction("GetTotalUnusedReservedMemoryLong", GetTotalUnusedReservedMemoryLong);
        L.RegFunction("GetTotalReservedMemoryLong", GetTotalReservedMemoryLong);
        L.RegFunction("GetAllocatedMemoryForGraphicsDriver", GetAllocatedMemoryForGraphicsDriver);
        L.RegFunction("EmitFrameMetaData", EmitFrameMetaData);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("supported", get_supported, null);
        L.RegVar("logFile", get_logFile, set_logFile);
        L.RegVar("enableBinaryLog", get_enableBinaryLog, set_enableBinaryLog);
        L.RegVar("maxUsedMemory", get_maxUsedMemory, set_maxUsedMemory);
        L.RegVar("enabled", get_enabled, set_enabled);
        L.RegVar("enableAllocationCallstacks", get_enableAllocationCallstacks, set_enableAllocationCallstacks);
        L.RegVar("areaCount", get_areaCount, null);
        L.RegVar("usedHeapSizeLong", get_usedHeapSizeLong, null);
        L.EndClass();
    }

    // RVA: 0x27C2AE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAreaEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ProfilerArea arg0 = (ProfilerArea)ToLua.CheckObject(L, 1, typeof(ProfilerArea));
            bool arg1 = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C2C94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAreaEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ProfilerArea arg0 = (ProfilerArea)ToLua.CheckObject(L, 1, typeof(ProfilerArea));
            bool ret = Profiler.GetAreaEnabled(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C2E88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddFramesFromFile(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C2FC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BeginThreadProfiling(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C310C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EndThreadProfiling(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            Profiler.EndThreadProfiling();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C3238
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BeginSample(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 1)
            {
                string arg0 = ToLua.CheckString(L, 1);
                return 0;
            }
            else if (LuaDLL.lua_gettop(L) == 2)
            {
                string arg0 = ToLua.CheckString(L, 1);
                ToLua.CheckObject<UnityEngine.Object>(L, 2);
                return 0;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Profiling.Profiler.BeginSample");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C3430
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EndSample(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C3554
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetRuntimeMemorySizeLong(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UnityEngine.Object arg0 = (UnityEngine.Object)ToLua.CheckObject<UnityEngine.Object>(L, 1);
            long ret = Profiler.GetRuntimeMemorySizeLong(arg0);
            LuaDLL.tolua_pushint64(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C3714
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetMonoHeapSizeLong(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            long ret = Profiler.GetMonoHeapSizeLong();
            LuaDLL.tolua_pushint64(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C387C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetMonoUsedSizeLong(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            long ret = Profiler.GetMonoUsedSizeLong();
            LuaDLL.tolua_pushint64(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C39E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTempAllocatorRequestedSize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            uint arg0 = (uint)LuaDLL.luaL_checknumber(L, 1);
            bool ret = Profiler.SetTempAllocatorRequestedSize(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C3B70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTempAllocatorSize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            uint ret = Profiler.GetTempAllocatorSize();
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C3CD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTotalAllocatedMemoryLong(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            long ret = Profiler.GetTotalAllocatedMemoryLong();
            LuaDLL.tolua_pushint64(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C3E40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTotalUnusedReservedMemoryLong(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            long ret = Profiler.GetTotalUnusedReservedMemoryLong();
            LuaDLL.tolua_pushint64(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C3FA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTotalReservedMemoryLong(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            long ret = Profiler.GetTotalReservedMemoryLong();
            LuaDLL.tolua_pushint64(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C4110
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAllocatedMemoryForGraphicsDriver(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            long ret = Profiler.GetAllocatedMemoryForGraphicsDriver();
            LuaDLL.tolua_pushint64(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C4278
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EmitFrameMetaData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Guid arg0 = StackTraits<Guid>.To(L, 1);
            int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
            Array arg2 = (Array)ToLua.CheckObject<Array>(L, 3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C443C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supported(IntPtr L)
    {
        try
        {
            bool ret = Profiler.supported;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C456C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_logFile(IntPtr L)
    {
        try
        {
            string ret = Profiler.logFile;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C469C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_enableBinaryLog(IntPtr L)
    {
        try
        {
            bool ret = Profiler.enableBinaryLog;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C47CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maxUsedMemory(IntPtr L)
    {
        try
        {
            int ret = Profiler.maxUsedMemory;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C48FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_enabled(IntPtr L)
    {
        try
        {
            bool ret = Profiler.enabled;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C4A2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_enableAllocationCallstacks(IntPtr L)
    {
        try
        {
            bool ret = Profiler.enableAllocationCallstacks;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C4B5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_areaCount(IntPtr L)
    {
        try
        {
            int ret = Profiler.areaCount;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C4C8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_usedHeapSizeLong(IntPtr L)
    {
        try
        {
            long ret = Profiler.usedHeapSizeLong;
            LuaDLL.tolua_pushint64(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C4DBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_logFile(IntPtr L)
    {
        try
        {
            Profiler.logFile = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C4EEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_enableBinaryLog(IntPtr L)
    {
        try
        {
            Profiler.enableBinaryLog = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C5020
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_maxUsedMemory(IntPtr L)
    {
        try
        {
            Profiler.maxUsedMemory = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C5154
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_enabled(IntPtr L)
    {
        try
        {
            Profiler.enabled = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C5288
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_enableAllocationCallstacks(IntPtr L)
    {
        try
        {
            Profiler.enableAllocationCallstacks = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
