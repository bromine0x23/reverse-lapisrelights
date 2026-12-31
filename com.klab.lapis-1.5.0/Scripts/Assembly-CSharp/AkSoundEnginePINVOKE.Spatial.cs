// =============================================================================
//  Lapis Re:Lights 1.5.0 — Stubs
//  AkSoundEnginePINVOKE（Wwise 空间音频 SWIG 边界，全局命名空间）
//  来源：Il2CppDumper 元数据（extern 名称与签名）
// =============================================================================

using System;
using System.Runtime.InteropServices;
using UnityEngine;

internal partial class AkSoundEnginePINVOKE
{
    // ---- AkTransform ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkTransform();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkTransform(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern Vector3 CSharp_AkTransform_Position(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern Vector3 CSharp_AkTransform_OrientationFront(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern Vector3 CSharp_AkTransform_OrientationTop(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkTransform_Set__SWIG_0(IntPtr jarg1, Vector3 jarg2, Vector3 jarg3, Vector3 jarg4);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkTransform_Set__SWIG_1(IntPtr jarg1, float jarg2, float jarg3, float jarg4, float jarg5, float jarg6, float jarg7, float jarg8, float jarg9, float jarg10);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkTransform_SetPosition__SWIG_0(IntPtr jarg1, Vector3 jarg2);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkTransform_SetPosition__SWIG_1(IntPtr jarg1, float jarg2, float jarg3, float jarg4);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkTransform_SetOrientation__SWIG_0(IntPtr jarg1, Vector3 jarg2, Vector3 jarg3);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkTransform_SetOrientation__SWIG_1(IntPtr jarg1, float jarg2, float jarg3, float jarg4, float jarg5, float jarg6, float jarg7);

    // ---- AkRoomParams ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkRoomParams();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkRoomParams(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkRoomParams_Up_set(IntPtr jarg1, Vector3 jarg2);
    [DllImport("AkSoundEngine")] public static extern Vector3 CSharp_AkRoomParams_Up_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkRoomParams_Front_set(IntPtr jarg1, Vector3 jarg2);
    [DllImport("AkSoundEngine")] public static extern Vector3 CSharp_AkRoomParams_Front_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkRoomParams_ReverbAuxBus_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkRoomParams_ReverbAuxBus_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkRoomParams_ReverbLevel_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkRoomParams_ReverbLevel_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkRoomParams_WallOcclusion_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkRoomParams_WallOcclusion_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkRoomParams_RoomGameObj_AuxSendLevelToSelf_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkRoomParams_RoomGameObj_AuxSendLevelToSelf_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkRoomParams_RoomGameObj_KeepRegistered_set(IntPtr jarg1, bool jarg2);
    [DllImport("AkSoundEngine")] public static extern bool CSharp_AkRoomParams_RoomGameObj_KeepRegistered_get(IntPtr jarg1);

