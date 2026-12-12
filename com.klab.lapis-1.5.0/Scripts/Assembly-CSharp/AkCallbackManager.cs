// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkCallbackManager（Wwise 回调管理器，全局命名空间）
//  来源：Il2CppDumper 元数据 + libil2cpp.so（逐指令还原）
//  已还原：IsLoggingEnabled、RemoveEventCallback(0x1FCA0D8)、
//          RemoveEventCallbackCookie(0x1FCA314)、RemoveBankCallback(0x1FCA574)、
//          SetLastAddedPlayingID(0x1FCA7D4)、Init(0x1FCA89C)、Term(0x1FCAA44)、
//          SetMonitoringCallback(0x1FCAB80)、SetBGMCallback(0x1FCAC6C)、
//          PostCallbacks(0x1FCAD14)、cctor(0x1FCC34C) 及全部嵌套类型。
//  依赖：AkCallbackSerializer、AkSoundEnginePINVOKE、Ak*CallbackInfo 包装器。
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

public static class AkCallbackManager
{
    private static bool IsLoggingEnabled { get; set; }   // 0x0

    private static readonly AkEventCallbackInfo AkEventCallbackInfo;                                // 0x8
    private static readonly AkDynamicSequenceItemCallbackInfo AkDynamicSequenceItemCallbackInfo;    // 0x10
    private static readonly AkMIDIEventCallbackInfo AkMIDIEventCallbackInfo;                        // 0x18
    private static readonly AkMarkerCallbackInfo AkMarkerCallbackInfo;                              // 0x20
    private static readonly AkDurationCallbackInfo AkDurationCallbackInfo;                          // 0x28
    private static readonly AkMusicSyncCallbackInfo AkMusicSyncCallbackInfo;                        // 0x30
    private static readonly AkMusicPlaylistCallbackInfo AkMusicPlaylistCallbackInfo;                // 0x38
    private static readonly AkAudioSourceChangeCallbackInfo AkAudioSourceChangeCallbackInfo;        // 0x40
    private static readonly AkMonitoringCallbackInfo AkMonitoringCallbackInfo;                      // 0x48
    private static readonly AkBankCallbackInfo AkBankCallbackInfo;                                  // 0x50

    private static readonly Dictionary<int, EventCallbackPackage> m_mapEventCallbacks;              // 0x58
    private static readonly Dictionary<int, BankCallbackPackage> m_mapBankCallbacks;                // 0x60
    private static EventCallbackPackage m_LastAddedEventPackage;                                    // 0x68
    private static IntPtr m_pNotifMem;                                                              // 0x70
    private static MonitoringCallback m_MonitoringCB;                                               // 0x78
    private static BGMCallbackPackage ms_sourceChangeCallbackPkg;                                   // 0x80

    // ---- 嵌套委托 ----
    public delegate void EventCallback(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info);

    public delegate void MonitoringCallback(
        AkMonitorErrorCode in_errorCode,
        AkMonitorErrorLevel in_errorLevel,
        uint in_playingID,
        ulong in_gameObjID,
        string in_msg);

    public delegate void BankCallback(
        uint in_bankID,
        IntPtr in_InMemoryBankPtr,
        AKRESULT in_eLoadResult,
        object in_Cookie);

    public delegate AKRESULT BGMCallback(bool in_bOtherAudioPlaying, object in_Cookie);

    // ---- 嵌套类型 ----
    public class EventCallbackPackage
    {
        public bool m_bNotifyEndOfEvent;   // 0x10
        public EventCallback m_Callback;   // 0x18
        public object m_Cookie;            // 0x20
        public uint m_playingID;           // 0x28

