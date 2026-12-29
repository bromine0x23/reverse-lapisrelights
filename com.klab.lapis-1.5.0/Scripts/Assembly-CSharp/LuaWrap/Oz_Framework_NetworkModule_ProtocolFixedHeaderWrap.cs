// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x25B4B68
using System;
using LuaInterface;
using Oz.Framework.NetworkModule;

public class Oz_Framework_NetworkModule_ProtocolFixedHeaderWrap
{
    // RVA: 0x25B491C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ProtocolFixedHeader), typeof(Protocol), null);
        L.RegFunction("Pack", Pack);
        L.RegFunction("ParserOutput", ParserOutput);
        L.RegFunction("Parser", Parser);
        L.RegFunction("Write", Write);
        L.RegFunction("New", _CreateOz_Framework_NetworkModule_ProtocolFixedHeader);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x25B39D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_Framework_NetworkModule_ProtocolFixedHeader(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.Framework.NetworkModule.ProtocolFixedHeader.New");
            ToLua.PushObject(L, new ProtocolFixedHeader());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25B3B88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Pack(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            ProtocolFixedHeader obj = (ProtocolFixedHeader)ToLua.CheckObject<ProtocolFixedHeader>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            long arg1 = LuaDLL.tolua_checkint64(L, 3);
            long arg2 = LuaDLL.tolua_checkint64(L, 4);
            byte[] arg3 = ToLua.CheckByteBuffer(L, 5);
            byte[] arg4 = obj.Pack(arg0, arg1, arg2, arg3);
            ToLua.Push(L, arg4);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25B3E04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ParserOutput(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            ProtocolFixedHeader obj = (ProtocolFixedHeader)ToLua.CheckObject<ProtocolFixedHeader>(L, 1);
            Channel arg0 = (Channel)ToLua.CheckObject<Channel>(L, 2);
            byte[] arg1 = ToLua.CheckByteBuffer(L, 3);
            int arg2 = (int)LuaDLL.luaL_checknumber(L, 4);
            int arg3 = (int)LuaDLL.luaL_checknumber(L, 5);
            PackData arg4 = obj.ParserOutput(arg0, arg1, ref arg2, arg3);
            ToLua.PushObject(L, arg4);
            LuaDLL.lua_pushinteger(L, arg2);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25B40D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Parser(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            ProtocolFixedHeader obj = (ProtocolFixedHeader)ToLua.CheckObject<ProtocolFixedHeader>(L, 1);
            Channel arg0 = (Channel)ToLua.CheckObject<Channel>(L, 2);
            byte[] arg1 = ToLua.CheckByteBuffer(L, 3);
            int arg2 = (int)LuaDLL.luaL_checknumber(L, 4);
            int arg3 = (int)LuaDLL.luaL_checknumber(L, 5);
            bool arg4 = obj.Parser(arg0, arg1, ref arg2, arg3);
            LuaDLL.lua_pushboolean(L, arg4);
            LuaDLL.lua_pushinteger(L, arg2);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25B43AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Write(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                ProtocolFixedHeader obj = (ProtocolFixedHeader)ToLua.CheckObject<ProtocolFixedHeader>(L, 1);
                int arg0 = (int)LuaDLL.lua_tonumber(L, 2);
                obj.Write(arg0);
                return 0;
            }
            else if (count == 2 && TypeChecker.CheckTypes<long>(L, 2))
            {
                ProtocolFixedHeader obj = (ProtocolFixedHeader)ToLua.CheckObject<ProtocolFixedHeader>(L, 1);
                long arg0 = LuaDLL.tolua_toint64(L, 2);
                obj.Write(arg0);
                return 0;
            }
            else if (count == 2 && TypeChecker.CheckTypes<byte[]>(L, 2))
            {
                ProtocolFixedHeader obj = (ProtocolFixedHeader)ToLua.CheckObject<ProtocolFixedHeader>(L, 1);
                byte[] arg0 = ToLua.CheckByteBuffer(L, 2);
                obj.Write(arg0);
                return 0;
            }
            else if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                ProtocolFixedHeader obj = (ProtocolFixedHeader)ToLua.CheckObject<ProtocolFixedHeader>(L, 1);
                string arg0 = ToLua.ToString(L, 2);
                obj.Write(arg0);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Framework.NetworkModule.ProtocolFixedHeader.Write");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
