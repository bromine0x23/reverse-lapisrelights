// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x16CD07C
using System;
using Jackpot;
using LuaInterface;
using UnityEngine;

public class Jackpot_PlatformWrap
{
    // RVA: 0x16CC5F0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Platform), typeof(object), null);
        L.RegFunction("GetBundleIdentifier", GetBundleIdentifier);
        L.RegFunction("GetBundleVersion", GetBundleVersion);
        L.RegFunction("Log", Log);
        L.RegFunction("GetDiskFreeSpace", GetDiskFreeSpace);
        L.RegFunction("GetPersistentDirectoryPath", GetPersistentDirectoryPath);
        L.RegFunction("GetInternalPersistentDirectoryPath", GetInternalPersistentDirectoryPath);
        L.RegFunction("GetExternalPersistentDirectoryPath", GetExternalPersistentDirectoryPath);
        L.RegFunction("GetCacheDirectoryPath", GetCacheDirectoryPath);
        L.RegFunction("GetLocaleIdentifier", GetLocaleIdentifier);
        L.RegFunction("GetLocaleCountryCode", GetLocaleCountryCode);
        L.RegFunction("GetLocaleLanguageCode", GetLocaleLanguageCode);
        L.RegFunction("GetDeviceTimeZone", GetDeviceTimeZone);
        L.RegFunction("IsIos", IsIos);
        L.RegFunction("IsAndroid", IsAndroid);
        L.RegFunction("IsEditor", IsEditor);
        L.RegFunction("GetOSVersion", GetOSVersion);
        L.RegFunction("GetUsedMemory", GetUsedMemory);
        L.RegFunction("GetFreeMemory", GetFreeMemory);
        L.RegFunction("GetTotalMemory", GetTotalMemory);
        L.RegFunction("LoadResemaraDetectionIdentifier", LoadResemaraDetectionIdentifier);
        L.RegFunction("IsRooted", IsRooted);
        L.RegFunction("IsUsbDebuggable", IsUsbDebuggable);
        L.RegFunction("IsEmulator", IsEmulator);
        L.RegFunction("IsWritable", IsWritable);
        L.RegFunction("GetInvalidDeviceProperties", GetInvalidDeviceProperties);
        L.RegFunction("SubscribeAssetStateLog", SubscribeAssetStateLog);
        L.RegFunction("GenerateAssetStateLog", GenerateAssetStateLog);
        L.RegFunction("GetBatteryStatus", GetBatteryStatus);
        L.RegFunction("GetBatteryLevel", GetBatteryLevel);
        L.RegFunction("GetBatteryTemperature", GetBatteryTemperature);
        L.RegFunction("GetBatteryVoltage", GetBatteryVoltage);
        L.RegFunction("LaunchApp", LaunchApp);
        L.RegFunction("StoreReview", StoreReview);
        L.RegFunction("GetThermalState", GetThermalState);
        L.RegFunction("GetMaximumFramesPerSecond", GetMaximumFramesPerSecond);
        L.RegFunction("ShowToastMessage", ShowToastMessage);
        L.RegFunction("RequestAtt", RequestAtt);
        L.RegFunction("New", _CreateJackpot_Platform);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x16C8C28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateJackpot_Platform(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Jackpot.Platform.New");
            ToLua.PushObject(L, new Platform());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C8DE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetBundleIdentifier(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            string ret = Platform.GetBundleIdentifier();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C8F48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetBundleVersion(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            string ret = Platform.GetBundleVersion();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C90B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Log(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1 && TypeChecker.CheckTypes<string>(L, 1))
            {
                string arg0 = ToLua.ToString(L, 1);
                Platform.Log(arg0, "");
                return 0;
            }
            else if (count == 1 && TypeChecker.CheckTypes<LoggerReport>(L, 1))
            {
                LoggerReport arg0 = (LoggerReport)ToLua.ToObject(L, 1);
                Platform.Log(arg0);
                return 0;
            }
            else if (count == 2)
            {
                string arg0 = ToLua.CheckString(L, 1);
                string arg1 = ToLua.CheckString(L, 2);
                Platform.Log(arg0, arg1);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Jackpot.Platform.Log");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C93D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetDiskFreeSpace(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            long ret = Platform.GetDiskFreeSpace();
            LuaDLL.tolua_pushint64(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C953C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPersistentDirectoryPath(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 0)
            {
                string ret = Platform.GetPersistentDirectoryPath();
                LuaDLL.lua_pushstring(L, ret);
                return 1;
            }
            else if (count == 1)
            {
                string arg0 = ToLua.CheckString(L, 1);
                string ret = Platform.GetPersistentDirectoryPath(arg0);
                LuaDLL.lua_pushstring(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Jackpot.Platform.GetPersistentDirectoryPath");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C9768
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetInternalPersistentDirectoryPath(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            string ret = Platform.GetInternalPersistentDirectoryPath();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C98D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetExternalPersistentDirectoryPath(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            string ret = Platform.GetExternalPersistentDirectoryPath();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C9A38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetCacheDirectoryPath(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 0)
            {
                string ret = Platform.GetCacheDirectoryPath();
                LuaDLL.lua_pushstring(L, ret);
                return 1;
            }
            else if (count == 1)
            {
                string arg0 = ToLua.CheckString(L, 1);
                string ret = Platform.GetCacheDirectoryPath(arg0);
                LuaDLL.lua_pushstring(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Jackpot.Platform.GetCacheDirectoryPath");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C9C64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetLocaleIdentifier(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            string ret = Platform.GetLocaleIdentifier();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C9DCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetLocaleCountryCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            string ret = Platform.GetLocaleCountryCode();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16C9F34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetLocaleLanguageCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            string ret = Platform.GetLocaleLanguageCode();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CA09C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetDeviceTimeZone(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            string ret = Platform.GetDeviceTimeZone();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CA204
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsIos(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            bool ret = Platform.IsIos();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CA36C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsAndroid(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            bool ret = Platform.IsAndroid();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CA4D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsEditor(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            bool ret = Platform.IsEditor();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CA63C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetOSVersion(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            Jackpot.Version ret = Platform.GetOSVersion();
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CA780
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetUsedMemory(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            double ret = Platform.GetUsedMemory();
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CA8F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetFreeMemory(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            double ret = Platform.GetFreeMemory();
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CAA68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTotalMemory(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            double ret = Platform.GetTotalMemory();
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CABDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadResemaraDetectionIdentifier(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Action<string> arg0 = (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 1);
            Platform.LoadResemaraDetectionIdentifier(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CAD44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsRooted(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            bool ret = Platform.IsRooted();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CAEAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsUsbDebuggable(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            bool ret = Platform.IsUsbDebuggable();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CB014
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsEmulator(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            bool ret = Platform.IsEmulator();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CB17C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsWritable(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            bool ret = Platform.IsWritable(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CB2F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetInvalidDeviceProperties(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            var ret = Platform.GetInvalidDeviceProperties();
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CB43C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SubscribeAssetStateLog(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            bool ret = Platform.SubscribeAssetStateLog();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CB5A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GenerateAssetStateLog(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            string ret = Platform.GenerateAssetStateLog(arg0);
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CB720
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetBatteryStatus(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            BatteryStatusKind ret = Platform.GetBatteryStatus();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CB878
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetBatteryLevel(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            int ret = Platform.GetBatteryLevel();
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CB9E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetBatteryTemperature(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            float ret = Platform.GetBatteryTemperature();
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CBB54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetBatteryVoltage(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            int ret = Platform.GetBatteryVoltage();
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CBCBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LaunchApp(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            bool ret = Platform.LaunchApp(arg0, arg1);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CBE58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StoreReview(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            bool ret = Platform.StoreReview();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CBFC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetThermalState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            int ret = Platform.GetThermalState();
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CC128
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetMaximumFramesPerSecond(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            int ret = Platform.GetMaximumFramesPerSecond();
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CC290
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ShowToastMessage(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                string arg0 = ToLua.CheckString(L, 1);
                Platform.ShowToastMessage(arg0);
                return 0;
            }
            else if (count == 2)
            {
                string arg0 = ToLua.CheckString(L, 1);
                bool arg1 = LuaDLL.luaL_checkboolean(L, 2);
                Platform.ShowToastMessage(arg0, arg1);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Jackpot.Platform.ShowToastMessage");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16CC4C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RequestAtt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            Platform.RequestAtt();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
