// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19DC648
// 来源：Il2CppDumper 元数据 + libil2cpp.so 反汇编

using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIDraggableObjectWrap
{
    // RVA: 0x19DBFCC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIDraggableObject), typeof(MonoBehaviour), null);
        L.RegFunction("OnBeginDrag", new LuaCSFunction(OnBeginDrag));
        L.RegFunction("OnDrag", new LuaCSFunction(OnDrag));
        L.RegFunction("OnPointerExit", new LuaCSFunction(OnPointerExit));
        L.RegFunction("OnPointerEnter", new LuaCSFunction(OnPointerEnter));
        L.RegFunction("OnEndDrag", new LuaCSFunction(OnEndDrag));
        L.RegFunction("IsDragging", new LuaCSFunction(IsDragging));
        L.RegFunction("SetDragTarget", new LuaCSFunction(SetDragTarget));
        L.RegFunction("SetParentDragTarget", new LuaCSFunction(SetParentDragTarget));
        L.RegFunction("SetDragFollow", new LuaCSFunction(SetDragFollow));
        L.RegFunction("SetBeginDragCallback", new LuaCSFunction(SetBeginDragCallback));
        L.RegFunction("SetDragCallback", new LuaCSFunction(SetDragCallback));
        L.RegFunction("__eq", new LuaCSFunction(op_Equality));
        L.RegFunction("__tostring", new LuaCSFunction(ToLua.op_ToString));
        L.RegVar("relyOnSV", new LuaCSFunction(get_relyOnSV), new LuaCSFunction(set_relyOnSV));
        L.RegVar("CanDrag", new LuaCSFunction(get_CanDrag), new LuaCSFunction(set_CanDrag));
        L.RegVar("onEndDrag", new LuaCSFunction(get_onEndDrag), new LuaCSFunction(set_onEndDrag));
        L.RegVar("isLeave", new LuaCSFunction(get_isLeave), new LuaCSFunction(set_isLeave));
        L.RegVar("isMove", new LuaCSFunction(get_isMove), new LuaCSFunction(set_isMove));
        L.RegVar("mOnLeave", new LuaCSFunction(get_mOnLeave), new LuaCSFunction(set_mOnLeave));
        L.EndClass();
    }

    // RVA: 0x19D9324
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnBeginDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDraggableObject obj = (UIDraggableObject)ToLua.CheckObject<UIDraggableObject>(L, 1);
            PointerEventData arg = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnBeginDrag(arg);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19D951C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDraggableObject obj = (UIDraggableObject)ToLua.CheckObject<UIDraggableObject>(L, 1);
            PointerEventData arg = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnDrag(arg);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19D9714
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerExit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDraggableObject obj = (UIDraggableObject)ToLua.CheckObject<UIDraggableObject>(L, 1);
            PointerEventData arg = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerExit(arg);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19D9910
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerEnter(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDraggableObject obj = (UIDraggableObject)ToLua.CheckObject<UIDraggableObject>(L, 1);
            PointerEventData arg = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerEnter(arg);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19D9AF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnEndDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDraggableObject obj = (UIDraggableObject)ToLua.CheckObject<UIDraggableObject>(L, 1);
            PointerEventData arg = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnEndDrag(arg);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19D9CF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsDragging(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIDraggableObject obj = (UIDraggableObject)ToLua.CheckObject<UIDraggableObject>(L, 1);
            bool result = obj.IsDragging();
            LuaDLL.lua_pushboolean(L, result);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19D9EB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDragTarget(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            UIDraggableObject obj = (UIDraggableObject)ToLua.CheckObject<UIDraggableObject>(L, 1);
            GameObject arg = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            bool arg2 = LuaDLL.luaL_checkboolean(L, 3);
            obj.SetDragTarget(arg, arg2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19DA100
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetParentDragTarget(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDraggableObject obj = (UIDraggableObject)ToLua.CheckObject<UIDraggableObject>(L, 1);
            GameObject arg = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            obj.SetParentDragTarget(arg);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19DA308
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDragFollow(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDraggableObject obj = (UIDraggableObject)ToLua.CheckObject<UIDraggableObject>(L, 1);
            bool arg = LuaDLL.luaL_checkboolean(L, 2);
            obj.SetDragFollow(arg);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19DA4D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetBeginDragCallback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDraggableObject obj = (UIDraggableObject)ToLua.CheckObject<UIDraggableObject>(L, 1);
            Action<PointerEventData> arg = (Action<PointerEventData>)ToLua.CheckDelegate<Action<PointerEventData>>(L, 2);
            obj.SetBeginDragCallback(arg);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19DA6A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDragCallback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDraggableObject obj = (UIDraggableObject)ToLua.CheckObject<UIDraggableObject>(L, 1);
            Action<PointerEventData> arg = (Action<PointerEventData>)ToLua.CheckDelegate<Action<PointerEventData>>(L, 2);
            obj.SetDragCallback(arg);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19DA86C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object obj = (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object obj2 = (UnityEngine.Object)ToLua.ToObject(L, 2);
            bool result = obj == obj2;
            LuaDLL.lua_pushboolean(L, result);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19DAAB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_relyOnSV(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, (object)((UIDraggableObject)o).relyOnSV);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index relyOnSV on a nil value");
        }
    }

    // RVA: 0x19DAC50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CanDrag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UIDraggableObject)o).CanDrag);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index CanDrag on a nil value");
        }
    }

    // RVA: 0x19DAE18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onEndDrag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIDraggableObject)o).onEndDrag);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index onEndDrag on a nil value");
        }
    }

    // RVA: 0x19DAFB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isLeave(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UIDraggableObject)o).isLeave);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index isLeave on a nil value");
        }
    }

    // RVA: 0x19DB180
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isMove(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UIDraggableObject)o).isMove);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index isMove on a nil value");
        }
    }

    // RVA: 0x19DB348
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mOnLeave(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIDraggableObject)o).mOnLeave);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index mOnLeave on a nil value");
        }
    }

    // RVA: 0x19DB4E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_relyOnSV(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            UIScrollView value = (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 2);
            ((UIDraggableObject)o).relyOnSV = value;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index relyOnSV on a nil value");
        }
    }

    // RVA: 0x19DB6D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_CanDrag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool value = LuaDLL.luaL_checkboolean(L, 2);
            ((UIDraggableObject)o).CanDrag = value;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index CanDrag on a nil value");
        }
    }

    // RVA: 0x19DB89C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onEndDrag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Action value = (Action)ToLua.CheckDelegate<Action>(L, 2);
            ((UIDraggableObject)o).onEndDrag = value;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index onEndDrag on a nil value");
        }
    }

    // RVA: 0x19DBA68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isLeave(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool value = LuaDLL.luaL_checkboolean(L, 2);
            ((UIDraggableObject)o).isLeave = value;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index isLeave on a nil value");
        }
    }

    // RVA: 0x19DBC34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isMove(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool value = LuaDLL.luaL_checkboolean(L, 2);
            ((UIDraggableObject)o).isMove = value;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index isMove on a nil value");
        }
    }

    // RVA: 0x19DBE00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_mOnLeave(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Action value = (Action)ToLua.CheckDelegate<Action>(L, 2);
            ((UIDraggableObject)o).mOnLeave = value;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index mOnLeave on a nil value");
        }
    }

    // RVA: 0x19DC648
    public UIDraggableObjectWrap()
    {
    }
}