        // RVA: 0x1FCCAC0
        public static EventCallbackPackage Create(EventCallback in_cb, object in_cookie, ref uint io_Flags)
        {
            if (in_cb == null || io_Flags == 0)     // 0x1FCCB00/0x1FCCB08
            {
                io_Flags = 0;                       // 0x1FCCBB8
                return null;
            }

            EventCallbackPackage evt = new EventCallbackPackage();
            evt.m_Callback = in_cb;                 // 0x1FCCB2C
            evt.m_Cookie = in_cookie;               // 0x1FCCB2C
            evt.m_bNotifyEndOfEvent = (io_Flags & 1) != 0;   // 0x1FCCB3C
            io_Flags |= 1;                          // 0x1FCCB48

            m_mapEventCallbacks[evt.GetHashCode()] = evt;    // 0x1FCCBA0（虚调用 slot 2）
            m_LastAddedEventPackage = evt;          // 0x1FCCBAC
            return evt;
        }

        // RVA: 0x1FCCBD4
        public EventCallbackPackage()
        {
        }
    }

    public class BankCallbackPackage
    {
        public BankCallback m_Callback;   // 0x10
        public object m_Cookie;           // 0x18

        // RVA: 0x1FCC948
        public BankCallbackPackage(BankCallback in_cb, object in_cookie)
        {
            m_Callback = in_cb;
            m_Cookie = in_cookie;
        }
    }

    public class BGMCallbackPackage
    {
        public BGMCallback m_Callback;   // 0x10
        public object m_Cookie;           // 0x18

        // RVA: 0x1FCAD0C
        public BGMCallbackPackage()
        {
        }
    }

    public class InitializationSettings
    {
        public static int DefaultBufferSize;         // 0x0
        public static bool DefaultIsLoggingEnabled;  // 0x4
        public int BufferSize;                       // 0x10
        public bool IsLoggingEnabled;                // 0x14

        // RVA: 0x1FCCBDC
        static InitializationSettings()
        {
            DefaultBufferSize = 0x1000;              // 4096
            DefaultIsLoggingEnabled = true;
        }

        // RVA: 0x1FC90F0
        public InitializationSettings()
        {
            BufferSize = DefaultBufferSize;
            IsLoggingEnabled = DefaultIsLoggingEnabled;
        }
    }

    // ---- 方法 ----
    // RVA: 0x1FCA0D8
    public static void RemoveEventCallback(uint in_playingID)
    {
        List<int> matched = new List<int>();                       // 0x1FCA148

        if (m_mapEventCallbacks != null)                           // 0x1FCA174
        {
            foreach (KeyValuePair<int, EventCallbackPackage> pair in m_mapEventCallbacks)
            {
                if (pair.Value.m_playingID == in_playingID)        // 0x1FCA1C4
                {
                    matched.Add(pair.Key);                         // 0x1FCA1E8
                }
            }
        }

        for (int i = 0; i < matched.Count; i++)                    // 0x1FCA204–0x1FCA278
        {
            m_mapEventCallbacks.Remove(matched[i]);                // 0x1FCA26C
        }

        AkSoundEnginePINVOKE.CSharp_CancelEventCallback(in_playingID);   // 0x1FCA2A4
    }

    // RVA: 0x1FCA314
    public static void RemoveEventCallbackCookie(object in_cookie)
    {
        List<int> matched = new List<int>();

        if (m_mapEventCallbacks != null)
        {
            foreach (KeyValuePair<int, EventCallbackPackage> pair in m_mapEventCallbacks)
            {
                if (pair.Value.m_Cookie == in_cookie)              // 0x1FCA408
                {
                    matched.Add(pair.Key);
                }
            }
        }

        for (int i = 0; i < matched.Count; i++)
        {
            m_mapEventCallbacks.Remove(matched[i]);
            AkSoundEnginePINVOKE.CSharp_CancelEventCallbackCookie((IntPtr)matched[i]);   // 0x1FCA4F4
        }
    }

