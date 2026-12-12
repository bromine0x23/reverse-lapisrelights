// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkSpatialAudioEmitter（Wwise 空间音频发射器设置，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;

public class AkSpatialAudioEmitter : MonoBehaviour
{
    public AK.Wwise.AuxBus reflectAuxBus;     // 0x18
    public float reflectionMaxPathLength;     // 0x20
    public float reflectionsAuxBusGain;       // 0x24
    public uint reflectionsOrder;             // 0x28
    public float roomReverbAuxBusGain;        // 0x2C
    public uint diffractionMaxEdges;          // 0x30
    public uint diffractionMaxPaths;          // 0x34
    public uint diffractionMaxPathLength;     // 0x38

    // RVA: 0x1CB49E4
    public AkSpatialAudioEmitter()
    {
        reflectAuxBus = new AK.Wwise.AuxBus();   // 0x1CB4A30
        reflectionMaxPathLength = 1000f;         // 0x1CB4A48（常量 0x3010710 低 32 位）
        reflectionsAuxBusGain = 1f;              // 0x1CB4A48（高 32 位）
        reflectionsOrder = 1;                    // 0x1CB4A4C（低 32 位）
        roomReverbAuxBusGain = 1f;               // 0x1CB4A4C（高 32 位 = 0x3F800000）
    }
}
