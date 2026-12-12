// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkSoundEngineController（Wwise 声音引擎生命周期控制，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  已还原：全部 10 个方法。
//  依赖：AkRoomManager / AkRoomAwareManager（空间音频子系统，尚未还原，见
//        Scripts/Stubs/WwiseSpatialStubs.cs）；AkWwiseInitializationSettings 已还原。
// =============================================================================

using UnityEngine;

public class AkSoundEngineController
{
    private static AkSoundEngineController ms_Instance;   // 0x0

    // RVA: 0x2B3799C
    public static AkSoundEngineController Instance
    {
        get
        {
            if (ms_Instance == null)                       // 0x2B379E0
            {
                ms_Instance = new AkSoundEngineController();
            }

            return ms_Instance;
        }
    }

    // RVA: 0x2B37A1C
    private AkSoundEngineController()
    {
    }

    // RVA: 0x2B37A24（析构函数 → Finalize）
    ~AkSoundEngineController()
    {
        if (ms_Instance == this)      // 0x2B37A6C
        {
            ms_Instance = null;       // 0x2B37A74
        }
    }

    // RVA: 0x2B37A8C
    public void LateUpdate()
    {
        AkRoomManager.Update();                                // 0x2B37AC0
        AkRoomAwareManager.UpdateRoomAwareObjects();           // 0x2B37AE8
        AkCallbackManager.PostCallbacks();                     // 0x2B37B10
        AkBankManager.DoUnloadBanks();                         // 0x2B37B38
        AkSoundEngine.RenderAudio();                           // 0x2B37B68
    }

    // RVA: 0x2B37B6C
    public void Init(AkInitializer akInitializer)
    {
        AkRoomManager.Init();                                  // 0x2B37BA8

        if (akInitializer == null)                             // 0x2B37BD8
        {
            Debug.LogError("WwiseUnity: AkInitializer must not be null. Sound engine will not be initialized.");   // 0x2B37CF0
            return;
        }

        bool isInitialized = AkSoundEngine.IsInitialized();    // 0x2B37C30
        AkLogger.Instance.Init();                              // 0x2B37CAC

        if (isInitialized)                                     // 0x2B37CB0
        {
            Debug.LogError("WwiseUnity: Sound engine is already initialized.");   // 0x2B37CF0
            return;
        }

        AkWwiseInitializationSettings.InitializeSoundEngine(); // 0x2B37D24
    }

    // RVA: 0x2B37D2C（空方法）
    public void OnDisable()
    {
    }

    // RVA: 0x2B37D30
    public void Terminate()
    {
        AkWwiseInitializationSettings.TerminateSoundEngine();  // 0x2B37D84
        AkRoomManager.Terminate();                             // 0x2B37D94
    }

    // RVA: 0x2B37D98
    public void OnApplicationPause(bool pauseStatus)
    {
        ActivateAudio(!pauseStatus);                           // 0x2B37DA4
    }

    // RVA: 0x2B37E90（空方法）
    public void OnApplicationFocus(bool focus)
    {
    }

    // RVA: 0x2B37DA8
    private void ActivateAudio(bool activate, bool renderAnyway = false)
    {
        if (!AkSoundEngine.IsInitialized())   // 0x2B37E0C
        {
            return;
        }

        if (activate)
        {
            AkSoundEngine.WakeupFromSuspend();   // 0x2B37E30
        }
        else
        {
            AkSoundEngine.Suspend(renderAnyway); // 0x2B37E60
        }

        AkSoundEngine.RenderAudio();             // 0x2B37E8C
    }
}