    // RVA: 0x1FCA574
    public static void RemoveBankCallback(object in_cookie)
    {
        List<int> matched = new List<int>();

        if (m_mapBankCallbacks != null)
        {
            foreach (KeyValuePair<int, BankCallbackPackage> pair in m_mapBankCallbacks)
            {
                if (pair.Value.m_Cookie == in_cookie)              // 0x1FCA668
                {
                    matched.Add(pair.Key);
                }
            }
        }

        for (int i = 0; i < matched.Count; i++)
        {
            m_mapBankCallbacks.Remove(matched[i]);
            AkSoundEnginePINVOKE.CSharp_CancelBankCallbackCookie((IntPtr)matched[i]);   // 0x1FCA754
        }
    }

    // RVA: 0x1FCA7D4
    public static void SetLastAddedPlayingID(uint in_playingID)
    {
        if (m_LastAddedEventPackage != null && m_LastAddedEventPackage.m_playingID == 0)   // 0x1FCA834/0x1FCA85C
        {
            m_LastAddedEventPackage.m_playingID = in_playingID;   // 0x1FCA888
        }
    }

    // RVA: 0x1FCA89C
    public static AKRESULT Init(InitializationSettings settings)
    {
        IsLoggingEnabled = settings.IsLoggingEnabled;              // 0x1FCA940
        m_pNotifMem = settings.BufferSize >= 1                     // 0x1FCA94C
            ? System.Runtime.InteropServices.Marshal.AllocHGlobal(settings.BufferSize)   // 0x1FCA978
            : IntPtr.Zero;

        return AkCallbackSerializer.Init(m_pNotifMem, (uint)settings.BufferSize);   // 0x1FCA9C4（尾调用）
    }

    // RVA: 0x1FCAA44
    public static void Term()
    {
        if (m_pNotifMem != IntPtr.Zero)                            // 0x1FCAAA8
        {
            AkCallbackSerializer.Term();                           // 0x1FCAAB0
            System.Runtime.InteropServices.Marshal.FreeHGlobal(m_pNotifMem);   // 0x1FCAB04
            m_pNotifMem = IntPtr.Zero;                             // 0x1FCAB10
        }
    }

    // RVA: 0x1FCAB80
    public static void SetMonitoringCallback(AkMonitorErrorLevel in_Level, MonitoringCallback in_CB)
    {
        AkCallbackSerializer.SetLocalOutput(in_CB != null ? (uint)in_Level : 0);   // 0x1FCABC0
        m_MonitoringCB = in_CB;                                    // 0x1FCABF0
    }

    // RVA: 0x1FCAC6C
    public static void SetBGMCallback(BGMCallback in_CB, object in_cookie)
    {
        BGMCallbackPackage pkg = new BGMCallbackPackage();
        pkg.m_Callback = in_CB;                                    // 0x1FCACC8
        pkg.m_Cookie = in_cookie;
        ms_sourceChangeCallbackPkg = pkg;                          // 0x1FCACF4
    }

