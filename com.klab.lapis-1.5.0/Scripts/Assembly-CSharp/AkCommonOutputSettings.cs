// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkCommonOutputSettings（Wwise 输出设置，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  说明：dump 中的 [Tooltip] 仅为编辑器展示属性，未还原。
// =============================================================================

using System;

[Serializable]
public class AkCommonOutputSettings
{
    public string m_AudioDeviceShareset;            // 0x10
    public uint m_DeviceID;                         // 0x18
    public AkCommonOutputSettings.PanningRule m_PanningRule;             // 0x1C
    public AkCommonOutputSettings.ChannelConfiguration m_ChannelConfig;   // 0x20

    // RVA: 0x1FCF20C
    public void CopyTo(AkOutputSettings settings)
    {
        uint shareSetId = 0;                                        // 0x1FCF258
        if (!string.IsNullOrEmpty(m_AudioDeviceShareset))          // 0x1FCF254
        {
            shareSetId = AkUtilities.ShortIDGenerator.Compute(m_AudioDeviceShareset);   // 0x1FCF290
        }

        settings.audioDeviceShareset = shareSetId;                  // 0x1FCF2A4
        settings.idDevice = m_DeviceID;                             // 0x1FCF2B4
        settings.ePanningRule = (AkPanningRule)m_PanningRule;                      // 0x1FCF2C4
        m_ChannelConfig.CopyTo(settings.channelConfig);             // 0x1FCF2F0
    }

    // RVA: 0x1FCF36C
    public AkCommonOutputSettings()
    {
        m_AudioDeviceShareset = string.Empty;                                  // 0x1FCF3B4
        m_ChannelConfig = new AkCommonOutputSettings.ChannelConfiguration();   // 0x1FCF3D4
    }

    public enum PanningRule
    {
        Speakers = 0,
        Headphones = 1,
    }

    // -------------------------------------------------------------------------
    //  嵌套：声道配置
    // -------------------------------------------------------------------------
    [Serializable]
    public class ChannelConfiguration
    {
        public ChannelConfigType m_ChannelConfigType;   // 0x10
        public ChannelMask m_ChannelMask;               // 0x14
        public uint m_NumberOfChannels;                 // 0x18

        // RVA: 0x1FCF2F8
        public void CopyTo(AkChannelConfig config)
        {
            switch (m_ChannelConfigType)                       // 0x1FCF300
            {
                case ChannelConfigType.Anonymous:              // 0x1FCF314
                    config.SetAnonymous(m_NumberOfChannels);   // 0x1FCF32C
                    break;
                case ChannelConfigType.Standard:               // 0x1FCF30C
                    config.SetStandard((uint)m_ChannelMask);   // 0x1FCF344
                    break;
                case ChannelConfigType.Ambisonic:              // 0x1FCF304
                    config.SetAmbisonic(m_NumberOfChannels);   // 0x1FCF35C
                    break;
            }
        }

        // RVA: 0x1FCF3EC
        public ChannelConfiguration()
        {
        }

        public enum ChannelConfigType
        {
            Anonymous = 0,
            Standard = 1,
            Ambisonic = 2,
        }

        public enum ChannelMask
        {
            NONE = 0,
            FRONT_LEFT = 1,
            FRONT_RIGHT = 2,
            FRONT_CENTER = 4,
            LOW_FREQUENCY = 8,
            BACK_LEFT = 16,
            BACK_RIGHT = 32,
            BACK_CENTER = 256,
            SIDE_LEFT = 512,
            SIDE_RIGHT = 1024,
            TOP = 2048,
            HEIGHT_FRONT_LEFT = 4096,
            HEIGHT_FRONT_CENTER = 8192,
            HEIGHT_FRONT_RIGHT = 16384,
            HEIGHT_BACK_LEFT = 32768,
            HEIGHT_BACK_CENTER = 65536,
            HEIGHT_BACK_RIGHT = 131072,
            SETUP_MONO = 4,
            SETUP_0POINT1 = 8,
            SETUP_1POINT1 = 12,
            SETUP_STEREO = 3,
            SETUP_2POINT1 = 11,
            SETUP_3STEREO = 7,
            SETUP_3POINT1 = 15,
            SETUP_4 = 1539,
            SETUP_4POINT1 = 1547,
            SETUP_5 = 1543,
            SETUP_5POINT1 = 1551,
            SETUP_6 = 1587,
            SETUP_6POINT1 = 1595,
            SETUP_7 = 1591,
            SETUP_7POINT1 = 1599,
            SETUP_SURROUND = 259,
            SETUP_DPL2 = 1539,
            SETUP_HEIGHT_4 = 184320,
            SETUP_HEIGHT_5 = 192512,
            SETUP_HEIGHT_ALL = 258048,
            SETUP_AURO_222 = 22019,
            SETUP_AURO_8 = 185859,
            SETUP_AURO_9 = 185863,
            SETUP_AURO_9POINT1 = 185871,
            SETUP_AURO_10 = 187911,
            SETUP_AURO_10POINT1 = 187919,
            SETUP_AURO_11 = 196103,
            SETUP_AURO_11POINT1 = 196111,
            SETUP_AURO_11_740 = 185911,
            SETUP_AURO_11POINT1_740 = 185919,
            SETUP_AURO_13_751 = 196151,
            SETUP_AURO_13POINT1_751 = 196159,
            SETUP_DOLBY_5_0_2 = 22023,
            SETUP_DOLBY_5_1_2 = 22031,
            SETUP_DOLBY_6_0_2 = 22067,
            SETUP_DOLBY_6_1_2 = 22075,
            SETUP_DOLBY_6_0_4 = 185907,
            SETUP_DOLBY_6_1_4 = 185915,
            SETUP_DOLBY_7_0_2 = 22071,
            SETUP_DOLBY_7_1_2 = 22079,
            SETUP_DOLBY_7_0_4 = 185911,
            SETUP_DOLBY_7_1_4 = 185919,
            SETUP_ALL_SPEAKERS = 261951,
        }
    }
}
