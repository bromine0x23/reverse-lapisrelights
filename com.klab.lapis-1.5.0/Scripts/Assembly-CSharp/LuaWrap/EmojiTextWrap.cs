// Assembly-CSharp 1.5.0 — IDA ARM64
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class EmojiTextWrap
{
    // RVA: 0x174CD70
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(EmojiText), typeof(Text), null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("preferredWidth", get_preferredWidth, null);
        L.RegVar("preferredHeight", get_preferredHeight, null);
        L.EndClass();
    }

    // RVA: 0x174C704
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object left = ToLua.ToObject(L, 1);
            object right = ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, (UnityEngine.Object)left == (UnityEngine.Object)right);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x174C948
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_preferredWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((EmojiText)o).preferredWidth);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index preferredWidth on a nil value");
        }
    }

    // RVA: 0x174CB5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_preferredHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((EmojiText)o).preferredHeight);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index preferredHeight on a nil value");
        }
    }

    // RVA: 0x174CF44
    public EmojiTextWrap()
    {
    }
}
