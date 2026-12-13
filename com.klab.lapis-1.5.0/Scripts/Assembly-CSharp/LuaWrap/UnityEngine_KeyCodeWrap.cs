// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的包装类：UnityEngine.KeyCode（枚举包装）
//  来源：dump_model.json + IDA ARM64（keycodewrap.json）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_KeyCodeWrap
{
    // RVA: 0x26F140C
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(KeyCode));
        L.RegVar("None", get_None, null);
        L.RegVar("Backspace", get_Backspace, null);
        L.RegVar("Delete", get_Delete, null);
        L.RegVar("Tab", get_Tab, null);
        L.RegVar("Clear", get_Clear, null);
        L.RegVar("Return", get_Return, null);
        L.RegVar("Pause", get_Pause, null);
        L.RegVar("Escape", get_Escape, null);
        L.RegVar("Space", get_Space, null);
        L.RegVar("Keypad0", get_Keypad0, null);
        L.RegVar("Keypad1", get_Keypad1, null);
        L.RegVar("Keypad2", get_Keypad2, null);
        L.RegVar("Keypad3", get_Keypad3, null);
        L.RegVar("Keypad4", get_Keypad4, null);
        L.RegVar("Keypad5", get_Keypad5, null);
        L.RegVar("Keypad6", get_Keypad6, null);
        L.RegVar("Keypad7", get_Keypad7, null);
        L.RegVar("Keypad8", get_Keypad8, null);
        L.RegVar("Keypad9", get_Keypad9, null);
        L.RegVar("KeypadPeriod", get_KeypadPeriod, null);
        L.RegVar("KeypadDivide", get_KeypadDivide, null);
        L.RegVar("KeypadMultiply", get_KeypadMultiply, null);
        L.RegVar("KeypadMinus", get_KeypadMinus, null);
        L.RegVar("KeypadPlus", get_KeypadPlus, null);
        L.RegVar("KeypadEnter", get_KeypadEnter, null);
        L.RegVar("KeypadEquals", get_KeypadEquals, null);
        L.RegVar("UpArrow", get_UpArrow, null);
        L.RegVar("DownArrow", get_DownArrow, null);
        L.RegVar("RightArrow", get_RightArrow, null);
        L.RegVar("LeftArrow", get_LeftArrow, null);
        L.RegVar("Insert", get_Insert, null);
        L.RegVar("Home", get_Home, null);
        L.RegVar("End", get_End, null);
        L.RegVar("PageUp", get_PageUp, null);
        L.RegVar("PageDown", get_PageDown, null);
        L.RegVar("F1", get_F1, null);
        L.RegVar("F2", get_F2, null);
        L.RegVar("F3", get_F3, null);
        L.RegVar("F4", get_F4, null);
        L.RegVar("F5", get_F5, null);
        L.RegVar("F6", get_F6, null);
        L.RegVar("F7", get_F7, null);
        L.RegVar("F8", get_F8, null);
        L.RegVar("F9", get_F9, null);
        L.RegVar("F10", get_F10, null);
        L.RegVar("F11", get_F11, null);
        L.RegVar("F12", get_F12, null);
        L.RegVar("F13", get_F13, null);
        L.RegVar("F14", get_F14, null);
        L.RegVar("F15", get_F15, null);
        L.RegVar("Alpha0", get_Alpha0, null);
        L.RegVar("Alpha1", get_Alpha1, null);
        L.RegVar("Alpha2", get_Alpha2, null);
        L.RegVar("Alpha3", get_Alpha3, null);
        L.RegVar("Alpha4", get_Alpha4, null);
        L.RegVar("Alpha5", get_Alpha5, null);
        L.RegVar("Alpha6", get_Alpha6, null);
        L.RegVar("Alpha7", get_Alpha7, null);
        L.RegVar("Alpha8", get_Alpha8, null);
        L.RegVar("Alpha9", get_Alpha9, null);
        L.RegVar("Exclaim", get_Exclaim, null);
        L.RegVar("DoubleQuote", get_DoubleQuote, null);
        L.RegVar("Hash", get_Hash, null);
        L.RegVar("Dollar", get_Dollar, null);
        L.RegVar("Percent", get_Percent, null);
        L.RegVar("Ampersand", get_Ampersand, null);
        L.RegVar("Quote", get_Quote, null);
        L.RegVar("LeftParen", get_LeftParen, null);
        L.RegVar("RightParen", get_RightParen, null);
        L.RegVar("Asterisk", get_Asterisk, null);
        L.RegVar("Plus", get_Plus, null);
        L.RegVar("Comma", get_Comma, null);
        L.RegVar("Minus", get_Minus, null);
        L.RegVar("Period", get_Period, null);
        L.RegVar("Slash", get_Slash, null);
        L.RegVar("Colon", get_Colon, null);
        L.RegVar("Semicolon", get_Semicolon, null);
        L.RegVar("Less", get_Less, null);
        L.RegVar("Equals", get_Equals, null);
        L.RegVar("Greater", get_Greater, null);
        L.RegVar("Question", get_Question, null);
        L.RegVar("At", get_At, null);
        L.RegVar("LeftBracket", get_LeftBracket, null);
        L.RegVar("Backslash", get_Backslash, null);
        L.RegVar("RightBracket", get_RightBracket, null);
        L.RegVar("Caret", get_Caret, null);
        L.RegVar("Underscore", get_Underscore, null);
        L.RegVar("BackQuote", get_BackQuote, null);
        L.RegVar("A", get_A, null);
        L.RegVar("B", get_B, null);
        L.RegVar("C", get_C, null);
        L.RegVar("D", get_D, null);
        L.RegVar("E", get_E, null);
        L.RegVar("F", get_F, null);
        L.RegVar("G", get_G, null);
        L.RegVar("H", get_H, null);
        L.RegVar("I", get_I, null);
        L.RegVar("J", get_J, null);
        L.RegVar("K", get_K, null);
        L.RegVar("L", get_L, null);
        L.RegVar("M", get_M, null);
        L.RegVar("N", get_N, null);
        L.RegVar("O", get_O, null);
        L.RegVar("P", get_P, null);
        L.RegVar("Q", get_Q, null);
        L.RegVar("R", get_R, null);
        L.RegVar("S", get_S, null);
        L.RegVar("T", get_T, null);
        L.RegVar("U", get_U, null);
        L.RegVar("V", get_V, null);
        L.RegVar("W", get_W, null);
        L.RegVar("X", get_X, null);
        L.RegVar("Y", get_Y, null);
        L.RegVar("Z", get_Z, null);
        L.RegVar("LeftCurlyBracket", get_LeftCurlyBracket, null);
        L.RegVar("Pipe", get_Pipe, null);
        L.RegVar("RightCurlyBracket", get_RightCurlyBracket, null);
        L.RegVar("Tilde", get_Tilde, null);
        L.RegVar("Numlock", get_Numlock, null);
        L.RegVar("CapsLock", get_CapsLock, null);
        L.RegVar("ScrollLock", get_ScrollLock, null);
        L.RegVar("RightShift", get_RightShift, null);
        L.RegVar("LeftShift", get_LeftShift, null);
        L.RegVar("RightControl", get_RightControl, null);
        L.RegVar("LeftControl", get_LeftControl, null);
        L.RegVar("RightAlt", get_RightAlt, null);
        L.RegVar("LeftAlt", get_LeftAlt, null);
        L.RegVar("LeftCommand", get_LeftCommand, null);
        L.RegVar("LeftApple", get_LeftApple, null);
        L.RegVar("LeftWindows", get_LeftWindows, null);
        L.RegVar("RightCommand", get_RightCommand, null);
        L.RegVar("RightApple", get_RightApple, null);
        L.RegVar("RightWindows", get_RightWindows, null);
        L.RegVar("AltGr", get_AltGr, null);
        L.RegVar("Help", get_Help, null);
        L.RegVar("Print", get_Print, null);
        L.RegVar("SysReq", get_SysReq, null);
        L.RegVar("Break", get_Break, null);
        L.RegVar("Menu", get_Menu, null);
        L.RegVar("Mouse0", get_Mouse0, null);
        L.RegVar("Mouse1", get_Mouse1, null);
        L.RegVar("Mouse2", get_Mouse2, null);
        L.RegVar("Mouse3", get_Mouse3, null);
        L.RegVar("Mouse4", get_Mouse4, null);
        L.RegVar("Mouse5", get_Mouse5, null);
        L.RegVar("Mouse6", get_Mouse6, null);
        L.RegVar("JoystickButton0", get_JoystickButton0, null);
        L.RegVar("JoystickButton1", get_JoystickButton1, null);
        L.RegVar("JoystickButton2", get_JoystickButton2, null);
        L.RegVar("JoystickButton3", get_JoystickButton3, null);
        L.RegVar("JoystickButton4", get_JoystickButton4, null);
        L.RegVar("JoystickButton5", get_JoystickButton5, null);
        L.RegVar("JoystickButton6", get_JoystickButton6, null);
        L.RegVar("JoystickButton7", get_JoystickButton7, null);
        L.RegVar("JoystickButton8", get_JoystickButton8, null);
        L.RegVar("JoystickButton9", get_JoystickButton9, null);
        L.RegVar("JoystickButton10", get_JoystickButton10, null);
        L.RegVar("JoystickButton11", get_JoystickButton11, null);
        L.RegVar("JoystickButton12", get_JoystickButton12, null);
        L.RegVar("JoystickButton13", get_JoystickButton13, null);
        L.RegVar("JoystickButton14", get_JoystickButton14, null);
        L.RegVar("JoystickButton15", get_JoystickButton15, null);
        L.RegVar("JoystickButton16", get_JoystickButton16, null);
        L.RegVar("JoystickButton17", get_JoystickButton17, null);
        L.RegVar("JoystickButton18", get_JoystickButton18, null);
        L.RegVar("JoystickButton19", get_JoystickButton19, null);
        L.RegVar("Joystick1Button0", get_Joystick1Button0, null);
        L.RegVar("Joystick1Button1", get_Joystick1Button1, null);
        L.RegVar("Joystick1Button2", get_Joystick1Button2, null);
        L.RegVar("Joystick1Button3", get_Joystick1Button3, null);
        L.RegVar("Joystick1Button4", get_Joystick1Button4, null);
        L.RegVar("Joystick1Button5", get_Joystick1Button5, null);
        L.RegVar("Joystick1Button6", get_Joystick1Button6, null);
        L.RegVar("Joystick1Button7", get_Joystick1Button7, null);
        L.RegVar("Joystick1Button8", get_Joystick1Button8, null);
        L.RegVar("Joystick1Button9", get_Joystick1Button9, null);
        L.RegVar("Joystick1Button10", get_Joystick1Button10, null);
        L.RegVar("Joystick1Button11", get_Joystick1Button11, null);
        L.RegVar("Joystick1Button12", get_Joystick1Button12, null);
        L.RegVar("Joystick1Button13", get_Joystick1Button13, null);
        L.RegVar("Joystick1Button14", get_Joystick1Button14, null);
        L.RegVar("Joystick1Button15", get_Joystick1Button15, null);
        L.RegVar("Joystick1Button16", get_Joystick1Button16, null);
        L.RegVar("Joystick1Button17", get_Joystick1Button17, null);
        L.RegVar("Joystick1Button18", get_Joystick1Button18, null);
        L.RegVar("Joystick1Button19", get_Joystick1Button19, null);
        L.RegVar("Joystick2Button0", get_Joystick2Button0, null);
        L.RegVar("Joystick2Button1", get_Joystick2Button1, null);
        L.RegVar("Joystick2Button2", get_Joystick2Button2, null);
        L.RegVar("Joystick2Button3", get_Joystick2Button3, null);
        L.RegVar("Joystick2Button4", get_Joystick2Button4, null);
        L.RegVar("Joystick2Button5", get_Joystick2Button5, null);
        L.RegVar("Joystick2Button6", get_Joystick2Button6, null);
        L.RegVar("Joystick2Button7", get_Joystick2Button7, null);
        L.RegVar("Joystick2Button8", get_Joystick2Button8, null);
        L.RegVar("Joystick2Button9", get_Joystick2Button9, null);
        L.RegVar("Joystick2Button10", get_Joystick2Button10, null);
        L.RegVar("Joystick2Button11", get_Joystick2Button11, null);
        L.RegVar("Joystick2Button12", get_Joystick2Button12, null);
        L.RegVar("Joystick2Button13", get_Joystick2Button13, null);
        L.RegVar("Joystick2Button14", get_Joystick2Button14, null);
        L.RegVar("Joystick2Button15", get_Joystick2Button15, null);
        L.RegVar("Joystick2Button16", get_Joystick2Button16, null);
        L.RegVar("Joystick2Button17", get_Joystick2Button17, null);
        L.RegVar("Joystick2Button18", get_Joystick2Button18, null);
        L.RegVar("Joystick2Button19", get_Joystick2Button19, null);
        L.RegVar("Joystick3Button0", get_Joystick3Button0, null);
        L.RegVar("Joystick3Button1", get_Joystick3Button1, null);
        L.RegVar("Joystick3Button2", get_Joystick3Button2, null);
        L.RegVar("Joystick3Button3", get_Joystick3Button3, null);
        L.RegVar("Joystick3Button4", get_Joystick3Button4, null);
        L.RegVar("Joystick3Button5", get_Joystick3Button5, null);
        L.RegVar("Joystick3Button6", get_Joystick3Button6, null);
        L.RegVar("Joystick3Button7", get_Joystick3Button7, null);
        L.RegVar("Joystick3Button8", get_Joystick3Button8, null);
        L.RegVar("Joystick3Button9", get_Joystick3Button9, null);
        L.RegVar("Joystick3Button10", get_Joystick3Button10, null);
        L.RegVar("Joystick3Button11", get_Joystick3Button11, null);
        L.RegVar("Joystick3Button12", get_Joystick3Button12, null);
        L.RegVar("Joystick3Button13", get_Joystick3Button13, null);
        L.RegVar("Joystick3Button14", get_Joystick3Button14, null);
        L.RegVar("Joystick3Button15", get_Joystick3Button15, null);
        L.RegVar("Joystick3Button16", get_Joystick3Button16, null);
        L.RegVar("Joystick3Button17", get_Joystick3Button17, null);
        L.RegVar("Joystick3Button18", get_Joystick3Button18, null);
        L.RegVar("Joystick3Button19", get_Joystick3Button19, null);
        L.RegVar("Joystick4Button0", get_Joystick4Button0, null);
        L.RegVar("Joystick4Button1", get_Joystick4Button1, null);
        L.RegVar("Joystick4Button2", get_Joystick4Button2, null);
        L.RegVar("Joystick4Button3", get_Joystick4Button3, null);
        L.RegVar("Joystick4Button4", get_Joystick4Button4, null);
        L.RegVar("Joystick4Button5", get_Joystick4Button5, null);
        L.RegVar("Joystick4Button6", get_Joystick4Button6, null);
        L.RegVar("Joystick4Button7", get_Joystick4Button7, null);
        L.RegVar("Joystick4Button8", get_Joystick4Button8, null);
        L.RegVar("Joystick4Button9", get_Joystick4Button9, null);
        L.RegVar("Joystick4Button10", get_Joystick4Button10, null);
        L.RegVar("Joystick4Button11", get_Joystick4Button11, null);
        L.RegVar("Joystick4Button12", get_Joystick4Button12, null);
        L.RegVar("Joystick4Button13", get_Joystick4Button13, null);
        L.RegVar("Joystick4Button14", get_Joystick4Button14, null);
        L.RegVar("Joystick4Button15", get_Joystick4Button15, null);
        L.RegVar("Joystick4Button16", get_Joystick4Button16, null);
        L.RegVar("Joystick4Button17", get_Joystick4Button17, null);
        L.RegVar("Joystick4Button18", get_Joystick4Button18, null);
        L.RegVar("Joystick4Button19", get_Joystick4Button19, null);
        L.RegVar("Joystick5Button0", get_Joystick5Button0, null);
        L.RegVar("Joystick5Button1", get_Joystick5Button1, null);
        L.RegVar("Joystick5Button2", get_Joystick5Button2, null);
        L.RegVar("Joystick5Button3", get_Joystick5Button3, null);
        L.RegVar("Joystick5Button4", get_Joystick5Button4, null);
        L.RegVar("Joystick5Button5", get_Joystick5Button5, null);
        L.RegVar("Joystick5Button6", get_Joystick5Button6, null);
        L.RegVar("Joystick5Button7", get_Joystick5Button7, null);
        L.RegVar("Joystick5Button8", get_Joystick5Button8, null);
        L.RegVar("Joystick5Button9", get_Joystick5Button9, null);
        L.RegVar("Joystick5Button10", get_Joystick5Button10, null);
        L.RegVar("Joystick5Button11", get_Joystick5Button11, null);
        L.RegVar("Joystick5Button12", get_Joystick5Button12, null);
        L.RegVar("Joystick5Button13", get_Joystick5Button13, null);
        L.RegVar("Joystick5Button14", get_Joystick5Button14, null);
        L.RegVar("Joystick5Button15", get_Joystick5Button15, null);
        L.RegVar("Joystick5Button16", get_Joystick5Button16, null);
        L.RegVar("Joystick5Button17", get_Joystick5Button17, null);
        L.RegVar("Joystick5Button18", get_Joystick5Button18, null);
        L.RegVar("Joystick5Button19", get_Joystick5Button19, null);
        L.RegVar("Joystick6Button0", get_Joystick6Button0, null);
        L.RegVar("Joystick6Button1", get_Joystick6Button1, null);
        L.RegVar("Joystick6Button2", get_Joystick6Button2, null);
        L.RegVar("Joystick6Button3", get_Joystick6Button3, null);
        L.RegVar("Joystick6Button4", get_Joystick6Button4, null);
        L.RegVar("Joystick6Button5", get_Joystick6Button5, null);
        L.RegVar("Joystick6Button6", get_Joystick6Button6, null);
        L.RegVar("Joystick6Button7", get_Joystick6Button7, null);
        L.RegVar("Joystick6Button8", get_Joystick6Button8, null);
        L.RegVar("Joystick6Button9", get_Joystick6Button9, null);
        L.RegVar("Joystick6Button10", get_Joystick6Button10, null);
        L.RegVar("Joystick6Button11", get_Joystick6Button11, null);
        L.RegVar("Joystick6Button12", get_Joystick6Button12, null);
        L.RegVar("Joystick6Button13", get_Joystick6Button13, null);
        L.RegVar("Joystick6Button14", get_Joystick6Button14, null);
        L.RegVar("Joystick6Button15", get_Joystick6Button15, null);
        L.RegVar("Joystick6Button16", get_Joystick6Button16, null);
        L.RegVar("Joystick6Button17", get_Joystick6Button17, null);
        L.RegVar("Joystick6Button18", get_Joystick6Button18, null);
        L.RegVar("Joystick6Button19", get_Joystick6Button19, null);
        L.RegVar("Joystick7Button0", get_Joystick7Button0, null);
        L.RegVar("Joystick7Button1", get_Joystick7Button1, null);
        L.RegVar("Joystick7Button2", get_Joystick7Button2, null);
        L.RegVar("Joystick7Button3", get_Joystick7Button3, null);
        L.RegVar("Joystick7Button4", get_Joystick7Button4, null);
        L.RegVar("Joystick7Button5", get_Joystick7Button5, null);
        L.RegVar("Joystick7Button6", get_Joystick7Button6, null);
        L.RegVar("Joystick7Button7", get_Joystick7Button7, null);
        L.RegVar("Joystick7Button8", get_Joystick7Button8, null);
        L.RegVar("Joystick7Button9", get_Joystick7Button9, null);
        L.RegVar("Joystick7Button10", get_Joystick7Button10, null);
        L.RegVar("Joystick7Button11", get_Joystick7Button11, null);
        L.RegVar("Joystick7Button12", get_Joystick7Button12, null);
        L.RegVar("Joystick7Button13", get_Joystick7Button13, null);
        L.RegVar("Joystick7Button14", get_Joystick7Button14, null);
        L.RegVar("Joystick7Button15", get_Joystick7Button15, null);
        L.RegVar("Joystick7Button16", get_Joystick7Button16, null);
        L.RegVar("Joystick7Button17", get_Joystick7Button17, null);
        L.RegVar("Joystick7Button18", get_Joystick7Button18, null);
        L.RegVar("Joystick7Button19", get_Joystick7Button19, null);
        L.RegVar("Joystick8Button0", get_Joystick8Button0, null);
        L.RegVar("Joystick8Button1", get_Joystick8Button1, null);
        L.RegVar("Joystick8Button2", get_Joystick8Button2, null);
        L.RegVar("Joystick8Button3", get_Joystick8Button3, null);
        L.RegVar("Joystick8Button4", get_Joystick8Button4, null);
        L.RegVar("Joystick8Button5", get_Joystick8Button5, null);
        L.RegVar("Joystick8Button6", get_Joystick8Button6, null);
        L.RegVar("Joystick8Button7", get_Joystick8Button7, null);
        L.RegVar("Joystick8Button8", get_Joystick8Button8, null);
        L.RegVar("Joystick8Button9", get_Joystick8Button9, null);
        L.RegVar("Joystick8Button10", get_Joystick8Button10, null);
        L.RegVar("Joystick8Button11", get_Joystick8Button11, null);
        L.RegVar("Joystick8Button12", get_Joystick8Button12, null);
        L.RegVar("Joystick8Button13", get_Joystick8Button13, null);
        L.RegVar("Joystick8Button14", get_Joystick8Button14, null);
        L.RegVar("Joystick8Button15", get_Joystick8Button15, null);
        L.RegVar("Joystick8Button16", get_Joystick8Button16, null);
        L.RegVar("Joystick8Button17", get_Joystick8Button17, null);
        L.RegVar("Joystick8Button18", get_Joystick8Button18, null);
        L.RegVar("Joystick8Button19", get_Joystick8Button19, null);
        L.EndEnum();
        TypeTraits<KeyCode>.Check = CheckType;
        StackTraits<KeyCode>.Push = Push;
    }

    // RVA: 0x26F6C50
    private static void Push(IntPtr L, KeyCode arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x26F6CEC
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(KeyCode), L, pos);
    }

    // RVA: 0x26E4780
    private static int get_None(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.None);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E481C
    private static int get_Backspace(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Backspace);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E48BC
    private static int get_Delete(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Delete);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E495C
    private static int get_Tab(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Tab);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E49FC
    private static int get_Clear(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Clear);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E4A9C
    private static int get_Return(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Return);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E4B3C
    private static int get_Pause(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Pause);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E4BDC
    private static int get_Escape(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Escape);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E4C7C
    private static int get_Space(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Space);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E4D1C
    private static int get_Keypad0(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Keypad0);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E4DBC
    private static int get_Keypad1(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Keypad1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E4E5C
    private static int get_Keypad2(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Keypad2);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E4EFC
    private static int get_Keypad3(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Keypad3);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E4F9C
    private static int get_Keypad4(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Keypad4);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E503C
    private static int get_Keypad5(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Keypad5);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E50DC
    private static int get_Keypad6(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Keypad6);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E517C
    private static int get_Keypad7(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Keypad7);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E521C
    private static int get_Keypad8(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Keypad8);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E52BC
    private static int get_Keypad9(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Keypad9);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E535C
    private static int get_KeypadPeriod(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.KeypadPeriod);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E53FC
    private static int get_KeypadDivide(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.KeypadDivide);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E549C
    private static int get_KeypadMultiply(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.KeypadMultiply);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E553C
    private static int get_KeypadMinus(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.KeypadMinus);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E55DC
    private static int get_KeypadPlus(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.KeypadPlus);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E567C
    private static int get_KeypadEnter(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.KeypadEnter);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E571C
    private static int get_KeypadEquals(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.KeypadEquals);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E57BC
    private static int get_UpArrow(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.UpArrow);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E585C
    private static int get_DownArrow(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.DownArrow);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E58FC
    private static int get_RightArrow(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.RightArrow);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E599C
    private static int get_LeftArrow(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.LeftArrow);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E5A3C
    private static int get_Insert(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Insert);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E5ADC
    private static int get_Home(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Home);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E5B7C
    private static int get_End(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.End);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E5C1C
    private static int get_PageUp(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.PageUp);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E5CBC
    private static int get_PageDown(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.PageDown);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E5D5C
    private static int get_F1(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.F1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E5DFC
    private static int get_F2(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.F2);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E5E9C
    private static int get_F3(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.F3);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E5F3C
    private static int get_F4(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.F4);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E5FDC
    private static int get_F5(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.F5);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E607C
    private static int get_F6(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.F6);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E611C
    private static int get_F7(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.F7);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E61BC
    private static int get_F8(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.F8);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E625C
    private static int get_F9(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.F9);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E62FC
    private static int get_F10(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.F10);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E639C
    private static int get_F11(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.F11);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E643C
    private static int get_F12(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.F12);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E64DC
    private static int get_F13(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.F13);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E657C
    private static int get_F14(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.F14);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E661C
    private static int get_F15(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.F15);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E66BC
    private static int get_Alpha0(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Alpha0);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E675C
    private static int get_Alpha1(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Alpha1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E67FC
    private static int get_Alpha2(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Alpha2);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E689C
    private static int get_Alpha3(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Alpha3);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E693C
    private static int get_Alpha4(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Alpha4);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E69DC
    private static int get_Alpha5(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Alpha5);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E6A7C
    private static int get_Alpha6(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Alpha6);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E6B1C
    private static int get_Alpha7(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Alpha7);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E6BBC
    private static int get_Alpha8(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Alpha8);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E6C5C
    private static int get_Alpha9(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Alpha9);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E6CFC
    private static int get_Exclaim(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Exclaim);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E6D9C
    private static int get_DoubleQuote(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.DoubleQuote);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E6E3C
    private static int get_Hash(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Hash);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E6EDC
    private static int get_Dollar(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Dollar);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E6F7C
    private static int get_Percent(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Percent);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E701C
    private static int get_Ampersand(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Ampersand);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E70BC
    private static int get_Quote(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Quote);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E715C
    private static int get_LeftParen(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.LeftParen);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E71FC
    private static int get_RightParen(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.RightParen);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E729C
    private static int get_Asterisk(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Asterisk);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E733C
    private static int get_Plus(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Plus);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E73DC
    private static int get_Comma(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Comma);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E747C
    private static int get_Minus(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Minus);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E751C
    private static int get_Period(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Period);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E75BC
    private static int get_Slash(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Slash);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E765C
    private static int get_Colon(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Colon);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E76FC
    private static int get_Semicolon(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Semicolon);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E779C
    private static int get_Less(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Less);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E783C
    private static int get_Equals(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Equals);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E78DC
    private static int get_Greater(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Greater);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E797C
    private static int get_Question(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Question);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E7A1C
    private static int get_At(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.At);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E7ABC
    private static int get_LeftBracket(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.LeftBracket);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E7B5C
    private static int get_Backslash(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Backslash);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E7BFC
    private static int get_RightBracket(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.RightBracket);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E7C9C
    private static int get_Caret(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Caret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E7D3C
    private static int get_Underscore(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Underscore);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E7DDC
    private static int get_BackQuote(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.BackQuote);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E7E7C
    private static int get_A(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.A);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E7F1C
    private static int get_B(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.B);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E7FBC
    private static int get_C(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.C);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E805C
    private static int get_D(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.D);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E80FC
    private static int get_E(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.E);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E819C
    private static int get_F(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.F);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E823C
    private static int get_G(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.G);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E82DC
    private static int get_H(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.H);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E837C
    private static int get_I(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.I);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E841C
    private static int get_J(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.J);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E84BC
    private static int get_K(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.K);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E855C
    private static int get_L(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.L);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E85FC
    private static int get_M(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.M);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E869C
    private static int get_N(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.N);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E873C
    private static int get_O(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.O);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E87DC
    private static int get_P(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.P);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E887C
    private static int get_Q(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Q);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E891C
    private static int get_R(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.R);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E89BC
    private static int get_S(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.S);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E8A5C
    private static int get_T(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.T);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E8AFC
    private static int get_U(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.U);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E8B9C
    private static int get_V(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.V);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E8C3C
    private static int get_W(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.W);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E8CDC
    private static int get_X(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.X);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E8D7C
    private static int get_Y(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Y);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E8E1C
    private static int get_Z(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Z);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E8EBC
    private static int get_LeftCurlyBracket(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.LeftCurlyBracket);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E8F5C
    private static int get_Pipe(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Pipe);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E8FFC
    private static int get_RightCurlyBracket(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.RightCurlyBracket);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E909C
    private static int get_Tilde(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Tilde);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E913C
    private static int get_Numlock(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Numlock);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E91DC
    private static int get_CapsLock(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.CapsLock);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E927C
    private static int get_ScrollLock(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.ScrollLock);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E931C
    private static int get_RightShift(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.RightShift);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E93BC
    private static int get_LeftShift(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.LeftShift);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E945C
    private static int get_RightControl(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.RightControl);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E94FC
    private static int get_LeftControl(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.LeftControl);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E959C
    private static int get_RightAlt(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.RightAlt);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E963C
    private static int get_LeftAlt(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.LeftAlt);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E96DC
    private static int get_LeftCommand(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.LeftCommand);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E977C
    private static int get_LeftApple(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.LeftApple);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E981C
    private static int get_LeftWindows(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.LeftWindows);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E98BC
    private static int get_RightCommand(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.RightCommand);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E995C
    private static int get_RightApple(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.RightApple);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E99FC
    private static int get_RightWindows(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.RightWindows);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E9A9C
    private static int get_AltGr(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.AltGr);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E9B3C
    private static int get_Help(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Help);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E9BDC
    private static int get_Print(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Print);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E9C7C
    private static int get_SysReq(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.SysReq);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E9D1C
    private static int get_Break(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Break);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E9DBC
    private static int get_Menu(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Menu);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E9E5C
    private static int get_Mouse0(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Mouse0);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E9EFC
    private static int get_Mouse1(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Mouse1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26E9F9C
    private static int get_Mouse2(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Mouse2);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EA03C
    private static int get_Mouse3(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Mouse3);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EA0DC
    private static int get_Mouse4(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Mouse4);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EA17C
    private static int get_Mouse5(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Mouse5);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EA21C
    private static int get_Mouse6(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Mouse6);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EA2BC
    private static int get_JoystickButton0(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton0);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EA35C
    private static int get_JoystickButton1(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EA3FC
    private static int get_JoystickButton2(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton2);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EA49C
    private static int get_JoystickButton3(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton3);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EA53C
    private static int get_JoystickButton4(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton4);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EA5DC
    private static int get_JoystickButton5(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton5);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EA67C
    private static int get_JoystickButton6(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton6);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EA71C
    private static int get_JoystickButton7(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton7);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EA7BC
    private static int get_JoystickButton8(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton8);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EA85C
    private static int get_JoystickButton9(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton9);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EA8FC
    private static int get_JoystickButton10(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton10);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EA99C
    private static int get_JoystickButton11(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton11);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EAA3C
    private static int get_JoystickButton12(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton12);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EAADC
    private static int get_JoystickButton13(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton13);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EAB7C
    private static int get_JoystickButton14(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton14);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EAC1C
    private static int get_JoystickButton15(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton15);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EACBC
    private static int get_JoystickButton16(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton16);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EAD5C
    private static int get_JoystickButton17(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton17);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EADFC
    private static int get_JoystickButton18(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton18);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EAE9C
    private static int get_JoystickButton19(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.JoystickButton19);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EAF3C
    private static int get_Joystick1Button0(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button0);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EAFDC
    private static int get_Joystick1Button1(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EB07C
    private static int get_Joystick1Button2(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button2);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EB11C
    private static int get_Joystick1Button3(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button3);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EB1BC
    private static int get_Joystick1Button4(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button4);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EB25C
    private static int get_Joystick1Button5(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button5);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EB2FC
    private static int get_Joystick1Button6(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button6);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EB39C
    private static int get_Joystick1Button7(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button7);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EB43C
    private static int get_Joystick1Button8(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button8);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EB4DC
    private static int get_Joystick1Button9(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button9);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EB57C
    private static int get_Joystick1Button10(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button10);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EB61C
    private static int get_Joystick1Button11(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button11);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EB6BC
    private static int get_Joystick1Button12(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button12);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EB75C
    private static int get_Joystick1Button13(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button13);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EB7FC
    private static int get_Joystick1Button14(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button14);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EB89C
    private static int get_Joystick1Button15(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button15);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EB93C
    private static int get_Joystick1Button16(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button16);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EB9DC
    private static int get_Joystick1Button17(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button17);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EBA7C
    private static int get_Joystick1Button18(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button18);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EBB1C
    private static int get_Joystick1Button19(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick1Button19);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EBBBC
    private static int get_Joystick2Button0(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button0);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EBC5C
    private static int get_Joystick2Button1(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EBCFC
    private static int get_Joystick2Button2(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button2);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EBD9C
    private static int get_Joystick2Button3(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button3);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EBE3C
    private static int get_Joystick2Button4(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button4);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EBEDC
    private static int get_Joystick2Button5(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button5);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EBF7C
    private static int get_Joystick2Button6(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button6);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EC01C
    private static int get_Joystick2Button7(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button7);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EC0BC
    private static int get_Joystick2Button8(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button8);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EC15C
    private static int get_Joystick2Button9(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button9);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EC1FC
    private static int get_Joystick2Button10(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button10);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EC29C
    private static int get_Joystick2Button11(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button11);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EC33C
    private static int get_Joystick2Button12(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button12);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EC3DC
    private static int get_Joystick2Button13(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button13);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EC47C
    private static int get_Joystick2Button14(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button14);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EC51C
    private static int get_Joystick2Button15(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button15);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EC5BC
    private static int get_Joystick2Button16(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button16);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EC65C
    private static int get_Joystick2Button17(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button17);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EC6FC
    private static int get_Joystick2Button18(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button18);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EC79C
    private static int get_Joystick2Button19(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick2Button19);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EC83C
    private static int get_Joystick3Button0(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button0);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EC8DC
    private static int get_Joystick3Button1(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EC97C
    private static int get_Joystick3Button2(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button2);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ECA1C
    private static int get_Joystick3Button3(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button3);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ECABC
    private static int get_Joystick3Button4(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button4);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ECB5C
    private static int get_Joystick3Button5(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button5);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ECBFC
    private static int get_Joystick3Button6(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button6);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ECC9C
    private static int get_Joystick3Button7(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button7);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ECD3C
    private static int get_Joystick3Button8(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button8);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ECDDC
    private static int get_Joystick3Button9(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button9);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ECE7C
    private static int get_Joystick3Button10(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button10);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ECF1C
    private static int get_Joystick3Button11(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button11);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ECFBC
    private static int get_Joystick3Button12(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button12);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ED05C
    private static int get_Joystick3Button13(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button13);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ED0FC
    private static int get_Joystick3Button14(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button14);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ED19C
    private static int get_Joystick3Button15(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button15);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ED23C
    private static int get_Joystick3Button16(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button16);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ED2DC
    private static int get_Joystick3Button17(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button17);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ED37C
    private static int get_Joystick3Button18(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button18);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ED41C
    private static int get_Joystick3Button19(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick3Button19);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ED4BC
    private static int get_Joystick4Button0(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button0);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ED55C
    private static int get_Joystick4Button1(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ED5FC
    private static int get_Joystick4Button2(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button2);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ED69C
    private static int get_Joystick4Button3(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button3);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ED73C
    private static int get_Joystick4Button4(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button4);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ED7DC
    private static int get_Joystick4Button5(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button5);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ED87C
    private static int get_Joystick4Button6(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button6);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ED91C
    private static int get_Joystick4Button7(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button7);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26ED9BC
    private static int get_Joystick4Button8(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button8);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EDA5C
    private static int get_Joystick4Button9(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button9);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EDAFC
    private static int get_Joystick4Button10(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button10);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EDB9C
    private static int get_Joystick4Button11(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button11);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EDC3C
    private static int get_Joystick4Button12(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button12);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EDCDC
    private static int get_Joystick4Button13(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button13);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EDD7C
    private static int get_Joystick4Button14(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button14);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EDE1C
    private static int get_Joystick4Button15(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button15);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EDEBC
    private static int get_Joystick4Button16(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button16);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EDF5C
    private static int get_Joystick4Button17(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button17);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EDFFC
    private static int get_Joystick4Button18(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button18);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EE09C
    private static int get_Joystick4Button19(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick4Button19);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EE13C
    private static int get_Joystick5Button0(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button0);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EE1DC
    private static int get_Joystick5Button1(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EE27C
    private static int get_Joystick5Button2(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button2);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EE31C
    private static int get_Joystick5Button3(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button3);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EE3BC
    private static int get_Joystick5Button4(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button4);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EE45C
    private static int get_Joystick5Button5(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button5);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EE4FC
    private static int get_Joystick5Button6(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button6);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EE59C
    private static int get_Joystick5Button7(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button7);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EE63C
    private static int get_Joystick5Button8(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button8);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EE6DC
    private static int get_Joystick5Button9(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button9);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EE77C
    private static int get_Joystick5Button10(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button10);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EE81C
    private static int get_Joystick5Button11(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button11);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EE8BC
    private static int get_Joystick5Button12(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button12);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EE95C
    private static int get_Joystick5Button13(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button13);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EE9FC
    private static int get_Joystick5Button14(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button14);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EEA9C
    private static int get_Joystick5Button15(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button15);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EEB3C
    private static int get_Joystick5Button16(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button16);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EEBDC
    private static int get_Joystick5Button17(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button17);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EEC7C
    private static int get_Joystick5Button18(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button18);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EED1C
    private static int get_Joystick5Button19(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick5Button19);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EEDBC
    private static int get_Joystick6Button0(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button0);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EEE5C
    private static int get_Joystick6Button1(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EEEFC
    private static int get_Joystick6Button2(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button2);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EEF9C
    private static int get_Joystick6Button3(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button3);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EF03C
    private static int get_Joystick6Button4(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button4);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EF0DC
    private static int get_Joystick6Button5(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button5);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EF17C
    private static int get_Joystick6Button6(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button6);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EF21C
    private static int get_Joystick6Button7(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button7);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EF2BC
    private static int get_Joystick6Button8(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button8);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EF35C
    private static int get_Joystick6Button9(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button9);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EF3FC
    private static int get_Joystick6Button10(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button10);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EF49C
    private static int get_Joystick6Button11(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button11);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EF53C
    private static int get_Joystick6Button12(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button12);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EF5DC
    private static int get_Joystick6Button13(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button13);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EF67C
    private static int get_Joystick6Button14(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button14);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EF71C
    private static int get_Joystick6Button15(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button15);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EF7BC
    private static int get_Joystick6Button16(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button16);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EF85C
    private static int get_Joystick6Button17(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button17);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EF8FC
    private static int get_Joystick6Button18(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button18);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EF99C
    private static int get_Joystick6Button19(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick6Button19);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EFA3C
    private static int get_Joystick7Button0(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button0);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EFADC
    private static int get_Joystick7Button1(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EFB7C
    private static int get_Joystick7Button2(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button2);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EFC1C
    private static int get_Joystick7Button3(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button3);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EFCBC
    private static int get_Joystick7Button4(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button4);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EFD5C
    private static int get_Joystick7Button5(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button5);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EFDFC
    private static int get_Joystick7Button6(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button6);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EFE9C
    private static int get_Joystick7Button7(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button7);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EFF3C
    private static int get_Joystick7Button8(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button8);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26EFFDC
    private static int get_Joystick7Button9(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button9);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F007C
    private static int get_Joystick7Button10(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button10);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F011C
    private static int get_Joystick7Button11(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button11);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F01BC
    private static int get_Joystick7Button12(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button12);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F025C
    private static int get_Joystick7Button13(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button13);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F02FC
    private static int get_Joystick7Button14(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button14);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F039C
    private static int get_Joystick7Button15(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button15);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F043C
    private static int get_Joystick7Button16(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button16);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F04DC
    private static int get_Joystick7Button17(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button17);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F057C
    private static int get_Joystick7Button18(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button18);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F061C
    private static int get_Joystick7Button19(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick7Button19);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F06BC
    private static int get_Joystick8Button0(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button0);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F075C
    private static int get_Joystick8Button1(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F07FC
    private static int get_Joystick8Button2(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button2);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F089C
    private static int get_Joystick8Button3(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button3);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F093C
    private static int get_Joystick8Button4(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button4);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F09DC
    private static int get_Joystick8Button5(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button5);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F0A7C
    private static int get_Joystick8Button6(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button6);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F0B1C
    private static int get_Joystick8Button7(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button7);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F0BBC
    private static int get_Joystick8Button8(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button8);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F0C5C
    private static int get_Joystick8Button9(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button9);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F0CFC
    private static int get_Joystick8Button10(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button10);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F0D9C
    private static int get_Joystick8Button11(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button11);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F0E3C
    private static int get_Joystick8Button12(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button12);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F0EDC
    private static int get_Joystick8Button13(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button13);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F0F7C
    private static int get_Joystick8Button14(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button14);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F101C
    private static int get_Joystick8Button15(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button15);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F10BC
    private static int get_Joystick8Button16(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button16);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F115C
    private static int get_Joystick8Button17(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button17);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F11FC
    private static int get_Joystick8Button18(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button18);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F129C
    private static int get_Joystick8Button19(IntPtr L)
    {
        try
        {
            ToLua.Push(L, KeyCode.Joystick8Button19);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F133C
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            KeyCode e = (KeyCode)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F6DA8
    public UnityEngine_KeyCodeWrap() : base() { }
}
