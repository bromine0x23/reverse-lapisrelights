// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x23EDDC8
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnityEngine_EventSystems_ExecuteEventsWrap
{
    // RVA: 0x23ED48C
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("ExecuteEvents");
        L.RegVar("pointerEnterHandler", get_pointerEnterHandler, null);
        L.RegVar("pointerExitHandler", get_pointerExitHandler, null);
        L.RegVar("pointerDownHandler", get_pointerDownHandler, null);
        L.RegVar("pointerUpHandler", get_pointerUpHandler, null);
        L.RegVar("pointerClickHandler", get_pointerClickHandler, null);
        L.RegVar("initializePotentialDrag", get_initializePotentialDrag, null);
        L.RegVar("beginDragHandler", get_beginDragHandler, null);
        L.RegVar("dragHandler", get_dragHandler, null);
        L.RegVar("endDragHandler", get_endDragHandler, null);
        L.RegVar("dropHandler", get_dropHandler, null);
        L.RegVar("scrollHandler", get_scrollHandler, null);
        L.RegVar("updateSelectedHandler", get_updateSelectedHandler, null);
        L.RegVar("selectHandler", get_selectHandler, null);
        L.RegVar("deselectHandler", get_deselectHandler, null);
        L.RegVar("moveHandler", get_moveHandler, null);
        L.RegVar("submitHandler", get_submitHandler, null);
        L.RegVar("cancelHandler", get_cancelHandler, null);
        L.RegFunction("UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler);
        L.RegFunction("UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler);
        L.RegFunction("UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler);
        L.RegFunction("UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler);
        L.RegFunction("UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler);
        L.RegFunction("UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler);
        L.RegFunction("UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler);
        L.RegFunction("UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler);
        L.RegFunction("UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler);
        L.RegFunction("UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler);
        L.RegFunction("UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler);
        L.RegFunction("UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler);
        L.RegFunction("UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler);
        L.RegFunction("UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler);
        L.RegFunction("UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler);
        L.RegFunction("UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler);
        L.RegFunction("UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler", UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler);
        L.EndStaticLibs();
    }

    // RVA: 0x23E90D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pointerEnterHandler(IntPtr L)
    {
        try
        {
            ExecuteEvents.EventFunction<IPointerEnterHandler> ret = ExecuteEvents.pointerEnterHandler;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E9264
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pointerExitHandler(IntPtr L)
    {
        try
        {
            ExecuteEvents.EventFunction<IPointerExitHandler> ret = ExecuteEvents.pointerExitHandler;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E93F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pointerDownHandler(IntPtr L)
    {
        try
        {
            ExecuteEvents.EventFunction<IPointerDownHandler> ret = ExecuteEvents.pointerDownHandler;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E958C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pointerUpHandler(IntPtr L)
    {
        try
        {
            ExecuteEvents.EventFunction<IPointerUpHandler> ret = ExecuteEvents.pointerUpHandler;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E9720
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pointerClickHandler(IntPtr L)
    {
        try
        {
            ExecuteEvents.EventFunction<IPointerClickHandler> ret = ExecuteEvents.pointerClickHandler;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E98B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_initializePotentialDrag(IntPtr L)
    {
        try
        {
            ExecuteEvents.EventFunction<IInitializePotentialDragHandler> ret = ExecuteEvents.initializePotentialDrag;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E9A48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_beginDragHandler(IntPtr L)
    {
        try
        {
            ExecuteEvents.EventFunction<IBeginDragHandler> ret = ExecuteEvents.beginDragHandler;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E9BDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_dragHandler(IntPtr L)
    {
        try
        {
            ExecuteEvents.EventFunction<IDragHandler> ret = ExecuteEvents.dragHandler;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E9D70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_endDragHandler(IntPtr L)
    {
        try
        {
            ExecuteEvents.EventFunction<IEndDragHandler> ret = ExecuteEvents.endDragHandler;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E9F04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_dropHandler(IntPtr L)
    {
        try
        {
            ExecuteEvents.EventFunction<IDropHandler> ret = ExecuteEvents.dropHandler;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EA098
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_scrollHandler(IntPtr L)
    {
        try
        {
            ExecuteEvents.EventFunction<IScrollHandler> ret = ExecuteEvents.scrollHandler;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EA22C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_updateSelectedHandler(IntPtr L)
    {
        try
        {
            ExecuteEvents.EventFunction<IUpdateSelectedHandler> ret = ExecuteEvents.updateSelectedHandler;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EA3C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_selectHandler(IntPtr L)
    {
        try
        {
            ExecuteEvents.EventFunction<ISelectHandler> ret = ExecuteEvents.selectHandler;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EA554
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_deselectHandler(IntPtr L)
    {
        try
        {
            ExecuteEvents.EventFunction<IDeselectHandler> ret = ExecuteEvents.deselectHandler;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EA6E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_moveHandler(IntPtr L)
    {
        try
        {
            ExecuteEvents.EventFunction<IMoveHandler> ret = ExecuteEvents.moveHandler;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EA87C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_submitHandler(IntPtr L)
    {
        try
        {
            ExecuteEvents.EventFunction<ISubmitHandler> ret = ExecuteEvents.submitHandler;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EAA10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cancelHandler(IntPtr L)
    {
        try
        {
            ExecuteEvents.EventFunction<ICancelHandler> ret = ExecuteEvents.cancelHandler;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EABA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ICancelHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ExecuteEvents.EventFunction<ICancelHandler> arg0 = (ExecuteEvents.EventFunction<ICancelHandler>)DelegateTraits<ExecuteEvents.EventFunction<ICancelHandler>>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ExecuteEvents.EventFunction<ICancelHandler> arg0 = (ExecuteEvents.EventFunction<ICancelHandler>)DelegateTraits<ExecuteEvents.EventFunction<ICancelHandler>>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EAE0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISubmitHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ExecuteEvents.EventFunction<ISubmitHandler> arg0 = (ExecuteEvents.EventFunction<ISubmitHandler>)DelegateTraits<ExecuteEvents.EventFunction<ISubmitHandler>>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ExecuteEvents.EventFunction<ISubmitHandler> arg0 = (ExecuteEvents.EventFunction<ISubmitHandler>)DelegateTraits<ExecuteEvents.EventFunction<ISubmitHandler>>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EB074
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IMoveHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ExecuteEvents.EventFunction<IMoveHandler> arg0 = (ExecuteEvents.EventFunction<IMoveHandler>)DelegateTraits<ExecuteEvents.EventFunction<IMoveHandler>>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ExecuteEvents.EventFunction<IMoveHandler> arg0 = (ExecuteEvents.EventFunction<IMoveHandler>)DelegateTraits<ExecuteEvents.EventFunction<IMoveHandler>>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EB2DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDeselectHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ExecuteEvents.EventFunction<IDeselectHandler> arg0 = (ExecuteEvents.EventFunction<IDeselectHandler>)DelegateTraits<ExecuteEvents.EventFunction<IDeselectHandler>>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ExecuteEvents.EventFunction<IDeselectHandler> arg0 = (ExecuteEvents.EventFunction<IDeselectHandler>)DelegateTraits<ExecuteEvents.EventFunction<IDeselectHandler>>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EB544
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_ISelectHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ExecuteEvents.EventFunction<ISelectHandler> arg0 = (ExecuteEvents.EventFunction<ISelectHandler>)DelegateTraits<ExecuteEvents.EventFunction<ISelectHandler>>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ExecuteEvents.EventFunction<ISelectHandler> arg0 = (ExecuteEvents.EventFunction<ISelectHandler>)DelegateTraits<ExecuteEvents.EventFunction<ISelectHandler>>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EB7AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IUpdateSelectedHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ExecuteEvents.EventFunction<IUpdateSelectedHandler> arg0 = (ExecuteEvents.EventFunction<IUpdateSelectedHandler>)DelegateTraits<ExecuteEvents.EventFunction<IUpdateSelectedHandler>>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ExecuteEvents.EventFunction<IUpdateSelectedHandler> arg0 = (ExecuteEvents.EventFunction<IUpdateSelectedHandler>)DelegateTraits<ExecuteEvents.EventFunction<IUpdateSelectedHandler>>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EBA14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IScrollHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ExecuteEvents.EventFunction<IScrollHandler> arg0 = (ExecuteEvents.EventFunction<IScrollHandler>)DelegateTraits<ExecuteEvents.EventFunction<IScrollHandler>>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ExecuteEvents.EventFunction<IScrollHandler> arg0 = (ExecuteEvents.EventFunction<IScrollHandler>)DelegateTraits<ExecuteEvents.EventFunction<IScrollHandler>>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EBC7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDropHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ExecuteEvents.EventFunction<IDropHandler> arg0 = (ExecuteEvents.EventFunction<IDropHandler>)DelegateTraits<ExecuteEvents.EventFunction<IDropHandler>>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ExecuteEvents.EventFunction<IDropHandler> arg0 = (ExecuteEvents.EventFunction<IDropHandler>)DelegateTraits<ExecuteEvents.EventFunction<IDropHandler>>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EBEE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IEndDragHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ExecuteEvents.EventFunction<IEndDragHandler> arg0 = (ExecuteEvents.EventFunction<IEndDragHandler>)DelegateTraits<ExecuteEvents.EventFunction<IEndDragHandler>>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ExecuteEvents.EventFunction<IEndDragHandler> arg0 = (ExecuteEvents.EventFunction<IEndDragHandler>)DelegateTraits<ExecuteEvents.EventFunction<IEndDragHandler>>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EC14C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IDragHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ExecuteEvents.EventFunction<IDragHandler> arg0 = (ExecuteEvents.EventFunction<IDragHandler>)DelegateTraits<ExecuteEvents.EventFunction<IDragHandler>>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ExecuteEvents.EventFunction<IDragHandler> arg0 = (ExecuteEvents.EventFunction<IDragHandler>)DelegateTraits<ExecuteEvents.EventFunction<IDragHandler>>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EC3B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IBeginDragHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ExecuteEvents.EventFunction<IBeginDragHandler> arg0 = (ExecuteEvents.EventFunction<IBeginDragHandler>)DelegateTraits<ExecuteEvents.EventFunction<IBeginDragHandler>>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ExecuteEvents.EventFunction<IBeginDragHandler> arg0 = (ExecuteEvents.EventFunction<IBeginDragHandler>)DelegateTraits<ExecuteEvents.EventFunction<IBeginDragHandler>>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EC61C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IInitializePotentialDragHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ExecuteEvents.EventFunction<IInitializePotentialDragHandler> arg0 = (ExecuteEvents.EventFunction<IInitializePotentialDragHandler>)DelegateTraits<ExecuteEvents.EventFunction<IInitializePotentialDragHandler>>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ExecuteEvents.EventFunction<IInitializePotentialDragHandler> arg0 = (ExecuteEvents.EventFunction<IInitializePotentialDragHandler>)DelegateTraits<ExecuteEvents.EventFunction<IInitializePotentialDragHandler>>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23EC884
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerClickHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ExecuteEvents.EventFunction<IPointerClickHandler> arg0 = (ExecuteEvents.EventFunction<IPointerClickHandler>)DelegateTraits<ExecuteEvents.EventFunction<IPointerClickHandler>>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ExecuteEvents.EventFunction<IPointerClickHandler> arg0 = (ExecuteEvents.EventFunction<IPointerClickHandler>)DelegateTraits<ExecuteEvents.EventFunction<IPointerClickHandler>>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23ECAEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerUpHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ExecuteEvents.EventFunction<IPointerUpHandler> arg0 = (ExecuteEvents.EventFunction<IPointerUpHandler>)DelegateTraits<ExecuteEvents.EventFunction<IPointerUpHandler>>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ExecuteEvents.EventFunction<IPointerUpHandler> arg0 = (ExecuteEvents.EventFunction<IPointerUpHandler>)DelegateTraits<ExecuteEvents.EventFunction<IPointerUpHandler>>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23ECD54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerDownHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ExecuteEvents.EventFunction<IPointerDownHandler> arg0 = (ExecuteEvents.EventFunction<IPointerDownHandler>)DelegateTraits<ExecuteEvents.EventFunction<IPointerDownHandler>>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ExecuteEvents.EventFunction<IPointerDownHandler> arg0 = (ExecuteEvents.EventFunction<IPointerDownHandler>)DelegateTraits<ExecuteEvents.EventFunction<IPointerDownHandler>>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23ECFBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerExitHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ExecuteEvents.EventFunction<IPointerExitHandler> arg0 = (ExecuteEvents.EventFunction<IPointerExitHandler>)DelegateTraits<ExecuteEvents.EventFunction<IPointerExitHandler>>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ExecuteEvents.EventFunction<IPointerExitHandler> arg0 = (ExecuteEvents.EventFunction<IPointerExitHandler>)DelegateTraits<ExecuteEvents.EventFunction<IPointerExitHandler>>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23ED224
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_EventSystems_ExecuteEvents_EventFunction_UnityEngine_EventSystems_IPointerEnterHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ExecuteEvents.EventFunction<IPointerEnterHandler> arg0 = (ExecuteEvents.EventFunction<IPointerEnterHandler>)DelegateTraits<ExecuteEvents.EventFunction<IPointerEnterHandler>>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ExecuteEvents.EventFunction<IPointerEnterHandler> arg0 = (ExecuteEvents.EventFunction<IPointerEnterHandler>)DelegateTraits<ExecuteEvents.EventFunction<IPointerEnterHandler>>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
