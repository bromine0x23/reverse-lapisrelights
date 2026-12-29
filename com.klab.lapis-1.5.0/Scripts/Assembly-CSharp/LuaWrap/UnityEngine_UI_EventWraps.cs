// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的包装类（global 命名空间）
//  来源：dump_model.json + IDA ARM64（wrap-batch.json）
// =============================================================================

using System;
using LuaInterface;

public class UnityEngine_UI_Button_ButtonClickedEventWrap
{
    // RVA: 0x1CF8750
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UnityEngine.UI.Button.ButtonClickedEvent),
            typeof(UnityEngine.Events.UnityEvent), null);
        L.RegFunction("New", _CreateUnityEngine_UI_Button_ButtonClickedEvent);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1CF8598
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_UI_Button_ButtonClickedEvent(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                return LuaDLL.luaL_throw(L,
                    "invalid arguments to ctor method: UnityEngine.UI.Button.ButtonClickedEvent.New");
            }
            ToLua.PushObject(L, new UnityEngine.UI.Button.ButtonClickedEvent());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1CF889C
    public UnityEngine_UI_Button_ButtonClickedEventWrap() : base() { }
}

public class UnityEngine_UI_Dropdown_DropdownEventWrap
{
    // RVA: 0x1CFF47C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UnityEngine.UI.Dropdown.DropdownEvent),
            typeof(UnityEngine.Events.UnityEvent<int>), null);
        L.RegFunction("New", _CreateUnityEngine_UI_Dropdown_DropdownEvent);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1CFF2C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_UI_Dropdown_DropdownEvent(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                return LuaDLL.luaL_throw(L,
                    "invalid arguments to ctor method: UnityEngine.UI.Dropdown.DropdownEvent.New");
            }
            ToLua.PushObject(L, new UnityEngine.UI.Dropdown.DropdownEvent());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1CFF5C8
    public UnityEngine_UI_Dropdown_DropdownEventWrap() : base() { }
}

public class UnityEngine_UI_InputField_OnChangeEventWrap
{
    // RVA: 0x21A13D4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UnityEngine.UI.InputField.OnChangeEvent),
            typeof(UnityEngine.Events.UnityEvent<string>), null);
        L.RegFunction("New", _CreateUnityEngine_UI_InputField_OnChangeEvent);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x21A121C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_UI_InputField_OnChangeEvent(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                return LuaDLL.luaL_throw(L,
                    "invalid arguments to ctor method: UnityEngine.UI.InputField.OnChangeEvent.New");
            }
            ToLua.PushObject(L, new UnityEngine.UI.InputField.OnChangeEvent());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x21A1520
    public UnityEngine_UI_InputField_OnChangeEventWrap() : base() { }
}

public class UnityEngine_UI_ScrollRect_ScrollRectEventWrap
{
    // RVA: 0x21B0EB0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UnityEngine.UI.ScrollRect.ScrollRectEvent),
            typeof(UnityEngine.Events.UnityEvent<UnityEngine.Vector2>), null);
        L.RegFunction("New", _CreateUnityEngine_UI_ScrollRect_ScrollRectEvent);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x21B0CF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_UI_ScrollRect_ScrollRectEvent(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                return LuaDLL.luaL_throw(L,
                    "invalid arguments to ctor method: UnityEngine.UI.ScrollRect.ScrollRectEvent.New");
            }
            ToLua.PushObject(L, new UnityEngine.UI.ScrollRect.ScrollRectEvent());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x21B0FFC
    public UnityEngine_UI_ScrollRect_ScrollRectEventWrap() : base() { }
}

public class UnityEngine_UI_Slider_SliderEventWrap
{
    // RVA: 0x21BF55C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UnityEngine.UI.Slider.SliderEvent),
            typeof(UnityEngine.Events.UnityEvent<float>), null);
        L.RegFunction("New", _CreateUnityEngine_UI_Slider_SliderEvent);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x21BF3A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_UI_Slider_SliderEvent(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                return LuaDLL.luaL_throw(L,
                    "invalid arguments to ctor method: UnityEngine.UI.Slider.SliderEvent.New");
            }
            ToLua.PushObject(L, new UnityEngine.UI.Slider.SliderEvent());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x21BF6A8
    public UnityEngine_UI_Slider_SliderEventWrap() : base() { }
}

public class UnityEngine_UI_Toggle_ToggleEventWrap
{
    // RVA: 0x24CA164
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UnityEngine.UI.Toggle.ToggleEvent),
            typeof(UnityEngine.Events.UnityEvent<bool>), null);
        L.RegFunction("New", _CreateUnityEngine_UI_Toggle_ToggleEvent);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x24C9FAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_UI_Toggle_ToggleEvent(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                return LuaDLL.luaL_throw(L,
                    "invalid arguments to ctor method: UnityEngine.UI.Toggle.ToggleEvent.New");
            }
            ToLua.PushObject(L, new UnityEngine.UI.Toggle.ToggleEvent());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x24CA2B0
    public UnityEngine_UI_Toggle_ToggleEventWrap() : base() { }
}

public class UnityEngine_UI_InputField_SubmitEventWrap
{
    // RVA: 0x21A16E0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UnityEngine.UI.InputField.SubmitEvent),
            typeof(UnityEngine.Events.UnityEvent<string>), null);
        L.RegFunction("New", _CreateUnityEngine_UI_InputField_SubmitEvent);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x21A1528
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_UI_InputField_SubmitEvent(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                return LuaDLL.luaL_throw(L,
                    "invalid arguments to ctor method: UnityEngine.UI.InputField.SubmitEvent.New");
            }
            ToLua.PushObject(L, new UnityEngine.UI.InputField.SubmitEvent());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x21A182C
    public UnityEngine_UI_InputField_SubmitEventWrap() : base() { }
}
