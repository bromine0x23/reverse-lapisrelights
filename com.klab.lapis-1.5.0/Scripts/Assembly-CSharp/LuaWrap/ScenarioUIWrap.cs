// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x194704C
using System;
using System.Collections.Generic;
using LuaInterface;

public class ScenarioUIWrap
{
    // RVA: 0x1946B08
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ScenarioUI), typeof(Module), null);
        L.RegFunction("Init", Init);
        L.RegFunction("Dispose", Dispose);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Controllers", get_Controllers, set_Controllers);
        L.RegVar("Views", get_Views, set_Views);
        L.RegVar("DialogPanel", get_DialogPanel, null);
        L.RegVar("ChapterGroup", get_ChapterGroup, null);
        L.RegVar("Chapter", get_Chapter, null);
        L.RegVar("Switch", get_Switch, null);
        L.RegVar("CG", get_CG, null);
        L.RegVar("Section", get_Section, null);
        L.RegVar("History", get_History, null);
        L.RegVar("controlls", get_controlls, null);
        L.RegVar("cover", get_cover, null);
        L.RegVar("video", get_video, null);
        L.EndClass();
    }

    // RVA: 0x1944D0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioUI obj = (ScenarioUI)ToLua.CheckObject<ScenarioUI>(L, 1);
            obj.Init();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1944EC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Dispose(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioUI obj = (ScenarioUI)ToLua.CheckObject<ScenarioUI>(L, 1);
            obj.Dispose();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1945074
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

    // RVA: 0x19452B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Controllers(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((ScenarioUI)o).Controllers);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Controllers on a nil value"); }
    }

    // RVA: 0x1945460
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Views(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((ScenarioUI)o).Views);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Views on a nil value"); }
    }

    // RVA: 0x1945608
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DialogPanel(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioUI)o).DialogPanel);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DialogPanel on a nil value"); }
    }

    // RVA: 0x19457B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ChapterGroup(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioUI)o).ChapterGroup);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ChapterGroup on a nil value"); }
    }

    // RVA: 0x1945960
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Chapter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioUI)o).Chapter);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Chapter on a nil value"); }
    }

    // RVA: 0x1945B0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Switch(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioUI)o).Switch);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Switch on a nil value"); }
    }

    // RVA: 0x1945CB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CG(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioUI)o).CG);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index CG on a nil value"); }
    }

    // RVA: 0x1945E64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Section(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioUI)o).Section);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Section on a nil value"); }
    }

    // RVA: 0x1946010
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_History(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioUI)o).History);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index History on a nil value"); }
    }

    // RVA: 0x19461BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_controlls(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioUI)o).controlls);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index controlls on a nil value"); }
    }

    // RVA: 0x1946368
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cover(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioUI)o).cover);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index cover on a nil value"); }
    }

    // RVA: 0x1946514
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_video(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioUI)o).video);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index video on a nil value"); }
    }

    // RVA: 0x19466C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Controllers(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioUI)o).Controllers = (List<UIController>)ToLua.CheckObject(L, 2, typeof(List<UIController>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Controllers on a nil value"); }
    }

    // RVA: 0x19468E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Views(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioUI)o).Views = (List<UIView>)ToLua.CheckObject(L, 2, typeof(List<UIView>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Views on a nil value"); }
    }
}
