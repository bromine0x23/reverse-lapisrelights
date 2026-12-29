// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UILoopScrollViewItemWrap
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;

public class UILoopScrollViewItemWrap
{
    // RVA: 0x172AD58
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UILoopScrollViewItem), typeof(MonoBehaviour), null);
        L.RegFunction("UpdateItem", UpdateItem);
        L.RegFunction("SetSelectState", SetSelectState);
        L.RegFunction("SetPosition", SetPosition);
        L.RegFunction("GetPosition", GetPosition);
        L.RegFunction("SetItemDepth", SetItemDepth);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("onSelectStateChanged", get_onSelectStateChanged,
            set_onSelectStateChanged);
        L.RegVar("OriginalIndex", get_OriginalIndex, set_OriginalIndex);
        L.RegVar("RealIndex", get_RealIndex, set_RealIndex);
        L.RegVar("CenterOffSet", get_CenterOffSet, set_CenterOffSet);
        L.EndClass();
    }

    // RVA: 0x17293DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateItem(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            UILoopScrollViewItem obj =
                (UILoopScrollViewItem)ToLua.CheckObject<UILoopScrollViewItem>(L, 1);
            Vector3 pos = ToLua.ToVector3(L, 2);
            int siblingIndex = (int)LuaDLL.luaL_checknumber(L, 3);
            float scaleValue = (float)LuaDLL.luaL_checknumber(L, 4);
            obj.UpdateItem(pos, siblingIndex, scaleValue);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x172960C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSelectState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UILoopScrollViewItem obj =
                (UILoopScrollViewItem)ToLua.CheckObject<UILoopScrollViewItem>(L, 1);
            bool isCenter = LuaDLL.luaL_checkboolean(L, 2);
            obj.SetSelectState(isCenter);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x17297DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetPosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UILoopScrollViewItem obj =
                (UILoopScrollViewItem)ToLua.CheckObject<UILoopScrollViewItem>(L, 1);
            Vector3 pos = ToLua.ToVector3(L, 2);
            obj.SetPosition(pos);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1729984
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UILoopScrollViewItem obj =
                (UILoopScrollViewItem)ToLua.CheckObject<UILoopScrollViewItem>(L, 1);
            Vector3 ret = obj.GetPosition();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1729B1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetItemDepth(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UILoopScrollViewItem obj =
                (UILoopScrollViewItem)ToLua.CheckObject<UILoopScrollViewItem>(L, 1);
            int siblingIndex = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.SetItemDepth(siblingIndex);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1729CEC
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

    // RVA: 0x1729F30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onSelectStateChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UILoopScrollViewItem)o).onSelectStateChanged);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index onSelectStateChanged on a nil value");
        }
    }

    // RVA: 0x172A0D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OriginalIndex(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((UILoopScrollViewItem)o).OriginalIndex);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index OriginalIndex on a nil value");
        }
    }

    // RVA: 0x172A294
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RealIndex(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((UILoopScrollViewItem)o).RealIndex);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index RealIndex on a nil value");
        }
    }

    // RVA: 0x172A458
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CenterOffSet(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UILoopScrollViewItem)o).CenterOffSet);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index CenterOffSet on a nil value");
        }
    }

    // RVA: 0x172A628
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onSelectStateChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UILoopScrollViewItem)o).onSelectStateChanged =
                (UnityAction<UILoopScrollViewItem, bool>)ToLua.CheckDelegate<
                    UnityAction<UILoopScrollViewItem, bool>>(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index onSelectStateChanged on a nil value");
        }
    }

    // RVA: 0x172A7F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OriginalIndex(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UILoopScrollViewItem)o).OriginalIndex = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index OriginalIndex on a nil value");
        }
    }

    // RVA: 0x172A9C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_RealIndex(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UILoopScrollViewItem)o).RealIndex = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index RealIndex on a nil value");
        }
    }

    // RVA: 0x172AB8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_CenterOffSet(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UILoopScrollViewItem)o).CenterOffSet =
                (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index CenterOffSet on a nil value");
        }
    }

    // RVA: 0x172B184
    public UILoopScrollViewItemWrap()
    {
    }
}
