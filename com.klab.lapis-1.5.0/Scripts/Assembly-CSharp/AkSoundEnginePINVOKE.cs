// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkSoundEnginePINVOKE（Wwise P/Invoke 边界，全局命名空间）
//  来源：Il2CppDumper 元数据（方法名与签名）+ libil2cpp.so
//  说明：仅声明 AkCallbackManager / AkCallbackSerializer / 回调信息包装器
//        实际调用的 extern 子集。原生库名按 Wwise Unity 集成约定为
//        "AkSoundEngine"（Android 上解析为 libAkSoundEngine.so）。
// =============================================================================

using System;
using System.Runtime.InteropServices;

internal static partial class AkSoundEnginePINVOKE
{
    // ---- AkCallbackSerializer ----
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkCallbackSerializer();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkCallbackSerializer(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AkCallbackSerializer_Init(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkCallbackSerializer_Term();
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_AkCallbackSerializer_Lock();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkCallbackSerializer_Unlock();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkCallbackSerializer_SetLocalOutput(uint jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AkCallbackSerializer_AudioSourceChangeCallbackFunc(bool jarg1, IntPtr jarg2);

    // ---- AkSerializedCallbackHeader ----
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_AkSerializedCallbackHeader_pPackage_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AkSerializedCallbackHeader_eType_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_AkSerializedCallbackHeader_GetData(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_AkSerializedCallbackHeader_pNext_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkSerializedCallbackHeader();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkSerializedCallbackHeader(IntPtr jarg1);

    // ---- Cancel callbacks ----
    [DllImport("AkSoundEngine")] internal static extern void CSharp_CancelEventCallback(uint jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_CancelEventCallbackCookie(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_CancelBankCallbackCookie(IntPtr jarg1);

    // ---- 回调信息包装器（新增/销毁） ----
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkCallbackInfo();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_AkCallbackInfo_pCookie_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern ulong CSharp_AkCallbackInfo_gameObjID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkEventCallbackInfo();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkEventCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern uint CSharp_AkEventCallbackInfo_playingID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern uint CSharp_AkEventCallbackInfo_eventID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkDynamicSequenceItemCallbackInfo();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkDynamicSequenceItemCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkMIDIEventCallbackInfo();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkMIDIEventCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkMarkerCallbackInfo();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkMarkerCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkDurationCallbackInfo();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkDurationCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkDurationCallbackInfo_fDuration_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkDurationCallbackInfo_fEstimatedDuration_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern uint CSharp_AkDurationCallbackInfo_audioNodeID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern uint CSharp_AkDurationCallbackInfo_mediaID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern bool CSharp_AkDurationCallbackInfo_bStreaming_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkMusicSyncCallbackInfo();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkMusicSyncCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkMusicPlaylistCallbackInfo();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkMusicPlaylistCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkAudioSourceChangeCallbackInfo();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkAudioSourceChangeCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkMonitoringCallbackInfo();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkMonitoringCallbackInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkBankCallbackInfo();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkBankCallbackInfo(IntPtr jarg1);

    // ---- 回调信息读取 ----
    [DllImport("AkSoundEngine")] internal static extern bool CSharp_AkAudioSourceChangeCallbackInfo_bOtherAudioPlaying_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern uint CSharp_AkBankCallbackInfo_bankID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_AkBankCallbackInfo_inMemoryBankPtr_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AkBankCallbackInfo_loadResult_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AkMonitoringCallbackInfo_errorCode_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AkMonitoringCallbackInfo_errorLevel_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern uint CSharp_AkMonitoringCallbackInfo_playingID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern ulong CSharp_AkMonitoringCallbackInfo_gameObjID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_AkMonitoringCallbackInfo_message_get(IntPtr jarg1);

    // ---- AkSoundEngine（AkBankManager 所需子集） ----
    [DllImport("AkSoundEngine")] internal static extern bool CSharp_IsInitialized();
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_GetCurrentLanguage();
    [DllImport("AkSoundEngine")] internal static extern int CSharp_LoadBank__SWIG_0(string jarg1, out uint jarg2);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_LoadBank__SWIG_2(string jarg1, IntPtr jarg2, IntPtr jarg3, out uint jarg4);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_UnloadBank__SWIG_0(string jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_UnloadBank__SWIG_3(uint jarg1, IntPtr jarg2, IntPtr jarg3, IntPtr jarg4);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_PrepareBank__SWIG_3(int jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_SetBasePath(string jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_LoadAndDecodeBank(string jarg1, bool jarg2, out uint jarg3);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AddDefaultListener(ulong jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_RemoveDefaultListener(ulong jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AddListener(ulong jarg1, ulong jarg2);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_RemoveListener(ulong jarg1, ulong jarg2);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_ResetListenersToDefault(ulong jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_SetObjectPosition(ulong jarg1, UnityEngine.Vector3 jarg2, UnityEngine.Vector3 jarg3, UnityEngine.Vector3 jarg4);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_SetListeners(ulong jarg1, ulong[] jarg2, uint jarg3);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_RegisterGameObjInternal_WithName(ulong jarg1, string jarg2);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_UnregisterGameObjInternal(ulong jarg1);

    // ---- AkAuxSendValue / AuxSend ----
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkAuxSendValue(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkAuxSendValue_listenerID_set(IntPtr jarg1, ulong jarg2);
    [DllImport("AkSoundEngine")] internal static extern ulong CSharp_AkAuxSendValue_listenerID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkAuxSendValue_auxBusID_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] internal static extern uint CSharp_AkAuxSendValue_auxBusID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkAuxSendValue_fControlValue_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkAuxSendValue_fControlValue_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkAuxSendValue_Set(IntPtr jarg1, ulong jarg2, uint jarg3, float jarg4);
    [DllImport("AkSoundEngine")] internal static extern bool CSharp_AkAuxSendValue_IsSame(IntPtr jarg1, ulong jarg2, uint jarg3);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AkAuxSendValue_GetSizeOf();
    [DllImport("AkSoundEngine")] internal static extern int CSharp_SetGameObjectAuxSendValues(ulong jarg1, IntPtr jarg2, uint jarg3);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_GetGameObjectAuxSendValues(ulong jarg1, IntPtr jarg2, ref uint jarg3);

    // ---- 渲染 / 挂起 / 日志 ----
    [DllImport("AkSoundEngine")] internal static extern int CSharp_RenderAudio__SWIG_0(bool jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_RenderAudio__SWIG_1();
    [DllImport("AkSoundEngine")] internal static extern int CSharp_Suspend__SWIG_0(bool jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_WakeupFromSuspend();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_SetErrorLogger__SWIG_0(AkLogger.ErrorLoggerInteropDelegate jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_SetErrorLogger__SWIG_1();

    // ---- 初始化 / 版本 / 全局 ----
    [DllImport("AkSoundEngine")] internal static extern int CSharp_Init(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_InitSpatialAudio(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_InitCommunication(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AddBasePath(string jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_SetDecodedBankPath(string jarg1);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_SetCurrentLanguage(string jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_StopAll__SWIG_1();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_Term();
    [DllImport("AkSoundEngine")] internal static extern int CSharp_ClearBanks();
    [DllImport("AkSoundEngine")] internal static extern uint CSharp_GetMajorMinorVersion();
    [DllImport("AkSoundEngine")] internal static extern uint CSharp_GetSubminorBuildVersion();
}
