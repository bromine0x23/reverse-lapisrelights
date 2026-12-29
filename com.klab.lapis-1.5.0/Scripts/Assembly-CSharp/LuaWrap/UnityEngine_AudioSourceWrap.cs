using System;
using LuaInterface;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Audio;

public class UnityEngine_AudioSourceWrap
{
    // RVA: 0x1420A4C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AudioSource), typeof(AudioBehaviour), null);
        L.RegFunction("Play", Play);
        L.RegFunction("PlayDelayed", PlayDelayed);
        L.RegFunction("PlayScheduled", PlayScheduled);
        L.RegFunction("PlayOneShot", PlayOneShot);
        L.RegFunction("SetScheduledStartTime", SetScheduledStartTime);
        L.RegFunction("SetScheduledEndTime", SetScheduledEndTime);
        L.RegFunction("Stop", Stop);
        L.RegFunction("Pause", Pause);
        L.RegFunction("UnPause", UnPause);
        L.RegFunction("PlayClipAtPoint", PlayClipAtPoint);
        L.RegFunction("SetCustomCurve", SetCustomCurve);
        L.RegFunction("GetCustomCurve", GetCustomCurve);
        L.RegFunction("GetOutputData", GetOutputData);
        L.RegFunction("GetSpectrumData", GetSpectrumData);
        L.RegFunction("SetSpatializerFloat", SetSpatializerFloat);
        L.RegFunction("GetSpatializerFloat", GetSpatializerFloat);
        L.RegFunction("GetAmbisonicDecoderFloat", GetAmbisonicDecoderFloat);
        L.RegFunction("SetAmbisonicDecoderFloat", SetAmbisonicDecoderFloat);
        L.RegFunction("DOTogglePause", DOTogglePause);
        L.RegFunction("DOSmoothRewind", DOSmoothRewind);
        L.RegFunction("DORewind", DORewind);
        L.RegFunction("DORestart", DORestart);
        L.RegFunction("DOPlayForward", DOPlayForward);
        L.RegFunction("DOPlayBackwards", DOPlayBackwards);
        L.RegFunction("DOPlay", DOPlay);
        L.RegFunction("DOPause", DOPause);
        L.RegFunction("DOGoto", DOGoto);
        L.RegFunction("DOFlip", DOFlip);
        L.RegFunction("DOKill", DOKill);
        L.RegFunction("DOComplete", DOComplete);
        L.RegFunction("New", _CreateUnityEngine_AudioSource);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("volume", get_volume, set_volume);
        L.RegVar("pitch", get_pitch, set_pitch);
        L.RegVar("time", get_time, set_time);
        L.RegVar("timeSamples", get_timeSamples, set_timeSamples);
        L.RegVar("clip", get_clip, set_clip);
        L.RegVar("outputAudioMixerGroup", get_outputAudioMixerGroup, set_outputAudioMixerGroup);
        L.RegVar("isPlaying", get_isPlaying, null);
        L.RegVar("isVirtual", get_isVirtual, null);
        L.RegVar("loop", get_loop, set_loop);
        L.RegVar("ignoreListenerVolume", get_ignoreListenerVolume, set_ignoreListenerVolume);
        L.RegVar("playOnAwake", get_playOnAwake, set_playOnAwake);
        L.RegVar("ignoreListenerPause", get_ignoreListenerPause, set_ignoreListenerPause);
        L.RegVar("velocityUpdateMode", get_velocityUpdateMode, set_velocityUpdateMode);
        L.RegVar("panStereo", get_panStereo, set_panStereo);
        L.RegVar("spatialBlend", get_spatialBlend, set_spatialBlend);
        L.RegVar("spatialize", get_spatialize, set_spatialize);
        L.RegVar("spatializePostEffects", get_spatializePostEffects, set_spatializePostEffects);
        L.RegVar("reverbZoneMix", get_reverbZoneMix, set_reverbZoneMix);
        L.RegVar("bypassEffects", get_bypassEffects, set_bypassEffects);
        L.RegVar("bypassListenerEffects", get_bypassListenerEffects, set_bypassListenerEffects);
        L.RegVar("bypassReverbZones", get_bypassReverbZones, set_bypassReverbZones);
        L.RegVar("dopplerLevel", get_dopplerLevel, set_dopplerLevel);
        L.RegVar("spread", get_spread, set_spread);
        L.RegVar("priority", get_priority, set_priority);
        L.RegVar("mute", get_mute, set_mute);
        L.RegVar("minDistance", get_minDistance, set_minDistance);
        L.RegVar("maxDistance", get_maxDistance, set_maxDistance);
        L.RegVar("rolloffMode", get_rolloffMode, set_rolloffMode);
        L.EndClass();
    }

    // RVA: 0x1416158
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_AudioSource(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.AudioSource.New");
            ToLua.PushSealed(L, new AudioSource());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1416318
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
                target.Play(LuaDLL.tolua_checkuint64(L, 2));
                return 0;
            }
            if (count == 1)
            {
                AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
                target.Play();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AudioSource.Play");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1416624
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayDelayed(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            target.PlayDelayed((float)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1416818
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayScheduled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            target.PlayScheduled(LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1416A08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayOneShot(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
                target.PlayOneShot((AudioClip)ToLua.CheckObject(L, 2, typeof(AudioClip)), (float)LuaDLL.luaL_checknumber(L, 3));
                return 0;
            }
            if (count == 2)
            {
                AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
                target.PlayOneShot((AudioClip)ToLua.CheckObject(L, 2, typeof(AudioClip)));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AudioSource.PlayOneShot");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1416DD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetScheduledStartTime(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            target.SetScheduledStartTime(LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1416FC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetScheduledEndTime(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            target.SetScheduledEndTime(LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14171B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Stop(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            target.Stop();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1417358
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Pause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            target.Pause();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1417500
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnPause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            target.UnPause();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14176A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayClipAtPoint(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                AudioSource.PlayClipAtPoint((AudioClip)ToLua.CheckObject(L, 1, typeof(AudioClip)), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3));
                return 0;
            }
            if (count == 2)
            {
                AudioSource.PlayClipAtPoint((AudioClip)ToLua.CheckObject(L, 1, typeof(AudioClip)), ToLua.ToVector3(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AudioSource.PlayClipAtPoint");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1417A10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetCustomCurve(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            target.SetCustomCurve((AudioSourceCurveType)ToLua.CheckObject(L, 2, typeof(AudioSourceCurveType)), (AnimationCurve)ToLua.CheckObject<AnimationCurve>(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1417C90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetCustomCurve(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            ToLua.PushObject(L, target.GetCustomCurve((AudioSourceCurveType)ToLua.CheckObject(L, 2, typeof(AudioSourceCurveType))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1417EC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetOutputData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            target.GetOutputData(ToLua.CheckNumberArray<float>(L, 2), (int)LuaDLL.luaL_checknumber(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14180DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetSpectrumData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            target.GetSpectrumData(ToLua.CheckNumberArray<float>(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (FFTWindow)ToLua.CheckObject(L, 4, typeof(FFTWindow)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1418368
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSpatializerFloat(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            LuaDLL.lua_pushboolean(L, target.SetSpatializerFloat((int)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x141859C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetSpatializerFloat(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            bool ok = target.GetSpatializerFloat((int)LuaDLL.luaL_checknumber(L, 2), out float output);
            LuaDLL.lua_pushboolean(L, ok);
            LuaDLL.lua_pushnumber(L, output);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14187C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAmbisonicDecoderFloat(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            bool ok = target.GetAmbisonicDecoderFloat((int)LuaDLL.luaL_checknumber(L, 2), out float output);
            LuaDLL.lua_pushboolean(L, ok);
            LuaDLL.lua_pushnumber(L, output);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14189E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAmbisonicDecoderFloat(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            LuaDLL.lua_pushboolean(L, target.SetAmbisonicDecoderFloat((int)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1418C18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOTogglePause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            LuaDLL.lua_pushinteger(L, target.DOTogglePause());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1418DF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOSmoothRewind(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            LuaDLL.lua_pushinteger(L, target.DOSmoothRewind());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1418FD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DORewind(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
                LuaDLL.lua_pushinteger(L, target.DORewind(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
                LuaDLL.lua_pushinteger(L, target.DORewind());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AudioSource.DORewind");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1419324
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DORestart(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
                LuaDLL.lua_pushinteger(L, target.DORestart(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
                LuaDLL.lua_pushinteger(L, target.DORestart());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AudioSource.DORestart");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1419670
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlayForward(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            LuaDLL.lua_pushinteger(L, target.DOPlayForward());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1419850
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlayBackwards(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            LuaDLL.lua_pushinteger(L, target.DOPlayBackwards());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1419A30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            LuaDLL.lua_pushinteger(L, target.DOPlay());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1419C10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            LuaDLL.lua_pushinteger(L, target.DOPause());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1419DF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOGoto(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
                LuaDLL.lua_pushinteger(L, target.DOGoto((float)LuaDLL.luaL_checknumber(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
                LuaDLL.lua_pushinteger(L, target.DOGoto((float)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AudioSource.DOGoto");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x141A188
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOFlip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
            LuaDLL.lua_pushinteger(L, target.DOFlip());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x141A368
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOKill(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
                LuaDLL.lua_pushinteger(L, target.DOKill(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
                LuaDLL.lua_pushinteger(L, target.DOKill());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AudioSource.DOKill");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x141A6B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOComplete(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
                LuaDLL.lua_pushinteger(L, target.DOComplete(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                AudioSource target = (AudioSource)ToLua.CheckObject(L, 1, typeof(AudioSource));
                LuaDLL.lua_pushinteger(L, target.DOComplete());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AudioSource.DOComplete");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x141AA00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushboolean(L, (UnityEngine.Object)ToLua.ToObject(L, 1) == (UnityEngine.Object)ToLua.ToObject(L, 2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x141AC44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_volume(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((AudioSource)obj).volume);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index volume on a nil value"); }
    }

    // RVA: 0x141AE08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pitch(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((AudioSource)obj).pitch);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index pitch on a nil value"); }
    }

    // RVA: 0x141AFCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_time(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((AudioSource)obj).time);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index time on a nil value"); }
    }

    // RVA: 0x141B190
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_timeSamples(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((AudioSource)obj).timeSamples);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index timeSamples on a nil value"); }
    }

    // RVA: 0x141B348
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_clip(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((AudioSource)obj).clip);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index clip on a nil value"); }
    }

    // RVA: 0x141B4E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_outputAudioMixerGroup(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((AudioSource)obj).outputAudioMixerGroup);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index outputAudioMixerGroup on a nil value"); }
    }

    // RVA: 0x141B678
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isPlaying(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((AudioSource)obj).isPlaying);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isPlaying on a nil value"); }
    }

    // RVA: 0x141B830
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isVirtual(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((AudioSource)obj).isVirtual);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isVirtual on a nil value"); }
    }

    // RVA: 0x141B9E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_loop(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((AudioSource)obj).loop);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index loop on a nil value"); }
    }

    // RVA: 0x141BBA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ignoreListenerVolume(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((AudioSource)obj).ignoreListenerVolume);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index ignoreListenerVolume on a nil value"); }
    }

    // RVA: 0x141BD58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_playOnAwake(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((AudioSource)obj).playOnAwake);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index playOnAwake on a nil value"); }
    }

    // RVA: 0x141BF10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ignoreListenerPause(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((AudioSource)obj).ignoreListenerPause);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index ignoreListenerPause on a nil value"); }
    }

    // RVA: 0x141C0C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_velocityUpdateMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((AudioSource)obj).velocityUpdateMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index velocityUpdateMode on a nil value"); }
    }

    // RVA: 0x141C278
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_panStereo(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((AudioSource)obj).panStereo);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index panStereo on a nil value"); }
    }

    // RVA: 0x141C43C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_spatialBlend(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((AudioSource)obj).spatialBlend);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index spatialBlend on a nil value"); }
    }

    // RVA: 0x141C600
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_spatialize(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((AudioSource)obj).spatialize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index spatialize on a nil value"); }
    }

    // RVA: 0x141C7B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_spatializePostEffects(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((AudioSource)obj).spatializePostEffects);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index spatializePostEffects on a nil value"); }
    }

    // RVA: 0x141C970
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_reverbZoneMix(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((AudioSource)obj).reverbZoneMix);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index reverbZoneMix on a nil value"); }
    }

    // RVA: 0x141CB34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_bypassEffects(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((AudioSource)obj).bypassEffects);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index bypassEffects on a nil value"); }
    }

    // RVA: 0x141CCEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_bypassListenerEffects(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((AudioSource)obj).bypassListenerEffects);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index bypassListenerEffects on a nil value"); }
    }

    // RVA: 0x141CEA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_bypassReverbZones(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((AudioSource)obj).bypassReverbZones);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index bypassReverbZones on a nil value"); }
    }

    // RVA: 0x141D05C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_dopplerLevel(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((AudioSource)obj).dopplerLevel);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index dopplerLevel on a nil value"); }
    }

    // RVA: 0x141D220
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_spread(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((AudioSource)obj).spread);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index spread on a nil value"); }
    }

    // RVA: 0x141D3E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_priority(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((AudioSource)obj).priority);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index priority on a nil value"); }
    }

    // RVA: 0x141D59C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mute(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((AudioSource)obj).mute);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index mute on a nil value"); }
    }

    // RVA: 0x141D754
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_minDistance(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((AudioSource)obj).minDistance);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index minDistance on a nil value"); }
    }

    // RVA: 0x141D918
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maxDistance(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((AudioSource)obj).maxDistance);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index maxDistance on a nil value"); }
    }

    // RVA: 0x141DADC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rolloffMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((AudioSource)obj).rolloffMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rolloffMode on a nil value"); }
    }

    // RVA: 0x141DC8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_volume(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).volume = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index volume on a nil value"); }
    }

    // RVA: 0x141DE44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_pitch(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).pitch = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index pitch on a nil value"); }
    }

    // RVA: 0x141DFFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_time(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).time = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index time on a nil value"); }
    }

    // RVA: 0x141E1B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_timeSamples(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).timeSamples = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index timeSamples on a nil value"); }
    }

    // RVA: 0x141E36C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_clip(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).clip = (AudioClip)ToLua.CheckObject(L, 2, typeof(AudioClip));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index clip on a nil value"); }
    }

    // RVA: 0x141E56C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_outputAudioMixerGroup(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).outputAudioMixerGroup = (AudioMixerGroup)ToLua.CheckObject<AudioMixerGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index outputAudioMixerGroup on a nil value"); }
    }

    // RVA: 0x141E74C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_loop(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).loop = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index loop on a nil value"); }
    }

    // RVA: 0x141E904
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ignoreListenerVolume(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).ignoreListenerVolume = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index ignoreListenerVolume on a nil value"); }
    }

    // RVA: 0x141EABC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_playOnAwake(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).playOnAwake = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index playOnAwake on a nil value"); }
    }

    // RVA: 0x141EC74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ignoreListenerPause(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).ignoreListenerPause = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index ignoreListenerPause on a nil value"); }
    }

    // RVA: 0x141EE2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_velocityUpdateMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).velocityUpdateMode = (AudioVelocityUpdateMode)ToLua.CheckObject(L, 2, typeof(AudioVelocityUpdateMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index velocityUpdateMode on a nil value"); }
    }

    // RVA: 0x141F034
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_panStereo(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).panStereo = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index panStereo on a nil value"); }
    }

    // RVA: 0x141F1EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_spatialBlend(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).spatialBlend = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index spatialBlend on a nil value"); }
    }

    // RVA: 0x141F3A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_spatialize(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).spatialize = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index spatialize on a nil value"); }
    }

    // RVA: 0x141F55C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_spatializePostEffects(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).spatializePostEffects = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index spatializePostEffects on a nil value"); }
    }

    // RVA: 0x141F714
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_reverbZoneMix(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).reverbZoneMix = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index reverbZoneMix on a nil value"); }
    }

    // RVA: 0x141F8CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_bypassEffects(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).bypassEffects = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index bypassEffects on a nil value"); }
    }

    // RVA: 0x141FA84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_bypassListenerEffects(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).bypassListenerEffects = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index bypassListenerEffects on a nil value"); }
    }

    // RVA: 0x141FC3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_bypassReverbZones(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).bypassReverbZones = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index bypassReverbZones on a nil value"); }
    }

    // RVA: 0x141FDF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_dopplerLevel(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).dopplerLevel = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index dopplerLevel on a nil value"); }
    }

    // RVA: 0x141FFAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_spread(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).spread = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index spread on a nil value"); }
    }

    // RVA: 0x1420164
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_priority(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).priority = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index priority on a nil value"); }
    }

    // RVA: 0x142031C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_mute(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).mute = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index mute on a nil value"); }
    }

    // RVA: 0x14204D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_minDistance(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).minDistance = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index minDistance on a nil value"); }
    }

    // RVA: 0x142068C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_maxDistance(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).maxDistance = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index maxDistance on a nil value"); }
    }

    // RVA: 0x1420844
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_rolloffMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((AudioSource)obj).rolloffMode = (AudioRolloffMode)ToLua.CheckObject(L, 2, typeof(AudioRolloffMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rolloffMode on a nil value"); }
    }

    // RVA: 0x1421E70
    public UnityEngine_AudioSourceWrap() { }
}
