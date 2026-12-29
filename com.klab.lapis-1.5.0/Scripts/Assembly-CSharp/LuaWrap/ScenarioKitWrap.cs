// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1B83E40
using System;
using LuaInterface;

public class ScenarioKitWrap
{
    // RVA: 0x1B8372C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ScenarioKit), typeof(ModuleManager), null);
        L.RegFunction("Init", Init);
        L.RegFunction("IsScenarioEditMode", IsScenarioEditMode);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Blueprint", get_Blueprint, set_Blueprint);
        L.RegVar("UI", get_UI, set_UI);
        L.RegVar("Events", get_Events, set_Events);
        L.RegVar("Cameras", get_Cameras, set_Cameras);
        L.RegVar("Actors", get_Actors, set_Actors);
        L.RegVar("Timelines", get_Timelines, set_Timelines);
        L.RegVar("Lua", get_Lua, set_Lua);
        L.RegVar("Sounds", get_Sounds, set_Sounds);
        L.RegVar("Objects", get_Objects, set_Objects);
        L.RegVar("manualItem", get_manualItem, set_manualItem);
        L.RegVar("Language", get_Language, set_Language);
        L.RegVar("saveLoad", get_saveLoad, set_saveLoad);
        L.RegVar("Instance", get_Instance, set_Instance);
        L.EndClass();
    }

    // RVA: 0x1B804A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioKit obj = (ScenarioKit)ToLua.CheckObject<ScenarioKit>(L, 1);
            obj.Init();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B80654
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsScenarioEditMode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushboolean(L, ScenarioKit.IsScenarioEditMode());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B807B8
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

    // RVA: 0x1B809FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Blueprint(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioKit)o).Blueprint);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Blueprint on a nil value"); }
    }

    // RVA: 0x1B80B9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UI(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioKit)o).UI);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index UI on a nil value"); }
    }

    // RVA: 0x1B80D3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Events(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioKit)o).Events);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Events on a nil value"); }
    }

    // RVA: 0x1B80EDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Cameras(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioKit)o).Cameras);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Cameras on a nil value"); }
    }

    // RVA: 0x1B8107C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Actors(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioKit)o).Actors);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Actors on a nil value"); }
    }

    // RVA: 0x1B8121C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Timelines(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioKit)o).Timelines);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Timelines on a nil value"); }
    }

    // RVA: 0x1B813BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Lua(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioKit)o).Lua);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Lua on a nil value"); }
    }

    // RVA: 0x1B8155C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Sounds(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioKit)o).Sounds);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Sounds on a nil value"); }
    }

    // RVA: 0x1B816FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Objects(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioKit)o).Objects);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Objects on a nil value"); }
    }

    // RVA: 0x1B8189C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_manualItem(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioKit)o).manualItem);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index manualItem on a nil value"); }
    }

    // RVA: 0x1B81A3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Language(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioKit)o).Language);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Language on a nil value"); }
    }

    // RVA: 0x1B81BDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_saveLoad(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioKit)o).saveLoad);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index saveLoad on a nil value"); }
    }

    // RVA: 0x1B81D7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Instance(IntPtr L)
    {
        try
        {
            ToLua.Push(L, ScenarioKit.Instance);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B81EA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Blueprint(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioKit)o).Blueprint = (Blueprint)ToLua.CheckObject<Blueprint>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Blueprint on a nil value"); }
    }

    // RVA: 0x1B82090
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_UI(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioKit)o).UI = (ScenarioUI)ToLua.CheckObject<ScenarioUI>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index UI on a nil value"); }
    }

    // RVA: 0x1B82278
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Events(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioKit)o).Events = (ScenarioEvents)ToLua.CheckObject<ScenarioEvents>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Events on a nil value"); }
    }

    // RVA: 0x1B82460
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Cameras(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioKit)o).Cameras = (ScenarioCamera)ToLua.CheckObject<ScenarioCamera>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Cameras on a nil value"); }
    }

    // RVA: 0x1B82648
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Actors(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioKit)o).Actors = (ScenarioActors)ToLua.CheckObject<ScenarioActors>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Actors on a nil value"); }
    }

    // RVA: 0x1B82830
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Timelines(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioKit)o).Timelines = (ScenarioTimelines)ToLua.CheckObject<ScenarioTimelines>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Timelines on a nil value"); }
    }

    // RVA: 0x1B82A18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Lua(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioKit)o).Lua = (ScenarioLua)ToLua.CheckObject<ScenarioLua>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Lua on a nil value"); }
    }

    // RVA: 0x1B82C00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Sounds(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioKit)o).Sounds = (ScenarioSounds)ToLua.CheckObject<ScenarioSounds>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Sounds on a nil value"); }
    }

    // RVA: 0x1B82DE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Objects(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioKit)o).Objects = (SceneObjects)ToLua.CheckObject<SceneObjects>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Objects on a nil value"); }
    }

    // RVA: 0x1B82FD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_manualItem(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioKit)o).manualItem = (SceneManualItem)ToLua.CheckObject<SceneManualItem>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index manualItem on a nil value"); }
    }

    // RVA: 0x1B831B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Language(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioKit)o).Language = (ScenarioLanguage)ToLua.CheckObject<ScenarioLanguage>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Language on a nil value"); }
    }

    // RVA: 0x1B833A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_saveLoad(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioKit)o).saveLoad = (ScenarioSaveLoad)ToLua.CheckObject<ScenarioSaveLoad>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index saveLoad on a nil value"); }
    }

    // RVA: 0x1B83588
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Instance(IntPtr L)
    {
        try
        {
            ScenarioKit.Instance = (ScenarioKit)ToLua.CheckObject<ScenarioKit>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