    // RVA: 0x1FCAD14
    public static int PostCallbacks()
    {
        if (m_pNotifMem == IntPtr.Zero)                            // 0x1FCAD94
        {
            return 0;
        }

        int n = 0;                                                 // w19
        IntPtr pHeader = AkCallbackSerializer.Lock();              // 0x1FCADA4

        while (pHeader != IntPtr.Zero)                             // 0x1FCADBC
        {
            IntPtr pPackage = AkSoundEnginePINVOKE.CSharp_AkSerializedCallbackHeader_pPackage_get(pHeader);   // 0x1FCADF0
            AkCallbackType eType = (AkCallbackType)AkSoundEnginePINVOKE.CSharp_AkSerializedCallbackHeader_eType_get(pHeader);
            IntPtr pData = AkSoundEnginePINVOKE.CSharp_AkSerializedCallbackHeader_GetData(pHeader);           // 0x1FCAE14

            if (eType == AkCallbackType.AK_AudioSourceChange)             // 0x1FCAE30
            {
                if (ms_sourceChangeCallbackPkg != null && ms_sourceChangeCallbackPkg.m_Callback != null)
                {
                    AkAudioSourceChangeCallbackInfo.setCPtr(pData);       // 0x1FCAEC4
                    ms_sourceChangeCallbackPkg.m_Callback(
                        AkAudioSourceChangeCallbackInfo.get_bOtherAudioPlaying(),   // 0x1FCAEF0
                        ms_sourceChangeCallbackPkg.m_Cookie);                       // 0x1FCAF14
                }
            }
            else if (eType == AkCallbackType.AK_Bank)                     // 0x1FCAE24
            {
                BankCallbackPackage pkg;
                if (!m_mapBankCallbacks.TryGetValue((int)pPackage, out pkg))   // 0x1FCB050
                {
                    Debug.LogError("WwiseUnity: BankCallbackPackage not found for <" + ((IntPtr)pPackage) + ">.");   // 0x1FCB644
                    AkCallbackSerializer.Unlock();                        // 0x1FCB6AC
                    return n;
                }

                m_mapBankCallbacks.Remove((int)pPackage);                 // 0x1FCB0A0

                if (pkg != null && pkg.m_Callback != null)                // 0x1FCB0A4/0x1FCB0B0
                {
                    AkBankCallbackInfo.setCPtr(pData);                    // 0x1FCB0E0
                    pkg.m_Callback(
                        AkBankCallbackInfo.get_bankID(),                  // 0x1FCB108
                        AkBankCallbackInfo.get_inMemoryBankPtr(),         // 0x1FCB120
                        AkBankCallbackInfo.get_loadResult(),              // 0x1FCB138
                        pkg.m_Cookie);                                    // 0x1FCB15C
                }
            }
            else if (eType == AkCallbackType.AK_Monitoring)               // 0x1FCAF1C
            {
                if (m_MonitoringCB != null)                               // 0x1FCB188
                {
                    AkMonitoringCallbackInfo.setCPtr(pData);              // 0x1FCB1B4
                    m_MonitoringCB(
                        AkMonitoringCallbackInfo.get_errorCode(),         // 0x1FCB1D8
                        AkMonitoringCallbackInfo.get_errorLevel(),        // 0x1FCB1F4
                        AkMonitoringCallbackInfo.get_playingID(),         // 0x1FCB210
                        AkMonitoringCallbackInfo.get_gameObjID(),         // 0x1FCB22C
                        AkMonitoringCallbackInfo.get_message());          // 0x1FCB248
                }
            }
            else if (eType == AkCallbackType.AK_AudioInterruption)         // 0x1FCAF20
            {
                // 0x1FCB314：忽略
            }
            else
            {
                EventCallbackPackage pkg;
                if (!m_mapEventCallbacks.TryGetValue((int)pPackage, out pkg))   // 0x1FCAF84
                {
                    Debug.LogError("WwiseUnity: EventCallbackPackage not found for <" + ((IntPtr)pPackage) + ">.");   // 0x1FCB644
                    AkCallbackSerializer.Unlock();
                    return n;
                }

                AkCallbackInfo info = null;
                bool invoke = true;

                switch (eType)
                {
                    case AkCallbackType.AK_EndOfEvent:                        // 0x1FCB364
                        m_mapEventCallbacks.Remove(pkg.GetHashCode());        // 0x1FCB3B8
                        if (!pkg.m_bNotifyEndOfEvent)                         // 0x1FCB3C4
                        {
                            invoke = false;
                        }
                        else
                        {
                            AkEventCallbackInfo.setCPtr(pData);               // 0x1FCB400
                            info = AkEventCallbackInfo;
                        }
                        break;

                    case AkCallbackType.AK_EndOfDynamicSequenceItem:          // 0x1FCB4E8
                        AkDynamicSequenceItemCallbackInfo.setCPtr(pData);
                        info = AkDynamicSequenceItemCallbackInfo;
                        break;

                    case AkCallbackType.AK_Marker:                            // 0x1FCB4A0
                        AkMarkerCallbackInfo.setCPtr(pData);
                        info = AkMarkerCallbackInfo;
                        break;

                    case AkCallbackType.AK_Duration:                          // 0x1FCB530
                        AkDurationCallbackInfo.setCPtr(pData);
                        info = AkDurationCallbackInfo;
                        break;

                    case AkCallbackType.AK_MusicPlaylistSelect:               // 0x1FCB450
                        AkMusicPlaylistCallbackInfo.setCPtr(pData);
                        info = AkMusicPlaylistCallbackInfo;
                        break;

                    case AkCallbackType.AK_MusicPlayStarted:                  // 0x1FCB408
                        AkEventCallbackInfo.setCPtr(pData);
                        info = AkEventCallbackInfo;
                        break;

                    case AkCallbackType.AK_MusicSyncBeat:                     // 0x1FCB2AC
                    case AkCallbackType.AK_MusicSyncBar:
                    case AkCallbackType.AK_MusicSyncEntry:
                    case AkCallbackType.AK_MusicSyncExit:
                    case AkCallbackType.AK_MusicSyncGrid:
                    case AkCallbackType.AK_MusicSyncUserCue:
                    case AkCallbackType.AK_MusicSyncPoint:
                        AkMusicSyncCallbackInfo.setCPtr(pData);
                        info = AkMusicSyncCallbackInfo;
                        break;

                    case AkCallbackType.AK_MIDIEvent:                         // 0x1FCAFB4
                        AkMIDIEventCallbackInfo.setCPtr(pData);
                        info = AkMIDIEventCallbackInfo;
                        break;

                    default:
                        Debug.LogError("WwiseUnity: PostCallbacks aborted due to error: Undefined callback type <"
                            + (int)eType + "> found. Callback object possibly corrupted.");   // 0x1FCB5E0
                        AkCallbackSerializer.Unlock();
                        return n;
                }

                if (invoke)
                {
                    pkg.m_Callback(pkg.m_Cookie, eType, info);                // 0x1FCB310
                }
            }

            pHeader = AkSoundEnginePINVOKE.CSharp_AkSerializedCallbackHeader_pNext_get(pHeader);   // 0x1FCB334
            n++;                                                          // 0x1FCB33C
        }

        AkCallbackSerializer.Unlock();                                    // 0x1FCC2EC
        return n;
    }

