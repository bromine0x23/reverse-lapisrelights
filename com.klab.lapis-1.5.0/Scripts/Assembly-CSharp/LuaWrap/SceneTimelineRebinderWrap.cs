// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x194D8A8
using System;
using System.Collections.Generic;
using LuaInterface;

public class SceneTimelineRebinderWrap
{
    // RVA: 0x194D588
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SceneTimelineRebinder), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("ReKey", ReKey);
        L.RegFunction("Rebind", Rebind);
        L.RegFunction("RebindManually", RebindManually);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("rebinding", get_rebinding, set_rebinding);
        L.RegVar("PlayAfterBind", get_PlayAfterBind, set_PlayAfterBind);
        L.RegVar("Director", get_Director, null);
        L.EndClass();
    }

    // RVA: 0x194C520
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ReKey(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SceneTimelineRebinder obj = (SceneTimelineRebinder)ToLua.CheckObject<SceneTimelineRebinder>(L, 1);
            obj.ReKey();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x194C6A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Rebind(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SceneTimelineRebinder obj = (SceneTimelineRebinder)ToLua.CheckObject<SceneTimelineRebinder>(L, 1);
            obj.Rebind();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x194C828
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RebindManually(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            SceneTimelineRebinder obj = (SceneTimelineRebinder)ToLua.CheckObject<SceneTimelineRebinder>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            UnityEngine.Object arg1 = (UnityEngine.Object)ToLua.CheckObject<UnityEngine.Object>(L, 3);
            obj.RebindManually(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x194CA38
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

    // RVA: 0x194CC7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rebinding(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((SceneTimelineRebinder)o).rebinding);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index rebinding on a nil value"); }
    }

    // RVA: 0x194CE24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_PlayAfterBind(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((SceneTimelineRebinder)o).PlayAfterBind);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index PlayAfterBind on a nil value"); }
    }

    // RVA: 0x194CFEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Director(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SceneTimelineRebinder)o).Director);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Director on a nil value"); }
    }

    // RVA: 0x194D198
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_rebinding(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SceneTimelineRebinder)o).rebinding = (List<SceneTimelineRebinder.Rebingding>)ToLua.CheckObject(L, 2, typeof(List<SceneTimelineRebinder.Rebingding>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index rebinding on a nil value"); }
    }

    // RVA: 0x194D3BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_PlayAfterBind(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SceneTimelineRebinder)o).PlayAfterBind = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index PlayAfterBind on a nil value"); }
    }
}
