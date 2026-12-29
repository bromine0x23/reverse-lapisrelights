// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1D08AE8
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class UnityEngine_UI_GridLayoutGroupWrap
{
    // RVA: 0x1D0862C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(GridLayoutGroup), typeof(LayoutGroup), null);
        L.RegFunction("CalculateLayoutInputHorizontal", CalculateLayoutInputHorizontal);
        L.RegFunction("CalculateLayoutInputVertical", CalculateLayoutInputVertical);
        L.RegFunction("SetLayoutHorizontal", SetLayoutHorizontal);
        L.RegFunction("SetLayoutVertical", SetLayoutVertical);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("startCorner", get_startCorner, set_startCorner);
        L.RegVar("startAxis", get_startAxis, set_startAxis);
        L.RegVar("cellSize", get_cellSize, set_cellSize);
        L.RegVar("spacing", get_spacing, set_spacing);
        L.RegVar("constraint", get_constraint, set_constraint);
        L.RegVar("constraintCount", get_constraintCount, set_constraintCount);
        L.EndClass();
    }

    // RVA: 0x1D06738
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateLayoutInputHorizontal(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GridLayoutGroup obj = (GridLayoutGroup)ToLua.CheckObject<GridLayoutGroup>(L, 1);
            obj.CalculateLayoutInputHorizontal();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D068F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateLayoutInputVertical(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GridLayoutGroup obj = (GridLayoutGroup)ToLua.CheckObject<GridLayoutGroup>(L, 1);
            obj.CalculateLayoutInputVertical();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D06AA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLayoutHorizontal(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GridLayoutGroup obj = (GridLayoutGroup)ToLua.CheckObject<GridLayoutGroup>(L, 1);
            obj.SetLayoutHorizontal();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D06C60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLayoutVertical(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GridLayoutGroup obj = (GridLayoutGroup)ToLua.CheckObject<GridLayoutGroup>(L, 1);
            obj.SetLayoutVertical();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D06E18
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

    // RVA: 0x1D0705C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_startCorner(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            GridLayoutGroup.Corner ret = ((GridLayoutGroup)o).startCorner;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index startCorner on a nil value"); }
    }

    // RVA: 0x1D07218
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_startAxis(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            GridLayoutGroup.Axis ret = ((GridLayoutGroup)o).startAxis;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index startAxis on a nil value"); }
    }

    // RVA: 0x1D073D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cellSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((GridLayoutGroup)o).cellSize;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index cellSize on a nil value"); }
    }

    // RVA: 0x1D07574
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_spacing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((GridLayoutGroup)o).spacing;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index spacing on a nil value"); }
    }

    // RVA: 0x1D07714
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_constraint(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            GridLayoutGroup.Constraint ret = ((GridLayoutGroup)o).constraint;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index constraint on a nil value"); }
    }

    // RVA: 0x1D078D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_constraintCount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((GridLayoutGroup)o).constraintCount;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index constraintCount on a nil value"); }
    }

    // RVA: 0x1D07A94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_startCorner(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((GridLayoutGroup)o).startCorner = (GridLayoutGroup.Corner)ToLua.CheckObject(L, 2, typeof(GridLayoutGroup.Corner));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index startCorner on a nil value"); }
    }

    // RVA: 0x1D07CB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_startAxis(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((GridLayoutGroup)o).startAxis = (GridLayoutGroup.Axis)ToLua.CheckObject(L, 2, typeof(GridLayoutGroup.Axis));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index startAxis on a nil value"); }
    }

    // RVA: 0x1D07EDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_cellSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((GridLayoutGroup)o).cellSize = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index cellSize on a nil value"); }
    }

    // RVA: 0x1D08088
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_spacing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((GridLayoutGroup)o).spacing = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index spacing on a nil value"); }
    }

    // RVA: 0x1D08234
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_constraint(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((GridLayoutGroup)o).constraint = (GridLayoutGroup.Constraint)ToLua.CheckObject(L, 2, typeof(GridLayoutGroup.Constraint));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index constraint on a nil value"); }
    }

    // RVA: 0x1D08458
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_constraintCount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((GridLayoutGroup)o).constraintCount = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index constraintCount on a nil value"); }
    }

}