    // ---- 房间 / 门户 ----
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRoom(ulong jarg1, IntPtr jarg2, [MarshalAs(UnmanagedType.LPStr)] string jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_RemoveRoom(ulong jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRoomPortal(ulong jarg1, IntPtr jarg2, Vector3 jarg3, bool jarg4, ulong jarg5, ulong jarg6);
    [DllImport("AkSoundEngine")] public static extern int CSharp_RemovePortal(ulong jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetGameObjectInRoom(ulong jarg1, ulong jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_PostEventOnRoom__SWIG_7(uint jarg1, ulong jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetPortalObstructionAndOcclusion(ulong jarg1, float jarg2, float jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetObjectObstructionAndOcclusion(ulong jarg1, ulong jarg2, float jarg3, float jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SeekOnEvent__SWIG_8(uint jarg1, ulong jarg2, float jarg3);

    // ---- 几何 ----
    [DllImport("AkSoundEngine")] public static extern int CSharp_RemoveGeometry(ulong jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetGeometry(ulong jarg1, IntPtr jarg2, uint jarg3, Vector3[] jarg4, uint jarg5, IntPtr jarg6, uint jarg7, ulong jarg8, bool jarg9, bool jarg10);

    // ---- AkObstructionOcclusionValues ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkObstructionOcclusionValues();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkObstructionOcclusionValues(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkObstructionOcclusionValues_occlusion_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkObstructionOcclusionValues_occlusion_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkObstructionOcclusionValues_obstruction_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkObstructionOcclusionValues_obstruction_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkObstructionOcclusionValues_Clear(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkObstructionOcclusionValues_GetSizeOf();
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkObstructionOcclusionValues_Clone(IntPtr jarg1, IntPtr jarg2);

    // ---- AkChannelEmitter ----
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkChannelEmitter(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkChannelEmitter_position_set(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkChannelEmitter_position_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkChannelEmitter_uInputChannels_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkChannelEmitter_uInputChannels_get(IntPtr jarg1);

    // ---- AkObjectInfo ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkObjectInfo();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkObjectInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkObjectInfo_objID_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkObjectInfo_objID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkObjectInfo_parentID_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkObjectInfo_parentID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkObjectInfo_iDepth_set(IntPtr jarg1, int jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkObjectInfo_iDepth_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkObjectInfo_Clear(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkObjectInfo_GetSizeOf();
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkObjectInfo_Clone(IntPtr jarg1, IntPtr jarg2);

    // ---- AkSourceSettings ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkSourceSettings();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkSourceSettings(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkSourceSettings_sourceID_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkSourceSettings_sourceID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkSourceSettings_pMediaMemory_set(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkSourceSettings_pMediaMemory_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkSourceSettings_uMediaSize_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkSourceSettings_uMediaSize_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkSourceSettings_Clear(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkSourceSettings_GetSizeOf();
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkSourceSettings_Clone(IntPtr jarg1, IntPtr jarg2);

    // ---- AkExternalSourceInfo ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkExternalSourceInfo__SWIG_0();
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkExternalSourceInfo__SWIG_1(IntPtr jarg1, uint jarg2, uint jarg3, uint jarg4);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkExternalSourceInfo__SWIG_2([MarshalAs(UnmanagedType.LPStr)] string jarg1, uint jarg2, uint jarg3);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkExternalSourceInfo__SWIG_3(uint jarg1, uint jarg2, uint jarg3);
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkExternalSourceInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkExternalSourceInfo_iExternalSrcCookie_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkExternalSourceInfo_iExternalSrcCookie_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkExternalSourceInfo_idCodec_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkExternalSourceInfo_idCodec_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkExternalSourceInfo_szFile_set(IntPtr jarg1, [MarshalAs(UnmanagedType.LPStr)] string jarg2);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkExternalSourceInfo_szFile_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkExternalSourceInfo_pInMemory_set(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkExternalSourceInfo_pInMemory_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkExternalSourceInfo_uiMemorySize_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkExternalSourceInfo_uiMemorySize_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkExternalSourceInfo_idFile_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkExternalSourceInfo_idFile_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkExternalSourceInfo_Clear(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkExternalSourceInfo_GetSizeOf();
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkExternalSourceInfo_Clone(IntPtr jarg1, IntPtr jarg2);

    // ---- AkDiffractionPathInfo ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkDiffractionPathInfo();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkDiffractionPathInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkDiffractionPathInfo_virtualPos_set(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkDiffractionPathInfo_virtualPos_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkDiffractionPathInfo_nodeCount_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkDiffractionPathInfo_nodeCount_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkDiffractionPathInfo_diffraction_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkDiffractionPathInfo_diffraction_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkDiffractionPathInfo_totLength_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkDiffractionPathInfo_totLength_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkDiffractionPathInfo_obstructionValue_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkDiffractionPathInfo_obstructionValue_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkDiffractionPathInfo_GetSizeOf();
    [DllImport("AkSoundEngine")] public static extern Vector3 CSharp_AkDiffractionPathInfo_GetNodes(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkDiffractionPathInfo_GetAngles(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern ulong CSharp_AkDiffractionPathInfo_GetPortals(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern ulong CSharp_AkDiffractionPathInfo_GetRooms(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkDiffractionPathInfo_Clone(IntPtr jarg1, IntPtr jarg2);

    // ---- AkReflectionPathInfo ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkReflectionPathInfo();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkReflectionPathInfo(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkReflectionPathInfo_imageSource_set(IntPtr jarg1, Vector3 jarg2);
    [DllImport("AkSoundEngine")] public static extern Vector3 CSharp_AkReflectionPathInfo_imageSource_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkReflectionPathInfo_numPathPoints_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkReflectionPathInfo_numPathPoints_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkReflectionPathInfo_numReflections_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkReflectionPathInfo_numReflections_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkReflectionPathInfo_level_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkReflectionPathInfo_level_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkReflectionPathInfo_isOccluded_set(IntPtr jarg1, bool jarg2);
    [DllImport("AkSoundEngine")] public static extern bool CSharp_AkReflectionPathInfo_isOccluded_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkReflectionPathInfo_GetSizeOf();
    [DllImport("AkSoundEngine")] public static extern Vector3 CSharp_AkReflectionPathInfo_GetPathPoint(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkReflectionPathInfo_GetAcousticSurface(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkReflectionPathInfo_GetDiffraction(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkReflectionPathInfo_Clone(IntPtr jarg1, IntPtr jarg2);

    // ---- AkDeviceDescription ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkDeviceDescription();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkDeviceDescription(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkDeviceDescription_idDevice_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkDeviceDescription_idDevice_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkDeviceDescription_deviceName_set(IntPtr jarg1, [MarshalAs(UnmanagedType.LPStr)] string jarg2);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkDeviceDescription_deviceName_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkDeviceDescription_deviceStateMask_set(IntPtr jarg1, int jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkDeviceDescription_deviceStateMask_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkDeviceDescription_isDefaultDevice_set(IntPtr jarg1, bool jarg2);
    [DllImport("AkSoundEngine")] public static extern bool CSharp_AkDeviceDescription_isDefaultDevice_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkDeviceDescription_Clear(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkDeviceDescription_GetSizeOf();
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkDeviceDescription_Clone(IntPtr jarg1, IntPtr jarg2);

    // ---- AkIterator ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkIterator();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkIterator(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkIterator_pItem_set(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkIterator_pItem_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkIterator_NextIter(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkIterator_PrevIter(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkIterator_GetItem(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern bool CSharp_AkIterator_IsEqualTo(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern bool CSharp_AkIterator_IsDifferentFrom(IntPtr jarg1, IntPtr jarg2);

    // ---- AkPlaylistItem ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkPlaylistItem__SWIG_0();
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkPlaylistItem__SWIG_1(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkPlaylistItem(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkPlaylistItem_Assign(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern bool CSharp_AkPlaylistItem_IsEqualTo(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkPlaylistItem_SetExternalSources(IntPtr jarg1, uint jarg2, IntPtr jarg3);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkPlaylistItem_audioNodeID_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkPlaylistItem_audioNodeID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkPlaylistItem_msDelay_set(IntPtr jarg1, int jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkPlaylistItem_msDelay_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkPlaylistItem_pCustomInfo_set(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkPlaylistItem_pCustomInfo_get(IntPtr jarg1);

    // ---- AkPlaylistArray ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkPlaylistArray();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkPlaylistArray(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkPlaylistArray_Begin(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkPlaylistArray_End(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkPlaylistArray_FindEx(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkPlaylistArray_Erase__SWIG_0(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkPlaylistArray_Erase__SWIG_1(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkPlaylistArray_EraseSwap(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern bool CSharp_AkPlaylistArray_IsGrowingAllowed(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkPlaylistArray_Reserve(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkPlaylistArray_Reserved(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkPlaylistArray_Term(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkPlaylistArray_Length(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkPlaylistArray_Data(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern bool CSharp_AkPlaylistArray_IsEmpty(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkPlaylistArray_Exists(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkPlaylistArray_AddLast__SWIG_0(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkPlaylistArray_AddLast__SWIG_1(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkPlaylistArray_Last(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkPlaylistArray_RemoveLast(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkPlaylistArray_Remove(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkPlaylistArray_RemoveSwap(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkPlaylistArray_RemoveAll(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkPlaylistArray_ItemAtIndex(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkPlaylistArray_Insert(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern bool CSharp_AkPlaylistArray_GrowArray__SWIG_0(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern bool CSharp_AkPlaylistArray_GrowArray__SWIG_1(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern bool CSharp_AkPlaylistArray_Resize(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkPlaylistArray_Transfer(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkPlaylistArray_Copy(IntPtr jarg1, IntPtr jarg2);

    // ---- AkPlaylist ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkPlaylist();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkPlaylist(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkPlaylist_SWIGUpcast(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkPlaylist_Enqueue__SWIG_0(IntPtr jarg1, uint jarg2, int jarg3, IntPtr jarg4, uint jarg5, IntPtr jarg6);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkPlaylist_Enqueue__SWIG_1(IntPtr jarg1, uint jarg2, int jarg3, IntPtr jarg4, uint jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkPlaylist_Enqueue__SWIG_2(IntPtr jarg1, uint jarg2, int jarg3, IntPtr jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkPlaylist_Enqueue__SWIG_3(IntPtr jarg1, uint jarg2, int jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AkPlaylist_Enqueue__SWIG_4(IntPtr jarg1, uint jarg2);

    // ---- AkSoundEngine 数组消费 API ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_DynamicSequenceLockPlaylist(uint jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetMultiplePositions__SWIG_0(ulong jarg1, IntPtr jarg2, ushort jarg3, int jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetMultiplePositions__SWIG_1(ulong jarg1, IntPtr jarg2, ushort jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetMultiplePositions__SWIG_2(ulong jarg1, IntPtr jarg2, ushort jarg3, int jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetMultiplePositions__SWIG_3(ulong jarg1, IntPtr jarg2, ushort jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetMedia(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_UnsetMedia(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetMultipleObstructionAndOcclusion(ulong jarg1, ulong jarg2, IntPtr jarg3, uint jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetDeviceList__SWIG_0(uint jarg1, uint jarg2, out uint jarg3, IntPtr jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetDeviceList__SWIG_1(uint jarg1, out uint jarg2, IntPtr jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_QueryAudioObjectIDs__SWIG_0(uint jarg1, ref uint jarg2, IntPtr jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_QueryAudioObjectIDs__SWIG_1([MarshalAs(UnmanagedType.LPStr)] string jarg1, ref uint jarg2, IntPtr jarg3);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_PostEventOnRoom__SWIG_0([MarshalAs(UnmanagedType.LPStr)] string jarg1, ulong jarg2, uint jarg3, IntPtr jarg4, IntPtr jarg5, uint jarg6, IntPtr jarg7, uint jarg8);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_PostEventOnRoom__SWIG_1([MarshalAs(UnmanagedType.LPStr)] string jarg1, ulong jarg2, uint jarg3, IntPtr jarg4, IntPtr jarg5, uint jarg6, IntPtr jarg7);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_PostEventOnRoom__SWIG_4(uint jarg1, ulong jarg2, uint jarg3, IntPtr jarg4, IntPtr jarg5, uint jarg6, IntPtr jarg7, uint jarg8);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_PostEventOnRoom__SWIG_5(uint jarg1, ulong jarg2, uint jarg3, IntPtr jarg4, IntPtr jarg5, uint jarg6, IntPtr jarg7);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_PostEventOnRoom__SWIG_6(uint jarg1, ulong jarg2, uint jarg3, IntPtr jarg4, IntPtr jarg5);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_PostEventOnRoom__SWIG_2([MarshalAs(UnmanagedType.LPStr)] string jarg1, ulong jarg2, uint jarg3, IntPtr jarg4, IntPtr jarg5);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_PostEventOnRoom__SWIG_3([MarshalAs(UnmanagedType.LPStr)] string jarg1, ulong jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetSourcePlayPosition__SWIG_0(uint jarg1, out int jarg2, bool jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetSourcePlayPosition__SWIG_1(uint jarg1, out int jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetScalingFactor(ulong jarg1, float jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetSwitch__SWIG_0(uint jarg1, uint jarg2, ulong jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetSwitch__SWIG_1([MarshalAs(UnmanagedType.LPStr)] string jarg1, [MarshalAs(UnmanagedType.LPStr)] string jarg2, ulong jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetState__SWIG_0(uint jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetState__SWIG_1([MarshalAs(UnmanagedType.LPStr)] string jarg1, [MarshalAs(UnmanagedType.LPStr)] string jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PostTrigger__SWIG_0(uint jarg1, ulong jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PostTrigger__SWIG_1([MarshalAs(UnmanagedType.LPStr)] string jarg1, ulong jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRTPCValue__SWIG_3(uint jarg1, float jarg2, ulong jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRTPCValue__SWIG_4(uint jarg1, float jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetRTPCValue__SWIG_0(uint jarg1, ulong jarg2, uint jarg3, out float jarg4, ref int jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetRTPCValue__SWIG_1([MarshalAs(UnmanagedType.LPStr)] string jarg1, ulong jarg2, uint jarg3, out float jarg4, ref int jarg5);

    // ---- AkAudioFormat ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkAudioFormat();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkAudioFormat(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkAudioFormat_uSampleRate_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkAudioFormat_uSampleRate_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkAudioFormat_channelConfig_set(IntPtr jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_AkAudioFormat_channelConfig_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkAudioFormat_uBitsPerSample_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkAudioFormat_uBitsPerSample_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkAudioFormat_uBlockAlign_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkAudioFormat_uBlockAlign_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkAudioFormat_uTypeID_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkAudioFormat_uTypeID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkAudioFormat_uInterleaveID_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkAudioFormat_uInterleaveID_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkAudioFormat_GetNumChannels(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkAudioFormat_GetBitsPerSample(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkAudioFormat_GetBlockAlign(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkAudioFormat_GetTypeID(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkAudioFormat_GetInterleaveID(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkAudioFormat_SetAll(IntPtr jarg1, uint jarg2, IntPtr jarg3, uint jarg4, uint jarg5, uint jarg6, uint jarg7);
    [DllImport("AkSoundEngine")] public static extern bool CSharp_AkAudioFormat_IsChannelConfigSupported(IntPtr jarg1);

    // ---- 音频输入回调 ----
    [DllImport("AkSoundEngine")] public static extern void CSharp_SetAudioInputCallbacks(
        AkAudioInputManager.AudioSamplesInteropDelegate jarg1,
        AkAudioInputManager.AudioFormatInteropDelegate jarg2);

    // ---- 内存 Bank ----
    [DllImport("AkSoundEngine")] public static extern int CSharp_LoadBankMemoryView__SWIG_0(IntPtr jarg1, uint jarg2, out uint jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_UnloadBank__SWIG_1(uint jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_RegisterSpatialAudioListener(ulong jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_UnregisterSpatialAudioListener(ulong jarg1);

    // ---- 早期反射 ----
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetEarlyReflectionsAuxSend(ulong jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetEarlyReflectionsVolume(ulong jarg1, float jarg2);

    // ---- AkRamp ----
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkRamp__SWIG_0();
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkRamp__SWIG_1(float jarg1, float jarg2);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkRamp_fPrev_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkRamp_fPrev_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkRamp_fNext_set(IntPtr jarg1, float jarg2);
    [DllImport("AkSoundEngine")] public static extern float CSharp_AkRamp_fNext_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkRamp(IntPtr jarg1);

    // ---- AkTaskContext ----
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkTaskContext_uIdxThread_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkTaskContext_uIdxThread_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkTaskContext();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkTaskContext(IntPtr jarg1);

    // ---- AkAudioSettings ----
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkAudioSettings_uNumSamplesPerFrame_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkAudioSettings_uNumSamplesPerFrame_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_AkAudioSettings_uNumSamplesPerSecond_set(IntPtr jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_AkAudioSettings_uNumSamplesPerSecond_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkAudioSettings();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkAudioSettings(IntPtr jarg1);

    // ---- AkAudioInterruptionCallbackInfo ----
    [DllImport("AkSoundEngine")] public static extern bool CSharp_AkAudioInterruptionCallbackInfo_bEnterInterruption_get(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern IntPtr CSharp_new_AkAudioInterruptionCallbackInfo();
    [DllImport("AkSoundEngine")] public static extern void CSharp_delete_AkAudioInterruptionCallbackInfo(IntPtr jarg1);

    // ---- AkSoundEngine 其余 Seek/Stop/RTPC 重载 ----
    [DllImport("AkSoundEngine")] public static extern void CSharp_StopAll__SWIG_0(ulong jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SeekOnEvent__SWIG_0(uint jarg1, ulong jarg2, int jarg3, bool jarg4, uint jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SeekOnEvent__SWIG_1(uint jarg1, ulong jarg2, int jarg3, bool jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SeekOnEvent__SWIG_2(uint jarg1, ulong jarg2, int jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SeekOnEvent__SWIG_3([MarshalAs(UnmanagedType.LPStr)] string jarg1, ulong jarg2, int jarg3, bool jarg4, uint jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SeekOnEvent__SWIG_4([MarshalAs(UnmanagedType.LPStr)] string jarg1, ulong jarg2, int jarg3, bool jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SeekOnEvent__SWIG_5([MarshalAs(UnmanagedType.LPStr)] string jarg1, ulong jarg2, int jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SeekOnEvent__SWIG_6(uint jarg1, ulong jarg2, float jarg3, bool jarg4, uint jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SeekOnEvent__SWIG_7(uint jarg1, ulong jarg2, float jarg3, bool jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SeekOnEvent__SWIG_9([MarshalAs(UnmanagedType.LPStr)] string jarg1, ulong jarg2, float jarg3, bool jarg4, uint jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SeekOnEvent__SWIG_10([MarshalAs(UnmanagedType.LPStr)] string jarg1, ulong jarg2, float jarg3, bool jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SeekOnEvent__SWIG_11([MarshalAs(UnmanagedType.LPStr)] string jarg1, ulong jarg2, float jarg3);
    [DllImport("AkSoundEngine")] public static extern void CSharp_StopPlayingID__SWIG_0(uint jarg1, int jarg2, int jarg3);
    [DllImport("AkSoundEngine")] public static extern void CSharp_StopPlayingID__SWIG_1(uint jarg1, int jarg2);
    [DllImport("AkSoundEngine")] public static extern void CSharp_StopPlayingID__SWIG_2(uint jarg1);
    [DllImport("AkSoundEngine")] public static extern void CSharp_ExecuteActionOnPlayingID__SWIG_0(int jarg1, uint jarg2, int jarg3, int jarg4);
    [DllImport("AkSoundEngine")] public static extern void CSharp_ExecuteActionOnPlayingID__SWIG_1(int jarg1, uint jarg2, int jarg3);
    [DllImport("AkSoundEngine")] public static extern void CSharp_ExecuteActionOnPlayingID__SWIG_2(int jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRTPCValue__SWIG_0(uint jarg1, float jarg2, ulong jarg3, int jarg4, int jarg5, bool jarg6);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRTPCValue__SWIG_1(uint jarg1, float jarg2, ulong jarg3, int jarg4, int jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRTPCValue__SWIG_2(uint jarg1, float jarg2, ulong jarg3, int jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRTPCValue__SWIG_5([MarshalAs(UnmanagedType.LPStr)] string jarg1, float jarg2, ulong jarg3, int jarg4, int jarg5, bool jarg6);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRTPCValue__SWIG_6([MarshalAs(UnmanagedType.LPStr)] string jarg1, float jarg2, ulong jarg3, int jarg4, int jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRTPCValue__SWIG_7([MarshalAs(UnmanagedType.LPStr)] string jarg1, float jarg2, ulong jarg3, int jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRTPCValue__SWIG_8([MarshalAs(UnmanagedType.LPStr)] string jarg1, float jarg2, ulong jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRTPCValue__SWIG_9([MarshalAs(UnmanagedType.LPStr)] string jarg1, float jarg2);


    // ---- DynamicSequence / Seek ----
    [DllImport("AkSoundEngine")] public static extern uint CSharp_DynamicSequenceOpen__SWIG_0(ulong jarg1, uint jarg2, IntPtr jarg3, IntPtr jarg4, int jarg5);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_DynamicSequenceOpen__SWIG_1(ulong jarg1, uint jarg2, IntPtr jarg3, IntPtr jarg4);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_DynamicSequenceOpen__SWIG_2(ulong jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_DynamicSequenceClose(uint jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_DynamicSequencePlay__SWIG_0(uint jarg1, int jarg2, int jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_DynamicSequencePlay__SWIG_1(uint jarg1, int jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_DynamicSequencePlay__SWIG_2(uint jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_DynamicSequencePause__SWIG_0(uint jarg1, int jarg2, int jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_DynamicSequencePause__SWIG_1(uint jarg1, int jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_DynamicSequencePause__SWIG_2(uint jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_DynamicSequenceResume__SWIG_0(uint jarg1, int jarg2, int jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_DynamicSequenceResume__SWIG_1(uint jarg1, int jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_DynamicSequenceResume__SWIG_2(uint jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_DynamicSequenceStop__SWIG_0(uint jarg1, int jarg2, int jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_DynamicSequenceStop__SWIG_1(uint jarg1, int jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_DynamicSequenceStop__SWIG_2(uint jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_DynamicSequenceBreak(uint jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_Seek__SWIG_0(uint jarg1, int jarg2, bool jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_Seek__SWIG_1(uint jarg1, float jarg2, bool jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_DynamicSequenceGetPauseTimes(uint jarg1, out uint jarg2, out uint jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_DynamicSequenceUnlockPlaylist(uint jarg1);


    [DllImport("AkSoundEngine")] public static extern void CSharp_MuteBackgroundMusic(bool jarg1);
    [DllImport("AkSoundEngine")] public static extern bool CSharp_GetBackgroundMusicMute();
    [DllImport("AkSoundEngine")] public static extern void CSharp_SetRandomSeed(uint jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_GetBufferTick();
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetTimeStamp();
    [DllImport("AkSoundEngine")] public static extern int CSharp_UnregisterAllGameObj();
    [DllImport("AkSoundEngine")] public static extern uint CSharp_GetIDFromString([MarshalAs(UnmanagedType.LPStr)] string jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_Suspend__SWIG_1();


    // ---- Bank / Prepare / Unload ----
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetBankLoadIOSettings(float jarg1, sbyte jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_LoadBank__SWIG_1(uint jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_LoadBank__SWIG_3(uint jarg1, IntPtr jarg2, IntPtr jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_LoadBankMemoryCopy__SWIG_0(IntPtr jarg1, uint jarg2, out uint jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_LoadBankMemoryCopy__SWIG_1(IntPtr jarg1, uint jarg2, IntPtr jarg3, IntPtr jarg4, out uint jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_LoadBankMemoryView__SWIG_1(IntPtr jarg1, uint jarg2, IntPtr jarg3, IntPtr jarg4, out uint jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_UnloadBank__SWIG_2([MarshalAs(UnmanagedType.LPStr)] string jarg1, IntPtr jarg2, IntPtr jarg3, IntPtr jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PrepareBank__SWIG_0(int jarg1, [MarshalAs(UnmanagedType.LPStr)] string jarg2, int jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PrepareBank__SWIG_1(int jarg1, [MarshalAs(UnmanagedType.LPStr)] string jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PrepareBank__SWIG_2(int jarg1, uint jarg2, int jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PrepareBank__SWIG_4(int jarg1, [MarshalAs(UnmanagedType.LPStr)] string jarg2, IntPtr jarg3, IntPtr jarg4, int jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PrepareBank__SWIG_5(int jarg1, [MarshalAs(UnmanagedType.LPStr)] string jarg2, IntPtr jarg3, IntPtr jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PrepareBank__SWIG_6(int jarg1, uint jarg2, IntPtr jarg3, IntPtr jarg4, int jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PrepareBank__SWIG_7(int jarg1, uint jarg2, IntPtr jarg3, IntPtr jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_ClearPreparedEvents();
    [DllImport("AkSoundEngine")] public static extern int CSharp_PrepareEvent__SWIG_0(int jarg1, IntPtr jarg2, uint jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PrepareEvent__SWIG_1(int jarg1, [In] [MarshalAs(UnmanagedType.LPArray)] uint[] jarg2, uint jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PrepareEvent__SWIG_2(int jarg1, IntPtr jarg2, uint jarg3, IntPtr jarg4, IntPtr jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PrepareEvent__SWIG_3(int jarg1, [In] [MarshalAs(UnmanagedType.LPArray)] uint[] jarg2, uint jarg3, IntPtr jarg4, IntPtr jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PrepareGameSyncs__SWIG_0(int jarg1, int jarg2, [MarshalAs(UnmanagedType.LPStr)] string jarg3, IntPtr jarg4, uint jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PrepareGameSyncs__SWIG_1(int jarg1, int jarg2, uint jarg3, [In] [MarshalAs(UnmanagedType.LPArray)] uint[] jarg4, uint jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PrepareGameSyncs__SWIG_2(int jarg1, int jarg2, [MarshalAs(UnmanagedType.LPStr)] string jarg3, IntPtr jarg4, uint jarg5, IntPtr jarg6, IntPtr jarg7);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PrepareGameSyncs__SWIG_3(int jarg1, int jarg2, uint jarg3, [In] [MarshalAs(UnmanagedType.LPArray)] uint[] jarg4, uint jarg5, IntPtr jarg6, IntPtr jarg7);


    // ---- Output / Capture ----
    [DllImport("AkSoundEngine")] public static extern int CSharp_StartOutputCapture([MarshalAs(UnmanagedType.LPStr)] string jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_StopOutputCapture();
    [DllImport("AkSoundEngine")] public static extern int CSharp_AddOutputCaptureMarker([MarshalAs(UnmanagedType.LPStr)] string jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_StartProfilerCapture([MarshalAs(UnmanagedType.LPStr)] string jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_StopProfilerCapture();
    [DllImport("AkSoundEngine")] public static extern int CSharp_RemoveOutput(ulong jarg1);
    [DllImport("AkSoundEngine")] public static extern ulong CSharp_GetOutputID__SWIG_0(uint jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern ulong CSharp_GetOutputID__SWIG_1([MarshalAs(UnmanagedType.LPStr)] string jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetOutputVolume(ulong jarg1, float jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetBusDevice__SWIG_0(uint jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetBusDevice__SWIG_1([MarshalAs(UnmanagedType.LPStr)] string jarg1, [MarshalAs(UnmanagedType.LPStr)] string jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetDeviceSpatialAudioSupport(uint jarg1);


    // ---- ImageSource / State / Position ----
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetImageSource(uint jarg1, IntPtr jarg2, uint jarg3, ulong jarg4, ulong jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_RemoveImageSource(uint jarg1, uint jarg2, ulong jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_ClearImageSources__SWIG_0(uint jarg1, ulong jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_ClearImageSources__SWIG_1(uint jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_ClearImageSources__SWIG_2();
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetSwitch__SWIG_0(uint jarg1, ulong jarg2, out uint jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetSwitch__SWIG_1([MarshalAs(UnmanagedType.LPStr)] string jarg1, ulong jarg2, out uint jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetState__SWIG_0(uint jarg1, out uint jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetState__SWIG_1([MarshalAs(UnmanagedType.LPStr)] string jarg1, out uint jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetPosition(ulong jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetListenerPosition(ulong jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetPlayingSegmentInfo__SWIG_0(uint jarg1, IntPtr jarg2, bool jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetPlayingSegmentInfo__SWIG_1(uint jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetSourceStreamBuffering(uint jarg1, out int jarg2, out int jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetGameObjectOutputBusVolume(ulong jarg1, ulong jarg2, float jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetGameObjectDryLevelValue(ulong jarg1, ulong jarg2, out float jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetObjectObstructionAndOcclusion(ulong jarg1, ulong jarg2, out float jarg3, out float jarg4);
    [DllImport("AkSoundEngine")] public static extern bool CSharp_GetIsGameObjectActive(ulong jarg1);
    [DllImport("AkSoundEngine")] public static extern float CSharp_GetMaxRadius(ulong jarg1);
    [DllImport("AkSoundEngine")] public static extern uint CSharp_GetEventIDFromPlayingID(uint jarg1);
    [DllImport("AkSoundEngine")] public static extern ulong CSharp_GetGameObjectFromPlayingID(uint jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetPlayingIDsFromGameObject(ulong jarg1, ref uint jarg2, [Out] [MarshalAs(UnmanagedType.LPArray)] uint[] jarg3);


    // ---- ResetRTPCValue / SetRTPCValueByPlayingID ----
    [DllImport("AkSoundEngine")] public static extern int CSharp_ResetRTPCValue__SWIG_0(uint jarg1, ulong jarg2, int jarg3, int jarg4, bool jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_ResetRTPCValue__SWIG_1(uint jarg1, ulong jarg2, int jarg3, int jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_ResetRTPCValue__SWIG_2(uint jarg1, ulong jarg2, int jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_ResetRTPCValue__SWIG_3(uint jarg1, ulong jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_ResetRTPCValue__SWIG_4(uint jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_ResetRTPCValue__SWIG_5([MarshalAs(UnmanagedType.LPStr)] string jarg1, ulong jarg2, int jarg3, int jarg4, bool jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_ResetRTPCValue__SWIG_6([MarshalAs(UnmanagedType.LPStr)] string jarg1, ulong jarg2, int jarg3, int jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_ResetRTPCValue__SWIG_7([MarshalAs(UnmanagedType.LPStr)] string jarg1, ulong jarg2, int jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_ResetRTPCValue__SWIG_8([MarshalAs(UnmanagedType.LPStr)] string jarg1, ulong jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_ResetRTPCValue__SWIG_9([MarshalAs(UnmanagedType.LPStr)] string jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRTPCValueByPlayingID__SWIG_0(uint jarg1, float jarg2, uint jarg3, int jarg4, int jarg5, bool jarg6);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRTPCValueByPlayingID__SWIG_1(uint jarg1, float jarg2, uint jarg3, int jarg4, int jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRTPCValueByPlayingID__SWIG_2(uint jarg1, float jarg2, uint jarg3, int jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRTPCValueByPlayingID__SWIG_3(uint jarg1, float jarg2, uint jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRTPCValueByPlayingID__SWIG_4([MarshalAs(UnmanagedType.LPStr)] string jarg1, float jarg2, uint jarg3, int jarg4, int jarg5, bool jarg6);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRTPCValueByPlayingID__SWIG_5([MarshalAs(UnmanagedType.LPStr)] string jarg1, float jarg2, uint jarg3, int jarg4, int jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRTPCValueByPlayingID__SWIG_6([MarshalAs(UnmanagedType.LPStr)] string jarg1, float jarg2, uint jarg3, int jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetRTPCValueByPlayingID__SWIG_7([MarshalAs(UnmanagedType.LPStr)] string jarg1, float jarg2, uint jarg3);


    // ---- Output / Bus / FX / Monitor ----
    [DllImport("AkSoundEngine")] public static extern int CSharp_AddOutput__SWIG_0(IntPtr jarg1, out ulong jarg2, ulong[] jarg3, uint jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AddOutput__SWIG_1(IntPtr jarg1, out ulong jarg2, ulong[] jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AddOutput__SWIG_2(IntPtr jarg1, out ulong jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_AddOutput__SWIG_3(IntPtr jarg1);
    [DllImport("AkSoundEngine")] public static extern int CSharp_ReplaceOutput__SWIG_0(IntPtr jarg1, ulong jarg2, out ulong jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_ReplaceOutput__SWIG_1(IntPtr jarg1, ulong jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PostCode__SWIG_0(int jarg1, int jarg2, uint jarg3, ulong jarg4, uint jarg5, bool jarg6);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PostCode__SWIG_1(int jarg1, int jarg2, uint jarg3, ulong jarg4, uint jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PostCode__SWIG_2(int jarg1, int jarg2, uint jarg3, ulong jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PostCode__SWIG_3(int jarg1, int jarg2, uint jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PostCode__SWIG_4(int jarg1, int jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PostString__SWIG_0([MarshalAs(UnmanagedType.LPStr)] string jarg1, int jarg2, uint jarg3, ulong jarg4, uint jarg5, bool jarg6);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PostString__SWIG_1([MarshalAs(UnmanagedType.LPStr)] string jarg1, int jarg2, uint jarg3, ulong jarg4, uint jarg5);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PostString__SWIG_2([MarshalAs(UnmanagedType.LPStr)] string jarg1, int jarg2, uint jarg3, ulong jarg4);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PostString__SWIG_3([MarshalAs(UnmanagedType.LPStr)] string jarg1, int jarg2, uint jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_PostString__SWIG_4([MarshalAs(UnmanagedType.LPStr)] string jarg1, int jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetActorMixerEffect(uint jarg1, uint jarg2, uint jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetBusEffect__SWIG_0(uint jarg1, uint jarg2, uint jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetBusEffect__SWIG_1([MarshalAs(UnmanagedType.LPStr)] string jarg1, uint jarg2, uint jarg3);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetMixer__SWIG_0(uint jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetMixer__SWIG_1([MarshalAs(UnmanagedType.LPStr)] string jarg1, uint jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetBusConfig__SWIG_0(uint jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_SetBusConfig__SWIG_1([MarshalAs(UnmanagedType.LPStr)] string jarg1, IntPtr jarg2);
    [DllImport("AkSoundEngine")] public static extern int CSharp_GetPositioningInfo(uint jarg1, IntPtr jarg2);

}
