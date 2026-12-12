// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkEarlyReflections（Wwise 早期反射组件，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using UnityEngine;

// dump 中另带 [AddComponentMenu]/[RequireComponent]/[DisallowMultipleComponent]，
// 其字符串参数不在元数据中，未还原。
public class AkEarlyReflections : MonoBehaviour
{
    public AK.Wwise.AuxBus reflectionsAuxBus;   // 0x18
    public float reflectionsVolume;             // 0x20

    // RVA: 0x1FD45B4
    private void OnEnable()
    {
        if (reflectionsAuxBus != null)   // 0x1FD45F0
        {
            AkSoundEngine.SetEarlyReflectionsAuxSend(
                gameObject, reflectionsAuxBus.Id);   // 0x1FD4650
        }

        AkSoundEngine.SetEarlyReflectionsVolume(
            gameObject, reflectionsVolume);          // 0x1FD46A8
    }

    // RVA: 0x1FD46B0
    public void SetEarlyReflectionsVolume(float volume)
    {
        if (reflectionsVolume == volume)   // 0x1FD46F0
        {
            return;
        }

        AkSoundEngine.SetEarlyReflectionsVolume(gameObject, volume);   // 0x1FD4738
        reflectionsVolume = volume;                                   // 0x1FD473C
    }

    // RVA: 0x1FD4750
    public AkEarlyReflections()
    {
        reflectionsAuxBus = new AK.Wwise.AuxBus();   // 0x1FD479C
        reflectionsVolume = 1f;                     // 0x1FD47A0
    }
}
