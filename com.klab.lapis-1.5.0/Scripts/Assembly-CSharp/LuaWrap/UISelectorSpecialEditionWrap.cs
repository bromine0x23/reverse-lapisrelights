using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;

public class UISelectorSpecialEditionWrap
{
    // RVA: 0x1DFDD9C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UISelectorSpecialEdition), typeof(MonoBehaviour), null);
        L.RegFunction("ReGenData", ReGenData);
        L.RegFunction("GetObjectAt", GetObjectAt);
        L.RegFunction("Previous", Previous);
        L.RegFunction("Next", Next);
        L.RegFunction("SetObjects", SetObjects);
        L.RegFunction("ResetObjectPosition", ResetObjectPosition);
        L.RegFunction("AlpahAnimNext", AlpahAnimNext);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("objects", get_objects, set_objects);
        L.RegVar("selectedIdx", get_selectedIdx, set_selectedIdx);
        L.RegVar("strength", get_strength, set_strength);
        L.RegVar("autoSwitchTime", get_autoSwitchTime, set_autoSwitchTime);
        L.RegVar("dragDistance", get_dragDistance, set_dragDistance);
        L.RegVar("forbidDrag", get_forbidDrag, set_forbidDrag);
        L.RegVar("isLerp", get_isLerp, set_isLerp);
        L.RegVar("isScale", get_isScale, set_isScale);
        L.RegVar("isAlphaAnim", get_isAlphaAnim, set_isAlphaAnim);
        L.RegVar("onChanged", get_onChanged, set_onChanged);
        L.RegVar("onMoveFinished", get_onMoveFinished, set_onMoveFinished);
        L.RegVar("DragEnable", get_DragEnable, set_DragEnable);
        L.RegVar("Size", get_Size, null);
        L.RegVar("Center", get_Center, null);
        L.RegVar("Selected", get_Selected, null);
        L.RegVar("IsDragging", get_IsDragging, null);
        L.RegFunction("OnChanged", UISelectorSpecialEdition_OnChanged);
        L.EndClass();
    }

    // RVA: 0x1DF9B88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ReGenData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (UISelectorSpecialEdition)ToLua.CheckObject<UISelectorSpecialEdition>(L, 1);
            obj.ReGenData();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DF9D0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetObjectAt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (UISelectorSpecialEdition)ToLua.CheckObject<UISelectorSpecialEdition>(L, 1);
            ToLua.Push(L, obj.GetObjectAt((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DF9EF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Previous(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (UISelectorSpecialEdition)ToLua.CheckObject<UISelectorSpecialEdition>(L, 1);
            obj.Previous();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DFA078
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Next(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (UISelectorSpecialEdition)ToLua.CheckObject<UISelectorSpecialEdition>(L, 1);
            obj.Next();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DFA1FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetObjects(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (UISelectorSpecialEdition)ToLua.CheckObject<UISelectorSpecialEdition>(L, 1);
            obj.SetObjects(ToLua.CheckObjectArray<UISelectorObject>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DFA3B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetObjectPosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (UISelectorSpecialEdition)ToLua.CheckObject<UISelectorSpecialEdition>(L, 1);
            obj.ResetObjectPosition();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DFA538
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AlpahAnimNext(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (UISelectorSpecialEdition)ToLua.CheckObject<UISelectorSpecialEdition>(L, 1);
            obj.AlpahAnimNext();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DFA6BC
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

    // RVA: 0x1DFA900
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_objects(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UISelectorSpecialEdition)o).objects);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index objects on a nil value"); }
    }

    // RVA: 0x1DFAAA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_selectedIdx(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((UISelectorSpecialEdition)o).selectedIdx);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index selectedIdx on a nil value"); }
    }

    // RVA: 0x1DFAC6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_strength(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UISelectorSpecialEdition)o).strength);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index strength on a nil value"); }
    }

    // RVA: 0x1DFAE3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_autoSwitchTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UISelectorSpecialEdition)o).autoSwitchTime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index autoSwitchTime on a nil value"); }
    }

    // RVA: 0x1DFB00C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_dragDistance(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UISelectorSpecialEdition)o).dragDistance);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index dragDistance on a nil value"); }
    }

    // RVA: 0x1DFB1DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_forbidDrag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UISelectorSpecialEdition)o).forbidDrag);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index forbidDrag on a nil value"); }
    }

    // RVA: 0x1DFB3A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isLerp(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UISelectorSpecialEdition)o).isLerp);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isLerp on a nil value"); }
    }

    // RVA: 0x1DFB56C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isScale(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UISelectorSpecialEdition)o).isScale);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isScale on a nil value"); }
    }

    // RVA: 0x1DFB734
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isAlphaAnim(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UISelectorSpecialEdition)o).isAlphaAnim);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isAlphaAnim on a nil value"); }
    }

    // RVA: 0x1DFB8FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UISelectorSpecialEdition)o).onChanged);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onChanged on a nil value"); }
    }

    // RVA: 0x1DFBA9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onMoveFinished(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UISelectorSpecialEdition)o).onMoveFinished);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onMoveFinished on a nil value"); }
    }

    // RVA: 0x1DFBC3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DragEnable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UISelectorSpecialEdition)o).DragEnable);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DragEnable on a nil value"); }
    }

    // RVA: 0x1DFBE04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Size(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((UISelectorSpecialEdition)o).Size);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Size on a nil value"); }
    }

    // RVA: 0x1DFC000
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Center(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((UISelectorSpecialEdition)o).Center);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Center on a nil value"); }
    }

    // RVA: 0x1DFC1D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Selected(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UISelectorSpecialEdition)o).Selected);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Selected on a nil value"); }
    }

    // RVA: 0x1DFC37C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsDragging(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UISelectorSpecialEdition)o).IsDragging);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsDragging on a nil value"); }
    }

    // RVA: 0x1DFC544
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_objects(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelectorSpecialEdition)o).objects = (List<UISelectorObject>)ToLua.CheckObject(L, 2, typeof(List<UISelectorObject>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index objects on a nil value"); }
    }

    // RVA: 0x1DFC768
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_selectedIdx(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelectorSpecialEdition)o).selectedIdx = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index selectedIdx on a nil value"); }
    }

    // RVA: 0x1DFC934
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_strength(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelectorSpecialEdition)o).strength = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index strength on a nil value"); }
    }

    // RVA: 0x1DFCB00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_autoSwitchTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelectorSpecialEdition)o).autoSwitchTime = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index autoSwitchTime on a nil value"); }
    }

    // RVA: 0x1DFCCCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_dragDistance(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelectorSpecialEdition)o).dragDistance = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index dragDistance on a nil value"); }
    }

    // RVA: 0x1DFCE98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_forbidDrag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelectorSpecialEdition)o).forbidDrag = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index forbidDrag on a nil value"); }
    }

    // RVA: 0x1DFD064
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isLerp(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelectorSpecialEdition)o).isLerp = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isLerp on a nil value"); }
    }

    // RVA: 0x1DFD230
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isScale(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelectorSpecialEdition)o).isScale = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isScale on a nil value"); }
    }

    // RVA: 0x1DFD3FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isAlphaAnim(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelectorSpecialEdition)o).isAlphaAnim = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isAlphaAnim on a nil value"); }
    }

    // RVA: 0x1DFD5C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelectorSpecialEdition)o).onChanged = (UISelectorSpecialEdition.OnChanged)ToLua.CheckDelegate<UISelectorSpecialEdition.OnChanged>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onChanged on a nil value"); }
    }

    // RVA: 0x1DFD794
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onMoveFinished(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelectorSpecialEdition)o).onMoveFinished = (Action)ToLua.CheckDelegate<Action>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onMoveFinished on a nil value"); }
    }

    // RVA: 0x1DFD960
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_DragEnable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UISelectorSpecialEdition)o).DragEnable = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DragEnable on a nil value"); }
    }

    // RVA: 0x1DFDB34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UISelectorSpecialEdition_OnChanged(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            Delegate result = count == 1 ? DelegateTraits<UISelectorSpecialEdition.OnChanged>.Create(func)
                : DelegateTraits<UISelectorSpecialEdition.OnChanged>.Create(func, ToLua.CheckLuaTable(L, 2));
            ToLua.Push(L, result);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1DFE6D8
    public UISelectorSpecialEditionWrap() { }
}
