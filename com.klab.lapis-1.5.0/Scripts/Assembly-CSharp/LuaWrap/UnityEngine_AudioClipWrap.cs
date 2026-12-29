// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1416150
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_AudioClipWrap
{
    // RVA: 0x1415BE0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AudioClip), typeof(UnityEngine.Object), null);
        L.RegFunction("LoadAudioData", LoadAudioData);
        L.RegFunction("UnloadAudioData", UnloadAudioData);
        L.RegFunction("GetData", GetData);
        L.RegFunction("SetData", SetData);
        L.RegFunction("Create", Create);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("length", get_length, null);
        L.RegVar("samples", get_samples, null);
        L.RegVar("channels", get_channels, null);
        L.RegVar("frequency", get_frequency, null);
        L.RegVar("loadType", get_loadType, null);
        L.RegVar("preloadAudioData", get_preloadAudioData, null);
        L.RegVar("ambisonic", get_ambisonic, null);
        L.RegVar("loadInBackground", get_loadInBackground, null);
        L.RegVar("loadState", get_loadState, null);
        L.RegFunction("PCMReaderCallback", UnityEngine_AudioClip_PCMReaderCallback);
        L.RegFunction("PCMSetPositionCallback", UnityEngine_AudioClip_PCMSetPositionCallback);
        L.EndClass();
    }

    // RVA: 0x14137EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadAudioData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AudioClip obj = (AudioClip)ToLua.CheckObject(L, 1, typeof(AudioClip));
            bool ret = obj.LoadAudioData();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14139D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnloadAudioData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AudioClip obj = (AudioClip)ToLua.CheckObject(L, 1, typeof(AudioClip));
            bool ret = obj.UnloadAudioData();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1413BB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            AudioClip obj = (AudioClip)ToLua.CheckObject(L, 1, typeof(AudioClip));
            float[] arg0 = ToLua.CheckNumberArray<float>(L, 2);
            int arg1 = (int)LuaDLL.luaL_checknumber(L, 3);
            bool ret = obj.GetData(arg0, arg1);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1413DE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            AudioClip obj = (AudioClip)ToLua.CheckObject(L, 1, typeof(AudioClip));
            float[] arg0 = ToLua.CheckNumberArray<float>(L, 2);
            int arg1 = (int)LuaDLL.luaL_checknumber(L, 3);
            bool ret = obj.SetData(arg0, arg1);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1414014
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Create(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 7)
            {
                string arg0 = ToLua.CheckString(L, 1);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
                int arg2 = (int)LuaDLL.luaL_checknumber(L, 3);
                int arg3 = (int)LuaDLL.luaL_checknumber(L, 4);
                bool arg4 = LuaDLL.luaL_checkboolean(L, 5);
                AudioClip.PCMReaderCallback arg5 = (AudioClip.PCMReaderCallback)ToLua.CheckDelegate<AudioClip.PCMReaderCallback>(L, 6);
                AudioClip.PCMSetPositionCallback arg6 = (AudioClip.PCMSetPositionCallback)ToLua.CheckDelegate<AudioClip.PCMSetPositionCallback>(L, 7);
                AudioClip ret = AudioClip.Create(arg0, arg1, arg2, arg3, arg4, arg5, arg6);
                ToLua.PushSealed(L, ret);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 6)
            {
                string arg0 = ToLua.CheckString(L, 1);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
                int arg2 = (int)LuaDLL.luaL_checknumber(L, 3);
                int arg3 = (int)LuaDLL.luaL_checknumber(L, 4);
                bool arg4 = LuaDLL.luaL_checkboolean(L, 5);
                AudioClip.PCMReaderCallback arg5 = (AudioClip.PCMReaderCallback)ToLua.CheckDelegate<AudioClip.PCMReaderCallback>(L, 6);
                AudioClip ret = AudioClip.Create(arg0, arg1, arg2, arg3, arg4, arg5);
                ToLua.PushSealed(L, ret);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 5)
            {
                string arg0 = ToLua.CheckString(L, 1);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
                int arg2 = (int)LuaDLL.luaL_checknumber(L, 3);
                int arg3 = (int)LuaDLL.luaL_checknumber(L, 4);
                bool arg4 = LuaDLL.luaL_checkboolean(L, 5);
                AudioClip ret = AudioClip.Create(arg0, arg1, arg2, arg3, arg4);
                ToLua.PushSealed(L, ret);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AudioClip.Create");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1414558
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

    // RVA: 0x141479C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_length(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((AudioClip)o).length;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index length on a nil value"); }
    }

    // RVA: 0x1414960
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_samples(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((AudioClip)o).samples;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index samples on a nil value"); }
    }

    // RVA: 0x1414B18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_channels(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((AudioClip)o).channels;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index channels on a nil value"); }
    }

    // RVA: 0x1414CD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_frequency(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((AudioClip)o).frequency;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index frequency on a nil value"); }
    }

    // RVA: 0x1414E88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_loadType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            AudioClipLoadType ret = ((AudioClip)o).loadType;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index loadType on a nil value"); }
    }

    // RVA: 0x1415038
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_preloadAudioData(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((AudioClip)o).preloadAudioData;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index preloadAudioData on a nil value"); }
    }

    // RVA: 0x14151F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ambisonic(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((AudioClip)o).ambisonic;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ambisonic on a nil value"); }
    }

    // RVA: 0x14153A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_loadInBackground(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((AudioClip)o).loadInBackground;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index loadInBackground on a nil value"); }
    }

    // RVA: 0x1415560
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_loadState(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            AudioDataLoadState ret = ((AudioClip)o).loadState;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index loadState on a nil value"); }
    }

    // RVA: 0x1415710
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_AudioClip_PCMReaderCallback(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                AudioClip.PCMReaderCallback arg0 = (AudioClip.PCMReaderCallback)DelegateTraits<AudioClip.PCMReaderCallback>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                AudioClip.PCMReaderCallback arg0 = (AudioClip.PCMReaderCallback)DelegateTraits<AudioClip.PCMReaderCallback>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1415978
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_AudioClip_PCMSetPositionCallback(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                AudioClip.PCMSetPositionCallback arg0 = (AudioClip.PCMSetPositionCallback)DelegateTraits<AudioClip.PCMSetPositionCallback>.Create(func);
                ToLua.Push(L, arg0);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                AudioClip.PCMSetPositionCallback arg0 = (AudioClip.PCMSetPositionCallback)DelegateTraits<AudioClip.PCMSetPositionCallback>.Create(func, table);
                ToLua.Push(L, arg0);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
