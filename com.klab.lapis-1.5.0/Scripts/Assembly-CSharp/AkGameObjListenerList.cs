// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkGameObjListenerList（单发射器的听者列表，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  已还原：全部 5 个方法。
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AkGameObjListenerList : AkAudioListener.BaseListenerList
{
    [System.NonSerialized] private AkGameObj akGameObj;                                // 0x20
    [SerializeField] public List<AkAudioListener> initialListenerList;   // 0x28
    [SerializeField] public bool useDefaultListeners;           // 0x30

    // RVA: 0x1FDA1B4
    public void SetUseDefaultListeners(bool useDefault)
    {
        if (useDefaultListeners == useDefault)                  // 0x1FDA1F4
        {
            return;
        }

        useDefaultListeners = useDefault;                       // 0x1FDA20C

        if (useDefault)
        {
            AkSoundEngine.ResetListenersToDefault(akGameObj.gameObject);   // 0x1FDA254

            for (int i = 0; i < ListenerList.Count; i++)        // 0x1FDA264
            {
                AkSoundEngine.AddListener(akGameObj.gameObject, ListenerList[i].gameObject);   // 0x1FDA2E4
            }
        }
        else
        {
            ulong[] listenerIds = GetListenerIds();              // 0x1FDA314
            AkSoundEngine.SetListeners(
                akGameObj.gameObject, listenerIds, (uint)listenerIds.Length);   // 0x1FDA384
        }
    }

    // RVA: 0x1FD92A8
    public void Init(AkGameObj akGameObj)
    {
        this.akGameObj = akGameObj;                             // 0x1FD92E8

        if (!useDefaultListeners)                               // 0x1FD92EC
        {
            AkSoundEngine.SetListeners(akGameObj.gameObject, null, 0);   // 0x1FD9338
        }

        for (int i = 0; i < initialListenerList.Count; i++)     // 0x1FD9348
        {
            initialListenerList[i].StartListeningToEmitter(akGameObj);   // 0x1FD937C
        }
    }

    // RVA: 0x1FDA38C
    public override bool Add(AkAudioListener listener)
    {
        if (!base.Add(listener))                                 // 0x1FDA3D4
        {
            return false;
        }

        if (AkSoundEngine.IsInitialized())                       // 0x1FDA400
        {
            AkSoundEngine.AddListener(akGameObj.gameObject, listener.gameObject);   // 0x1FDA458
        }

        return true;
    }

    // RVA: 0x1FDA47C
    public override bool Remove(AkAudioListener listener)
    {
        if (!base.Remove(listener))                              // 0x1FDA4C4
        {
            return false;
        }

        if (AkSoundEngine.IsInitialized())                       // 0x1FDA4F0
        {
            AkSoundEngine.RemoveListener(akGameObj.gameObject, listener.gameObject);   // 0x1FDA548
        }

        return true;
    }

    // RVA: 0x1FD9A18
    public AkGameObjListenerList()
    {
        initialListenerList = new List<AkAudioListener>();       // 0x1FD9A74
        useDefaultListeners = true;                              // 0x1FD9A78
    }
}
