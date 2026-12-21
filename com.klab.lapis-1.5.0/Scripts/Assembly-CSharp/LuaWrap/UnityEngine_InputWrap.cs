using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.Rendering;

public class UnityEngine_InputWrap
{
    // RVA: 0x24C4614
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("Input");
        L.RegFunction("GetAxis", GetAxis);
        L.RegFunction("GetAxisRaw", GetAxisRaw);
        L.RegFunction("GetButton", GetButton);
        L.RegFunction("GetButtonDown", GetButtonDown);
        L.RegFunction("GetButtonUp", GetButtonUp);
        L.RegFunction("GetMouseButton", GetMouseButton);
        L.RegFunction("GetMouseButtonDown", GetMouseButtonDown);
        L.RegFunction("GetMouseButtonUp", GetMouseButtonUp);
        L.RegFunction("ResetInputAxes", ResetInputAxes);
        L.RegFunction("GetJoystickNames", GetJoystickNames);
        L.RegFunction("GetAccelerationEvent", GetAccelerationEvent);
        L.RegFunction("GetKey", GetKey);
        L.RegFunction("GetKeyUp", GetKeyUp);
        L.RegFunction("GetKeyDown", GetKeyDown);
        L.RegFunction("GetTouch", GetTouch);
        L.RegVar("simulateMouseWithTouches", get_simulateMouseWithTouches, set_simulateMouseWithTouches);
        L.RegVar("anyKey", get_anyKey, null);
        L.RegVar("anyKeyDown", get_anyKeyDown, null);
        L.RegVar("inputString", get_inputString, null);
        L.RegVar("mousePosition", get_mousePosition, null);
        L.RegVar("mouseScrollDelta", get_mouseScrollDelta, null);
        L.RegVar("imeCompositionMode", get_imeCompositionMode, set_imeCompositionMode);
        L.RegVar("compositionString", get_compositionString, null);
        L.RegVar("imeIsSelected", get_imeIsSelected, null);
        L.RegVar("compositionCursorPos", get_compositionCursorPos, set_compositionCursorPos);
        L.RegVar("mousePresent", get_mousePresent, null);
        L.RegVar("touchCount", get_touchCount, null);
        L.RegVar("touchPressureSupported", get_touchPressureSupported, null);
        L.RegVar("stylusTouchSupported", get_stylusTouchSupported, null);
        L.RegVar("touchSupported", get_touchSupported, null);
        L.RegVar("multiTouchEnabled", get_multiTouchEnabled, set_multiTouchEnabled);
        L.RegVar("deviceOrientation", get_deviceOrientation, null);
        L.RegVar("acceleration", get_acceleration, null);
        L.RegVar("compensateSensors", get_compensateSensors, set_compensateSensors);
        L.RegVar("accelerationEventCount", get_accelerationEventCount, null);
        L.RegVar("backButtonLeavesApp", get_backButtonLeavesApp, set_backButtonLeavesApp);
        L.RegVar("compass", get_compass, null);
        L.RegVar("gyro", get_gyro, null);
        L.RegVar("touches", get_touches, null);
        L.RegVar("accelerationEvents", get_accelerationEvents, null);
        L.EndStaticLibs();
    }

    // RVA: 0x24C0548
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAxis(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushnumber(L, Input.GetAxis(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C06D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAxisRaw(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushnumber(L, Input.GetAxisRaw(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C0858
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetButton(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushboolean(L, Input.GetButton(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C09D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetButtonDown(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushboolean(L, Input.GetButtonDown(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C0B50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetButtonUp(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushboolean(L, Input.GetButtonUp(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C0CCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetMouseButton(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushboolean(L, Input.GetMouseButton((int)LuaDLL.luaL_checknumber(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C0E4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetMouseButtonDown(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushboolean(L, Input.GetMouseButtonDown((int)LuaDLL.luaL_checknumber(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C0FCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetMouseButtonUp(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushboolean(L, Input.GetMouseButtonUp((int)LuaDLL.luaL_checknumber(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C114C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetInputAxes(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            Input.ResetInputAxes();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C1278
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetJoystickNames(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            ToLua.Push(L, Input.GetJoystickNames());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C13BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAccelerationEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToLua.PushValue(L, Input.GetAccelerationEvent((int)LuaDLL.luaL_checknumber(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C1540
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetKey(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1 && TypeChecker.CheckTypes<KeyCode>(L, 1))
                LuaDLL.lua_pushboolean(L, Input.GetKey((KeyCode)ToLua.ToObject(L, 1)));
            else if (count == 1 && TypeChecker.CheckTypes<string>(L, 1))
                LuaDLL.lua_pushboolean(L, Input.GetKey(ToLua.ToString(L, 1)));
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Input.GetKey");
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C1848
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetKeyUp(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1 && TypeChecker.CheckTypes<KeyCode>(L, 1))
                LuaDLL.lua_pushboolean(L, Input.GetKeyUp((KeyCode)ToLua.ToObject(L, 1)));
            else if (count == 1 && TypeChecker.CheckTypes<string>(L, 1))
                LuaDLL.lua_pushboolean(L, Input.GetKeyUp(ToLua.ToString(L, 1)));
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Input.GetKeyUp");
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C1B50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetKeyDown(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1 && TypeChecker.CheckTypes<KeyCode>(L, 1))
                LuaDLL.lua_pushboolean(L, Input.GetKeyDown((KeyCode)ToLua.ToObject(L, 1)));
            else if (count == 1 && TypeChecker.CheckTypes<string>(L, 1))
                LuaDLL.lua_pushboolean(L, Input.GetKeyDown(ToLua.ToString(L, 1)));
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Input.GetKeyDown");
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C1E58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTouch(IntPtr L)
    {
        try
        {
            int index = (int)LuaDLL.luaL_checknumber(L, 1);
            int flag = LuaDLL.luaL_optinteger(L, 2, 7);
            ToLua.Push(L, Input.GetTouch(index), flag);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C2014
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_simulateMouseWithTouches(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Input.simulateMouseWithTouches);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C2144
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_anyKey(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Input.anyKey);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C2274
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_anyKeyDown(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Input.anyKeyDown);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C23A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_inputString(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, Input.inputString);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C24D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mousePosition(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Input.mousePosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C262C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mouseScrollDelta(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Input.mouseScrollDelta);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C2770
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_imeCompositionMode(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Input.imeCompositionMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C28B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_compositionString(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, Input.compositionString);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C29E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_imeIsSelected(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Input.imeIsSelected);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C2B18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_compositionCursorPos(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Input.compositionCursorPos);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C2C5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mousePresent(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Input.mousePresent);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C2D8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_touchCount(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, Input.touchCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C2EBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_touchPressureSupported(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Input.touchPressureSupported);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C2FEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_stylusTouchSupported(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Input.stylusTouchSupported);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C311C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_touchSupported(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Input.touchSupported);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C324C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_multiTouchEnabled(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Input.multiTouchEnabled);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C337C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_deviceOrientation(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Input.deviceOrientation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C34C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_acceleration(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Input.acceleration);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C361C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_compensateSensors(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Input.compensateSensors);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C374C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_accelerationEventCount(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, Input.accelerationEventCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C387C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_backButtonLeavesApp(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Input.backButtonLeavesApp);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C39AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_compass(IntPtr L)
    {
        try
        {
            ToLua.PushObject(L, Input.compass);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C3ADC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_gyro(IntPtr L)
    {
        try
        {
            ToLua.PushObject(L, Input.gyro);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C3C0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_touches(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Input.touches);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C3D3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_accelerationEvents(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Input.accelerationEvents);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C3E6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_simulateMouseWithTouches(IntPtr L)
    {
        try
        {
            Input.simulateMouseWithTouches = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C3FA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_imeCompositionMode(IntPtr L)
    {
        try
        {
            Input.imeCompositionMode = (UnityEngine.IMECompositionMode)ToLua.CheckObject(L, 2, typeof(UnityEngine.IMECompositionMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C4148
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_compositionCursorPos(IntPtr L)
    {
        try
        {
            Input.compositionCursorPos = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C4278
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_multiTouchEnabled(IntPtr L)
    {
        try
        {
            Input.multiTouchEnabled = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C43AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_compensateSensors(IntPtr L)
    {
        try
        {
            Input.compensateSensors = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C44E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_backButtonLeavesApp(IntPtr L)
    {
        try
        {
            Input.backButtonLeavesApp = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C51C8
    public UnityEngine_InputWrap() { }
}
