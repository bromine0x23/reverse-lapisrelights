// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1B28C24
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIScrollTestWrap
{
    // RVA: 0x1B277F4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIScrollTest), typeof(UnityEngine.EventSystems.UIBehaviour), null);
        L.RegFunction("IsActive", IsActive);
        L.RegFunction("StopMovement", StopMovement);
        L.RegFunction("OnScroll", OnScroll);
        L.RegFunction("OnInitializePotentialDrag", OnInitializePotentialDrag);
        L.RegFunction("OnBeginDrag", OnBeginDrag);
        L.RegFunction("OnEndDrag", OnEndDrag);
        L.RegFunction("OnDrag", OnDrag);
        L.RegFunction("SetLayoutHorizontal", SetLayoutHorizontal);
        L.RegFunction("SetLayoutVertical", SetLayoutVertical);
        L.RegFunction("BackTop", BackTop);
        L.RegFunction("ScrollTo", ScrollTo);
        L.RegFunction("ResetList", ResetList);
        L.RegFunction("RefreshList", RefreshList);
        L.RegFunction("GetSelectIdx", GetSelectIdx);
        L.RegFunction("SetItemsState", SetItemsState);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("isMoving", get_isMoving, set_isMoving);
        L.RegVar("m_CurLine", get_m_CurLine, set_m_CurLine);
        L.RegVar("onChanged", get_onChanged, set_onChanged);
        L.RegVar("viewport", get_viewport, set_viewport);
        L.RegVar("content", get_content, set_content);
        L.RegVar("prefab", get_prefab, set_prefab);
        L.RegVar("numItems", get_numItems, set_numItems);
        L.RegVar("motionType", get_motionType, set_motionType);
        L.RegVar("movementType", get_movementType, set_movementType);
        L.RegVar("dateType", get_dateType, set_dateType);
        L.RegVar("elasticity", get_elasticity, set_elasticity);
        L.RegVar("inertia", get_inertia, set_inertia);
        L.RegVar("decelerationRate", get_decelerationRate, set_decelerationRate);
        L.RegVar("scrollSensitivity", get_scrollSensitivity, set_scrollSensitivity);
        L.RegVar("margin", get_margin, set_margin);
        L.RegVar("fixedCount", get_fixedCount, set_fixedCount);
        L.RegVar("itemSize", get_itemSize, set_itemSize);
        L.RegVar("space", get_space, set_space);
        L.RegVar("loop", get_loop, set_loop);
        L.RegVar("autoAttach", get_autoAttach, set_autoAttach);
        L.RegVar("attachSnap", get_attachSnap, set_attachSnap);
        L.RegVar("scaleCurve", get_scaleCurve, set_scaleCurve);
        L.RegVar("scaleAnimation", get_scaleAnimation, set_scaleAnimation);
        L.RegVar("horizontalScrollbar", get_horizontalScrollbar, set_horizontalScrollbar);
        L.RegVar("verticalScrollbar", get_verticalScrollbar, set_verticalScrollbar);
        L.RegVar("horizontalScrollbarVisibility", get_horizontalScrollbarVisibility, set_horizontalScrollbarVisibility);
        L.RegVar("verticalScrollbarVisibility", get_verticalScrollbarVisibility, set_verticalScrollbarVisibility);
        L.RegVar("horizontalScrollbarSpacing", get_horizontalScrollbarSpacing, set_horizontalScrollbarSpacing);
        L.RegVar("verticalScrollbarSpacing", get_verticalScrollbarSpacing, set_verticalScrollbarSpacing);
        L.RegVar("onValueChanged", get_onValueChanged, set_onValueChanged);
        L.RegVar("onItemRender", get_onItemRender, set_onItemRender);
        L.RegVar("onScrollChange", get_onScrollChange, set_onScrollChange);
        L.RegVar("velocity", get_velocity, set_velocity);
        L.RegVar("autoScrollState", get_autoScrollState, null);
        L.RegVar("normalizedPosition", get_normalizedPosition, set_normalizedPosition);
        L.RegVar("horizontalNormalizedPosition", get_horizontalNormalizedPosition, set_horizontalNormalizedPosition);
        L.RegVar("verticalNormalizedPosition", get_verticalNormalizedPosition, set_verticalNormalizedPosition);
        L.RegFunction("OnChanged", UIScrollTest_OnChanged);
        L.EndClass();
    }

    // RVA: 0x1B1D4CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsActive(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollTest obj = (UIScrollTest)ToLua.CheckObject<UIScrollTest>(L, 1);
            LuaDLL.lua_pushboolean(L, obj.IsActive());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B1D6BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StopMovement(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollTest obj = (UIScrollTest)ToLua.CheckObject<UIScrollTest>(L, 1);
            obj.StopMovement();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B1E230
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLayoutHorizontal(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollTest obj = (UIScrollTest)ToLua.CheckObject<UIScrollTest>(L, 1);
            obj.SetLayoutHorizontal();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B1E3E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLayoutVertical(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollTest obj = (UIScrollTest)ToLua.CheckObject<UIScrollTest>(L, 1);
            obj.SetLayoutVertical();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B1E5A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BackTop(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollTest obj = (UIScrollTest)ToLua.CheckObject<UIScrollTest>(L, 1);
            obj.BackTop();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B1E924
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetList(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollTest obj = (UIScrollTest)ToLua.CheckObject<UIScrollTest>(L, 1);
            obj.ResetList();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B1EAAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RefreshList(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollTest obj = (UIScrollTest)ToLua.CheckObject<UIScrollTest>(L, 1);
            obj.RefreshList();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B1D844
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnScroll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollTest obj = (UIScrollTest)ToLua.CheckObject<UIScrollTest>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnScroll(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B1DA40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnInitializePotentialDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollTest obj = (UIScrollTest)ToLua.CheckObject<UIScrollTest>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnInitializePotentialDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B1DC3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnBeginDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollTest obj = (UIScrollTest)ToLua.CheckObject<UIScrollTest>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnBeginDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B1DE38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnEndDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollTest obj = (UIScrollTest)ToLua.CheckObject<UIScrollTest>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnEndDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B1E034
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollTest obj = (UIScrollTest)ToLua.CheckObject<UIScrollTest>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B1E728
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ScrollTo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            UIScrollTest obj = (UIScrollTest)ToLua.CheckObject<UIScrollTest>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
            obj.ScrollTo(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B1EC34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetSelectIdx(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollTest obj = (UIScrollTest)ToLua.CheckObject<UIScrollTest>(L, 1);
            int arg0 = obj.GetSelectIdx();
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B1EDF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetItemsState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollTest obj = (UIScrollTest)ToLua.CheckObject<UIScrollTest>(L, 1);
            bool arg0 = LuaDLL.luaL_checkboolean(L, 2);
            obj.SetItemsState(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B1EFCC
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

    // RVA: 0x1B2758C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UIScrollTest_OnChanged(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                UIScrollTest.OnChanged arg0 = (UIScrollTest.OnChanged)DelegateTraits<UIScrollTest.OnChanged>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                UIScrollTest.OnChanged arg0 = (UIScrollTest.OnChanged)DelegateTraits<UIScrollTest.OnChanged>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B1F210
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isMoving(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UIScrollTest)o).isMoving);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isMoving on a nil value"); }
    }

    // RVA: 0x1B231A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isMoving(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).isMoving = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isMoving on a nil value"); }
    }

    // RVA: 0x1B1F3D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_CurLine(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((UIScrollTest)o).m_CurLine);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_CurLine on a nil value"); }
    }

    // RVA: 0x1B2336C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_CurLine(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).m_CurLine = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_CurLine on a nil value"); }
    }

    // RVA: 0x1B1F59C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollTest)o).onChanged);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onChanged on a nil value"); }
    }

    // RVA: 0x1B23538
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).onChanged = (UIScrollTest.OnChanged)ToLua.CheckDelegate<UIScrollTest.OnChanged>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onChanged on a nil value"); }
    }

    // RVA: 0x1B1F73C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_viewport(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UIScrollTest)o).viewport);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index viewport on a nil value"); }
    }

    // RVA: 0x1B23704
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_viewport(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).viewport = (RectTransform)ToLua.CheckObject(L, 2, typeof(RectTransform));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index viewport on a nil value"); }
    }

    // RVA: 0x1B1F8E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_content(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UIScrollTest)o).content);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index content on a nil value"); }
    }

    // RVA: 0x1B23920
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_content(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).content = (RectTransform)ToLua.CheckObject(L, 2, typeof(RectTransform));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index content on a nil value"); }
    }

    // RVA: 0x1B1FA8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_prefab(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UIScrollTest)o).prefab);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index prefab on a nil value"); }
    }

    // RVA: 0x1B23B28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_prefab(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).prefab = (RectTransform)ToLua.CheckObject(L, 2, typeof(RectTransform));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index prefab on a nil value"); }
    }

    // RVA: 0x1B1FC34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_numItems(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIScrollTest)o).numItems);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index numItems on a nil value"); }
    }

    // RVA: 0x1B23D44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_numItems(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).numItems = (uint)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index numItems on a nil value"); }
    }

    // RVA: 0x1B1FDF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_motionType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollTest)o).motionType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index motionType on a nil value"); }
    }

    // RVA: 0x1B23F28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_motionType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).motionType = (UIScrollTest.MotionType)ToLua.CheckObject(L, 2, typeof(UIScrollTest.MotionType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index motionType on a nil value"); }
    }

    // RVA: 0x1B1FFB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_movementType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollTest)o).movementType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index movementType on a nil value"); }
    }

    // RVA: 0x1B24144
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_movementType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).movementType = (UIScrollTest.MovementType)ToLua.CheckObject(L, 2, typeof(UIScrollTest.MovementType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index movementType on a nil value"); }
    }

    // RVA: 0x1B20170
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_dateType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollTest)o).dateType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index dateType on a nil value"); }
    }

    // RVA: 0x1B24360
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_dateType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).dateType = (UIScrollTest.DateType)ToLua.CheckObject(L, 2, typeof(UIScrollTest.DateType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index dateType on a nil value"); }
    }

    // RVA: 0x1B2032C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_elasticity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIScrollTest)o).elasticity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index elasticity on a nil value"); }
    }

    // RVA: 0x1B2457C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_elasticity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).elasticity = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index elasticity on a nil value"); }
    }

    // RVA: 0x1B204FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_inertia(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UIScrollTest)o).inertia);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index inertia on a nil value"); }
    }

    // RVA: 0x1B24748
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_inertia(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).inertia = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index inertia on a nil value"); }
    }

    // RVA: 0x1B206C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_decelerationRate(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIScrollTest)o).decelerationRate);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index decelerationRate on a nil value"); }
    }

    // RVA: 0x1B24914
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_decelerationRate(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).decelerationRate = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index decelerationRate on a nil value"); }
    }

    // RVA: 0x1B20894
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_scrollSensitivity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIScrollTest)o).scrollSensitivity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scrollSensitivity on a nil value"); }
    }

    // RVA: 0x1B24AE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_scrollSensitivity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).scrollSensitivity = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scrollSensitivity on a nil value"); }
    }

    // RVA: 0x1B20A64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_margin(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((UIScrollTest)o).margin);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index margin on a nil value"); }
    }

    // RVA: 0x1B24CAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_margin(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).margin = (UnityEngine.RectOffset)ToLua.CheckObject<UnityEngine.RectOffset>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index margin on a nil value"); }
    }

    // RVA: 0x1B20C14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fixedCount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIScrollTest)o).fixedCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fixedCount on a nil value"); }
    }

    // RVA: 0x1B24E94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fixedCount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).fixedCount = (uint)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fixedCount on a nil value"); }
    }

    // RVA: 0x1B20DD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_itemSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollTest)o).itemSize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index itemSize on a nil value"); }
    }

    // RVA: 0x1B2506C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_itemSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).itemSize = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index itemSize on a nil value"); }
    }

    // RVA: 0x1B20F78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_space(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollTest)o).space);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index space on a nil value"); }
    }

    // RVA: 0x1B25210
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_space(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).space = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index space on a nil value"); }
    }

    // RVA: 0x1B21118
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_loop(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UIScrollTest)o).loop);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index loop on a nil value"); }
    }

    // RVA: 0x1B253B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_loop(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).loop = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index loop on a nil value"); }
    }

    // RVA: 0x1B212E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_autoAttach(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UIScrollTest)o).autoAttach);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index autoAttach on a nil value"); }
    }

    // RVA: 0x1B25588
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_autoAttach(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).autoAttach = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index autoAttach on a nil value"); }
    }

    // RVA: 0x1B214A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_attachSnap(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((UIScrollTest)o).attachSnap);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index attachSnap on a nil value"); }
    }

    // RVA: 0x1B25754
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_attachSnap(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).attachSnap = StackTraits<UIScrollTest.AttachSnap>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index attachSnap on a nil value"); }
    }

    // RVA: 0x1B21650
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_scaleCurve(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UIScrollTest)o).scaleCurve);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scaleCurve on a nil value"); }
    }

    // RVA: 0x1B2593C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_scaleCurve(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).scaleCurve = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scaleCurve on a nil value"); }
    }

    // RVA: 0x1B21818
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_scaleAnimation(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((UIScrollTest)o).scaleAnimation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scaleAnimation on a nil value"); }
    }

    // RVA: 0x1B25B08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_scaleAnimation(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).scaleAnimation = (UnityEngine.AnimationCurve)ToLua.CheckObject<UnityEngine.AnimationCurve>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scaleAnimation on a nil value"); }
    }

    // RVA: 0x1B219B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_horizontalScrollbar(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollTest)o).horizontalScrollbar);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontalScrollbar on a nil value"); }
    }

    // RVA: 0x1B25CF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_horizontalScrollbar(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).horizontalScrollbar = (UnityEngine.UI.Scrollbar)ToLua.CheckObject<UnityEngine.UI.Scrollbar>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontalScrollbar on a nil value"); }
    }

    // RVA: 0x1B21B58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_verticalScrollbar(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollTest)o).verticalScrollbar);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index verticalScrollbar on a nil value"); }
    }

    // RVA: 0x1B25EEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_verticalScrollbar(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).verticalScrollbar = (UnityEngine.UI.Scrollbar)ToLua.CheckObject<UnityEngine.UI.Scrollbar>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index verticalScrollbar on a nil value"); }
    }

    // RVA: 0x1B21CF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_horizontalScrollbarVisibility(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollTest)o).horizontalScrollbarVisibility);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontalScrollbarVisibility on a nil value"); }
    }

    // RVA: 0x1B260E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_horizontalScrollbarVisibility(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).horizontalScrollbarVisibility = (UIScrollTest.ScrollbarVisibility)ToLua.CheckObject(L, 2, typeof(UIScrollTest.ScrollbarVisibility));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontalScrollbarVisibility on a nil value"); }
    }

    // RVA: 0x1B21EB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_verticalScrollbarVisibility(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollTest)o).verticalScrollbarVisibility);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index verticalScrollbarVisibility on a nil value"); }
    }

    // RVA: 0x1B2630C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_verticalScrollbarVisibility(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).verticalScrollbarVisibility = (UIScrollTest.ScrollbarVisibility)ToLua.CheckObject(L, 2, typeof(UIScrollTest.ScrollbarVisibility));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index verticalScrollbarVisibility on a nil value"); }
    }

    // RVA: 0x1B22070
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_horizontalScrollbarSpacing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIScrollTest)o).horizontalScrollbarSpacing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontalScrollbarSpacing on a nil value"); }
    }

    // RVA: 0x1B26530
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_horizontalScrollbarSpacing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).horizontalScrollbarSpacing = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontalScrollbarSpacing on a nil value"); }
    }

    // RVA: 0x1B22240
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_verticalScrollbarSpacing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIScrollTest)o).verticalScrollbarSpacing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index verticalScrollbarSpacing on a nil value"); }
    }

    // RVA: 0x1B26704
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_verticalScrollbarSpacing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).verticalScrollbarSpacing = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index verticalScrollbarSpacing on a nil value"); }
    }

    // RVA: 0x1B22410
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onValueChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((UIScrollTest)o).onValueChanged);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onValueChanged on a nil value"); }
    }

    // RVA: 0x1B268D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onValueChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).onValueChanged = (UIScrollTest.ScrollRectEvent)ToLua.CheckObject<UIScrollTest.ScrollRectEvent>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onValueChanged on a nil value"); }
    }

    // RVA: 0x1B225B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onItemRender(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((UIScrollTest)o).onItemRender);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onItemRender on a nil value"); }
    }

    // RVA: 0x1B26AC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onItemRender(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).onItemRender = (UIScrollTest.ScrollRenderEvent)ToLua.CheckObject<UIScrollTest.ScrollRenderEvent>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onItemRender on a nil value"); }
    }

    // RVA: 0x1B22750
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onScrollChange(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((UIScrollTest)o).onScrollChange);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onScrollChange on a nil value"); }
    }

    // RVA: 0x1B26CA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onScrollChange(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).onScrollChange = (UIScrollTest.ScrollChangeEvent)ToLua.CheckObject<UIScrollTest.ScrollChangeEvent>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onScrollChange on a nil value"); }
    }

    // RVA: 0x1B228F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_velocity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollTest)o).velocity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index velocity on a nil value"); }
    }

    // RVA: 0x1B26E90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_velocity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).velocity = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index velocity on a nil value"); }
    }

    // RVA: 0x1B22A94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_autoScrollState(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((UIScrollTest)o).autoScrollState);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index autoScrollState on a nil value"); }
    }

    // RVA: 0x1B22C34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_normalizedPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollTest)o).normalizedPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index normalizedPosition on a nil value"); }
    }

    // RVA: 0x1B27038
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_normalizedPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).normalizedPosition = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index normalizedPosition on a nil value"); }
    }

    // RVA: 0x1B22DE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_horizontalNormalizedPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIScrollTest)o).horizontalNormalizedPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontalNormalizedPosition on a nil value"); }
    }

    // RVA: 0x1B271E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_horizontalNormalizedPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).horizontalNormalizedPosition = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontalNormalizedPosition on a nil value"); }
    }

    // RVA: 0x1B22FC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_verticalNormalizedPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIScrollTest)o).verticalNormalizedPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index verticalNormalizedPosition on a nil value"); }
    }

    // RVA: 0x1B273B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_verticalNormalizedPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollTest)o).verticalNormalizedPosition = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index verticalNormalizedPosition on a nil value"); }
    }
}
