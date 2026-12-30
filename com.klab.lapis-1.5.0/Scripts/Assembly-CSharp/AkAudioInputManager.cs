// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkAudioInputManager（Wwise 音频输入回调管理，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  说明：dump 中的 [MonoPInvokeCallback] 属 AOT 提示，按仓库惯例未还原。
// =============================================================================

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public static class AkAudioInputManager
{
    public delegate bool AudioSamplesDelegate(uint playingID, uint channelIndex, float[] samples);

    public delegate void AudioFormatDelegate(uint playingID, AkAudioFormat format);

    // 调用约定在 dump 中仅显示为特性地址，Android/ARM64 下与 Cdecl 等价。
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate bool AudioSamplesInteropDelegate(uint playingID, [In, Out] float[] samples,
        uint channelIndex, uint frames);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void AudioFormatInteropDelegate(uint playingID, IntPtr format);

    private static bool initialized;                                                       // 0x0
    private static readonly Dictionary<uint, AudioSamplesDelegate> audioSamplesDelegates;   // 0x8
    private static readonly Dictionary<uint, AudioFormatDelegate> audioFormatDelegates;     // 0x10
    private static readonly AkAudioFormat audioFormat;                                      // 0x18
    private static readonly AudioSamplesInteropDelegate audioSamplesDelegate;               // 0x20
    private static readonly AudioFormatInteropDelegate audioFormatDelegate;                 // 0x28

    // RVA: 0x163E150
    private static bool InternalAudioSamplesDelegate(uint playingID, float[] samples, uint channelIndex, uint frames)
    {
        if (!audioSamplesDelegates.ContainsKey(playingID))   // 0x163E1D0
        {
            return false;
        }

        return audioSamplesDelegates[playingID](playingID, channelIndex, samples);   // 0x163E230
    }

    // RVA: 0x163E24C
    private static void InternalAudioFormatDelegate(uint playingID, IntPtr format)
    {
        if (!audioFormatDelegates.ContainsKey(playingID))   // 0x163E2C8
        {
            return;
        }

        audioFormat.setCPtr(format);                        // 0x163E304
        audioFormatDelegates[playingID](playingID, audioFormat);   // 0x163E34C
    }

    // RVA: 0x163E444
    private static void TryInitialize()
    {
        if (initialized)   // 0x163E49C
        {
            return;
        }

        initialized = true;   // 0x163E4D0
        AkSoundEngine.SetAudioInputCallbacks(audioSamplesDelegate, audioFormatDelegate);   // 0x163E514
    }

    // RVA: 0x163E518
    private static void AddPlayingID(uint playingID, AudioSamplesDelegate sampleDelegate,
        AudioFormatDelegate formatDelegate)
    {
        if (playingID == 0)   // 0x163E558
        {
            return;
        }

        if (sampleDelegate != null)   // 0x163E55C
        {
            audioSamplesDelegates.Add(playingID, sampleDelegate);   // 0x163E5A4
        }

        if (formatDelegate != null)
        {
            audioFormatDelegates.Add(playingID, formatDelegate);    // 0x163E5F4
        }
    }

    // RVA: 0x163E364
    public static uint PostAudioInputEvent(AK.Wwise.Event akEvent, GameObject gameObject,
        AudioSamplesDelegate sampleDelegate, AudioFormatDelegate formatDelegate = null)
    {
        TryInitialize();   // 0x163E3CC

        uint playingID = akEvent.Post(gameObject, (uint)AkCallbackType.AK_EndOfEvent,
            EventCallback, null);   // 0x163E414
        AddPlayingID(playingID, sampleDelegate, formatDelegate);   // 0x163E424
        return playingID;
    }

    // RVA: 0x163E60C
    public static uint PostAudioInputEvent(uint akEventID, GameObject gameObject,
        AudioSamplesDelegate sampleDelegate, AudioFormatDelegate formatDelegate = null)
    {
        TryInitialize();   // 0x163E674

        uint playingID = AkSoundEngine.PostEvent(akEventID, gameObject,
            (uint)AkCallbackType.AK_EndOfEvent, EventCallback, null);   // 0x163E6DC
        AddPlayingID(playingID, sampleDelegate, formatDelegate);        // 0x163E6EC
        return playingID;
    }

    // RVA: 0x163E708
    public static uint PostAudioInputEvent(string akEventName, GameObject gameObject,
        AudioSamplesDelegate sampleDelegate, AudioFormatDelegate formatDelegate = null)
    {
        TryInitialize();   // 0x163E770

        uint playingID = AkSoundEngine.PostEvent(akEventName, gameObject,
            (uint)AkCallbackType.AK_EndOfEvent, EventCallback, null);   // 0x163E7D8
        AddPlayingID(playingID, sampleDelegate, formatDelegate);        // 0x163E7E8
        return playingID;
    }

    // RVA: 0x163ED24
    private static void EventCallback(object cookie, AkCallbackType type, AkCallbackInfo callbackInfo)
    {
        if (type != AkCallbackType.AK_EndOfEvent || callbackInfo == null)   // 0x163ED60 / 0x163ED68
        {
            return;
        }

        AkEventCallbackInfo info = callbackInfo as AkEventCallbackInfo;   // 0x163ED6C
        if (info == null)
        {
            return;
        }

        audioSamplesDelegates.Remove(info.playingID);   // 0x163EE08
        audioFormatDelegates.Remove(info.playingID);    // 0x163EE48
    }

    // RVA: 0x163EE50
    static AkAudioInputManager()
    {
        audioSamplesDelegates = new Dictionary<uint, AudioSamplesDelegate>();   // 0x163EEB4
        audioFormatDelegates = new Dictionary<uint, AudioFormatDelegate>();     // 0x163EEE4
        audioFormat = new AkAudioFormat();                                      // 0x163EF08
        audioSamplesDelegate = new AudioSamplesInteropDelegate(InternalAudioSamplesDelegate);   // 0x163EF3C
        audioFormatDelegate = new AudioFormatInteropDelegate(InternalAudioFormatDelegate);      // 0x163EF70
    }
}
