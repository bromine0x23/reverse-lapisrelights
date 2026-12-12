// =============================================================================
//  Lapis Re:Lights 1.5.0 — Stubs
//  AkSoundEnginePINVOKE：Wwise 结构体/镜像声源 SWIG 边界（全局命名空间）
//  来源：Il2CppDumper 元数据，extern 签名与 dump.cs 一致
// =============================================================================

using System;
using System.Runtime.InteropServices;
using UnityEngine;

internal static partial class AkSoundEnginePINVOKE
{
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkSegmentInfo_iCurrentPosition_set(IntPtr jarg1, int jarg2);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AkSegmentInfo_iCurrentPosition_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkSegmentInfo_iPreEntryDuration_set(IntPtr jarg1, int jarg2);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AkSegmentInfo_iPreEntryDuration_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkSegmentInfo_iActiveDuration_set(IntPtr jarg1, int jarg2);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AkSegmentInfo_iActiveDuration_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkSegmentInfo_iPostExitDuration_set(IntPtr jarg1, int jarg2);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AkSegmentInfo_iPostExitDuration_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkSegmentInfo_iRemainingLookAheadTime_set(IntPtr jarg1, int jarg2);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AkSegmentInfo_iRemainingLookAheadTime_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkSegmentInfo_fBeatDuration_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkSegmentInfo_fBeatDuration_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkSegmentInfo_fBarDuration_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkSegmentInfo_fBarDuration_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkSegmentInfo_fGridDuration_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkSegmentInfo_fGridDuration_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkSegmentInfo_fGridOffset_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkSegmentInfo_fGridOffset_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkSegmentInfo();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkSegmentInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkResourceMonitorDataSummary_totalCPU_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkResourceMonitorDataSummary_totalCPU_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkResourceMonitorDataSummary_pluginCPU_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkResourceMonitorDataSummary_pluginCPU_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkResourceMonitorDataSummary_physicalVoices_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] internal static extern uint CSharp_AkResourceMonitorDataSummary_physicalVoices_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkResourceMonitorDataSummary_virtualVoices_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] internal static extern uint CSharp_AkResourceMonitorDataSummary_virtualVoices_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkResourceMonitorDataSummary_totalVoices_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] internal static extern uint CSharp_AkResourceMonitorDataSummary_totalVoices_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkResourceMonitorDataSummary_nbActiveEvents_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] internal static extern uint CSharp_AkResourceMonitorDataSummary_nbActiveEvents_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkResourceMonitorDataSummary();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkResourceMonitorDataSummary(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkPositioningInfo_fCenterPct_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkPositioningInfo_fCenterPct_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkPositioningInfo_pannerType_set(IntPtr jarg1, int jarg2);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AkPositioningInfo_pannerType_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkPositioningInfo_e3dPositioningType_set(IntPtr jarg1, int jarg2);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AkPositioningInfo_e3dPositioningType_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkPositioningInfo_bHoldEmitterPosAndOrient_set(IntPtr jarg1, bool jarg2);
    [DllImport("AkSoundEngine")] internal static extern bool CSharp_AkPositioningInfo_bHoldEmitterPosAndOrient_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkPositioningInfo_e3DSpatializationMode_set(IntPtr jarg1, int jarg2);
    [DllImport("AkSoundEngine")] internal static extern int CSharp_AkPositioningInfo_e3DSpatializationMode_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkPositioningInfo_bEnableAttenuation_set(IntPtr jarg1, bool jarg2);
    [DllImport("AkSoundEngine")] internal static extern bool CSharp_AkPositioningInfo_bEnableAttenuation_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkPositioningInfo_bUseConeAttenuation_set(IntPtr jarg1, bool jarg2);
    [DllImport("AkSoundEngine")] internal static extern bool CSharp_AkPositioningInfo_bUseConeAttenuation_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkPositioningInfo_fInnerAngle_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkPositioningInfo_fInnerAngle_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkPositioningInfo_fOuterAngle_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkPositioningInfo_fOuterAngle_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkPositioningInfo_fConeMaxAttenuation_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkPositioningInfo_fConeMaxAttenuation_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkPositioningInfo_LPFCone_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkPositioningInfo_LPFCone_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkPositioningInfo_HPFCone_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkPositioningInfo_HPFCone_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkPositioningInfo_fMaxDistance_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkPositioningInfo_fMaxDistance_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkPositioningInfo_fVolDryAtMaxDist_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkPositioningInfo_fVolDryAtMaxDist_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkPositioningInfo_fVolAuxGameDefAtMaxDist_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkPositioningInfo_fVolAuxGameDefAtMaxDist_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkPositioningInfo_fVolAuxUserDefAtMaxDist_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkPositioningInfo_fVolAuxUserDefAtMaxDist_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkPositioningInfo_LPFValueAtMaxDist_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkPositioningInfo_LPFValueAtMaxDist_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkPositioningInfo_HPFValueAtMaxDist_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkPositioningInfo_HPFValueAtMaxDist_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkPositioningInfo();
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkPositioningInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkImageSourceParams__SWIG_0();
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkImageSourceParams__SWIG_1(Vector3 jarg1, float jarg2, float jarg3);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkImageSourceParams_sourcePosition_set(IntPtr jarg1, Vector3 jarg2);
    [DllImport("AkSoundEngine")] internal static extern Vector3 CSharp_AkImageSourceParams_sourcePosition_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkImageSourceParams_fDistanceScalingFactor_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkImageSourceParams_fDistanceScalingFactor_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkImageSourceParams_fLevel_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkImageSourceParams_fLevel_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkImageSourceParams_fDiffraction_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] internal static extern float CSharp_AkImageSourceParams_fDiffraction_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkImageSourceParams_uDiffractionEmitterSide_set(IntPtr jarg1, byte jarg2);
    [DllImport("AkSoundEngine")] internal static extern byte CSharp_AkImageSourceParams_uDiffractionEmitterSide_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkImageSourceParams_uDiffractionListenerSide_set(IntPtr jarg1, byte jarg2);
    [DllImport("AkSoundEngine")] internal static extern byte CSharp_AkImageSourceParams_uDiffractionListenerSide_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkImageSourceParams(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkImageSourceSettings__SWIG_0();
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_new_AkImageSourceSettings__SWIG_1(Vector3 jarg1, float jarg2, float jarg3);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_delete_AkImageSourceSettings(IntPtr jarg1);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkImageSourceSettings_SetOneTexture(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkImageSourceSettings_SetName(IntPtr jarg1, string jarg2);
    [DllImport("AkSoundEngine")] internal static extern void CSharp_AkImageSourceSettings_params__set(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] internal static extern IntPtr CSharp_AkImageSourceSettings_params__get(IntPtr jarg1);
}
