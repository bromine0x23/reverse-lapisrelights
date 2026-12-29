// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19AC9DC
using System;
using LuaInterface;
using Oz.Utility;

public class Oz_Utility_RNGUtilWrap
{
    // RVA: 0x19AC550
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(RNGUtil), typeof(object), null);
        L.RegFunction("ResetSeed", ResetSeed);
        L.RegFunction("GetSeed", GetSeed);
        L.RegFunction("SetCurPos", SetCurPos);
        L.RegFunction("GetCurPos", GetCurPos);
        L.RegFunction("RollRandomInt32", RollRandomInt32);
        L.RegFunction("RollRandomInt16", RollRandomInt16);
        L.RegFunction("RollRandomByte", RollRandomByte);
        L.RegFunction("RollRandomIntLessThan", RollRandomIntLessThan);
        L.RegFunction("RollRandomIntInRange", RollRandomIntInRange);
        L.RegFunction("RollRandomFloatZeroToOne", RollRandomFloatZeroToOne);
        L.RegFunction("RollRandomFloatInRange", RollRandomFloatInRange);
        L.RegFunction("RollRandomChance", RollRandomChance);
        L.RegFunction("GetNoiseHash", GetNoiseHash);
        L.RegFunction("New", _CreateOz_Utility_RNGUtil);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x19AA814
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_Utility_RNGUtil(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 1)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.Utility.RNGUtil.New");
            uint arg0 = (uint)LuaDLL.luaL_checknumber(L, 1);
            ToLua.PushObject(L, new RNGUtil(arg0));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AAA1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetSeed(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                RNGUtil obj = (RNGUtil)ToLua.CheckObject<RNGUtil>(L, 1);
                uint arg0 = (uint)LuaDLL.luaL_checknumber(L, 2);
                obj.ResetSeed(arg0);
                return 0;
            }
            else if (count == 3)
            {
                RNGUtil obj = (RNGUtil)ToLua.CheckObject<RNGUtil>(L, 1);
                uint arg0 = (uint)LuaDLL.luaL_checknumber(L, 2);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 3);
                obj.ResetSeed(arg0, arg1);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.RNGUtil.ResetSeed");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AAD60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetSeed(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RNGUtil obj = (RNGUtil)ToLua.CheckObject<RNGUtil>(L, 1);
            uint ret = obj.GetSeed();
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AAF1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetCurPos(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            RNGUtil obj = (RNGUtil)ToLua.CheckObject<RNGUtil>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.SetCurPos(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AB0E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetCurPos(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RNGUtil obj = (RNGUtil)ToLua.CheckObject<RNGUtil>(L, 1);
            int ret = obj.GetCurPos();
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AB2A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RollRandomInt32(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RNGUtil obj = (RNGUtil)ToLua.CheckObject<RNGUtil>(L, 1);
            uint ret = obj.RollRandomInt32();
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AB468
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RollRandomInt16(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RNGUtil obj = (RNGUtil)ToLua.CheckObject<RNGUtil>(L, 1);
            short ret = obj.RollRandomInt16();
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AB630
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RollRandomByte(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RNGUtil obj = (RNGUtil)ToLua.CheckObject<RNGUtil>(L, 1);
            byte ret = obj.RollRandomByte();
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AB7F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RollRandomIntLessThan(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            RNGUtil obj = (RNGUtil)ToLua.CheckObject<RNGUtil>(L, 1);
            uint arg0 = (uint)LuaDLL.luaL_checknumber(L, 2);
            uint ret = obj.RollRandomIntLessThan(arg0);
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AB9F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RollRandomIntInRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            RNGUtil obj = (RNGUtil)ToLua.CheckObject<RNGUtil>(L, 1);
            uint arg0 = (uint)LuaDLL.luaL_checknumber(L, 2);
            uint arg1 = (uint)LuaDLL.luaL_checknumber(L, 3);
            uint ret = obj.RollRandomIntInRange(arg0, arg1);
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19ABC14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RollRandomFloatZeroToOne(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RNGUtil obj = (RNGUtil)ToLua.CheckObject<RNGUtil>(L, 1);
            float ret = obj.RollRandomFloatZeroToOne();
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19ABDE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RollRandomFloatInRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            RNGUtil obj = (RNGUtil)ToLua.CheckObject<RNGUtil>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
            float ret = obj.RollRandomFloatInRange(arg0, arg1);
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19ABFFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RollRandomChance(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            RNGUtil obj = (RNGUtil)ToLua.CheckObject<RNGUtil>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            bool ret = obj.RollRandomChance(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AC1E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetNoiseHash(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                RNGUtil obj = (RNGUtil)ToLua.CheckObject<RNGUtil>(L, 1);
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                ulong ret = obj.GetNoiseHash(arg0);
                LuaDLL.tolua_pushuint64(L, ret);
                return 1;
            }
            else if (count == 3)
            {
                RNGUtil obj = (RNGUtil)ToLua.CheckObject<RNGUtil>(L, 1);
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                ulong arg1 = LuaDLL.tolua_checkuint64(L, 3);
                ulong ret = obj.GetNoiseHash(arg0, arg1);
                LuaDLL.tolua_pushuint64(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.RNGUtil.GetNoiseHash");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