    // RVA: 0x1FCC34C
    static AkCallbackManager()
    {
        AkEventCallbackInfo = new AkEventCallbackInfo(IntPtr.Zero, false);
        AkDynamicSequenceItemCallbackInfo = new AkDynamicSequenceItemCallbackInfo(IntPtr.Zero, false);
        AkMIDIEventCallbackInfo = new AkMIDIEventCallbackInfo(IntPtr.Zero, false);
        AkMarkerCallbackInfo = new AkMarkerCallbackInfo(IntPtr.Zero, false);
        AkDurationCallbackInfo = new AkDurationCallbackInfo(IntPtr.Zero, false);
        AkMusicSyncCallbackInfo = new AkMusicSyncCallbackInfo(IntPtr.Zero, false);
        AkMusicPlaylistCallbackInfo = new AkMusicPlaylistCallbackInfo(IntPtr.Zero, false);
        AkAudioSourceChangeCallbackInfo = new AkAudioSourceChangeCallbackInfo(IntPtr.Zero, false);
        AkMonitoringCallbackInfo = new AkMonitoringCallbackInfo(IntPtr.Zero, false);
        AkBankCallbackInfo = new AkBankCallbackInfo(IntPtr.Zero, false);

        m_mapEventCallbacks = new Dictionary<int, EventCallbackPackage>();
        m_mapBankCallbacks = new Dictionary<int, BankCallbackPackage>();
        m_pNotifMem = IntPtr.Zero;
    }
}
