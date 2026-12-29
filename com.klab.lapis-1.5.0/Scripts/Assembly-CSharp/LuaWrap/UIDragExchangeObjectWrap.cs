// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIDragExchangeObjectWrap
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;

public class UIDragExchangeObjectWrap
{
    // RVA: 0x19D6C38
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIDragExchangeObject), typeof(MonoBehaviour), null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("CanDrag", get_CanDrag, set_CanDrag);
        L.RegVar("ObjIndex", get_ObjIndex, set_ObjIndex);
        L.EndClass();
    }

    // RVA: 0x19D62D0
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
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19D6514
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CanDrag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((UIDragExchangeObject)o).CanDrag;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index CanDrag on a nil value");
        }
    }

    // RVA: 0x19D66DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ObjIndex(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((UIDragExchangeObject)o).ObjIndex;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index ObjIndex on a nil value");
        }
    }

    // RVA: 0x19D68A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_CanDrag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIDragExchangeObject)o).CanDrag = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index CanDrag on a nil value");
        }
    }

    // RVA: 0x19D6A6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ObjIndex(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIDragExchangeObject)o).ObjIndex = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index ObjIndex on a nil value");
        }
    }

    // RVA: 0x19D6E54
    public UIDragExchangeObjectWrap()
    {
    }
}
