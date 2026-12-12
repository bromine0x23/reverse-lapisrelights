// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkCommonCommSettings（Wwise 通信设置，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  说明：dump 中的 [Tooltip] 仅为编辑器展示属性，未还原。
// =============================================================================

using System;
using UnityEngine;

[Serializable]
public class AkCommonCommSettings
{
    public uint m_PoolSize;                              // 0x10
    public static ushort DefaultDiscoveryBroadcastPort;  // 0x0
    public ushort m_DiscoveryBroadcastPort;              // 0x14
    public ushort m_CommandPort;                         // 0x16
    public ushort m_NotificationPort;                    // 0x18
    public bool m_InitializeSystemComms;                 // 0x1A
    public string m_NetworkName;                         // 0x20

    // RVA: 0x1FCEDB8
    public virtual void CopyTo(AkCommunicationSettings settings)
    {
        settings.uPoolSize = m_PoolSize;                             // 0x1FCEDD8
        settings.uDiscoveryBroadcastPort = m_DiscoveryBroadcastPort; // 0x1FCEDE4
        settings.uCommandPort = m_CommandPort;                       // 0x1FCEDF0
        settings.uNotificationPort = m_NotificationPort;             // 0x1FCEDFC
        settings.bInitSystemLib = m_InitializeSystemComms;           // 0x1FCEE08

        string networkName = m_NetworkName;                          // 0x1FCEE0C
        if (string.IsNullOrEmpty(networkName))                       // 0x1FCEE1C
        {
            networkName = Application.productName;                   // 0x1FCEE28
        }

        settings.szAppNetworkName = networkName;                     // 0x1FCEE3C
    }

    // RVA: 0x1FCF12C（空方法）
    public virtual void Validate()
    {
    }

    // RVA: 0x1FCF130
    public AkCommonCommSettings()
    {
        m_PoolSize = 262144;                                   // 0x1FCF168
        m_InitializeSystemComms = true;                        // 0x1FCF1A4
        m_DiscoveryBroadcastPort = DefaultDiscoveryBroadcastPort;   // 0x1FCF1A8
    }

    // RVA: 0x1FCF1B8
    static AkCommonCommSettings()
    {
        DefaultDiscoveryBroadcastPort = 24024;   // 0x1FCF1FC（0x5DD8）
    }
}
