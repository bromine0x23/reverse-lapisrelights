// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x180AC08
using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;

public class HermiteSplineWrap
{
    // RVA: 0x180AC08
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(HermiteSpline), typeof(MonoBehaviour), null);
        L.RegFunction("Interpolate", Interpolate);
        L.RegFunction("InsertControlPoint", InsertControlPoint);
        L.RegFunction("RemoveControlPoint", RemoveControlPoint);
        L.RegFunction("SetControlPoint", SetControlPoint);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("closed", get_closed, set_closed);
        L.RegVar("points", get_points, set_points);
        L.EndClass();
    }

    // RVA: 0x1809A30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Interpolate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            HermiteSpline obj = (HermiteSpline)ToLua.CheckObject<HermiteSpline>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            Vector3 ret = obj.Interpolate(arg0);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1809C14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InsertControlPoint(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            HermiteSpline obj = (HermiteSpline)ToLua.CheckObject<HermiteSpline>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 3);
            obj.InsertControlPoint(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1809E54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveControlPoint(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            HermiteSpline obj = (HermiteSpline)ToLua.CheckObject<HermiteSpline>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.RemoveControlPoint(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x180A024
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetControlPoint(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            HermiteSpline obj = (HermiteSpline)ToLua.CheckObject<HermiteSpline>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 3);
            obj.SetControlPoint(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x180A264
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

    // RVA: 0x180A4A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_closed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((HermiteSpline)o).closed;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index closed on a nil value"); }
    }

    // RVA: 0x180A670
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_points(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            List<Transform> ret = ((HermiteSpline)o).points;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index points on a nil value"); }
    }

    // RVA: 0x180A818
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_closed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HermiteSpline)o).closed = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index closed on a nil value"); }
    }

    // RVA: 0x180A9E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_points(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HermiteSpline)o).points = (List<Transform>)ToLua.CheckObject(L, 2, typeof(List<Transform>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index points on a nil value"); }
    }

    // RVA: 0x180AF24
    public HermiteSplineWrap()
    {
    }
}
