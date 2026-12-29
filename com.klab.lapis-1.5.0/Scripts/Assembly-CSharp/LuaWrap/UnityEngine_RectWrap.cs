// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x23BCAF8
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_RectWrap
{
    // RVA: 0x23BC1BC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Rect), null, null);
        L.RegFunction("MinMaxRect", MinMaxRect);
        L.RegFunction("Set", Set);
        L.RegFunction("Contains", Contains);
        L.RegFunction("Overlaps", Overlaps);
        L.RegFunction("NormalizedToPoint", NormalizedToPoint);
        L.RegFunction("PointToNormalized", PointToNormalized);
        L.RegFunction("GetHashCode", GetHashCode);
        L.RegFunction("Equals", Equals);
        L.RegFunction("ToString", ToString);
        L.RegFunction("New", _CreateUnityEngine_Rect);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("zero", get_zero, null);
        L.RegVar("x", get_x, set_x);
        L.RegVar("y", get_y, set_y);
        L.RegVar("position", get_position, set_position);
        L.RegVar("center", get_center, set_center);
        L.RegVar("min", get_min, set_min);
        L.RegVar("max", get_max, set_max);
        L.RegVar("width", get_width, set_width);
        L.RegVar("height", get_height, set_height);
        L.RegVar("size", get_size, set_size);
        L.RegVar("xMin", get_xMin, set_xMin);
        L.RegVar("yMin", get_yMin, set_yMin);
        L.RegVar("xMax", get_xMax, set_xMax);
        L.RegVar("yMax", get_yMax, set_yMax);
        L.EndClass();
    }

    // RVA: 0x23B6C14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Rect(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 4)
            {
                float arg0 = (float)LuaDLL.luaL_checknumber(L, 1);
                float arg1 = (float)LuaDLL.luaL_checknumber(L, 2);
                float arg2 = (float)LuaDLL.luaL_checknumber(L, 3);
                float arg3 = (float)LuaDLL.luaL_checknumber(L, 4);
                Rect obj = new Rect(arg0, arg1, arg2, arg3);
                ToLua.PushValue(L, obj);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 2)
            {
                Vector2 arg0 = ToLua.ToVector2(L, 1);
                Vector2 arg1 = ToLua.ToVector2(L, 2);
                Rect obj = new Rect(arg0, arg1);
                ToLua.PushValue(L, obj);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 1)
            {
                Rect arg0 = StackTraits<Rect>.Check(L, 1);
                Rect obj = new Rect(arg0);
                ToLua.PushValue(L, obj);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.Rect.New");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B7040
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MinMaxRect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 1);
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 4);
            Rect ret = Rect.MinMaxRect(arg0, arg1, arg2, arg3);
            ToLua.PushValue(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B7230
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Set(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            Rect obj = (Rect)ToLua.CheckObject(L, 1, typeof(Rect));
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 4);
            float arg3 = (float)LuaDLL.luaL_checknumber(L, 5);
            obj.Set(arg0, arg1, arg2, arg3);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B74C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Contains(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 3)
            {
                Rect obj = (Rect)ToLua.CheckObject(L, 1, typeof(Rect));
                Vector3 arg0 = ToLua.ToVector3(L, 2);
                bool arg1 = LuaDLL.luaL_checkboolean(L, 3);
                bool ret = obj.Contains(arg0, arg1);
                LuaDLL.lua_pushboolean(L, ret);
                ToLua.SetBack(L, 1, obj);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 2)
            {
                if (TypeChecker.CheckTypes<Vector2>(L, 2))
                {
                    Rect obj = (Rect)ToLua.CheckObject(L, 1, typeof(Rect));
                    Vector2 arg0 = ToLua.ToVector2(L, 2);
                    bool ret = obj.Contains(arg0);
                    LuaDLL.lua_pushboolean(L, ret);
                    ToLua.SetBack(L, 1, obj);
                    return 1;
                }
                else if (TypeChecker.CheckTypes<Vector3>(L, 2))
                {
                    Rect obj = (Rect)ToLua.CheckObject(L, 1, typeof(Rect));
                    Vector3 arg0 = ToLua.ToVector3(L, 2);
                    bool ret = obj.Contains(arg0);
                    LuaDLL.lua_pushboolean(L, ret);
                    ToLua.SetBack(L, 1, obj);
                    return 1;
                }
                else
                    return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rect.Contains");
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rect.Contains");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B7AAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Overlaps(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 3)
            {
                Rect obj = (Rect)ToLua.CheckObject(L, 1, typeof(Rect));
                Rect arg0 = StackTraits<Rect>.Check(L, 2);
                bool arg1 = LuaDLL.luaL_checkboolean(L, 3);
                bool ret = obj.Overlaps(arg0, arg1);
                LuaDLL.lua_pushboolean(L, ret);
                ToLua.SetBack(L, 1, obj);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 2)
            {
                Rect obj = (Rect)ToLua.CheckObject(L, 1, typeof(Rect));
                Rect arg0 = StackTraits<Rect>.Check(L, 2);
                bool ret = obj.Overlaps(arg0);
                LuaDLL.lua_pushboolean(L, ret);
                ToLua.SetBack(L, 1, obj);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rect.Overlaps");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B7F5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int NormalizedToPoint(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Rect arg0 = StackTraits<Rect>.Check(L, 1);
            Vector2 arg1 = ToLua.ToVector2(L, 2);
            Vector2 ret = Rect.NormalizedToPoint(arg0, arg1);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B8144
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PointToNormalized(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Rect arg0 = StackTraits<Rect>.Check(L, 1);
            Vector2 arg1 = ToLua.ToVector2(L, 2);
            Vector2 ret = Rect.PointToNormalized(arg0, arg1);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B832C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Rect arg0 = StackTraits<Rect>.Check(L, 1);
            Rect arg1 = StackTraits<Rect>.Check(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B855C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetHashCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Rect obj = (Rect)ToLua.CheckObject(L, 1, typeof(Rect));
            int ret = obj.GetHashCode();
            LuaDLL.lua_pushinteger(L, ret);
            ToLua.SetBack(L, 1, obj);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B8788
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Equals(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                if (TypeChecker.CheckTypes<Rect>(L, 2))
                {
                    Rect obj = (Rect)ToLua.CheckObject(L, 1, typeof(Rect));
                    Rect arg0 = StackTraits<Rect>.Check(L, 2);
                    bool ret = obj.Equals(arg0);
                    LuaDLL.lua_pushboolean(L, ret);
                    ToLua.SetBack(L, 1, obj);
                    return 1;
                }
                else if (TypeChecker.CheckTypes<object>(L, 2))
                {
                    Rect obj = (Rect)ToLua.CheckObject(L, 1, typeof(Rect));
                    object arg0 = ToLua.ToVarObject(L, 2);
                    bool ret = obj.Equals(arg0);
                    LuaDLL.lua_pushboolean(L, ret);
                    ToLua.SetBack(L, 1, obj);
                    return 1;
                }
                else
                    return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rect.Equals");
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rect.Equals");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B8C2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                Rect obj = (Rect)ToLua.CheckObject(L, 1, typeof(Rect));
                string arg0 = ToLua.CheckString(L, 2);
                LuaDLL.lua_pushstring(L, obj.ToString(arg0));
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 1)
            {
                Rect obj = (Rect)ToLua.CheckObject(L, 1, typeof(Rect));
                LuaDLL.lua_pushstring(L, obj.ToString());
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rect.ToString");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B8FAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_zero(IntPtr L)
    {
        try
        {
            Rect ret = Rect.zero;
            ToLua.PushValue(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B9114
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_x(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Rect)o).x;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index x on a nil value"); }
    }

    // RVA: 0x23BA850
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_x(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rect obj = (Rect)o;
            obj.x = (float)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index x on a nil value"); }
    }

    // RVA: 0x23B92F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_y(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Rect)o).y;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index y on a nil value"); }
    }

    // RVA: 0x23BAA54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_y(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rect obj = (Rect)o;
            obj.y = (float)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index y on a nil value"); }
    }

    // RVA: 0x23B9B7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_width(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Rect)o).width;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index width on a nil value"); }
    }

    // RVA: 0x23BB3C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_width(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rect obj = (Rect)o;
            obj.width = (float)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index width on a nil value"); }
    }

    // RVA: 0x23B9D58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_height(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Rect)o).height;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index height on a nil value"); }
    }

    // RVA: 0x23BB5CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_height(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rect obj = (Rect)o;
            obj.height = (float)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index height on a nil value"); }
    }

    // RVA: 0x23BA0E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_xMin(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Rect)o).xMin;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index xMin on a nil value"); }
    }

    // RVA: 0x23BB9AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_xMin(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rect obj = (Rect)o;
            obj.xMin = (float)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index xMin on a nil value"); }
    }

    // RVA: 0x23BA2BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_yMin(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Rect)o).yMin;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index yMin on a nil value"); }
    }

    // RVA: 0x23BBBB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_yMin(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rect obj = (Rect)o;
            obj.yMin = (float)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index yMin on a nil value"); }
    }

    // RVA: 0x23BA498
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_xMax(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Rect)o).xMax;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index xMax on a nil value"); }
    }

    // RVA: 0x23BBDB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_xMax(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rect obj = (Rect)o;
            obj.xMax = (float)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index xMax on a nil value"); }
    }

    // RVA: 0x23BA674
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_yMax(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Rect)o).yMax;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index yMax on a nil value"); }
    }

    // RVA: 0x23BBFB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_yMax(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rect obj = (Rect)o;
            obj.yMax = (float)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index yMax on a nil value"); }
    }

    // RVA: 0x23B94CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_position(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((Rect)o).position;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index position on a nil value"); }
    }

    // RVA: 0x23BAC58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_position(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rect obj = (Rect)o;
            obj.position = ToLua.ToVector2(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index position on a nil value"); }
    }

    // RVA: 0x23B9678
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_center(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((Rect)o).center;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index center on a nil value"); }
    }

    // RVA: 0x23BAE34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_center(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rect obj = (Rect)o;
            obj.center = ToLua.ToVector2(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index center on a nil value"); }
    }

    // RVA: 0x23B9824
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_min(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((Rect)o).min;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index min on a nil value"); }
    }

    // RVA: 0x23BB010
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_min(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rect obj = (Rect)o;
            obj.min = ToLua.ToVector2(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index min on a nil value"); }
    }

    // RVA: 0x23B99D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_max(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((Rect)o).max;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index max on a nil value"); }
    }

    // RVA: 0x23BB1EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_max(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rect obj = (Rect)o;
            obj.max = ToLua.ToVector2(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index max on a nil value"); }
    }

    // RVA: 0x23B9F34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_size(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((Rect)o).size;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index size on a nil value"); }
    }

    // RVA: 0x23BB7D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_size(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rect obj = (Rect)o;
            obj.size = ToLua.ToVector2(L, 2);
            ToLua.SetBack(L, 1, obj);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index size on a nil value"); }
    }

}
