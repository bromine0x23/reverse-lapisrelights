// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x133D298
using System;
using LuaInterface;
using Oz.ActorModule;
using Oz.Timeline;

public class LiveUtilityWrap
{
    // RVA: 0x133CEC8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(LiveUtility), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("Init", Init);
        L.RegFunction("Play", Play);
        L.RegFunction("PlayWithLipSync", PlayWithLipSync);
        L.RegFunction("EventCallback", EventCallback);
        L.RegFunction("PauseLive", PauseLive);
        L.RegFunction("ResumeLive", ResumeLive);
        L.RegFunction("PauseMusic", PauseMusic);
        L.RegFunction("ResumeMusic", ResumeMusic);
        L.RegFunction("StopMusic", StopMusic);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("time", get_time, null);
        L.EndClass();
    }

    // RVA: 0x133BB3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            LiveUtility obj = (LiveUtility)ToLua.CheckObject<LiveUtility>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            Timeline arg1 = (Timeline)ToLua.CheckObject<Timeline>(L, 3);
            obj.Init(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133BD40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LiveUtility obj = (LiveUtility)ToLua.CheckObject<LiveUtility>(L, 1);
            obj.Play();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133BEC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayWithLipSync(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LiveUtility obj = (LiveUtility)ToLua.CheckObject<LiveUtility>(L, 1);
            Actor[] arg0 = ToLua.CheckObjectArray<Actor>(L, 2);
            obj.PlayWithLipSync(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133C074
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EventCallback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            LiveUtility obj = (LiveUtility)ToLua.CheckObject<LiveUtility>(L, 1);
            object arg0 = ToLua.ToVarObject(L, 2);
            AkCallbackType arg1 = (AkCallbackType)ToLua.CheckObject(L, 3, typeof(AkCallbackType));
            AkCallbackInfo arg2 = (AkCallbackInfo)ToLua.CheckObject<AkCallbackInfo>(L, 4);
            obj.EventCallback(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133C2F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PauseLive(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LiveUtility obj = (LiveUtility)ToLua.CheckObject<LiveUtility>(L, 1);
            obj.PauseLive();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133C47C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResumeLive(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LiveUtility obj = (LiveUtility)ToLua.CheckObject<LiveUtility>(L, 1);
            obj.ResumeLive();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133C604
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PauseMusic(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LiveUtility obj = (LiveUtility)ToLua.CheckObject<LiveUtility>(L, 1);
            obj.PauseMusic();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133C794
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResumeMusic(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LiveUtility obj = (LiveUtility)ToLua.CheckObject<LiveUtility>(L, 1);
            obj.ResumeMusic();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133C924
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StopMusic(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LiveUtility obj = (LiveUtility)ToLua.CheckObject<LiveUtility>(L, 1);
            obj.StopMusic();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x133CAB4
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

    // RVA: 0x133CCF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_time(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((LiveUtility)o).time);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index time on a nil value"); }
    }
}
