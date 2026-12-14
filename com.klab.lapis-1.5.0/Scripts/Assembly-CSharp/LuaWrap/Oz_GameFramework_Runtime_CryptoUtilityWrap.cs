// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x20A2114
using System;
using LuaInterface;
using Oz.GameFramework.Runtime;

public class Oz_GameFramework_Runtime_CryptoUtilityWrap
{
    // RVA: 0x20A1C9C
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("CryptoUtility");
        L.RegFunction("BytesToHexString", BytesToHexString);
        L.RegFunction("Hexlify", Hexlify);
        L.RegFunction("GetBase64String", GetBase64String);
        L.RegFunction("CalcFileHash", CalcFileHash);
        L.RegFunction("CalcBytesHash", CalcBytesHash);
        L.RegFunction("CalcStringHash", CalcStringHash);
        L.RegFunction("HmacSha1", HmacSha1);
        L.RegFunction("CalcFileSHA256", CalcFileSHA256);
        L.RegFunction("CalcBytesSHA256", CalcBytesSHA256);
        L.RegFunction("CalcStringSHA256", CalcStringSHA256);
        L.RegFunction("GetDES3Bytes", GetDES3Bytes);
        L.RegFunction("DecryptDES3", DecryptDES3);
        L.RegFunction("PublicEncrypt", PublicEncrypt);
        L.RegFunction("Rand", Rand);
        L.RegFunction("RandomBytes", RandomBytes);
        L.RegFunction("XorBytes", XorBytes);
        L.EndStaticLibs();
    }

    // RVA: 0x20A01C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BytesToHexString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            string arg1 = CryptoUtility.BytesToHexString(arg0);
            LuaDLL.lua_pushstring(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A036C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Hexlify(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            string arg1 = CryptoUtility.Hexlify(arg0);
            LuaDLL.lua_pushstring(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A0510
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetBase64String(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            string arg1 = CryptoUtility.GetBase64String(arg0);
            LuaDLL.lua_pushstring(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A06B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalcFileHash(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = CryptoUtility.CalcFileHash(arg0);
            LuaDLL.lua_pushstring(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A0858
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalcBytesHash(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
            int arg2 = (int)LuaDLL.luaL_checknumber(L, 3);
            string arg3 = CryptoUtility.CalcBytesHash(arg0, arg1, arg2);
            LuaDLL.lua_pushstring(L, arg3);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A0A44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalcStringHash(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = CryptoUtility.CalcStringHash(arg0);
            LuaDLL.lua_pushstring(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A0BE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int HmacSha1(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            byte[] arg1 = ToLua.CheckByteBuffer(L, 2);
            byte[] arg2 = CryptoUtility.HmacSha1(arg0, arg1);
            ToLua.Push(L, arg2);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A0D88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalcFileSHA256(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = CryptoUtility.CalcFileSHA256(arg0);
            LuaDLL.lua_pushstring(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A0F2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalcBytesSHA256(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
            int arg2 = (int)LuaDLL.luaL_checknumber(L, 3);
            string arg3 = CryptoUtility.CalcBytesSHA256(arg0, arg1, arg2);
            LuaDLL.lua_pushstring(L, arg3);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A1118
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalcStringSHA256(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = CryptoUtility.CalcStringSHA256(arg0);
            LuaDLL.lua_pushstring(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A12BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetDES3Bytes(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            byte[] arg1 = ToLua.CheckByteBuffer(L, 2);
            byte[] arg2 = CryptoUtility.GetDES3Bytes(arg0, arg1);
            ToLua.Push(L, arg2);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A145C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DecryptDES3(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            byte[] arg1 = ToLua.CheckByteBuffer(L, 2);
            byte[] arg2 = CryptoUtility.DecryptDES3(arg0, arg1);
            ToLua.Push(L, arg2);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A15FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PublicEncrypt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            byte[] arg2 = CryptoUtility.PublicEncrypt(arg0, arg1);
            ToLua.Push(L, arg2);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A179C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Rand(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
            uint arg1 = CryptoUtility.Rand(arg0);
            LuaDLL.lua_pushnumber(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A194C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RandomBytes(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
            byte[] arg1 = CryptoUtility.RandomBytes(arg0);
            ToLua.Push(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A1AFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int XorBytes(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            byte[] arg1 = ToLua.CheckByteBuffer(L, 2);
            byte[] arg2 = CryptoUtility.XorBytes(arg0, arg1);
            ToLua.Push(L, arg2);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
