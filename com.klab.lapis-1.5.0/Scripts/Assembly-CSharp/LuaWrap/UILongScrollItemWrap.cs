// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x17278FC

using System;
using LuaInterface;
using UnityEngine;

public class UILongScrollItemWrap
{
    // RVA: 0x17276B0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UILongScrollItem), typeof(MonoBehaviour), null);
        L.RegFunction("Init", Init);
        L.RegFunction("AddText", AddText);
        L.RegFunction("AddImage", AddImage);
        L.RegFunction("AddDescription", AddDescription);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1726DD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (UILongScrollItem)ToLua.CheckObject<UILongScrollItem>(L, 1);
            obj.Init();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1726F5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddText(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (UILongScrollItem)ToLua.CheckObject<UILongScrollItem>(L, 1);
            string text = ToLua.CheckString(L, 2);
            obj.AddText(text);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x172710C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddImage(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (UILongScrollItem)ToLua.CheckObject<UILongScrollItem>(L, 1);
            string imageName = ToLua.CheckString(L, 2);
            obj.AddImage(imageName);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x17272BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddDescription(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (UILongScrollItem)ToLua.CheckObject<UILongScrollItem>(L, 1);
            string description = ToLua.CheckString(L, 2);
            obj.AddDescription(description);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x172746C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object left = ToLua.ToObject(L, 1);
            object right = ToLua.ToObject(L, 2);
            UnityEngine.Object leftObj = (UnityEngine.Object)left;
            UnityEngine.Object rightObj = (UnityEngine.Object)right;
            LuaDLL.lua_pushboolean(L, leftObj == rightObj);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x17278FC
    public UILongScrollItemWrap()
    {
    }
}
