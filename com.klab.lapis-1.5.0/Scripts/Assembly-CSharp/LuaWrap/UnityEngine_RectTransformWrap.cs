// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x23B6C0C
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_RectTransformWrap
{
    // RVA: 0x23B6514
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(RectTransform), typeof(Transform), null);
        L.RegFunction("ForceUpdateRectTransforms", ForceUpdateRectTransforms);
        L.RegFunction("GetLocalCorners", GetLocalCorners);
        L.RegFunction("GetWorldCorners", GetWorldCorners);
        L.RegFunction("SetInsetAndSizeFromParentEdge", SetInsetAndSizeFromParentEdge);
        L.RegFunction("SetSizeWithCurrentAnchors", SetSizeWithCurrentAnchors);
        L.RegFunction("New", _CreateUnityEngine_RectTransform);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("rect", get_rect, null);
        L.RegVar("anchorMin", get_anchorMin, set_anchorMin);
        L.RegVar("anchorMax", get_anchorMax, set_anchorMax);
        L.RegVar("anchoredPosition", get_anchoredPosition, set_anchoredPosition);
        L.RegVar("sizeDelta", get_sizeDelta, set_sizeDelta);
        L.RegVar("pivot", get_pivot, set_pivot);
        L.RegVar("anchoredPosition3D", get_anchoredPosition3D, set_anchoredPosition3D);
        L.RegVar("offsetMin", get_offsetMin, set_offsetMin);
        L.RegVar("offsetMax", get_offsetMax, set_offsetMax);
        L.RegVar("reapplyDrivenProperties", get_reapplyDrivenProperties, set_reapplyDrivenProperties);
        L.RegFunction("ReapplyDrivenProperties", UnityEngine_RectTransform_ReapplyDrivenProperties);
        L.EndClass();
    }

    // RVA: 0x23B33D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_RectTransform(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.RectTransform.New");
            ToLua.PushSealed(L, new RectTransform());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B3594
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ForceUpdateRectTransforms(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RectTransform obj = (RectTransform)ToLua.CheckObject(L, 1, typeof(RectTransform));
            obj.ForceUpdateRectTransforms();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B373C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetLocalCorners(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                RectTransform obj = (RectTransform)ToLua.CheckObject(L, 1, typeof(RectTransform));
                Vector3[] arg0 = ToLua.CheckStructArray<Vector3>(L, 2);
                obj.GetLocalCorners(arg0);
                return 0;
            }
            else if (LuaDLL.lua_gettop(L) == 1)
            {
                RectTransform obj = (RectTransform)ToLua.CheckObject(L, 1, typeof(RectTransform));
                Vector3[] arg0 = new Vector3[4];
                obj.GetLocalCorners(arg0);
                ToLua.Push(L, arg0);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.RectTransform.GetLocalCorners");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B3A74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetWorldCorners(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                RectTransform obj = (RectTransform)ToLua.CheckObject(L, 1, typeof(RectTransform));
                Vector3[] arg0 = ToLua.CheckStructArray<Vector3>(L, 2);
                obj.GetWorldCorners(arg0);
                return 0;
            }
            else if (LuaDLL.lua_gettop(L) == 1)
            {
                RectTransform obj = (RectTransform)ToLua.CheckObject(L, 1, typeof(RectTransform));
                Vector3[] arg0 = new Vector3[4];
                obj.GetWorldCorners(arg0);
                ToLua.Push(L, arg0);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.RectTransform.GetWorldCorners");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B3DAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetInsetAndSizeFromParentEdge(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            RectTransform obj = (RectTransform)ToLua.CheckObject(L, 1, typeof(RectTransform));
            RectTransform.Edge arg0 = (RectTransform.Edge)ToLua.CheckObject(L, 2, typeof(RectTransform.Edge));
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 4);
            obj.SetInsetAndSizeFromParentEdge(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B4038
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSizeWithCurrentAnchors(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            RectTransform obj = (RectTransform)ToLua.CheckObject(L, 1, typeof(RectTransform));
            RectTransform.Axis arg0 = (RectTransform.Axis)ToLua.CheckObject(L, 2, typeof(RectTransform.Axis));
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
            obj.SetSizeWithCurrentAnchors(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B4298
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

    // RVA: 0x23B44DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rect ret = ((RectTransform)o).rect;
            ToLua.PushValue(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index rect on a nil value"); }
    }

    // RVA: 0x23B4674
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_anchorMin(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((RectTransform)o).anchorMin;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index anchorMin on a nil value"); }
    }

    // RVA: 0x23B53D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_anchorMin(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((RectTransform)o).anchorMin = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index anchorMin on a nil value"); }
    }

    // RVA: 0x23B4804
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_anchorMax(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((RectTransform)o).anchorMax;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index anchorMax on a nil value"); }
    }

    // RVA: 0x23B5560
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_anchorMax(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((RectTransform)o).anchorMax = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index anchorMax on a nil value"); }
    }

    // RVA: 0x23B4994
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_anchoredPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((RectTransform)o).anchoredPosition;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index anchoredPosition on a nil value"); }
    }

    // RVA: 0x23B56F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_anchoredPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((RectTransform)o).anchoredPosition = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index anchoredPosition on a nil value"); }
    }

    // RVA: 0x23B4B24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sizeDelta(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((RectTransform)o).sizeDelta;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sizeDelta on a nil value"); }
    }

    // RVA: 0x23B5880
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sizeDelta(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((RectTransform)o).sizeDelta = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sizeDelta on a nil value"); }
    }

    // RVA: 0x23B4CB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pivot(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((RectTransform)o).pivot;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pivot on a nil value"); }
    }

    // RVA: 0x23B5A10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_pivot(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((RectTransform)o).pivot = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pivot on a nil value"); }
    }

    // RVA: 0x23B4FD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_offsetMin(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((RectTransform)o).offsetMin;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index offsetMin on a nil value"); }
    }

    // RVA: 0x23B5D30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_offsetMin(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((RectTransform)o).offsetMin = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index offsetMin on a nil value"); }
    }

    // RVA: 0x23B5164
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_offsetMax(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((RectTransform)o).offsetMax;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index offsetMax on a nil value"); }
    }

    // RVA: 0x23B5EC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_offsetMax(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((RectTransform)o).offsetMax = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index offsetMax on a nil value"); }
    }

    // RVA: 0x23B4E44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_anchoredPosition3D(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector3 ret = ((RectTransform)o).anchoredPosition3D;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index anchoredPosition3D on a nil value"); }
    }

    // RVA: 0x23B5BA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_anchoredPosition3D(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((RectTransform)o).anchoredPosition3D = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index anchoredPosition3D on a nil value"); }
    }

    // RVA: 0x23B52F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_reapplyDrivenProperties(IntPtr L)
    {
        try
        {
            ToLua.Push(L, new EventObject(typeof(RectTransform.ReapplyDrivenProperties)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B6050
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_reapplyDrivenProperties(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_isuserdata(L, 2) != 0)
            {
                EventObject ev = ToLua.ToObject(L, 2) as EventObject;
                if (ev != null)
                {
                    if (ev.op == EventOp.Add)
                        RectTransform.reapplyDrivenProperties += (RectTransform.ReapplyDrivenProperties)ev.func;
                    else if (ev.op == EventOp.Sub)
                        RectTransform.reapplyDrivenProperties -= (RectTransform.ReapplyDrivenProperties)ev.func;
                    return 0;
                }
            }
            return LuaDLL.luaL_throw(L, "The event 'UnityEngine.RectTransform.reapplyDrivenProperties' can only appear on the left hand side of += or -= when used outside of the type 'UnityEngine.RectTransform'");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23B62AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_RectTransform_ReapplyDrivenProperties(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                RectTransform.ReapplyDrivenProperties arg0 = (RectTransform.ReapplyDrivenProperties)DelegateTraits<RectTransform.ReapplyDrivenProperties>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                RectTransform.ReapplyDrivenProperties arg0 = (RectTransform.ReapplyDrivenProperties)DelegateTraits<RectTransform.ReapplyDrivenProperties>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
