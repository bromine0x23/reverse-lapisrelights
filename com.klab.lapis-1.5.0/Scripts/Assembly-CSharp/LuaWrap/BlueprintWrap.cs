// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x199DE98
using System;
using System.Collections.Generic;
using LuaInterface;

public class BlueprintWrap
{
    // RVA: 0x199D874
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Blueprint), typeof(Module), null);
        L.RegFunction("Init", Init);
        L.RegFunction("LoadAssets", LoadAssets);
        L.RegFunction("CreateSceneComplete", CreateSceneComplete);
        L.RegFunction("CollectTimeLine", CollectTimeLine);
        L.RegFunction("CollectRefObject", CollectRefObject);
        L.RegFunction("Play", Play);
        L.RegFunction("LoadRecords", LoadRecords);
        L.RegFunction("Save", Save);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Loadtiming", get_Loadtiming, set_Loadtiming);
        L.RegVar("Playtiming", get_Playtiming, set_Playtiming);
        L.RegVar("ObjectRefs", get_ObjectRefs, set_ObjectRefs);
        L.RegVar("rebinders", get_rebinders, set_rebinders);
        L.RegVar("AvatarCache", get_AvatarCache, set_AvatarCache);
        L.RegVar("MainTimeline", get_MainTimeline, set_MainTimeline);
        L.RegVar("LoadComplate", get_LoadComplate, set_LoadComplate);
        L.EndClass();
    }

    // RVA: 0x199AE5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Blueprint obj = (Blueprint)ToLua.CheckObject<Blueprint>(L, 1);
            obj.Init();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x199B010
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadAssets(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Blueprint obj = (Blueprint)ToLua.CheckObject<Blueprint>(L, 1);
            obj.LoadAssets();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x199B194
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CreateSceneComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Blueprint obj = (Blueprint)ToLua.CheckObject<Blueprint>(L, 1);
            obj.CreateSceneComplete();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x199B318
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CollectTimeLine(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Blueprint obj = (Blueprint)ToLua.CheckObject<Blueprint>(L, 1);
            obj.CollectTimeLine();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x199B49C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CollectRefObject(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Blueprint obj = (Blueprint)ToLua.CheckObject<Blueprint>(L, 1);
            obj.CollectRefObject();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x199B620
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                Blueprint obj = (Blueprint)ToLua.CheckObject<Blueprint>(L, 1);
                obj.Play(null);
                return 0;
            }
            else if (count == 2)
            {
                Blueprint obj = (Blueprint)ToLua.CheckObject<Blueprint>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                obj.Play(arg0);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Blueprint.Play");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x199B8CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadRecords(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Blueprint obj = (Blueprint)ToLua.CheckObject<Blueprint>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            List<ScenarioSaveLoadStringData> o = obj.LoadRecords(arg0);
            ToLua.PushSealed(L, o);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x199BA9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Save(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Blueprint obj = (Blueprint)ToLua.CheckObject<Blueprint>(L, 1);
            obj.Save();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x199BC20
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

    // RVA: 0x199BE64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Loadtiming(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Blueprint)o).Loadtiming);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Loadtiming on a nil value"); }
    }

    // RVA: 0x199C020
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Playtiming(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Blueprint)o).Playtiming);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Playtiming on a nil value"); }
    }

    // RVA: 0x199C1DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ObjectRefs(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((Blueprint)o).ObjectRefs);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ObjectRefs on a nil value"); }
    }

    // RVA: 0x199C384
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rebinders(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((Blueprint)o).rebinders);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index rebinders on a nil value"); }
    }

    // RVA: 0x199C52C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AvatarCache(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((Blueprint)o).AvatarCache);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index AvatarCache on a nil value"); }
    }

    // RVA: 0x199C6D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MainTimeline(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Blueprint)o).MainTimeline);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MainTimeline on a nil value"); }
    }

    // RVA: 0x199C898
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LoadComplate(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Blueprint)o).LoadComplate);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LoadComplate on a nil value"); }
    }

    // RVA: 0x199CA60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Loadtiming(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Blueprint)o).Loadtiming = (Blueprint.Timing)ToLua.CheckObject(L, 2, typeof(Blueprint.Timing));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Loadtiming on a nil value"); }
    }

    // RVA: 0x199CC7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Playtiming(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Blueprint)o).Playtiming = (Blueprint.Timing)ToLua.CheckObject(L, 2, typeof(Blueprint.Timing));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Playtiming on a nil value"); }
    }

    // RVA: 0x199CE98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ObjectRefs(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Blueprint)o).ObjectRefs = (List<SceneObject>)ToLua.CheckObject(L, 2, typeof(List<SceneObject>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ObjectRefs on a nil value"); }
    }

    // RVA: 0x199D0BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_rebinders(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Blueprint)o).rebinders = (List<SceneTimelineRebinder>)ToLua.CheckObject(L, 2, typeof(List<SceneTimelineRebinder>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index rebinders on a nil value"); }
    }

    // RVA: 0x199D2E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_AvatarCache(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Blueprint)o).AvatarCache = (List<int>)ToLua.CheckObject(L, 2, typeof(List<int>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index AvatarCache on a nil value"); }
    }

    // RVA: 0x199D504
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_MainTimeline(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Blueprint)o).MainTimeline = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MainTimeline on a nil value"); }
    }

    // RVA: 0x199D6A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_LoadComplate(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Blueprint)o).LoadComplate = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index LoadComplate on a nil value"); }
    }
}
