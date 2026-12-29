// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x132FD8C
using System;
using Kc.Utility;
using LuaInterface;

public class Kc_Utility_CryptographyUtilWrap
{
    // RVA: 0x132F740
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(CryptographyUtil), typeof(object), null);
        L.RegFunction("GetFileHash", GetFileHash);
        L.RegFunction("GetSha1BytesHash", GetSha1BytesHash);
        L.RegFunction("GetSHA1Bytes", GetSHA1Bytes);
        L.RegFunction("GetSHA1BytesString", GetSHA1BytesString);
        L.RegFunction("GetFileSHA1", GetFileSHA1);
        L.RegFunction("GetSHA1", GetSHA1);
        L.RegFunction("GetMd5Bytes", GetMd5Bytes);
        L.RegFunction("GetMd5BytesString", GetMd5BytesString);
        L.RegFunction("GetFileMd5", GetFileMd5);
        L.RegFunction("GetMd5", GetMd5);
        L.RegFunction("GetDES3", GetDES3);
        L.RegFunction("GetDES3Bytes", GetDES3Bytes);
        L.RegFunction("DecryptDES3", DecryptDES3);
        L.RegFunction("PublicEncrypt", PublicEncrypt);
        L.RegFunction("RandomBytes", RandomBytes);
        L.RegFunction("GetMakData", GetMakData);
        L.RegFunction("GetBase64String", GetBase64String);
        L.RegFunction("HmacSha1", HmacSha1);
        L.RegFunction("Hexlify", Hexlify);
        L.RegFunction("XorBytes", XorBytes);
        L.RegFunction("New", _CreateKc_Utility_CryptographyUtil);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x132CB38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateKc_Utility_CryptographyUtil(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Kc.Utility.CryptographyUtil.New");
            ToLua.PushObject(L, new CryptographyUtil());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132CCF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetFileHash(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            string ret = CryptographyUtil.GetFileHash(arg0);
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132CE94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetSha1BytesHash(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            string ret = CryptographyUtil.GetSha1BytesHash(arg0);
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132D038
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetSHA1Bytes(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
                byte[] ret = CryptographyUtil.GetSHA1Bytes(arg0);
                ToLua.Push(L, ret);
                return 1;
            }
            else if (count == 2)
            {
                byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
                byte[] ret = CryptographyUtil.GetSHA1Bytes(arg0, arg1);
                ToLua.Push(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Kc.Utility.CryptographyUtil.GetSHA1Bytes");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132D2F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetSHA1BytesString(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
                string ret = CryptographyUtil.GetSHA1BytesString(arg0);
                LuaDLL.lua_pushstring(L, ret);
                return 1;
            }
            else if (count == 2)
            {
                byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
                string ret = CryptographyUtil.GetSHA1BytesString(arg0, arg1);
                LuaDLL.lua_pushstring(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Kc.Utility.CryptographyUtil.GetSHA1BytesString");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132D5D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetFileSHA1(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                string arg0 = ToLua.CheckString(L, 1);
                string ret = CryptographyUtil.GetFileSHA1(arg0);
                LuaDLL.lua_pushstring(L, ret);
                return 1;
            }
            else if (count == 2)
            {
                string arg0 = ToLua.CheckString(L, 1);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
                string ret = CryptographyUtil.GetFileSHA1(arg0, arg1);
                LuaDLL.lua_pushstring(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Kc.Utility.CryptographyUtil.GetFileSHA1");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132D8B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetSHA1(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                string arg0 = ToLua.CheckString(L, 1);
                string ret = CryptographyUtil.GetSHA1(arg0);
                LuaDLL.lua_pushstring(L, ret);
                return 1;
            }
            else if (count == 2)
            {
                string arg0 = ToLua.CheckString(L, 1);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
                string ret = CryptographyUtil.GetSHA1(arg0, arg1);
                LuaDLL.lua_pushstring(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Kc.Utility.CryptographyUtil.GetSHA1");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132DB8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetMd5Bytes(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
                byte[] ret = CryptographyUtil.GetMd5Bytes(arg0);
                ToLua.Push(L, ret);
                return 1;
            }
            else if (count == 2)
            {
                byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
                byte[] ret = CryptographyUtil.GetMd5Bytes(arg0, arg1);
                ToLua.Push(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Kc.Utility.CryptographyUtil.GetMd5Bytes");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132DE4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetMd5BytesString(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
                string ret = CryptographyUtil.GetMd5BytesString(arg0);
                LuaDLL.lua_pushstring(L, ret);
                return 1;
            }
            else if (count == 2)
            {
                byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
                string ret = CryptographyUtil.GetMd5BytesString(arg0, arg1);
                LuaDLL.lua_pushstring(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Kc.Utility.CryptographyUtil.GetMd5BytesString");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132E128
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetFileMd5(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                string arg0 = ToLua.CheckString(L, 1);
                string ret = CryptographyUtil.GetFileMd5(arg0);
                LuaDLL.lua_pushstring(L, ret);
                return 1;
            }
            else if (count == 2)
            {
                string arg0 = ToLua.CheckString(L, 1);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
                string ret = CryptographyUtil.GetFileMd5(arg0, arg1);
                LuaDLL.lua_pushstring(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Kc.Utility.CryptographyUtil.GetFileMd5");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132E404
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetMd5(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                string arg0 = ToLua.CheckString(L, 1);
                string ret = CryptographyUtil.GetMd5(arg0);
                LuaDLL.lua_pushstring(L, ret);
                return 1;
            }
            else if (count == 2)
            {
                string arg0 = ToLua.CheckString(L, 1);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
                string ret = CryptographyUtil.GetMd5(arg0, arg1);
                LuaDLL.lua_pushstring(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Kc.Utility.CryptographyUtil.GetMd5");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132E6E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetDES3(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            string ret = CryptographyUtil.GetDES3(arg0, arg1);
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132E8A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetDES3Bytes(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            byte[] arg1 = ToLua.CheckByteBuffer(L, 2);
            byte[] ret = CryptographyUtil.GetDES3Bytes(arg0, arg1);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132EA44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DecryptDES3(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            byte[] arg1 = ToLua.CheckByteBuffer(L, 2);
            byte[] ret = CryptographyUtil.DecryptDES3(arg0, arg1);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132EBE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PublicEncrypt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            byte[] ret = CryptographyUtil.PublicEncrypt(arg0);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132ED64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RandomBytes(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
            byte[] ret = CryptographyUtil.RandomBytes(arg0);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132EF14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetMakData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            string ret = CryptographyUtil.GetMakData(arg0);
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132F0B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetBase64String(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            string ret = CryptographyUtil.GetBase64String(arg0);
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132F25C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int HmacSha1(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            byte[] arg1 = ToLua.CheckByteBuffer(L, 2);
            byte[] ret = CryptographyUtil.HmacSha1(arg0, arg1);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132F3FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Hexlify(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            string ret = CryptographyUtil.Hexlify(arg0);
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x132F5A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int XorBytes(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            byte[] arg1 = ToLua.CheckByteBuffer(L, 2);
            byte[] ret = CryptographyUtil.XorBytes(arg0, arg1);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
