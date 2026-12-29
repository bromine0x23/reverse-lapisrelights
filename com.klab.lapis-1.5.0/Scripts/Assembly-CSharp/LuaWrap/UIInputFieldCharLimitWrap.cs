// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1724C1C
using System;
using LuaInterface;
using UnityEngine.UI;

public class UIInputFieldCharLimitWrap
{
    // RVA: 0x1724A00
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIInputFieldCharLimit), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Input_Field", get_Input_Field, set_Input_Field);
        L.RegVar("MaxLimitChar", get_MaxLimitChar, set_MaxLimitChar);
        L.EndClass();
    }

    // RVA: 0x17240A4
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

    // RVA: 0x17242E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Input_Field(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIInputFieldCharLimit)o).Input_Field);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Input_Field on a nil value"); }
    }

    // RVA: 0x1724488
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MaxLimitChar(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((UIInputFieldCharLimit)o).MaxLimitChar);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MaxLimitChar on a nil value"); }
    }

    // RVA: 0x172464C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Input_Field(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIInputFieldCharLimit)o).Input_Field = (InputField)ToLua.CheckObject<InputField>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Input_Field on a nil value"); }
    }

    // RVA: 0x1724834
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_MaxLimitChar(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIInputFieldCharLimit)o).MaxLimitChar = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MaxLimitChar on a nil value"); }
    }
}
