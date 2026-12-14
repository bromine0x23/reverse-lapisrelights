// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x16DF2A4
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_TextAssetWrap
{
    // RVA: 0x16DF050
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(TextAsset), typeof(UnityEngine.Object), null);
        L.RegFunction("ToString", ToString);
        L.RegFunction("New", _CreateUnityEngine_TextAsset);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("text", get_text, null);
        L.RegVar("bytes", get_bytes, null);
        L.EndClass();
    }

    // RVA: 0x16DE668
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_TextAsset(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 0)
            {
                ToLua.Push(L, new TextAsset());
                return 1;
            }
            else if (count == 1)
            {
                string arg0 = ToLua.CheckString(L, 1);
                ToLua.Push(L, new TextAsset(arg0));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.TextAsset.New");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16DE898
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TextAsset obj = (TextAsset)ToLua.CheckObject<TextAsset>(L, 1);
            string ret = obj.ToString();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16DEA88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object arg0 = (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object arg1 = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16DECCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_text(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((TextAsset)o).text;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index text on a nil value"); }
    }

    // RVA: 0x16DEEA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_bytes(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            byte[] ret = ((TextAsset)o).bytes;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index bytes on a nil value"); }
    }
}
