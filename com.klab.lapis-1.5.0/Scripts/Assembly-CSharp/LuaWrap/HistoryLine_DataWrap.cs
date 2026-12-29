// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1758644
using System;
using LuaInterface;

public class HistoryLine_DataWrap
{
    // RVA: 0x17582F0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(HistoryLine.Data), typeof(object), null);
        L.RegFunction("New", _CreateHistoryLine_Data);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("actorId", get_actorId, set_actorId);
        L.RegVar("actorName", get_actorName, set_actorName);
        L.RegVar("Txt", get_Txt, set_Txt);
        L.RegVar("vol", get_vol, set_vol);
        L.RegVar("strIcon", get_strIcon, set_strIcon);
        L.EndClass();
    }

    // RVA: 0x1757008
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateHistoryLine_Data(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: HistoryLine.Data.New");
            ToLua.PushObject(L, new HistoryLine.Data());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17571C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_actorId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int arg0 = ((HistoryLine.Data)o).actorId;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index actorId on a nil value"); }
    }

    // RVA: 0x1757384
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_actorName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((HistoryLine.Data)o).actorName;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index actorName on a nil value"); }
    }

    // RVA: 0x1757548
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Txt(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((HistoryLine.Data)o).Txt;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Txt on a nil value"); }
    }

    // RVA: 0x175770C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_vol(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((HistoryLine.Data)o).vol;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index vol on a nil value"); }
    }

    // RVA: 0x17578D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_strIcon(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((HistoryLine.Data)o).strIcon;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index strIcon on a nil value"); }
    }

    // RVA: 0x1757A94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_actorId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HistoryLine.Data)o).actorId = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index actorId on a nil value"); }
    }

    // RVA: 0x1757C60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_actorName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HistoryLine.Data)o).actorName = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index actorName on a nil value"); }
    }

    // RVA: 0x1757E04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Txt(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HistoryLine.Data)o).Txt = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Txt on a nil value"); }
    }

    // RVA: 0x1757FA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_vol(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HistoryLine.Data)o).vol = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index vol on a nil value"); }
    }

    // RVA: 0x175814C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_strIcon(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HistoryLine.Data)o).strIcon = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index strIcon on a nil value"); }
    }
}
