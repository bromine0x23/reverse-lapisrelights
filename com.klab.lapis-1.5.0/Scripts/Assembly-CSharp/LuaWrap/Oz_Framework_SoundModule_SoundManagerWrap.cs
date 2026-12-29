using System;
using LuaInterface;
using Oz.Framework.SoundModule;
using UnityEngine;

public class Oz_Framework_SoundModule_SoundManagerWrap
{
    // RVA: 0x25C1DFC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SoundManager), null, null);
        L.RegFunction("Initialize", Initialize);
        L.RegFunction("LoadBank", LoadBank);
        L.RegFunction("LoadBankAsync", LoadBankAsync);
        L.RegFunction("UnloadBank", UnloadBank);
        L.RegFunction("DelayUnloadBank", DelayUnloadBank);
        L.RegFunction("SetBGMVolume", SetBGMVolume);
        L.RegFunction("SetMusicVolume", SetMusicVolume);
        L.RegFunction("SetSoundVolume", SetSoundVolume);
        L.RegFunction("SetVoiceVolume", SetVoiceVolume);
        L.RegFunction("GetBGMVolume", GetBGMVolume);
        L.RegFunction("GetMusicVolume", GetMusicVolume);
        L.RegFunction("GetSoundVolume", GetSoundVolume);
        L.RegFunction("GetVoiceVolume", GetVoiceVolume);
        L.RegFunction("PostEvent", PostEvent);
        L.RegFunction("ExecuteActionOnEvent", ExecuteActionOnEvent);
        L.RegFunction("SetRTPCValue", SetRTPCValue);
        L.RegFunction("SetSwitch", SetSwitch);
        L.RegFunction("SeekOnEvent", SeekOnEvent);
        L.RegFunction("StopAll", StopAll);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Instance", get_Instance, null);
        L.EndClass();
    }

    // RVA: 0x25BF408
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Initialize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameObject listenerRoot = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            SoundManager.Initialize(listenerRoot);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25BF5AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadBank(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            string name = ToLua.CheckString(L, 1);
            bool decodeBank = LuaDLL.luaL_checkboolean(L, 2);
            bool saveDecodedBank = LuaDLL.luaL_checkboolean(L, 3);
            SoundManager.LoadBank(name, decodeBank, saveDecodedBank);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25BF750
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadBankAsync(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                string name = ToLua.CheckString(L, 1);
                var callback = (AkCallbackManager.BankCallback)ToLua.CheckDelegate<AkCallbackManager.BankCallback>(L, 2);
                SoundManager.LoadBankAsync(name, callback);
                return 0;
            }
            if (count == 1)
            {
                SoundManager.LoadBankAsync(ToLua.CheckString(L, 1), null);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Framework.SoundModule.SoundManager.LoadBankAsync");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25BF99C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnloadBank(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string name = ToLua.CheckString(L, 1);
            SoundManager.UnloadBank(name);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25BFADC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DelayUnloadBank(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string name = ToLua.CheckString(L, 1);
            float delay = (float)LuaDLL.luaL_checknumber(L, 2);
            SoundManager.DelayUnloadBank(name, delay);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25BFC64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetBGMVolume(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            float volume = (float)LuaDLL.luaL_checknumber(L, 1);
            SoundManager.SetBGMVolume(volume);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25BFDCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetMusicVolume(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            float volume = (float)LuaDLL.luaL_checknumber(L, 1);
            SoundManager.SetMusicVolume(volume);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25BFF34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSoundVolume(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            float volume = (float)LuaDLL.luaL_checknumber(L, 1);
            SoundManager.SetSoundVolume(volume);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C009C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetVoiceVolume(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            float volume = (float)LuaDLL.luaL_checknumber(L, 1);
            SoundManager.SetVoiceVolume(volume);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C0204
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetBGMVolume(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushnumber(L, SoundManager.GetBGMVolume());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C0378
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetMusicVolume(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushnumber(L, SoundManager.GetMusicVolume());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C04EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetSoundVolume(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushnumber(L, SoundManager.GetSoundVolume());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C0660
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetVoiceVolume(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushnumber(L, SoundManager.GetVoiceVolume());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C07D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PostEvent(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<uint, GameObject>(L, 1))
            {
                uint arg1 = (uint)LuaDLL.lua_tonumber(L, 1);
                GameObject arg2 = (GameObject)ToLua.ToObject(L, 2);
                LuaDLL.lua_pushnumber(L, SoundManager.PostEvent(arg1, arg2));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<uint, GameObject, uint, AkCallbackManager.EventCallback, object>(L, 1))
            {
                uint arg1 = (uint)LuaDLL.lua_tonumber(L, 1);
                GameObject arg2 = (GameObject)ToLua.ToObject(L, 2);
                uint arg3 = (uint)LuaDLL.lua_tonumber(L, 3);
                AkCallbackManager.EventCallback arg4 = (AkCallbackManager.EventCallback)ToLua.ToObject(L, 4);
                object arg5 = ToLua.ToVarObject(L, 5);
                LuaDLL.lua_pushnumber(L, SoundManager.PostEvent(arg1, arg2, arg3, arg4, arg5));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, GameObject>(L, 1))
            {
                string arg1 = ToLua.ToString(L, 1);
                GameObject arg2 = (GameObject)ToLua.ToObject(L, 2);
                LuaDLL.lua_pushnumber(L, SoundManager.PostEvent(arg1, arg2));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<string, GameObject, uint, AkCallbackManager.EventCallback, object>(L, 1))
            {
                string arg1 = ToLua.ToString(L, 1);
                GameObject arg2 = (GameObject)ToLua.ToObject(L, 2);
                uint arg3 = (uint)LuaDLL.lua_tonumber(L, 3);
                AkCallbackManager.EventCallback arg4 = (AkCallbackManager.EventCallback)ToLua.ToObject(L, 4);
                object arg5 = ToLua.ToVarObject(L, 5);
                LuaDLL.lua_pushnumber(L, SoundManager.PostEvent(arg1, arg2, arg3, arg4, arg5));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Framework.SoundModule.SoundManager.PostEvent");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C0E68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ExecuteActionOnEvent(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<uint, int>(L, 1))
            {
                uint arg1 = (uint)LuaDLL.lua_tonumber(L, 1);
                int arg2 = (int)LuaDLL.lua_tonumber(L, 2);
                LuaDLL.lua_pushinteger(L, SoundManager.ExecuteActionOnEvent(arg1, arg2));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, int>(L, 1))
            {
                string arg1 = ToLua.ToString(L, 1);
                int arg2 = (int)LuaDLL.lua_tonumber(L, 2);
                LuaDLL.lua_pushinteger(L, SoundManager.ExecuteActionOnEvent(arg1, arg2));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Framework.SoundModule.SoundManager.ExecuteActionOnEvent");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C1170
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRTPCValue(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<uint, float>(L, 1))
            {
                uint arg1 = (uint)LuaDLL.lua_tonumber(L, 1);
                float arg2 = (float)LuaDLL.lua_tonumber(L, 2);
                ToLua.Push(L, SoundManager.SetRTPCValue(arg1, arg2));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, float>(L, 1))
            {
                string arg1 = ToLua.ToString(L, 1);
                float arg2 = (float)LuaDLL.lua_tonumber(L, 2);
                ToLua.Push(L, SoundManager.SetRTPCValue(arg1, arg2));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Framework.SoundModule.SoundManager.SetRTPCValue");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C14D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSwitch(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            string group = ToLua.CheckString(L, 1);
            string state = ToLua.CheckString(L, 2);
            GameObject go = (GameObject)ToLua.CheckObject(L, 3, typeof(GameObject));
            ToLua.Push(L, SoundManager.SetSwitch(group, state, go));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C16E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SeekOnEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            string eventName = ToLua.CheckString(L, 1);
            float percent = (float)LuaDLL.luaL_checknumber(L, 2);
            GameObject go = (GameObject)ToLua.CheckObject(L, 3, typeof(GameObject));
            ToLua.Push(L, SoundManager.SeekOnEvent(eventName, percent, go));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C1930
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StopAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            SoundManager.StopAll();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C1A5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object a = (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object b = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, a == b);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C1CA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Instance(IntPtr L)
    {
        try
        {
            ToLua.Push(L, SoundManager.Instance);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C2430
    public Oz_Framework_SoundModule_SoundManagerWrap() { }
}
