// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1941760
using System;
using System.Collections.Generic;
using LuaInterface;
using Oz.Framework.SoundModule;

public class ScenarioSoundsWrap
{
    // RVA: 0x19411AC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ScenarioSounds), typeof(Module), null);
        L.RegFunction("Init", Init);
        L.RegFunction("LoadBanks", LoadBanks);
        L.RegFunction("Dispose", Dispose);
        L.RegFunction("RegistEvent", RegistEvent);
        L.RegFunction("UnRegistEvent", UnRegistEvent);
        L.RegFunction("StopAll", StopAll);
        L.RegFunction("Pause", Pause);
        L.RegFunction("Resume", Resume);
        L.RegFunction("Play", Play);
        L.RegFunction("Stop", Stop);
        L.RegFunction("PostEvent", PostEvent);
        L.RegFunction("PlayBGM", PlayBGM);
        L.RegFunction("GetPosition", GetPosition);
        L.RegFunction("PlayVoice", PlayVoice);
        L.RegFunction("StopVoice", StopVoice);
        L.RegFunction("VoiceChange", VoiceChange);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Banks", get_Banks, set_Banks);
        L.EndClass();
    }

    // RVA: 0x193EF64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioSounds obj = (ScenarioSounds)ToLua.CheckObject<ScenarioSounds>(L, 1);
            obj.Init();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x193F118
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadBanks(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioSounds obj = (ScenarioSounds)ToLua.CheckObject<ScenarioSounds>(L, 1);
            obj.LoadBanks();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x193F29C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Dispose(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioSounds obj = (ScenarioSounds)ToLua.CheckObject<ScenarioSounds>(L, 1);
            obj.Dispose();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x193F450
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RegistEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioSounds obj = (ScenarioSounds)ToLua.CheckObject<ScenarioSounds>(L, 1);
            obj.RegistEvent();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x193F604
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnRegistEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioSounds obj = (ScenarioSounds)ToLua.CheckObject<ScenarioSounds>(L, 1);
            obj.UnRegistEvent();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x193F7B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StopAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioSounds obj = (ScenarioSounds)ToLua.CheckObject<ScenarioSounds>(L, 1);
            obj.StopAll();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x193F93C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Pause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ScenarioSounds obj = (ScenarioSounds)ToLua.CheckObject<ScenarioSounds>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            obj.Pause(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x193FAE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Resume(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ScenarioSounds obj = (ScenarioSounds)ToLua.CheckObject<ScenarioSounds>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            obj.Resume(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x193FC94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                ScenarioSounds obj = (ScenarioSounds)ToLua.CheckObject<ScenarioSounds>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                obj.Play(arg0);
                return 0;
            }
            else if (count == 4)
            {
                ScenarioSounds obj = (ScenarioSounds)ToLua.CheckObject<ScenarioSounds>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                AkCallbackManager.EventCallback arg1 =
                    (AkCallbackManager.EventCallback)ToLua.CheckDelegate<AkCallbackManager.EventCallback>(L, 3);
                object arg2 = ToLua.ToVarObject(L, 4);
                obj.Play(arg0, arg1, arg2);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: ScenarioSounds.Play");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x193FFDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Stop(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ScenarioSounds obj = (ScenarioSounds)ToLua.CheckObject<ScenarioSounds>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            obj.Stop(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x194018C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PostEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ScenarioSounds obj = (ScenarioSounds)ToLua.CheckObject<ScenarioSounds>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            obj.PostEvent(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x194034C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayBGM(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ScenarioSounds obj = (ScenarioSounds)ToLua.CheckObject<ScenarioSounds>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            obj.PlayBGM(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19404FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPosition(IntPtr L)
    {
        try
        {
            int position = 0;
            ToLua.CheckArgsCount(L, 3);
            ScenarioSounds obj = (ScenarioSounds)ToLua.CheckObject<ScenarioSounds>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            obj.GetPosition(arg0, out position);
            LuaDLL.lua_pushinteger(L, position);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19406E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayVoice(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ScenarioSounds obj = (ScenarioSounds)ToLua.CheckObject<ScenarioSounds>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            obj.PlayVoice(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1940894
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StopVoice(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioSounds obj = (ScenarioSounds)ToLua.CheckObject<ScenarioSounds>(L, 1);
            obj.StopVoice();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1940A18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int VoiceChange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioSounds obj = (ScenarioSounds)ToLua.CheckObject<ScenarioSounds>(L, 1);
            obj.VoiceChange();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1940B9C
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

    // RVA: 0x1940DE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Banks(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((ScenarioSounds)o).Banks);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Banks on a nil value"); }
    }

    // RVA: 0x1940F88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Banks(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioSounds)o).Banks = (List<string>)ToLua.CheckObject(L, 2, typeof(List<string>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Banks on a nil value"); }
    }
}
