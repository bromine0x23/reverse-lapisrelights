// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkEmitterObstructionOcclusion（Wwise 发射器遮挡/阻隔，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public class AkEmitterObstructionOcclusion : AkObstructionOcclusion
{
    private AkGameObj m_gameObj;   // 0x48

    // RVA: 0x1FD47C0
    private void Awake()
    {
        InitIntervalsAndFadeRates();          // 0x1FD47FC
        m_gameObj = GetComponent<AkGameObj>(); // 0x1FD4810
    }

    // RVA: 0x1FD4824
    protected override void UpdateCurrentListenerList()
    {
        // 有空间音频听者且至少存在一个 AkRoom 时，只使用 SpatialAudioListener；
        // 条件中的静态类型由 IDA 注释确认为 AkRoom_TypeInfo（RoomCount 位于静态偏移 0x8）。
        if (AkSpatialAudioListener.TheSpatialAudioListener != null && AkRoom.RoomCount >= 1)   // 0x1FD48B8 / 0x1FD4928
        {
            currentListenerList.Add(AkSpatialAudioListener.TheSpatialAudioListener);   // 0x1FD4978
        }
        else
        {
            if (m_gameObj.IsUsingDefaultListeners)   // 0x1FD4984 / 0x1FD498C
            {
                currentListenerList.AddRange(AkAudioListener.DefaultListeners.ListenerList);   // 0x1FD4A1C
            }

            currentListenerList.AddRange(m_gameObj.ListenerList);   // 0x1FD4A58
        }
    }

    // RVA: 0x1FD4A98
    protected override void SetObstructionOcclusion(
        KeyValuePair<AkAudioListener, AkObstructionOcclusion.ObstructionOcclusionValue> ObsOccPair)
    {
        if (AkSpatialAudioListener.TheSpatialAudioListener != null && AkRoom.RoomCount >= 1)   // 0x1FD4B3C / 0x1FD4BB0
        {
            // 空间音频模式下，遮挡值来自射线检测，阻隔值保持 0。
            AkSoundEngine.SetObjectObstructionAndOcclusion(
                gameObject, ObsOccPair.Key.gameObject,
                ObsOccPair.Value.currentValue, 0f);   // 0x1FD4C00 / 0x1FD4C88
        }
        else
        {
            // 普通模式下，遮挡值保持 0，阻隔值来自射线检测。
            AkSoundEngine.SetObjectObstructionAndOcclusion(
                gameObject, ObsOccPair.Key.gameObject,
                0f, ObsOccPair.Value.currentValue);   // 0x1FD4C60 / 0x1FD4C88
        }
    }

    // RVA: 0x1FD4C90
    public AkEmitterObstructionOcclusion()
    {
    }
}
