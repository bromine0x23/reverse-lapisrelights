using System;
using LuaInterface;
using Oz.Framework.UIModule;
using UnityEngine;

public class Oz_Framework_UIModule_UIManagerWrap
{
    // RVA: 0x25C48D0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIManager), null, null);
        L.RegFunction("GetResoulutionX", GetResoulutionX);
        L.RegFunction("GetResoulutionY", GetResoulutionY);
        L.RegFunction("AddLayer", AddLayer);
        L.RegFunction("RemoveLayer", RemoveLayer);
        L.RegFunction("GetLayerNode", GetLayerNode);
        L.RegFunction("AttachToLayer", AttachToLayer);
        L.RegFunction("DetachFromLayer", DetachFromLayer);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("screenOrientationAction", get_screenOrientationAction, set_screenOrientationAction);
        L.RegVar("focusChangeAction", get_focusChangeAction, set_focusChangeAction);
        L.RegVar("RootCanvasTransform", get_RootCanvasTransform, null);
        L.RegVar("RootCanvas", get_RootCanvas, null);
        L.RegVar("RootCanvasScaler", get_RootCanvasScaler, null);
        L.RegVar("RootGraphicRaycaster", get_RootGraphicRaycaster, null);
        L.RegVar("UIEvetSystem", get_UIEvetSystem, null);
        L.RegVar("InputModule", get_InputModule, null);
        L.RegVar("UICamera", get_UICamera, null);
        L.EndClass();
    }

    // RVA: 0x25C2CD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetResoulutionX(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushinteger(L, UIManager.GetResoulutionX());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C2E38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetResoulutionY(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushinteger(L, UIManager.GetResoulutionY());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C2FA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddLayer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string layerName = ToLua.CheckString(L, 1);
            ToLua.PushSealed(L, UIManager.AddLayer(layerName));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C3100
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveLayer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string layerName = ToLua.CheckString(L, 1);
            UIManager.RemoveLayer(layerName);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C3240
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetLayerNode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string layerName = ToLua.CheckString(L, 1);
            ToLua.PushSealed(L, UIManager.GetLayerNode(layerName));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C33A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AttachToLayer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject uiGameObject = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            string layerName = ToLua.CheckString(L, 2);
            LuaDLL.lua_pushboolean(L, UIManager.AttachToLayer(uiGameObject, layerName));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C35A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DetachFromLayer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameObject uiGameObject = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            UIManager.DetachFromLayer(uiGameObject);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C374C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object a = (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object b = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, a == b);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C3990
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_screenOrientationAction(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIManager)o).screenOrientationAction);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index screenOrientationAction on a nil value"); }
    }

    // RVA: 0x25C3B30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_focusChangeAction(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIManager)o).focusChangeAction);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index focusChangeAction on a nil value"); }
    }

    // RVA: 0x25C3CD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RootCanvasTransform(IntPtr L)
    {
        try
        {
            ToLua.PushSealed(L, UIManager.RootCanvasTransform);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C3E08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RootCanvas(IntPtr L)
    {
        try
        {
            ToLua.PushSealed(L, UIManager.RootCanvas);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C3F40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RootCanvasScaler(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UIManager.RootCanvasScaler);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C4070
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RootGraphicRaycaster(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UIManager.RootGraphicRaycaster);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C41A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UIEvetSystem(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UIManager.UIEvetSystem);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C42D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_InputModule(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UIManager.InputModule);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C4400
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UICamera(IntPtr L)
    {
        try
        {
            ToLua.PushSealed(L, UIManager.UICamera);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C4538
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_screenOrientationAction(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Action value = (Action)ToLua.CheckDelegate<Action>(L, 2);
            ((UIManager)o).screenOrientationAction = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index screenOrientationAction on a nil value"); }
    }

    // RVA: 0x25C4704
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_focusChangeAction(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Action<bool> value = (Action<bool>)ToLua.CheckDelegate<Action<bool>>(L, 2);
            ((UIManager)o).focusChangeAction = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index focusChangeAction on a nil value"); }
    }

    // RVA: 0x25C4E6C
    public Oz_Framework_UIModule_UIManagerWrap() { }
}
