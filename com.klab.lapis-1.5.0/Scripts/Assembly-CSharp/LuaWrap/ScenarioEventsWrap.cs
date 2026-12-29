// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1B7FC34
using System;
using System.Collections.Generic;
using LuaInterface;
using Oz.Timeline;
using SeanLib.Core.Event;
using UnityEngine;

public class ScenarioEventsWrap
{
    // RVA: 0x1B7F3A0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ScenarioEvents), typeof(Module), null);
        L.RegFunction("ShowEvents", ShowEvents);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("OnClickDialog", get_OnClickDialog, set_OnClickDialog);
        L.RegVar("OnRefreshDialogData", get_OnRefreshDialogData, set_OnRefreshDialogData);
        L.RegVar("OnClickSkip", get_OnClickSkip, set_OnClickSkip);
        L.RegVar("OnClickSkipAll", get_OnClickSkipAll, set_OnClickSkipAll);
        L.RegVar("OnCheckAuto", get_OnCheckAuto, set_OnCheckAuto);
        L.RegVar("OnExit", get_OnExit, set_OnExit);
        L.RegVar("OnComplete", get_OnComplete, set_OnComplete);
        L.RegVar("OnSwitch", get_OnSwitch, set_OnSwitch);
        L.RegVar("OnShowSwitch", get_OnShowSwitch, set_OnShowSwitch);
        L.RegVar("OnSelect", get_OnSelect, set_OnSelect);
        L.RegVar("OnSelectLua", get_OnSelectLua, set_OnSelectLua);
        L.RegVar("NewCheckPoint", get_NewCheckPoint, set_NewCheckPoint);
        L.RegVar("LoadAssetsComplate", get_LoadAssetsComplate, set_LoadAssetsComplate);
        L.RegVar("ToEnd", get_ToEnd, set_ToEnd);
        L.RegVar("VoiceChange", get_VoiceChange, set_VoiceChange);
        L.RegVar("AnimIdle", get_AnimIdle, set_AnimIdle);
        L.RegVar("OnAwait", get_OnAwait, null);
        L.RegVar("OnResume", get_OnResume, null);
        L.EndClass();
    }

    // RVA: 0x1B7B3F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ShowEvents(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioEvents obj = (ScenarioEvents)ToLua.CheckObject<ScenarioEvents>(L, 1);
            obj.ShowEvents();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B7B574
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

    // RVA: 0x1B7B7B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnClickDialog(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioEvents)o).OnClickDialog);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnClickDialog on a nil value"); }
    }

    // RVA: 0x1B7B958
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnRefreshDialogData(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioEvents)o).OnRefreshDialogData);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnRefreshDialogData on a nil value"); }
    }

    // RVA: 0x1B7BAF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnClickSkip(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioEvents)o).OnClickSkip);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnClickSkip on a nil value"); }
    }

    // RVA: 0x1B7BC98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnClickSkipAll(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioEvents)o).OnClickSkipAll);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnClickSkipAll on a nil value"); }
    }

    // RVA: 0x1B7BE38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnCheckAuto(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioEvents)o).OnCheckAuto);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnCheckAuto on a nil value"); }
    }

    // RVA: 0x1B7BFD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnExit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioEvents)o).OnExit);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnExit on a nil value"); }
    }

    // RVA: 0x1B7C178
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnComplete(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioEvents)o).OnComplete);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnComplete on a nil value"); }
    }

    // RVA: 0x1B7C318
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnSwitch(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioEvents)o).OnSwitch);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnSwitch on a nil value"); }
    }

    // RVA: 0x1B7C4B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnShowSwitch(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioEvents)o).OnShowSwitch);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnShowSwitch on a nil value"); }
    }

    // RVA: 0x1B7C658
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnSelect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioEvents)o).OnSelect);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnSelect on a nil value"); }
    }

    // RVA: 0x1B7C7F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnSelectLua(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioEvents)o).OnSelectLua);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnSelectLua on a nil value"); }
    }

    // RVA: 0x1B7C998
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_NewCheckPoint(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioEvents)o).NewCheckPoint);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index NewCheckPoint on a nil value"); }
    }

    // RVA: 0x1B7CB38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LoadAssetsComplate(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioEvents)o).LoadAssetsComplate);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LoadAssetsComplate on a nil value"); }
    }

    // RVA: 0x1B7CCD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ToEnd(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioEvents)o).ToEnd);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ToEnd on a nil value"); }
    }

    // RVA: 0x1B7CE78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_VoiceChange(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioEvents)o).VoiceChange);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index VoiceChange on a nil value"); }
    }

    // RVA: 0x1B7D018
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AnimIdle(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioEvents)o).AnimIdle);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index AnimIdle on a nil value"); }
    }

    // RVA: 0x1B7D1B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnAwait(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioEvents)o).OnAwait);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnAwait on a nil value"); }
    }

    // RVA: 0x1B7D36C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnResume(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioEvents)o).OnResume);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnResume on a nil value"); }
    }

    // RVA: 0x1B7D520
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnClickDialog(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioEvents)o).OnClickDialog = (Signal<object>)ToLua.CheckObject<Signal<object>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnClickDialog on a nil value"); }
    }

    // RVA: 0x1B7D708
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnRefreshDialogData(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioEvents)o).OnRefreshDialogData =
                (Signal<Dialog, float>)ToLua.CheckObject<Signal<Dialog, float>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnRefreshDialogData on a nil value"); }
    }

    // RVA: 0x1B7D8F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnClickSkip(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioEvents)o).OnClickSkip = (Signal<object>)ToLua.CheckObject<Signal<object>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnClickSkip on a nil value"); }
    }

    // RVA: 0x1B7DAD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnClickSkipAll(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioEvents)o).OnClickSkipAll = (Signal<object>)ToLua.CheckObject<Signal<object>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnClickSkipAll on a nil value"); }
    }

    // RVA: 0x1B7DCC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnCheckAuto(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioEvents)o).OnCheckAuto = (Signal<bool>)ToLua.CheckObject<Signal<bool>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnCheckAuto on a nil value"); }
    }

    // RVA: 0x1B7DEA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnExit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioEvents)o).OnExit = (Signal<bool>)ToLua.CheckObject<Signal<bool>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnExit on a nil value"); }
    }

    // RVA: 0x1B7E090
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnComplete(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioEvents)o).OnComplete = (Signal<object>)ToLua.CheckObject<Signal<object>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnComplete on a nil value"); }
    }

    // RVA: 0x1B7E278
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnSwitch(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioEvents)o).OnSwitch =
                (Signal<Switch, List<Switch.Case>>)ToLua.CheckObject<Signal<Switch, List<Switch.Case>>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnSwitch on a nil value"); }
    }

    // RVA: 0x1B7E460
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnShowSwitch(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioEvents)o).OnShowSwitch =
                (Signal<Switch, List<Switch.Case>>)ToLua.CheckObject<Signal<Switch, List<Switch.Case>>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnShowSwitch on a nil value"); }
    }

    // RVA: 0x1B7E648
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnSelect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioEvents)o).OnSelect =
                (Signal<Switch, Switch.Case>)ToLua.CheckObject<Signal<Switch, Switch.Case>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnSelect on a nil value"); }
    }

    // RVA: 0x1B7E830
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnSelectLua(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioEvents)o).OnSelectLua =
                (Signal<Phone_SwitchController.LuaCase>)ToLua.CheckObject<Signal<Phone_SwitchController.LuaCase>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnSelectLua on a nil value"); }
    }

    // RVA: 0x1B7EA18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_NewCheckPoint(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioEvents)o).NewCheckPoint =
                (Signal<ScenarioSaveLoadData.CheckPoint>)ToLua.CheckObject<Signal<ScenarioSaveLoadData.CheckPoint>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index NewCheckPoint on a nil value"); }
    }

    // RVA: 0x1B7EC00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_LoadAssetsComplate(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioEvents)o).LoadAssetsComplate = (Signal<object>)ToLua.CheckObject<Signal<object>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LoadAssetsComplate on a nil value"); }
    }

    // RVA: 0x1B7EDE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ToEnd(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioEvents)o).ToEnd = (Signal<object>)ToLua.CheckObject<Signal<object>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ToEnd on a nil value"); }
    }

    // RVA: 0x1B7EFD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_VoiceChange(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioEvents)o).VoiceChange = (Signal<bool>)ToLua.CheckObject<Signal<bool>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index VoiceChange on a nil value"); }
    }

    // RVA: 0x1B7F1B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_AnimIdle(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioEvents)o).AnimIdle = (Signal<Animator>)ToLua.CheckObject<Signal<Animator>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index AnimIdle on a nil value"); }
    }
}
