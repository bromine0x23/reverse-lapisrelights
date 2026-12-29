using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;

public class UISelectorWrap
{
    // RVA: 0x1E028BC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UISelector), typeof(MonoBehaviour), null);
        L.RegFunction("GetObjectAt", GetObjectAt);
        L.RegFunction("ReGenData", ReGenData);
        L.RegFunction("Previous", Previous);
        L.RegFunction("Next", Next);
        L.RegFunction("PreviousIgnoreDragEnable", PreviousIgnoreDragEnable);
        L.RegFunction("NextIgnoreDragEnable", NextIgnoreDragEnable);
        L.RegFunction("SetObjects", SetObjects);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("objects", get_objects, set_objects);
        L.RegVar("selectedIdx", get_selectedIdx, set_selectedIdx);
        L.RegVar("timeInterval", get_timeInterval, set_timeInterval);
        L.RegVar("strength", get_strength, set_strength);
        L.RegVar("transitionTime", get_transitionTime, set_transitionTime);
        L.RegVar("selectedScale", get_selectedScale, set_selectedScale);
        L.RegVar("selectedAlpha", get_selectedAlpha, set_selectedAlpha);
        L.RegVar("dragEnable", get_dragEnable, set_dragEnable);
        L.RegVar("isLerp", get_isLerp, set_isLerp);
        L.RegVar("isScale", get_isScale, set_isScale);
        L.RegVar("onChanged", get_onChanged, set_onChanged);
        L.RegVar("onMoveFinished", get_onMoveFinished, set_onMoveFinished);
        L.RegVar("Size", get_Size, null);
        L.RegVar("Center", get_Center, null);
        L.RegVar("Selected", get_Selected, null);
        L.RegVar("IsDragging", get_IsDragging, null);
        L.RegFunction("OnChanged", UISelector_OnChanged);
        L.EndClass();
    }

    // RVA: 0x1DFE6E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetObjectAt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (UISelector)ToLua.CheckObject<UISelector>(L, 1);
            ToLua.Push(L, obj.GetObjectAt((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DFE8C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ReGenData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (UISelector)ToLua.CheckObject<UISelector>(L, 1);
            obj.ReGenData();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DFEA4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Previous(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (UISelector)ToLua.CheckObject<UISelector>(L, 1);
            obj.Previous();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DFEBD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Next(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (UISelector)ToLua.CheckObject<UISelector>(L, 1);
            obj.Next();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DFED64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PreviousIgnoreDragEnable(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (UISelector)ToLua.CheckObject<UISelector>(L, 1);
            obj.PreviousIgnoreDragEnable();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DFEEE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int NextIgnoreDragEnable(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (UISelector)ToLua.CheckObject<UISelector>(L, 1);
            obj.NextIgnoreDragEnable();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DFF06C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetObjects(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (UISelector)ToLua.CheckObject<UISelector>(L, 1);
            obj.SetObjects(ToLua.CheckObjectArray<UISelectorObject>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DFF224
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var a = (UnityEngine.Object)ToLua.ToObject(L, 1);
            var b = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, a == b);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DFF468
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_objects(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UISelector)o).objects);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index objects on a nil value"); }
    }

    // RVA: 0x1DFF610
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_selectedIdx(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((UISelector)o).selectedIdx);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index selectedIdx on a nil value"); }
    }

    // RVA: 0x1DFF7D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_timeInterval(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UISelector)o).timeInterval);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index timeInterval on a nil value"); }
    }

    // RVA: 0x1DFF9A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_strength(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UISelector)o).strength);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index strength on a nil value"); }
    }

    // RVA: 0x1DFFB74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_transitionTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UISelector)o).transitionTime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index transitionTime on a nil value"); }
    }

    // RVA: 0x1DFFD44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_selectedScale(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UISelector)o).selectedScale);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index selectedScale on a nil value"); }
    }

    // RVA: 0x1DFFEE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_selectedAlpha(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UISelector)o).selectedAlpha);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index selectedAlpha on a nil value"); }
    }

    // RVA: 0x1E000B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_dragEnable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UISelector)o).dragEnable);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index dragEnable on a nil value"); }
    }

    // RVA: 0x1E00280
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isLerp(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UISelector)o).isLerp);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isLerp on a nil value"); }
    }

    // RVA: 0x1E00448
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isScale(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UISelector)o).isScale);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isScale on a nil value"); }
    }

    // RVA: 0x1E00610
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UISelector)o).onChanged);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onChanged on a nil value"); }
    }

    // RVA: 0x1E007B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onMoveFinished(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UISelector)o).onMoveFinished);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onMoveFinished on a nil value"); }
    }

    // RVA: 0x1E00950
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Size(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((UISelector)o).Size);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Size on a nil value"); }
    }

    // RVA: 0x1E00B4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Center(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((UISelector)o).Center);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Center on a nil value"); }
    }

    // RVA: 0x1E00D1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Selected(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UISelector)o).Selected);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Selected on a nil value"); }
    }

    // RVA: 0x1E00EC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsDragging(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UISelector)o).IsDragging);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsDragging on a nil value"); }
    }

    // RVA: 0x1E01090
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_objects(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelector)o).objects = (List<UISelectorObject>)ToLua.CheckObject(L, 2, typeof(List<UISelectorObject>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index objects on a nil value"); }
    }

    // RVA: 0x1E012B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_selectedIdx(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelector)o).selectedIdx = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index selectedIdx on a nil value"); }
    }

    // RVA: 0x1E01480
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_timeInterval(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelector)o).timeInterval = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index timeInterval on a nil value"); }
    }

    // RVA: 0x1E0164C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_strength(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelector)o).strength = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index strength on a nil value"); }
    }

    // RVA: 0x1E01818
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_transitionTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelector)o).transitionTime = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index transitionTime on a nil value"); }
    }

    // RVA: 0x1E019E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_selectedScale(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelector)o).selectedScale = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index selectedScale on a nil value"); }
    }

    // RVA: 0x1E01B8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_selectedAlpha(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelector)o).selectedAlpha = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index selectedAlpha on a nil value"); }
    }

    // RVA: 0x1E01D58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_dragEnable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelector)o).dragEnable = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index dragEnable on a nil value"); }
    }

    // RVA: 0x1E01F24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isLerp(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelector)o).isLerp = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isLerp on a nil value"); }
    }

    // RVA: 0x1E020F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isScale(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelector)o).isScale = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isScale on a nil value"); }
    }

    // RVA: 0x1E022BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelector)o).onChanged = (UISelector.OnChanged)ToLua.CheckDelegate<UISelector.OnChanged>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onChanged on a nil value"); }
    }

    // RVA: 0x1E02488
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onMoveFinished(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelector)o).onMoveFinished = (Action)ToLua.CheckDelegate<Action>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onMoveFinished on a nil value"); }
    }

    // RVA: 0x1E02654
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UISelector_OnChanged(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UISelector.OnChanged>.Create(func)
                : DelegateTraits<UISelector.OnChanged>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E031F8
    public UISelectorWrap() { }
}
