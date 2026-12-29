using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.Video;

public class UnityEngine_Video_VideoPlayerWrap
{
    // RVA: 0x24D967C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(VideoPlayer), typeof(Behaviour), null);
        L.RegFunction("Prepare", Prepare);
        L.RegFunction("Play", Play);
        L.RegFunction("Pause", Pause);
        L.RegFunction("Stop", Stop);
        L.RegFunction("StepForward", StepForward);
        L.RegFunction("GetAudioLanguageCode", GetAudioLanguageCode);
        L.RegFunction("GetAudioChannelCount", GetAudioChannelCount);
        L.RegFunction("GetAudioSampleRate", GetAudioSampleRate);
        L.RegFunction("EnableAudioTrack", EnableAudioTrack);
        L.RegFunction("IsAudioTrackEnabled", IsAudioTrackEnabled);
        L.RegFunction("GetDirectAudioVolume", GetDirectAudioVolume);
        L.RegFunction("SetDirectAudioVolume", SetDirectAudioVolume);
        L.RegFunction("GetDirectAudioMute", GetDirectAudioMute);
        L.RegFunction("SetDirectAudioMute", SetDirectAudioMute);
        L.RegFunction("GetTargetAudioSource", GetTargetAudioSource);
        L.RegFunction("SetTargetAudioSource", SetTargetAudioSource);
        L.RegFunction("New", _CreateUnityEngine_Video_VideoPlayer);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("source", get_source, set_source);
        L.RegVar("url", get_url, set_url);
        L.RegVar("clip", get_clip, set_clip);
        L.RegVar("renderMode", get_renderMode, set_renderMode);
        L.RegVar("targetCamera", get_targetCamera, set_targetCamera);
        L.RegVar("targetTexture", get_targetTexture, set_targetTexture);
        L.RegVar("targetMaterialRenderer", get_targetMaterialRenderer, set_targetMaterialRenderer);
        L.RegVar("targetMaterialProperty", get_targetMaterialProperty, set_targetMaterialProperty);
        L.RegVar("aspectRatio", get_aspectRatio, set_aspectRatio);
        L.RegVar("targetCameraAlpha", get_targetCameraAlpha, set_targetCameraAlpha);
        L.RegVar("targetCamera3DLayout", get_targetCamera3DLayout, set_targetCamera3DLayout);
        L.RegVar("texture", get_texture, null);
        L.RegVar("isPrepared", get_isPrepared, null);
        L.RegVar("waitForFirstFrame", get_waitForFirstFrame, set_waitForFirstFrame);
        L.RegVar("playOnAwake", get_playOnAwake, set_playOnAwake);
        L.RegVar("isPlaying", get_isPlaying, null);
        L.RegVar("isPaused", get_isPaused, null);
        L.RegVar("canSetTime", get_canSetTime, null);
        L.RegVar("time", get_time, set_time);
        L.RegVar("frame", get_frame, set_frame);
        L.RegVar("clockTime", get_clockTime, null);
        L.RegVar("canStep", get_canStep, null);
        L.RegVar("canSetPlaybackSpeed", get_canSetPlaybackSpeed, null);
        L.RegVar("playbackSpeed", get_playbackSpeed, set_playbackSpeed);
        L.RegVar("isLooping", get_isLooping, set_isLooping);
        L.RegVar("canSetTimeSource", get_canSetTimeSource, null);
        L.RegVar("timeSource", get_timeSource, set_timeSource);
        L.RegVar("timeReference", get_timeReference, set_timeReference);
        L.RegVar("externalReferenceTime", get_externalReferenceTime, set_externalReferenceTime);
        L.RegVar("canSetSkipOnDrop", get_canSetSkipOnDrop, null);
        L.RegVar("skipOnDrop", get_skipOnDrop, set_skipOnDrop);
        L.RegVar("frameCount", get_frameCount, null);
        L.RegVar("frameRate", get_frameRate, null);
        L.RegVar("length", get_length, null);
        L.RegVar("width", get_width, null);
        L.RegVar("height", get_height, null);
        L.RegVar("pixelAspectRatioNumerator", get_pixelAspectRatioNumerator, null);
        L.RegVar("pixelAspectRatioDenominator", get_pixelAspectRatioDenominator, null);
        L.RegVar("audioTrackCount", get_audioTrackCount, null);
        L.RegVar("controlledAudioTrackMaxCount", get_controlledAudioTrackMaxCount, null);
        L.RegVar("controlledAudioTrackCount", get_controlledAudioTrackCount, set_controlledAudioTrackCount);
        L.RegVar("audioOutputMode", get_audioOutputMode, set_audioOutputMode);
        L.RegVar("canSetDirectAudioVolume", get_canSetDirectAudioVolume, null);
        L.RegVar("sendFrameReadyEvents", get_sendFrameReadyEvents, set_sendFrameReadyEvents);
        L.RegVar("prepareCompleted", get_prepareCompleted, set_prepareCompleted);
        L.RegVar("loopPointReached", get_loopPointReached, set_loopPointReached);
        L.RegVar("started", get_started, set_started);
        L.RegVar("frameDropped", get_frameDropped, set_frameDropped);
        L.RegVar("errorReceived", get_errorReceived, set_errorReceived);
        L.RegVar("seekCompleted", get_seekCompleted, set_seekCompleted);
        L.RegVar("clockResyncOccurred", get_clockResyncOccurred, set_clockResyncOccurred);
        L.RegVar("frameReady", get_frameReady, set_frameReady);
        L.RegFunction("FrameReadyEventHandler", UnityEngine_Video_VideoPlayer_FrameReadyEventHandler);
        L.RegFunction("TimeEventHandler", UnityEngine_Video_VideoPlayer_TimeEventHandler);
        L.RegFunction("EventHandler", UnityEngine_Video_VideoPlayer_EventHandler);
        L.RegFunction("ErrorEventHandler", UnityEngine_Video_VideoPlayer_ErrorEventHandler);
        L.EndClass();
    }

    // RVA: 0x24CD268
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Video_VideoPlayer(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.Video.VideoPlayer.New");
            ToLua.PushSealed(L, new VideoPlayer());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CD428
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Prepare(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            target.Prepare();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CD5D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            target.Play();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CD778
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Pause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            target.Pause();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CD920
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Stop(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            target.Stop();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CDAC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StepForward(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            target.StepForward();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CDC70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAudioLanguageCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            LuaDLL.lua_pushstring(L, target.GetAudioLanguageCode((ushort)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CDE88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAudioChannelCount(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            LuaDLL.lua_pushnumber(L, target.GetAudioChannelCount((ushort)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CE0A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAudioSampleRate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            LuaDLL.lua_pushnumber(L, target.GetAudioSampleRate((ushort)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CE2BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EnableAudioTrack(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            target.EnableAudioTrack((ushort)LuaDLL.luaL_checknumber(L, 2), LuaDLL.luaL_checkboolean(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CE4D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsAudioTrackEnabled(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            LuaDLL.lua_pushboolean(L, target.IsAudioTrackEnabled((ushort)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CE6EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetDirectAudioVolume(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            LuaDLL.lua_pushnumber(L, target.GetDirectAudioVolume((ushort)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CE904
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDirectAudioVolume(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            target.SetDirectAudioVolume((ushort)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CEB1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetDirectAudioMute(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            LuaDLL.lua_pushboolean(L, target.GetDirectAudioMute((ushort)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CED34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDirectAudioMute(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            target.SetDirectAudioMute((ushort)LuaDLL.luaL_checknumber(L, 2), LuaDLL.luaL_checkboolean(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CEF4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTargetAudioSource(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            ToLua.PushSealed(L, target.GetTargetAudioSource((ushort)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CF16C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTargetAudioSource(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            target.SetTargetAudioSource((ushort)LuaDLL.luaL_checknumber(L, 2), (AudioSource)ToLua.CheckObject(L, 3, typeof(AudioSource)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CF3C4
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

    // RVA: 0x24CF608
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_source(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((VideoPlayer)obj).source);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index source on a nil value"); }
    }

    // RVA: 0x24CF7B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_url(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((VideoPlayer)obj).url);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index url on a nil value"); }
    }

    // RVA: 0x24CF970
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_clip(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((VideoPlayer)obj).clip);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index clip on a nil value"); }
    }

    // RVA: 0x24CFB0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_renderMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((VideoPlayer)obj).renderMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index renderMode on a nil value"); }
    }

    // RVA: 0x24CFCBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_targetCamera(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((VideoPlayer)obj).targetCamera);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index targetCamera on a nil value"); }
    }

    // RVA: 0x24CFE58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_targetTexture(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((VideoPlayer)obj).targetTexture);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index targetTexture on a nil value"); }
    }

    // RVA: 0x24CFFEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_targetMaterialRenderer(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((VideoPlayer)obj).targetMaterialRenderer);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index targetMaterialRenderer on a nil value"); }
    }

    // RVA: 0x24D0180
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_targetMaterialProperty(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((VideoPlayer)obj).targetMaterialProperty);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index targetMaterialProperty on a nil value"); }
    }

    // RVA: 0x24D0338
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_aspectRatio(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((VideoPlayer)obj).aspectRatio);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index aspectRatio on a nil value"); }
    }

    // RVA: 0x24D04E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_targetCameraAlpha(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((VideoPlayer)obj).targetCameraAlpha);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index targetCameraAlpha on a nil value"); }
    }

    // RVA: 0x24D06AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_targetCamera3DLayout(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((VideoPlayer)obj).targetCamera3DLayout);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index targetCamera3DLayout on a nil value"); }
    }

    // RVA: 0x24D085C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_texture(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((VideoPlayer)obj).texture);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index texture on a nil value"); }
    }

    // RVA: 0x24D09F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isPrepared(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((VideoPlayer)obj).isPrepared);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isPrepared on a nil value"); }
    }

    // RVA: 0x24D0BA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_waitForFirstFrame(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((VideoPlayer)obj).waitForFirstFrame);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index waitForFirstFrame on a nil value"); }
    }

    // RVA: 0x24D0D60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_playOnAwake(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((VideoPlayer)obj).playOnAwake);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index playOnAwake on a nil value"); }
    }

    // RVA: 0x24D0F18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isPlaying(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((VideoPlayer)obj).isPlaying);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isPlaying on a nil value"); }
    }

    // RVA: 0x24D10D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isPaused(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((VideoPlayer)obj).isPaused);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isPaused on a nil value"); }
    }

    // RVA: 0x24D1288
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_canSetTime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((VideoPlayer)obj).canSetTime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index canSetTime on a nil value"); }
    }

    // RVA: 0x24D1440
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_time(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((VideoPlayer)obj).time);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index time on a nil value"); }
    }

    // RVA: 0x24D1604
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_frame(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.tolua_pushint64(L, ((VideoPlayer)obj).frame);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index frame on a nil value"); }
    }

    // RVA: 0x24D17BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_clockTime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((VideoPlayer)obj).clockTime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index clockTime on a nil value"); }
    }

    // RVA: 0x24D1980
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_canStep(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((VideoPlayer)obj).canStep);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index canStep on a nil value"); }
    }

    // RVA: 0x24D1B38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_canSetPlaybackSpeed(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((VideoPlayer)obj).canSetPlaybackSpeed);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index canSetPlaybackSpeed on a nil value"); }
    }

    // RVA: 0x24D1CF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_playbackSpeed(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((VideoPlayer)obj).playbackSpeed);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index playbackSpeed on a nil value"); }
    }

    // RVA: 0x24D1EB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isLooping(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((VideoPlayer)obj).isLooping);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isLooping on a nil value"); }
    }

    // RVA: 0x24D206C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_canSetTimeSource(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((VideoPlayer)obj).canSetTimeSource);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index canSetTimeSource on a nil value"); }
    }

    // RVA: 0x24D2224
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_timeSource(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((VideoPlayer)obj).timeSource);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index timeSource on a nil value"); }
    }

    // RVA: 0x24D23D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_timeReference(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((VideoPlayer)obj).timeReference);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index timeReference on a nil value"); }
    }

    // RVA: 0x24D2584
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_externalReferenceTime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((VideoPlayer)obj).externalReferenceTime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index externalReferenceTime on a nil value"); }
    }

    // RVA: 0x24D2748
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_canSetSkipOnDrop(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((VideoPlayer)obj).canSetSkipOnDrop);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index canSetSkipOnDrop on a nil value"); }
    }

    // RVA: 0x24D2900
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_skipOnDrop(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((VideoPlayer)obj).skipOnDrop);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index skipOnDrop on a nil value"); }
    }

    // RVA: 0x24D2AB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_frameCount(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.tolua_pushuint64(L, ((VideoPlayer)obj).frameCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index frameCount on a nil value"); }
    }

    // RVA: 0x24D2C70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_frameRate(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((VideoPlayer)obj).frameRate);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index frameRate on a nil value"); }
    }

    // RVA: 0x24D2E34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_length(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((VideoPlayer)obj).length);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index length on a nil value"); }
    }

    // RVA: 0x24D2FF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_width(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((VideoPlayer)obj).width);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index width on a nil value"); }
    }

    // RVA: 0x24D31B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_height(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((VideoPlayer)obj).height);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index height on a nil value"); }
    }

    // RVA: 0x24D3368
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pixelAspectRatioNumerator(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((VideoPlayer)obj).pixelAspectRatioNumerator);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index pixelAspectRatioNumerator on a nil value"); }
    }

    // RVA: 0x24D3520
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pixelAspectRatioDenominator(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((VideoPlayer)obj).pixelAspectRatioDenominator);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index pixelAspectRatioDenominator on a nil value"); }
    }

    // RVA: 0x24D36D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_audioTrackCount(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((VideoPlayer)obj).audioTrackCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index audioTrackCount on a nil value"); }
    }

    // RVA: 0x24D3894
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_controlledAudioTrackMaxCount(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, VideoPlayer.controlledAudioTrackMaxCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24D39C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_controlledAudioTrackCount(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((VideoPlayer)obj).controlledAudioTrackCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index controlledAudioTrackCount on a nil value"); }
    }

    // RVA: 0x24D3B84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_audioOutputMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((VideoPlayer)obj).audioOutputMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index audioOutputMode on a nil value"); }
    }

    // RVA: 0x24D3D34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_canSetDirectAudioVolume(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((VideoPlayer)obj).canSetDirectAudioVolume);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index canSetDirectAudioVolume on a nil value"); }
    }

    // RVA: 0x24D3EEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sendFrameReadyEvents(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((VideoPlayer)obj).sendFrameReadyEvents);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sendFrameReadyEvents on a nil value"); }
    }

    // RVA: 0x24D40A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_prepareCompleted(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(VideoPlayer.EventHandler)));
        return 1;
    }

    // RVA: 0x24D4180
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_loopPointReached(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(VideoPlayer.EventHandler)));
        return 1;
    }

    // RVA: 0x24D425C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_started(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(VideoPlayer.EventHandler)));
        return 1;
    }

    // RVA: 0x24D4338
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_frameDropped(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(VideoPlayer.EventHandler)));
        return 1;
    }

    // RVA: 0x24D4414
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_errorReceived(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(VideoPlayer.ErrorEventHandler)));
        return 1;
    }

    // RVA: 0x24D44F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_seekCompleted(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(VideoPlayer.EventHandler)));
        return 1;
    }

    // RVA: 0x24D45CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_clockResyncOccurred(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(VideoPlayer.TimeEventHandler)));
        return 1;
    }

    // RVA: 0x24D46A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_frameReady(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(VideoPlayer.FrameReadyEventHandler)));
        return 1;
    }

    // RVA: 0x24D4784
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_source(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).source = (VideoSource)ToLua.CheckObject(L, 2, typeof(VideoSource));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index source on a nil value"); }
    }

    // RVA: 0x24D498C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_url(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).url = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index url on a nil value"); }
    }

    // RVA: 0x24D4B24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_clip(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).clip = (VideoClip)ToLua.CheckObject(L, 2, typeof(VideoClip));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index clip on a nil value"); }
    }

    // RVA: 0x24D4D24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_renderMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).renderMode = (VideoRenderMode)ToLua.CheckObject(L, 2, typeof(VideoRenderMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index renderMode on a nil value"); }
    }

    // RVA: 0x24D4F2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_targetCamera(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).targetCamera = (Camera)ToLua.CheckObject(L, 2, typeof(Camera));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index targetCamera on a nil value"); }
    }

    // RVA: 0x24D512C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_targetTexture(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).targetTexture = (RenderTexture)ToLua.CheckObject<RenderTexture>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index targetTexture on a nil value"); }
    }

    // RVA: 0x24D530C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_targetMaterialRenderer(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).targetMaterialRenderer = (Renderer)ToLua.CheckObject<Renderer>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index targetMaterialRenderer on a nil value"); }
    }

    // RVA: 0x24D54EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_targetMaterialProperty(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).targetMaterialProperty = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index targetMaterialProperty on a nil value"); }
    }

    // RVA: 0x24D5684
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_aspectRatio(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).aspectRatio = (VideoAspectRatio)ToLua.CheckObject(L, 2, typeof(VideoAspectRatio));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index aspectRatio on a nil value"); }
    }

    // RVA: 0x24D588C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_targetCameraAlpha(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).targetCameraAlpha = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index targetCameraAlpha on a nil value"); }
    }

    // RVA: 0x24D5A44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_targetCamera3DLayout(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).targetCamera3DLayout = (Video3DLayout)ToLua.CheckObject(L, 2, typeof(Video3DLayout));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index targetCamera3DLayout on a nil value"); }
    }

    // RVA: 0x24D5C4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_waitForFirstFrame(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).waitForFirstFrame = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index waitForFirstFrame on a nil value"); }
    }

    // RVA: 0x24D5E04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_playOnAwake(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).playOnAwake = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index playOnAwake on a nil value"); }
    }

    // RVA: 0x24D5FBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_time(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).time = LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index time on a nil value"); }
    }

    // RVA: 0x24D6170
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_frame(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).frame = LuaDLL.tolua_checkint64(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index frame on a nil value"); }
    }

    // RVA: 0x24D632C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_playbackSpeed(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).playbackSpeed = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index playbackSpeed on a nil value"); }
    }

    // RVA: 0x24D64E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isLooping(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).isLooping = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isLooping on a nil value"); }
    }

    // RVA: 0x24D669C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_timeSource(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).timeSource = (VideoTimeSource)ToLua.CheckObject(L, 2, typeof(VideoTimeSource));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index timeSource on a nil value"); }
    }

    // RVA: 0x24D68A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_timeReference(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).timeReference = (VideoTimeReference)ToLua.CheckObject(L, 2, typeof(VideoTimeReference));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index timeReference on a nil value"); }
    }

    // RVA: 0x24D6AAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_externalReferenceTime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).externalReferenceTime = LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index externalReferenceTime on a nil value"); }
    }

    // RVA: 0x24D6C60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_skipOnDrop(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).skipOnDrop = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index skipOnDrop on a nil value"); }
    }

    // RVA: 0x24D6E18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_controlledAudioTrackCount(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).controlledAudioTrackCount = (ushort)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index controlledAudioTrackCount on a nil value"); }
    }

    // RVA: 0x24D6FDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_audioOutputMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).audioOutputMode = (VideoAudioOutputMode)ToLua.CheckObject(L, 2, typeof(VideoAudioOutputMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index audioOutputMode on a nil value"); }
    }

    // RVA: 0x24D71E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sendFrameReadyEvents(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((VideoPlayer)obj).sendFrameReadyEvents = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sendFrameReadyEvents on a nil value"); }
    }

    // RVA: 0x24D739C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_prepareCompleted(IntPtr L)
    {
        try
        {
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UnityEngine.Video.VideoPlayer.prepareCompleted' can only appear on the left hand side of += or -= when used outside of the type 'UnityEngine.Video.VideoPlayer'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.prepareCompleted += (VideoPlayer.EventHandler)ev.func;
            else if (ev.op == EventOp.Sub)
                target.prepareCompleted -= (VideoPlayer.EventHandler)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24D76C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_loopPointReached(IntPtr L)
    {
        try
        {
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UnityEngine.Video.VideoPlayer.loopPointReached' can only appear on the left hand side of += or -= when used outside of the type 'UnityEngine.Video.VideoPlayer'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.loopPointReached += (VideoPlayer.EventHandler)ev.func;
            else if (ev.op == EventOp.Sub)
                target.loopPointReached -= (VideoPlayer.EventHandler)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24D79EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_started(IntPtr L)
    {
        try
        {
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UnityEngine.Video.VideoPlayer.started' can only appear on the left hand side of += or -= when used outside of the type 'UnityEngine.Video.VideoPlayer'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.started += (VideoPlayer.EventHandler)ev.func;
            else if (ev.op == EventOp.Sub)
                target.started -= (VideoPlayer.EventHandler)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24D7D14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_frameDropped(IntPtr L)
    {
        try
        {
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UnityEngine.Video.VideoPlayer.frameDropped' can only appear on the left hand side of += or -= when used outside of the type 'UnityEngine.Video.VideoPlayer'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.frameDropped += (VideoPlayer.EventHandler)ev.func;
            else if (ev.op == EventOp.Sub)
                target.frameDropped -= (VideoPlayer.EventHandler)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24D803C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_errorReceived(IntPtr L)
    {
        try
        {
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UnityEngine.Video.VideoPlayer.errorReceived' can only appear on the left hand side of += or -= when used outside of the type 'UnityEngine.Video.VideoPlayer'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.errorReceived += (VideoPlayer.ErrorEventHandler)ev.func;
            else if (ev.op == EventOp.Sub)
                target.errorReceived -= (VideoPlayer.ErrorEventHandler)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24D8364
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_seekCompleted(IntPtr L)
    {
        try
        {
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UnityEngine.Video.VideoPlayer.seekCompleted' can only appear on the left hand side of += or -= when used outside of the type 'UnityEngine.Video.VideoPlayer'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.seekCompleted += (VideoPlayer.EventHandler)ev.func;
            else if (ev.op == EventOp.Sub)
                target.seekCompleted -= (VideoPlayer.EventHandler)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24D868C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_clockResyncOccurred(IntPtr L)
    {
        try
        {
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UnityEngine.Video.VideoPlayer.clockResyncOccurred' can only appear on the left hand side of += or -= when used outside of the type 'UnityEngine.Video.VideoPlayer'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.clockResyncOccurred += (VideoPlayer.TimeEventHandler)ev.func;
            else if (ev.op == EventOp.Sub)
                target.clockResyncOccurred -= (VideoPlayer.TimeEventHandler)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24D89B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_frameReady(IntPtr L)
    {
        try
        {
            VideoPlayer target = (VideoPlayer)ToLua.CheckObject(L, 1, typeof(VideoPlayer));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UnityEngine.Video.VideoPlayer.frameReady' can only appear on the left hand side of += or -= when used outside of the type 'UnityEngine.Video.VideoPlayer'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.frameReady += (VideoPlayer.FrameReadyEventHandler)ev.func;
            else if (ev.op == EventOp.Sub)
                target.frameReady -= (VideoPlayer.FrameReadyEventHandler)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24D8CDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Video_VideoPlayer_FrameReadyEventHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ToLua.Push(L, DelegateTraits<VideoPlayer.FrameReadyEventHandler>.Create(func));
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ToLua.Push(L, DelegateTraits<VideoPlayer.FrameReadyEventHandler>.Create(func, table));
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24D8F44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Video_VideoPlayer_TimeEventHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ToLua.Push(L, DelegateTraits<VideoPlayer.TimeEventHandler>.Create(func));
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ToLua.Push(L, DelegateTraits<VideoPlayer.TimeEventHandler>.Create(func, table));
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24D91AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Video_VideoPlayer_EventHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ToLua.Push(L, DelegateTraits<VideoPlayer.EventHandler>.Create(func));
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ToLua.Push(L, DelegateTraits<VideoPlayer.EventHandler>.Create(func, table));
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24D9414
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Video_VideoPlayer_ErrorEventHandler(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ToLua.Push(L, DelegateTraits<VideoPlayer.ErrorEventHandler>.Create(func));
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ToLua.Push(L, DelegateTraits<VideoPlayer.ErrorEventHandler>.Create(func, table));
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24DAF58
    public UnityEngine_Video_VideoPlayerWrap() { }
}
