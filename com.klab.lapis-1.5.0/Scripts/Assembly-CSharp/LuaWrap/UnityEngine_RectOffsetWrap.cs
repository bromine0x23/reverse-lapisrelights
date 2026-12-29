// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x23B1388
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_RectOffsetWrap
{
    // RVA: 0x23B0F54
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(RectOffset), typeof(object), null);
        L.RegFunction("ToString", ToString);
        L.RegFunction("Add", Add);
        L.RegFunction("Remove", Remove);
        L.RegFunction("New", _CreateUnityEngine_RectOffset);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("left", get_left, set_left);
        L.RegVar("right", get_right, set_right);
        L.RegVar("top", get_top, set_top);
        L.RegVar("bottom", get_bottom, set_bottom);
        L.RegVar("horizontal", get_horizontal, null);
        L.RegVar("vertical", get_vertical, null);
        L.EndClass();
    }

    // RVA: 0x23AF450
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_RectOffset(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 0)
            {
                ToLua.PushObject(L, new RectOffset());
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 4)
            {
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
                int arg2 = (int)LuaDLL.luaL_checknumber(L, 3);
                int arg3 = (int)LuaDLL.luaL_checknumber(L, 4);
                ToLua.PushObject(L, new RectOffset(arg0, arg1, arg2, arg3));
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.RectOffset.New");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AF70C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RectOffset obj = (RectOffset)ToLua.CheckObject<RectOffset>(L, 1);
            string ret = obj.ToString();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AF8FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Add(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            RectOffset obj = (RectOffset)ToLua.CheckObject<RectOffset>(L, 1);
            Rect arg0 = StackTraits<Rect>.Check(L, 2);
            Rect ret = obj.Add(arg0);
            ToLua.PushValue(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AFB04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Remove(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            RectOffset obj = (RectOffset)ToLua.CheckObject<RectOffset>(L, 1);
            Rect arg0 = StackTraits<Rect>.Check(L, 2);
            Rect ret = obj.Remove(arg0);
            ToLua.PushValue(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AFD0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_left(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((RectOffset)o).left;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index left on a nil value"); }
    }

    // RVA: 0x23B0804
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_left(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((RectOffset)o).left = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index left on a nil value"); }
    }

    // RVA: 0x23AFEE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_right(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((RectOffset)o).right;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index right on a nil value"); }
    }

    // RVA: 0x23B09D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_right(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((RectOffset)o).right = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index right on a nil value"); }
    }

    // RVA: 0x23B00B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_top(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((RectOffset)o).top;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index top on a nil value"); }
    }

    // RVA: 0x23B0BAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_top(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((RectOffset)o).top = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index top on a nil value"); }
    }

    // RVA: 0x23B0288
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_bottom(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((RectOffset)o).bottom;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index bottom on a nil value"); }
    }

    // RVA: 0x23B0D80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_bottom(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((RectOffset)o).bottom = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index bottom on a nil value"); }
    }

    // RVA: 0x23B045C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_horizontal(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((RectOffset)o).horizontal;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontal on a nil value"); }
    }

    // RVA: 0x23B0630
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_vertical(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((RectOffset)o).vertical;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index vertical on a nil value"); }
    }

}
