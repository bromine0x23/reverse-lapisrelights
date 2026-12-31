// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkSoundEnginePINVOKE（Wwise P/Invoke 边界，全局命名空间）
//  来源：Il2CppDumper、Wwise Unity 2019.2.5.1831 Android SWIG 及两种 ARM Profile 库。
//  各 partial 文件共 1072 个导入，入口与方法同名；字符串和数组按 SWIG 标注封送。
// =============================================================================

using System;
using System.Runtime.InteropServices;

internal partial class AkSoundEnginePINVOKE
{
    // RVA: 0x2B37E94
    static AkSoundEnginePINVOKE() { }
    // RVA: 0x2B5D198
    public AkSoundEnginePINVOKE() { }

    // ---- AkCallbackSerializer ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkCallbackSerializer();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkCallbackSerializer(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkCallbackSerializer_Init(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkCallbackSerializer_Term();
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkCallbackSerializer_Lock();
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkCallbackSerializer_Unlock();
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkCallbackSerializer_SetLocalOutput(uint jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkCallbackSerializer_AudioSourceChangeCallbackFunc(bool jarg1, IntPtr jarg2);

    // ---- AkSerializedCallbackHeader ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkSerializedCallbackHeader_pPackage_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkSerializedCallbackHeader_eType_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkSerializedCallbackHeader_GetData(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkSerializedCallbackHeader_pNext_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkSerializedCallbackHeader();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkSerializedCallbackHeader(IntPtr jarg1);

    // ---- Cancel callbacks ----
    [DllImport("AkSoundEngine")] public static extern void CSharp_CancelEventCallback(uint jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_CancelEventCallbackCookie(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_CancelBankCallbackCookie(IntPtr jarg1);

    // ---- 回调信息包装器（新增/销毁） ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkCallbackInfo();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkCallbackInfo_pCookie_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern ulong CSharp_AkCallbackInfo_gameObjID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkEventCallbackInfo();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkEventCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkEventCallbackInfo_playingID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkEventCallbackInfo_eventID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkDynamicSequenceItemCallbackInfo();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkDynamicSequenceItemCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkMIDIEventCallbackInfo();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkMIDIEventCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkMarkerCallbackInfo();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkMarkerCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkDurationCallbackInfo();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkDurationCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkDurationCallbackInfo_fDuration_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkDurationCallbackInfo_fEstimatedDuration_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkDurationCallbackInfo_audioNodeID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkDurationCallbackInfo_mediaID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern bool CSharp_AkDurationCallbackInfo_bStreaming_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkMusicSyncCallbackInfo();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkMusicSyncCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkMusicPlaylistCallbackInfo();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkMusicPlaylistCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkAudioSourceChangeCallbackInfo();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkAudioSourceChangeCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkMonitoringCallbackInfo();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkMonitoringCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkBankCallbackInfo();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkBankCallbackInfo(IntPtr jarg1);

    // ---- 回调信息读取 ----
    [DllImport("AkSoundEngine")] public static extern bool CSharp_AkAudioSourceChangeCallbackInfo_bOtherAudioPlaying_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkBankCallbackInfo_bankID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkBankCallbackInfo_inMemoryBankPtr_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkBankCallbackInfo_loadResult_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkMonitoringCallbackInfo_errorCode_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkMonitoringCallbackInfo_errorLevel_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkMonitoringCallbackInfo_playingID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern ulong CSharp_AkMonitoringCallbackInfo_gameObjID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkMonitoringCallbackInfo_message_get(IntPtr jarg1);

    // ---- AkSoundEngine（AkBankManager 所需子集） ----
    [DllImport("AkSoundEngine")] public static extern bool CSharp_IsInitialized();
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_GetCurrentLanguage();
    [DllImport("AkSoundEngine")] public static extern int CSharp_LoadBank__SWIG_0([MarshalAs(UnmanagedType.LPStr)] string jarg1, out uint jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_LoadBank__SWIG_2([MarshalAs(UnmanagedType.LPStr)] string jarg1, IntPtr jarg2, IntPtr jarg3, out uint jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_UnloadBank__SWIG_0([MarshalAs(UnmanagedType.LPStr)] string jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_UnloadBank__SWIG_3(uint jarg1, IntPtr jarg2, IntPtr jarg3, IntPtr jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PrepareBank__SWIG_3(int jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetBasePath([MarshalAs(UnmanagedType.LPStr)] string jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_LoadAndDecodeBank([MarshalAs(UnmanagedType.LPStr)] string jarg1, bool jarg2, out uint jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AddDefaultListener(ulong jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_RemoveDefaultListener(ulong jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AddListener(ulong jarg1, ulong jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_RemoveListener(ulong jarg1, ulong jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_ResetListenersToDefault(ulong jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetObjectPosition(ulong jarg1, UnityEngine.Vector3 jarg2, UnityEngine.Vector3 jarg3, UnityEngine.Vector3 jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetListeners(ulong jarg1, ulong[] jarg2, uint jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_RegisterGameObjInternal_WithName(ulong jarg1, [MarshalAs(UnmanagedType.LPStr)] string jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_UnregisterGameObjInternal(ulong jarg1);

    // ---- AkAuxSendValue / AuxSend ----
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkAuxSendValue(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkAuxSendValue_listenerID_set(IntPtr jarg1, ulong jarg2);
    [DllImport("AkSoundEngine")] public static extern ulong CSharp_AkAuxSendValue_listenerID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkAuxSendValue_auxBusID_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkAuxSendValue_auxBusID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkAuxSendValue_fControlValue_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkAuxSendValue_fControlValue_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkAuxSendValue_Set(IntPtr jarg1, ulong jarg2, uint jarg3, float jarg4);
    [DllImport("AkSoundEngine")] public static extern bool CSharp_AkAuxSendValue_IsSame(IntPtr jarg1, ulong jarg2, uint jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkAuxSendValue_GetSizeOf();
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetGameObjectAuxSendValues(ulong jarg1, IntPtr jarg2, uint jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetGameObjectAuxSendValues(ulong jarg1, IntPtr jarg2, ref uint jarg3);

    // ---- 渲染 / 挂起 / 日志 ----
    [DllImport("AkSoundEngine")] public static extern int CSharp_RenderAudio__SWIG_0(bool jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_RenderAudio__SWIG_1();
    [DllImport("AkSoundEngine")] public static extern int CSharp_Suspend__SWIG_0(bool jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_WakeupFromSuspend();
    [DllImport("AkSoundEngine")] public static extern void CSharp_SetErrorLogger__SWIG_0(AkLogger.ErrorLoggerInteropDelegate jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_SetErrorLogger__SWIG_1();

    // ---- 初始化 / 版本 / 全局 ----
    [DllImport("AkSoundEngine")] public static extern int CSharp_Init(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_InitSpatialAudio(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_InitCommunication(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AddBasePath([MarshalAs(UnmanagedType.LPStr)] string jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetDecodedBankPath([MarshalAs(UnmanagedType.LPStr)] string jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetCurrentLanguage([MarshalAs(UnmanagedType.LPStr)] string jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_StopAll__SWIG_1();
    [DllImport("AkSoundEngine")] public static extern void CSharp_Term();
    [DllImport("AkSoundEngine")] public static extern int CSharp_ClearBanks();
    [DllImport("AkSoundEngine")] public static extern uint CSharp_GetMajorMinorVersion();
    [DllImport("AkSoundEngine")] public static extern uint CSharp_GetSubminorBuildVersion();

    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkDynamicSequenceItemCallbackInfo_playingID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkDynamicSequenceItemCallbackInfo_audioNodeID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkDynamicSequenceItemCallbackInfo_pCustomInfo_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern byte CSharp_AkMIDIEventCallbackInfo_byChan_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern byte CSharp_AkMIDIEventCallbackInfo_byParam1_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern byte CSharp_AkMIDIEventCallbackInfo_byParam2_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkMIDIEventCallbackInfo_byType_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern byte CSharp_AkMIDIEventCallbackInfo_byOnOffNote_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern byte CSharp_AkMIDIEventCallbackInfo_byVelocity_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkMIDIEventCallbackInfo_byCc_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern byte CSharp_AkMIDIEventCallbackInfo_byCcValue_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern byte CSharp_AkMIDIEventCallbackInfo_byValueLsb_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern byte CSharp_AkMIDIEventCallbackInfo_byValueMsb_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern byte CSharp_AkMIDIEventCallbackInfo_byAftertouchNote_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern byte CSharp_AkMIDIEventCallbackInfo_byNoteAftertouchValue_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern byte CSharp_AkMIDIEventCallbackInfo_byChanAftertouchValue_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern byte CSharp_AkMIDIEventCallbackInfo_byProgramNum_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkMarkerCallbackInfo_uIdentifier_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkMarkerCallbackInfo_uPosition_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkMarkerCallbackInfo_strLabel_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkMusicPlaylistCallbackInfo_playlistID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkMusicPlaylistCallbackInfo_uNumPlaylistItems_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkMusicPlaylistCallbackInfo_uPlaylistSelection_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkMusicPlaylistCallbackInfo_uPlaylistItemDone_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkMusicSyncCallbackInfo_playingID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkMusicSyncCallbackInfo_segmentInfo_iCurrentPosition_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkMusicSyncCallbackInfo_segmentInfo_iPreEntryDuration_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkMusicSyncCallbackInfo_segmentInfo_iActiveDuration_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkMusicSyncCallbackInfo_segmentInfo_iPostExitDuration_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkMusicSyncCallbackInfo_segmentInfo_iRemainingLookAheadTime_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkMusicSyncCallbackInfo_segmentInfo_fBeatDuration_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkMusicSyncCallbackInfo_segmentInfo_fBarDuration_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkMusicSyncCallbackInfo_segmentInfo_fGridDuration_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkMusicSyncCallbackInfo_segmentInfo_fGridOffset_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkMusicSyncCallbackInfo_musicSyncType_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkMusicSyncCallbackInfo_userCueName_get(IntPtr jarg1);

    // RVA: 0x2B40B40
    [DllImport("AkSoundEngine")] public static extern int CSharp_ExecuteActionOnEvent__SWIG_0(uint jarg1, int jarg2, ulong jarg3, int jarg4, int jarg5, uint jarg6);
    // RVA: 0x2B40CB0
    [DllImport("AkSoundEngine")] public static extern int CSharp_ExecuteActionOnEvent__SWIG_2(uint jarg1, int jarg2, ulong jarg3, int jarg4);
    // RVA: 0x2B40D58
    [DllImport("AkSoundEngine")] public static extern int CSharp_ExecuteActionOnEvent__SWIG_3(uint jarg1, int jarg2, ulong jarg3);
    // RVA: 0x2B40E80
    [DllImport("AkSoundEngine")] public static extern int CSharp_ExecuteActionOnEvent__SWIG_5([MarshalAs(UnmanagedType.LPStr)] string jarg1, int jarg2, ulong jarg3, int jarg4, int jarg5, uint jarg6);
    // RVA: 0x2B40F58
    [DllImport("AkSoundEngine")] public static extern int CSharp_ExecuteActionOnEvent__SWIG_6([MarshalAs(UnmanagedType.LPStr)] string jarg1, int jarg2, ulong jarg3, int jarg4, int jarg5);
    // RVA: 0x2B41020
    [DllImport("AkSoundEngine")] public static extern int CSharp_ExecuteActionOnEvent__SWIG_7([MarshalAs(UnmanagedType.LPStr)] string jarg1, int jarg2, ulong jarg3, int jarg4);
    // RVA: 0x2B410E0
    [DllImport("AkSoundEngine")] public static extern int CSharp_ExecuteActionOnEvent__SWIG_8([MarshalAs(UnmanagedType.LPStr)] string jarg1, int jarg2, ulong jarg3);
    // RVA: 0x2B420FC
    [DllImport("AkSoundEngine")] public static extern void CSharp_CancelEventCallbackGameObject(ulong jarg1);
    // RVA: 0x2B429A0
    [DllImport("AkSoundEngine")] public static extern int CSharp_SendPluginCustomGameData(uint jarg1, ulong jarg2, int jarg3, uint jarg4, uint jarg5, IntPtr jarg6, uint jarg7);
    // RVA: 0x2B4469C
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetListenerSpatialization__SWIG_0(ulong jarg1, bool jarg2, IntPtr jarg3, [In] [MarshalAs(UnmanagedType.LPArray)] float[] jarg4);
    // RVA: 0x2B4474C
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetListenerSpatialization__SWIG_1(ulong jarg1, bool jarg2, IntPtr jarg3);
    // RVA: 0x2B4DCD0
    [DllImport("AkSoundEngine")] public static extern void CSharp_LocalOutput(int jarg1, [MarshalAs(UnmanagedType.LPStr)] string jarg2, int jarg3, uint jarg4, ulong jarg5);
    // RVA: 0x2B56C5C
    [DllImport("AkSoundEngine")] public static extern int CSharp_QueryReflectionPaths(ulong jarg1, ref UnityEngine.Vector3 jarg2, ref UnityEngine.Vector3 jarg3, IntPtr jarg4, out uint jarg5);
    // RVA: 0x2B571F4
    [DllImport("AkSoundEngine")] public static extern int CSharp_QueryDiffractionPaths(ulong jarg1, ref UnityEngine.Vector3 jarg2, ref UnityEngine.Vector3 jarg3, IntPtr jarg4, out uint jarg5);
    // RVA: 0x2B5ADF8
    [DllImport("AkSoundEngine")] public static extern int CSharp_RegisterGameObjInternal(ulong jarg1);

    // RVA: 0x2B37E98
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AK_SOUNDBANK_VERSION_get();
    // RVA: 0x2B3A058
    [DllImport("AkSoundEngine")] public static extern ushort CSharp_AK_INT_get();
    // RVA: 0x2B3A0CC
    [DllImport("AkSoundEngine")] public static extern ushort CSharp_AK_FLOAT_get();
    // RVA: 0x2B3A140
    [DllImport("AkSoundEngine")] public static extern byte CSharp_AK_INTERLEAVED_get();
    // RVA: 0x2B3A1B4
    [DllImport("AkSoundEngine")] public static extern byte CSharp_AK_NONINTERLEAVED_get();
    // RVA: 0x2B3A228
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AK_LE_NATIVE_BITSPERSAMPLE_get();
    // RVA: 0x2B3A29C
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AK_LE_NATIVE_SAMPLETYPE_get();
    // RVA: 0x2B3A310
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AK_LE_NATIVE_INTERLEAVE_get();
    // RVA: 0x2B3FAF8
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetAudioSettings(IntPtr jarg1);
    // RVA: 0x2B3FB78
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_GetSpeakerConfiguration__SWIG_0(ulong jarg1);
    // RVA: 0x2B3FBF8
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_GetSpeakerConfiguration__SWIG_1();
    // RVA: 0x2B3FC6C
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetPanningRule__SWIG_0(out int jarg1, ulong jarg2);
    // RVA: 0x2B3FCFC
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetPanningRule__SWIG_1(out int jarg1);
    // RVA: 0x2B3FD7C
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetPanningRule__SWIG_0(int jarg1, ulong jarg2);
    // RVA: 0x2B3FE0C
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetPanningRule__SWIG_1(int jarg1);
    // RVA: 0x2B3FE8C
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetSpeakerAngles__SWIG_0([In] [Out] [MarshalAs(UnmanagedType.LPArray)] float[] jarg1, ref uint jarg2, out float jarg3, ulong jarg4);
    // RVA: 0x2B3FF3C
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetSpeakerAngles__SWIG_1([In] [Out] [MarshalAs(UnmanagedType.LPArray)] float[] jarg1, ref uint jarg2, out float jarg3);
    // RVA: 0x2B3FFDC
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetSpeakerAngles__SWIG_0([In] [MarshalAs(UnmanagedType.LPArray)] float[] jarg1, uint jarg2, float jarg3, ulong jarg4);
    // RVA: 0x2B4008C
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetSpeakerAngles__SWIG_1([In] [MarshalAs(UnmanagedType.LPArray)] float[] jarg1, uint jarg2, float jarg3);
    // RVA: 0x2B40134
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetVolumeThreshold(float jarg1);
    // RVA: 0x2B401BC
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetMaxNumVoicesLimit(ushort jarg1);
    // RVA: 0x2B40330
    [DllImport("AkSoundEngine")] public static extern int CSharp_RegisterPluginDLL__SWIG_0([MarshalAs(UnmanagedType.LPStr)] string jarg1, [MarshalAs(UnmanagedType.LPStr)] string jarg2);
    // RVA: 0x2B403F0
    [DllImport("AkSoundEngine")] public static extern int CSharp_RegisterPluginDLL__SWIG_1([MarshalAs(UnmanagedType.LPStr)] string jarg1);
    // RVA: 0x2B413F0
    [DllImport("AkSoundEngine")] public static extern int CSharp_StopMIDIOnEvent__SWIG_2();
    // RVA: 0x2B41464
    [DllImport("AkSoundEngine")] public static extern int CSharp_PinEventInStreamCache__SWIG_0(uint jarg1, sbyte jarg2, sbyte jarg3);
    // RVA: 0x2B414FC
    [DllImport("AkSoundEngine")] public static extern int CSharp_PinEventInStreamCache__SWIG_1([MarshalAs(UnmanagedType.LPStr)] string jarg1, sbyte jarg2, sbyte jarg3);
    // RVA: 0x2B415AC
    [DllImport("AkSoundEngine")] public static extern int CSharp_UnpinEventInStreamCache__SWIG_0(uint jarg1);
    // RVA: 0x2B4162C
    [DllImport("AkSoundEngine")] public static extern int CSharp_UnpinEventInStreamCache__SWIG_1([MarshalAs(UnmanagedType.LPStr)] string jarg1);
    // RVA: 0x2B416C4
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetBufferStatusForPinnedEvent__SWIG_0(uint jarg1, out float jarg2, out int jarg3);
    // RVA: 0x2B4175C
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetBufferStatusForPinnedEvent__SWIG_1([MarshalAs(UnmanagedType.LPStr)] string jarg1, out float jarg2, out int jarg3);
    // RVA: 0x2B482F4
    [DllImport("AkSoundEngine")] public static extern byte CSharp_AK_INVALID_MIDI_CHANNEL_get();
    // RVA: 0x2B48368
    [DllImport("AkSoundEngine")] public static extern byte CSharp_AK_INVALID_MIDI_NOTE_get();
    // RVA: 0x2B4E8E8
    [DllImport("AkSoundEngine")] public static extern uint CSharp_GetNumNonZeroBits(uint jarg1);
    // RVA: 0x2B4E968
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkGetDefaultHighPriorityThreadProperties(IntPtr jarg1);
    // RVA: 0x2B4E9E8
    [DllImport("AkSoundEngine")] public static extern uint CSharp_ResolveDialogueEvent__SWIG_0(uint jarg1, [In] [MarshalAs(UnmanagedType.LPArray)] uint[] jarg2, uint jarg3, uint jarg4);
    // RVA: 0x2B4EA98
    [DllImport("AkSoundEngine")] public static extern uint CSharp_ResolveDialogueEvent__SWIG_1(uint jarg1, [In] [MarshalAs(UnmanagedType.LPArray)] uint[] jarg2, uint jarg3);
    // RVA: 0x2B4EB38
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetDialogueEventCustomPropertyValue__SWIG_0(uint jarg1, uint jarg2, out int jarg3);
    // RVA: 0x2B4EBD0
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetDialogueEventCustomPropertyValue__SWIG_1(uint jarg1, uint jarg2, out float jarg3);
    // RVA: 0x2B51230
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetCustomPropertyValue__SWIG_0(uint jarg1, uint jarg2, out int jarg3);
    // RVA: 0x2B512C8
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetCustomPropertyValue__SWIG_1(uint jarg1, uint jarg2, out float jarg3);
    // RVA: 0x2B51360
    [DllImport("AkSoundEngine")] public static extern void CSharp_AK_SPEAKER_SETUP_FIX_LEFT_TO_CENTER(ref uint jarg1);
    // RVA: 0x2B513E0
    [DllImport("AkSoundEngine")] public static extern void CSharp_AK_SPEAKER_SETUP_FIX_REAR_TO_SIDE(ref uint jarg1);
    // RVA: 0x2B51460
    [DllImport("AkSoundEngine")] public static extern void CSharp_AK_SPEAKER_SETUP_CONVERT_TO_SUPPORTED(ref uint jarg1);
    // RVA: 0x2B514E0
    [DllImport("AkSoundEngine")] public static extern byte CSharp_ChannelMaskToNumChannels(uint jarg1);
    // RVA: 0x2B51560
    [DllImport("AkSoundEngine")] public static extern uint CSharp_ChannelMaskFromNumChannels(uint jarg1);
    // RVA: 0x2B515E0
    [DllImport("AkSoundEngine")] public static extern byte CSharp_ChannelBitToIndex(uint jarg1, uint jarg2);
    // RVA: 0x2B51670
    [DllImport("AkSoundEngine")] public static extern bool CSharp_HasSurroundChannels(uint jarg1);
    // RVA: 0x2B516F8
    [DllImport("AkSoundEngine")] public static extern bool CSharp_HasStrictlyOnePairOfSurroundChannels(uint jarg1);
    // RVA: 0x2B51780
    [DllImport("AkSoundEngine")] public static extern bool CSharp_HasSideAndRearChannels(uint jarg1);
    // RVA: 0x2B51808
    [DllImport("AkSoundEngine")] public static extern bool CSharp_HasHeightChannels(uint jarg1);
    // RVA: 0x2B51890
    [DllImport("AkSoundEngine")] public static extern uint CSharp_BackToSideChannels(uint jarg1);
    // RVA: 0x2B51910
    [DllImport("AkSoundEngine")] public static extern uint CSharp_StdChannelIndexToDisplayIndex(int jarg1, uint jarg2, uint jarg3);
    // RVA: 0x2B52C68
    [DllImport("AkSoundEngine")] public static extern float CSharp_kDefaultMaxPathLength_get();
    // RVA: 0x2B52CD8
    [DllImport("AkSoundEngine")] public static extern uint CSharp_kDefaultDiffractionMaxEdges_get();
    // RVA: 0x2B52D4C
    [DllImport("AkSoundEngine")] public static extern uint CSharp_kDefaultDiffractionMaxPaths_get();
    // RVA: 0x2B52DC0
    [DllImport("AkSoundEngine")] public static extern float CSharp_kMaxDiffraction_get();
    // RVA: 0x2B52E30
    [DllImport("AkSoundEngine")] public static extern uint CSharp_kDiffractionMaxEdges_get();
    // RVA: 0x2B52EA4
    [DllImport("AkSoundEngine")] public static extern uint CSharp_kDiffractionMaxPaths_get();
    // RVA: 0x2B52F18
    [DllImport("AkSoundEngine")] public static extern uint CSharp_kPortalToPortalDiffractionMaxPaths_get();
    // RVA: 0x2B56E9C
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetReflectionsOrder(uint jarg1, bool jarg2);
    // RVA: 0x2B56F2C
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetNumberOfPrimaryRays(uint jarg1);
    // RVA: 0x2B57164
    [DllImport("AkSoundEngine")] public static extern int CSharp_QueryWetDiffraction(ulong jarg1, out float jarg2);
    // RVA: 0x2B57CBC
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetFastPathSettings(IntPtr jarg1, IntPtr jarg2);
    // RVA: 0x2B5B0D4
    [DllImport("AkSoundEngine")] public static extern int CSharp_LoadFilePackage([MarshalAs(UnmanagedType.LPStr)] string jarg1, out uint jarg2);
    // RVA: 0x2B5B214
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetGameName([MarshalAs(UnmanagedType.LPStr)] string jarg1);
    // RVA: 0x2B5B3F4
    [DllImport("AkSoundEngine")] public static extern int CSharp_LoadAndDecodeBankFromMemory(IntPtr jarg1, uint jarg2, bool jarg3, [MarshalAs(UnmanagedType.LPStr)] string jarg4, bool jarg5, out uint jarg6);
    // RVA: 0x2B5B884
    [DllImport("AkSoundEngine")] public static extern int CSharp_UnloadFilePackage(uint jarg1);
    // RVA: 0x2B5B904
    [DllImport("AkSoundEngine")] public static extern int CSharp_UnloadAllFilePackages();
    // RVA: 0x2B5BA58
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetSourceMultiplePlayPositions__SWIG_0(uint jarg1, [Out] [MarshalAs(UnmanagedType.LPArray)] uint[] jarg2, [Out] [MarshalAs(UnmanagedType.LPArray)] uint[] jarg3, [Out] [MarshalAs(UnmanagedType.LPArray)] int[] jarg4, ref uint jarg5, bool jarg6);
    // RVA: 0x2B5BC68
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetSourceMultiplePlayPositions__SWIG_1(uint jarg1, [Out] [MarshalAs(UnmanagedType.LPArray)] uint[] jarg2, [Out] [MarshalAs(UnmanagedType.LPArray)] uint[] jarg3, [Out] [MarshalAs(UnmanagedType.LPArray)] int[] jarg4, ref uint jarg5);
    // RVA: 0x2B5BEF4
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetDefaultListeners(ulong[] jarg1, uint jarg2);
    // RVA: 0x2B5C1E8
    [DllImport("AkSoundEngine")] public static extern void CSharp_GetDefaultStreamSettings(IntPtr jarg1);
    // RVA: 0x2B5C268
    [DllImport("AkSoundEngine")] public static extern void CSharp_GetDefaultDeviceSettings(IntPtr jarg1);
    // RVA: 0x2B5C2E8
    [DllImport("AkSoundEngine")] public static extern void CSharp_GetDefaultMusicSettings(IntPtr jarg1);
    // RVA: 0x2B5C368
    [DllImport("AkSoundEngine")] public static extern void CSharp_GetDefaultInitSettings(IntPtr jarg1);
    // RVA: 0x2B5C3E8
    [DllImport("AkSoundEngine")] public static extern void CSharp_GetDefaultPlatformInitSettings(IntPtr jarg1);
    // RVA: 0x2B5C550
    [DllImport("AkSoundEngine")] public static extern void CSharp_StartResourceMonitoring();
    // RVA: 0x2B5C5C0
    [DllImport("AkSoundEngine")] public static extern void CSharp_StopResourceMonitoring();
    // RVA: 0x2B5C630
    [DllImport("AkSoundEngine")] public static extern void CSharp_GetResourceMonitorDataSummary(IntPtr jarg1);
}
