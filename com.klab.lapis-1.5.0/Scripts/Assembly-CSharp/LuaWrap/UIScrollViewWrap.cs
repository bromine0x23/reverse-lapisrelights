// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1B3F09C
using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIScrollViewWrap
{
    // RVA: 0x1B3DD30
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIScrollView), typeof(UnityEngine.EventSystems.UIBehaviour), null);
        L.RegFunction("SetUIScrollParent", SetUIScrollParent);
        L.RegFunction("IsDragging", IsDragging);
        L.RegFunction("GraphicUpdateComplete", GraphicUpdateComplete);
        L.RegFunction("LayoutComplete", LayoutComplete);
        L.RegFunction("Rebuild", Rebuild);
        L.RegFunction("SetViewBounds", SetViewBounds);
        L.RegFunction("ReCalcContentChildLayout", ReCalcContentChildLayout);
        L.RegFunction("IsActive", IsActive);
        L.RegFunction("Initialize", Initialize);
        L.RegFunction("StopMovement", StopMovement);
        L.RegFunction("OnInitializePotentialDrag", OnInitializePotentialDrag);
        L.RegFunction("OnBeginDrag", OnBeginDrag);
        L.RegFunction("OnDrag", OnDrag);
        L.RegFunction("OnEndDrag", OnEndDrag);
        L.RegFunction("OnScroll", OnScroll);
        L.RegFunction("SetContentAnchoredPosition", SetContentAnchoredPosition);
        L.RegFunction("SetContentPosImmediate", SetContentPosImmediate);
        L.RegFunction("SetContentPos", SetContentPos);
        L.RegFunction("SetDrggingValidity", SetDrggingValidity);
        L.RegFunction("ReCalculateContentBounds", ReCalculateContentBounds);
        L.RegFunction("SetInitPos", SetInitPos);
        L.RegFunction("SetFinalPos", SetFinalPos);
        L.RegFunction("ResetScrollView", ResetScrollView);
        L.RegFunction("DestroyEntryRoot", DestroyEntryRoot);
        L.RegFunction("UpdateVisibleEntriesData", UpdateVisibleEntriesData);
        L.RegFunction("SetInitVisibleEntriesData", SetInitVisibleEntriesData);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("onSlippingComplete", get_onSlippingComplete, set_onSlippingComplete);
        L.RegVar("onBottomReached", get_onBottomReached, set_onBottomReached);
        L.RegVar("beginDragCB", get_beginDragCB, set_beginDragCB);
        L.RegVar("onScrollBottomCb", get_onScrollBottomCb, set_onScrollBottomCb);
        L.RegVar("LateUpdateEntryData", get_LateUpdateEntryData, set_LateUpdateEntryData);
        L.RegVar("viewRect", get_viewRect, null);
        L.RegVar("content", get_content, set_content);
        L.RegVar("velocity", get_velocity, set_velocity);
        L.RegVar("movementType", get_movementType, set_movementType);
        L.RegVar("horizontal", get_horizontal, set_horizontal);
        L.RegVar("vertical", get_vertical, set_vertical);
        L.RegVar("horizontalScrollbar", get_horizontalScrollbar, set_horizontalScrollbar);
        L.RegVar("verticalScrollbar", get_verticalScrollbar, set_verticalScrollbar);
        L.RegVar("scrollSensitivity", get_scrollSensitivity, set_scrollSensitivity);
        L.RegVar("elasticity", get_elasticity, set_elasticity);
        L.RegVar("inertia", get_inertia, set_inertia);
        L.RegVar("decelerationRate", get_decelerationRate, set_decelerationRate);
        L.RegVar("onValueChanged", get_onValueChanged, set_onValueChanged);
        L.RegVar("OnVisibleEntriesChanged", get_OnVisibleEntriesChanged, set_OnVisibleEntriesChanged);
        L.RegVar("needCalcVisibleEntries", get_needCalcVisibleEntries, set_needCalcVisibleEntries);
        L.RegVar("EntryStartPosOffset", get_EntryStartPosOffset, set_EntryStartPosOffset);
        L.RegVar("EntryRoots", get_EntryRoots, null);
        L.RegVar("CachedEntryObjects", get_CachedEntryObjects, null);
        L.RegVar("ScrollViewInitPos", get_ScrollViewInitPos, set_ScrollViewInitPos);
        L.RegVar("DragLimitAngle", get_DragLimitAngle, set_DragLimitAngle);
        L.RegVar("CanDrag", get_CanDrag, set_CanDrag);
        L.RegVar("LayoutGroup", get_LayoutGroup, null);
        L.RegVar("normalizedPosition", get_normalizedPosition, set_normalizedPosition);
        L.RegVar("horizontalNormalizedPosition", get_horizontalNormalizedPosition, set_horizontalNormalizedPosition);
        L.RegVar("verticalNormalizedPosition", get_verticalNormalizedPosition, set_verticalNormalizedPosition);
        L.EndClass();
    }

    // RVA: 0x1B33D98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetUIScrollParent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            UIScrollView arg0 = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 2);
            obj.SetUIScrollParent(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B33F6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsDragging(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            LuaDLL.lua_pushboolean(L, obj.IsDragging());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B3498C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsActive(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            LuaDLL.lua_pushboolean(L, obj.IsActive());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B3412C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GraphicUpdateComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            obj.GraphicUpdateComplete();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B342AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LayoutComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            obj.LayoutComplete();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B34684
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetViewBounds(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            obj.SetViewBounds();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B34808
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ReCalcContentChildLayout(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            obj.ReCalcContentChildLayout();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B35660
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StopMovement(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            obj.StopMovement();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B36BA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ReCalculateContentBounds(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            obj.ReCalculateContentBounds();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B36D28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetInitPos(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            obj.SetInitPos();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B36EAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetFinalPos(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            obj.SetFinalPos();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B37534
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateVisibleEntriesData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            obj.UpdateVisibleEntriesData();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B376B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetInitVisibleEntriesData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            obj.SetInitVisibleEntriesData();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B3442C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Rebuild(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            CanvasUpdate arg0 = (CanvasUpdate)ToLua.CheckObject(L, 2, typeof(CanvasUpdate));
            obj.Rebuild(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B34B7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Initialize(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                obj.Initialize(arg0, null, true, false, null, 0f);
                return 0;
            }
            else if (count == 3)
            {
                UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                RectTransform arg1 = (RectTransform)ToLua.CheckObject(L, 3, typeof(RectTransform));
                obj.Initialize(arg0, arg1, true, false, null, 0f);
                return 0;
            }
            else if (count == 4)
            {
                UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                RectTransform arg1 = (RectTransform)ToLua.CheckObject(L, 3, typeof(RectTransform));
                bool arg2 = LuaDLL.luaL_checkboolean(L, 4);
                obj.Initialize(arg0, arg1, arg2, false, null, 0f);
                return 0;
            }
            else if (count == 5)
            {
                UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                RectTransform arg1 = (RectTransform)ToLua.CheckObject(L, 3, typeof(RectTransform));
                bool arg2 = LuaDLL.luaL_checkboolean(L, 4);
                bool arg3 = LuaDLL.luaL_checkboolean(L, 5);
                obj.Initialize(arg0, arg1, arg2, arg3, null, 0f);
                return 0;
            }
            else if (count == 6)
            {
                UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                RectTransform arg1 = (RectTransform)ToLua.CheckObject(L, 3, typeof(RectTransform));
                bool arg2 = LuaDLL.luaL_checkboolean(L, 4);
                bool arg3 = LuaDLL.luaL_checkboolean(L, 5);
                Oz.GameFramework.Runtime.Resource.AssetRef arg4 = (Oz.GameFramework.Runtime.Resource.AssetRef)ToLua.CheckObject<Oz.GameFramework.Runtime.Resource.AssetRef>(L, 6);
                obj.Initialize(arg0, arg1, arg2, arg3, arg4, 0f);
                return 0;
            }
            else if (count == 7)
            {
                UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                RectTransform arg1 = (RectTransform)ToLua.CheckObject(L, 3, typeof(RectTransform));
                bool arg2 = LuaDLL.luaL_checkboolean(L, 4);
                bool arg3 = LuaDLL.luaL_checkboolean(L, 5);
                Oz.GameFramework.Runtime.Resource.AssetRef arg4 = (Oz.GameFramework.Runtime.Resource.AssetRef)ToLua.CheckObject<Oz.GameFramework.Runtime.Resource.AssetRef>(L, 6);
                float arg5 = (float)LuaDLL.luaL_checknumber(L, 7);
                obj.Initialize(arg0, arg1, arg2, arg3, arg4, arg5);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UIScrollView.Initialize");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B357E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnInitializePotentialDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnInitializePotentialDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B35A14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnBeginDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnBeginDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B35C44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B35E74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnEndDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnEndDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B360A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnScroll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnScroll(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B362D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetContentAnchoredPosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            Vector2 arg0 = ToLua.ToVector2(L, 2);
            obj.SetContentAnchoredPosition(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B3647C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetContentPosImmediate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            Vector2 arg0 = ToLua.ToVector2(L, 2);
            obj.SetContentPosImmediate(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B36624
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetContentPos(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
                Vector2 arg0 = ToLua.ToVector2(L, 2);
                float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
                obj.SetContentPos(arg0, arg1, null);
                return 0;
            }
            else if (count == 4)
            {
                UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
                Vector2 arg0 = ToLua.ToVector2(L, 2);
                float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
                UnityAction arg2 = (UnityAction)ToLua.CheckDelegate<UnityAction>(L, 4);
                obj.SetContentPos(arg0, arg1, arg2);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UIScrollView.SetContentPos");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B369D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDrggingValidity(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            obj.SetDrggingValidity(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B37030
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetScrollView(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                obj.ResetScrollView(arg0, false);
                return 0;
            }
            else if (count == 3)
            {
                UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                bool arg1 = LuaDLL.luaL_checkboolean(L, 3);
                obj.ResetScrollView(arg0, arg1);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UIScrollView.ResetScrollView");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B37364
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DestroyEntryRoot(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollView obj = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 1);
            obj.DestroyEntryRoot((int)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B3783C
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

    // RVA: 0x1B37A80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onSlippingComplete(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollView)o).onSlippingComplete);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onSlippingComplete on a nil value"); }
    }

    // RVA: 0x1B3ADD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onSlippingComplete(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).onSlippingComplete = (UnityAction)ToLua.CheckDelegate<UnityAction>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onSlippingComplete on a nil value"); }
    }

    // RVA: 0x1B37C20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onBottomReached(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollView)o).onBottomReached);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onBottomReached on a nil value"); }
    }

    // RVA: 0x1B3AFA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onBottomReached(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).onBottomReached = (UnityAction)ToLua.CheckDelegate<UnityAction>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onBottomReached on a nil value"); }
    }

    // RVA: 0x1B37DC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_beginDragCB(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollView)o).beginDragCB);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index beginDragCB on a nil value"); }
    }

    // RVA: 0x1B3B170
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_beginDragCB(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).beginDragCB = (UnityAction)ToLua.CheckDelegate<UnityAction>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index beginDragCB on a nil value"); }
    }

    // RVA: 0x1B37F60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onScrollBottomCb(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollView)o).onScrollBottomCb);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onScrollBottomCb on a nil value"); }
    }

    // RVA: 0x1B3B33C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onScrollBottomCb(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).onScrollBottomCb = (UnityAction<float>)ToLua.CheckDelegate<UnityAction<float>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onScrollBottomCb on a nil value"); }
    }

    // RVA: 0x1B38100
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LateUpdateEntryData(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UIScrollView)o).LateUpdateEntryData);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LateUpdateEntryData on a nil value"); }
    }

    // RVA: 0x1B3B508
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_LateUpdateEntryData(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).LateUpdateEntryData = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LateUpdateEntryData on a nil value"); }
    }

    // RVA: 0x1B382C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_viewRect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UIScrollView)o).viewRect);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index viewRect on a nil value"); }
    }

    // RVA: 0x1B3847C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_content(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UIScrollView)o).content);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index content on a nil value"); }
    }

    // RVA: 0x1B3B6D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_content(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).content = (RectTransform)ToLua.CheckObject(L, 2, typeof(RectTransform));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index content on a nil value"); }
    }

    // RVA: 0x1B38624
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_velocity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollView)o).velocity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index velocity on a nil value"); }
    }

    // RVA: 0x1B3B8DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_velocity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).velocity = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index velocity on a nil value"); }
    }

    // RVA: 0x1B387C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_movementType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollView)o).movementType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index movementType on a nil value"); }
    }

    // RVA: 0x1B3BA84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_movementType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).movementType = (UIScrollView.MovementType)ToLua.CheckObject(L, 2, typeof(UIScrollView.MovementType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index movementType on a nil value"); }
    }

    // RVA: 0x1B38984
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_horizontal(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UIScrollView)o).horizontal);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontal on a nil value"); }
    }

    // RVA: 0x1B3BCA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_horizontal(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).horizontal = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontal on a nil value"); }
    }

    // RVA: 0x1B38B4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_vertical(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UIScrollView)o).vertical);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index vertical on a nil value"); }
    }

    // RVA: 0x1B3BE6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_vertical(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).vertical = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index vertical on a nil value"); }
    }

    // RVA: 0x1B38D14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_horizontalScrollbar(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollView)o).horizontalScrollbar);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontalScrollbar on a nil value"); }
    }

    // RVA: 0x1B3C038
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_horizontalScrollbar(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).horizontalScrollbar = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontalScrollbar on a nil value"); }
    }

    // RVA: 0x1B38EB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_verticalScrollbar(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollView)o).verticalScrollbar);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index verticalScrollbar on a nil value"); }
    }

    // RVA: 0x1B3C230
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_verticalScrollbar(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).verticalScrollbar = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index verticalScrollbar on a nil value"); }
    }

    // RVA: 0x1B39054
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_scrollSensitivity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIScrollView)o).scrollSensitivity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scrollSensitivity on a nil value"); }
    }

    // RVA: 0x1B3C428
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_scrollSensitivity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).scrollSensitivity = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scrollSensitivity on a nil value"); }
    }

    // RVA: 0x1B39224
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_elasticity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIScrollView)o).elasticity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index elasticity on a nil value"); }
    }

    // RVA: 0x1B3C5F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_elasticity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).elasticity = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index elasticity on a nil value"); }
    }

    // RVA: 0x1B393F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_inertia(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UIScrollView)o).inertia);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index inertia on a nil value"); }
    }

    // RVA: 0x1B3C7C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_inertia(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).inertia = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index inertia on a nil value"); }
    }

    // RVA: 0x1B395BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_decelerationRate(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIScrollView)o).decelerationRate);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index decelerationRate on a nil value"); }
    }

    // RVA: 0x1B3C98C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_decelerationRate(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).decelerationRate = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index decelerationRate on a nil value"); }
    }

    // RVA: 0x1B3978C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onValueChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((UIScrollView)o).onValueChanged);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onValueChanged on a nil value"); }
    }

    // RVA: 0x1B3CB58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onValueChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).onValueChanged = (UIScrollView.ScrollViewEvent)ToLua.CheckObject<UIScrollView.ScrollViewEvent>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onValueChanged on a nil value"); }
    }

    // RVA: 0x1B3992C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnVisibleEntriesChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((UIScrollView)o).OnVisibleEntriesChanged);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnVisibleEntriesChanged on a nil value"); }
    }

    // RVA: 0x1B3CD40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnVisibleEntriesChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).OnVisibleEntriesChanged = (UIScrollView.ScrollViewChangedEvent)ToLua.CheckObject<UIScrollView.ScrollViewChangedEvent>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnVisibleEntriesChanged on a nil value"); }
    }

    // RVA: 0x1B39ACC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_needCalcVisibleEntries(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UIScrollView)o).needCalcVisibleEntries);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index needCalcVisibleEntries on a nil value"); }
    }

    // RVA: 0x1B3CF28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_needCalcVisibleEntries(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).needCalcVisibleEntries = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index needCalcVisibleEntries on a nil value"); }
    }

    // RVA: 0x1B39C94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EntryStartPosOffset(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollView)o).EntryStartPosOffset);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index EntryStartPosOffset on a nil value"); }
    }

    // RVA: 0x1B3D0F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_EntryStartPosOffset(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).EntryStartPosOffset = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index EntryStartPosOffset on a nil value"); }
    }

    // RVA: 0x1B39E3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EntryRoots(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UIScrollView)o).EntryRoots);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index EntryRoots on a nil value"); }
    }

    // RVA: 0x1B39FE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CachedEntryObjects(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UIScrollView)o).CachedEntryObjects);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index CachedEntryObjects on a nil value"); }
    }

    // RVA: 0x1B3A18C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ScrollViewInitPos(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollView)o).ScrollViewInitPos);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ScrollViewInitPos on a nil value"); }
    }

    // RVA: 0x1B3D29C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ScrollViewInitPos(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).ScrollViewInitPos = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ScrollViewInitPos on a nil value"); }
    }

    // RVA: 0x1B3A334
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DragLimitAngle(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIScrollView)o).DragLimitAngle);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DragLimitAngle on a nil value"); }
    }

    // RVA: 0x1B3D448
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_DragLimitAngle(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).DragLimitAngle = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DragLimitAngle on a nil value"); }
    }

    // RVA: 0x1B3A504
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CanDrag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UIScrollView)o).CanDrag);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index CanDrag on a nil value"); }
    }

    // RVA: 0x1B3D614
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_CanDrag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).CanDrag = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index CanDrag on a nil value"); }
    }

    // RVA: 0x1B3A6CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LayoutGroup(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollView)o).LayoutGroup);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LayoutGroup on a nil value"); }
    }

    // RVA: 0x1B3A878
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_normalizedPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIScrollView)o).normalizedPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index normalizedPosition on a nil value"); }
    }

    // RVA: 0x1B3D7E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_normalizedPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).normalizedPosition = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index normalizedPosition on a nil value"); }
    }

    // RVA: 0x1B3AA20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_horizontalNormalizedPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIScrollView)o).horizontalNormalizedPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontalNormalizedPosition on a nil value"); }
    }

    // RVA: 0x1B3D988
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_horizontalNormalizedPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).horizontalNormalizedPosition = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index horizontalNormalizedPosition on a nil value"); }
    }

    // RVA: 0x1B3ABFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_verticalNormalizedPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIScrollView)o).verticalNormalizedPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index verticalNormalizedPosition on a nil value"); }
    }

    // RVA: 0x1B3DB5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_verticalNormalizedPosition(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollView)o).verticalNormalizedPosition = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index verticalNormalizedPosition on a nil value"); }
    }
}
