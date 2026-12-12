// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkRoomPortalObstruction（Wwise 房间传送门遮挡/阻隔，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public class AkRoomPortalObstruction : AkObstructionOcclusion
{
    private AkRoomPortal m_portal;   // 0x48

    // RVA: 0x15A1798
    private void Awake()
    {
        InitIntervalsAndFadeRates();            // 0x15A17D8
        m_portal = GetComponent<AkRoomPortal>(); // 0x15A1800
    }

    // RVA: 0x15A1814
    protected override void UpdateCurrentListenerList()
    {
        currentListenerList.Add(AkSpatialAudioListener.TheSpatialAudioListener);   // 0x15A1894
    }

    // RVA: 0x15A189C
    protected override void SetObstructionOcclusion(
        KeyValuePair<AkAudioListener, AkObstructionOcclusion.ObstructionOcclusionValue> ObsOccPair)
    {
        // 汇编在调用点内联了 AkRoomPortal.IsValid（0x15A0A58：frontRoomID != backRoomID）。
        if (!m_portal.IsValid)   // 0x15A18E8 / 0x15A18F4 / 0x15A18FC
        {
            return;
        }

        // GetInstanceID 返回 int；汇编以 sxtw 扩展为 64 位。
        AkSoundEngine.SetPortalObstructionAndOcclusion(
            (ulong)m_portal.GetInstanceID(),
            ObsOccPair.Value.currentValue, 0f);   // 0x15A1970
    }

    // RVA: 0x15A19F8
    public AkRoomPortalObstruction()
    {
    }
}
