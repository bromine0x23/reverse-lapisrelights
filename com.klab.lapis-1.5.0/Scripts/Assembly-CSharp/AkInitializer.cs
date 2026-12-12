// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkInitializer（Wwise 初始化入口，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  已还原：Awake/OnEnable/OnDisable/OnDestroy/OnApplicationPause/
//          OnApplicationFocus/OnApplicationQuit/LateUpdate/ctor。
//  依赖：AkWwiseInitializationSettings、AkSoundEngineController（尚未还原，暂以桩代替）。
// =============================================================================

using UnityEngine;

[AddComponentMenu("Wwise/AkInitializer")]
[DisallowMultipleComponent]
[ExecuteInEditMode]
[DefaultExecutionOrder(-100)]
public class AkInitializer : MonoBehaviour
{
    private static AkInitializer ms_Instance;   // 0x0
    public AkWwiseInitializationSettings InitializationSettings;   // 0x18

    // RVA: 0x1FDC584
    private void Awake()
    {
        if (ms_Instance != null)                 // 0x1FDC5F8
        {
            DestroyImmediate(this);              // 0x1FDC62C
            return;
        }

        ms_Instance = this;                      // 0x1FDC638
        DontDestroyOnLoad(this);                 // 0x1FDC668
    }

    // RVA: 0x1FDC66C
    private void OnEnable()
    {
        InitializationSettings = AkWwiseInitializationSettings.Instance;   // 0x1FDC6C8

        if (ms_Instance == this)                 // 0x1FDC70C
        {
            AkSoundEngineController.Instance.Init(this);   // 0x1FDC730
        }
    }

    // RVA: 0x1FDC744
    private void OnDisable()
    {
        if (ms_Instance == this)                 // 0x1FDC7B8
        {
            AkSoundEngineController.Instance.OnDisable();   // 0x1FDC7D8
        }
    }

    // RVA: 0x1FDC7EC
    private void OnDestroy()
    {
        if (ms_Instance == this)                 // 0x1FDC864
        {
            ms_Instance = null;                  // 0x1FDC874
        }
    }

    // RVA: 0x1FDC888
    private void OnApplicationPause(bool pauseStatus)
    {
        if (ms_Instance == this)                 // 0x1FDC904
        {
            AkSoundEngineController.Instance.OnApplicationPause(pauseStatus);   // 0x1FDC92C
        }
    }

    // RVA: 0x1FDC944
    private void OnApplicationFocus(bool focus)
    {
        if (ms_Instance == this)                 // 0x1FDC9C0
        {
            AkSoundEngineController.Instance.OnApplicationFocus(focus);   // 0x1FDC9E8
        }
    }

    // RVA: 0x1FDCA00
    private void OnApplicationQuit()
    {
        if (ms_Instance == this)                 // 0x1FDCA74
        {
            AkSoundEngineController.Instance.Terminate();   // 0x1FDCA94
        }
    }

    // RVA: 0x1FDCAA8
    private void LateUpdate()
    {
        if (ms_Instance == this)                 // 0x1FDCB1C
        {
            AkSoundEngineController.Instance.LateUpdate();   // 0x1FDCB3C
        }
    }

    // RVA: 0x1FDCB50
    public AkInitializer()
    {
    }
}
