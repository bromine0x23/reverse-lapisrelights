// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkObstructionOcclusion（Wwise 遮挡/阻隔衰减基类，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public abstract class AkObstructionOcclusion : MonoBehaviour
{
    private readonly List<AkAudioListener> listenersToRemove;                          // 0x18
    protected readonly List<AkAudioListener> currentListenerList;                      // 0x20
    private readonly Dictionary<AkAudioListener, ObstructionOcclusionValue> ObstructionOcclusionValues; // 0x28
    protected float fadeRate;                                                          // 0x30
    public float fadeTime = 0.5f;                                                      // 0x34
    public LayerMask LayerMask = -1;                                                   // 0x38
    public float maxDistance = -1f;                                                    // 0x3C
    public float refreshInterval = 1f;                                                 // 0x40
    private float refreshTime;                                                         // 0x44

    // RVA: 0x1594810
    protected void InitIntervalsAndFadeRates()
    {
        refreshTime = Random.Range(0f, refreshInterval);   // 0x159482C
        fadeRate = 1f / fadeTime;                          // 0x1594838
    }

    // RVA: -1 (Slot: 4)
    protected abstract void UpdateCurrentListenerList();

    // RVA: 0x1594850
    private void UpdateObstructionOcclusionValues()
    {
        for (int i = 0; i < currentListenerList.Count; i++)   // 0x15948C4
        {
            AkAudioListener listener = currentListenerList[i];   // 0x15948FC
            if (!ObstructionOcclusionValues.ContainsKey(listener))   // 0x1594900
            {
                ObstructionOcclusionValues.Add(listener, new ObstructionOcclusionValue());   // 0x1594958
            }
        }

        // 枚举字典，收集已不在当前听者列表中的键。
        foreach (KeyValuePair<AkAudioListener, ObstructionOcclusionValue> pair in ObstructionOcclusionValues)   // 0x1594984
        {
            if (!currentListenerList.Contains(pair.Key))   // 0x15949D8
            {
                listenersToRemove.Add(pair.Key);            // 0x15949F0
            }
        }

        for (int i = 0; i < listenersToRemove.Count; i++)   // 0x1594A20
        {
            ObstructionOcclusionValues.Remove(listenersToRemove[i]);   // 0x1594A5C
        }

        listenersToRemove.Clear();   // 0x1594A80
    }

    // RVA: 0x1594AFC
    private void CastRays()
    {
        if (refreshTime > refreshInterval)   // 0x1594B60
        {
            refreshTime -= refreshInterval;   // 0x1594B70

            foreach (KeyValuePair<AkAudioListener, ObstructionOcclusionValue> pair in ObstructionOcclusionValues)   // 0x1594B8C
            {
                Vector3 listenerPosition = pair.Key.transform.position;   // 0x1594BDC
                Vector3 emitterPosition = transform.position;              // 0x1594C00
                Vector3 direction = listenerPosition - emitterPosition;    // 0x1594C44
                float distance = direction.magnitude;                      // 0x1594C58

                if (maxDistance > 0f && distance > maxDistance)   // 0x1594C60 / 0x1594C6C
                {
                    pair.Value.targetValue = pair.Value.currentValue;   // 0x1594C78 / 0x1594C7C
                    continue;
                }

                bool hit = Physics.Raycast(transform.position, direction / distance, distance, LayerMask.value);   // 0x1594D18
                pair.Value.targetValue = hit ? 1f : 0f;   // 0x1594D20
            }
        }

        refreshTime += Time.deltaTime;   // 0x1594D54 / 0x1594D60
    }

    // RVA: -1 (Slot: 5)
    protected abstract void SetObstructionOcclusion(KeyValuePair<AkAudioListener, ObstructionOcclusionValue> ObsOccPair);

    // RVA: 0x1594E30
    private void Update()
    {
        currentListenerList.Clear();          // 0x1594E90
        UpdateCurrentListenerList();          // 0x1594EA0
        UpdateObstructionOcclusionValues();   // 0x1594EA8
        CastRays();                           // 0x1594EB0

        foreach (KeyValuePair<AkAudioListener, ObstructionOcclusionValue> pair in ObstructionOcclusionValues)   // 0x1594ECC
        {
            if (pair.Value.Update(fadeRate))   // 0x1594EFC
            {
                SetObstructionOcclusion(pair);   // 0x1594F18
            }
        }
    }

    // RVA: 0x1595088
    protected AkObstructionOcclusion()
    {
        listenersToRemove = new List<AkAudioListener>();                    // 0x15950E4
        currentListenerList = new List<AkAudioListener>();                  // 0x15950FC
        ObstructionOcclusionValues =
            new Dictionary<AkAudioListener, ObstructionOcclusionValue>();   // 0x1595130
        fadeTime = 0.5f;             // 0x1595124
        LayerMask = -1;              // 0x1595138（LayerMask.op_Implicit(-1)）
        maxDistance = -1f;           // 0x1595150（常量 0x300C850 低 32 位）
        refreshInterval = 1f;        // 0x1595150（常量 0x300C850 高 32 位）
    }

    // -------------------------------------------------------------------------
    //  RVA: 0x1594AF4（.ctor）
    protected class ObstructionOcclusionValue
    {
        public float currentValue;   // 0x10
        public float targetValue;    // 0x14

        // RVA: 0x1594F98
        public bool Update(float fadeRate)
        {
            if (Mathf.Approximately(targetValue, currentValue))   // 0x1595008
            {
                return false;
            }

            currentValue = Mathf.Clamp(
                currentValue + Mathf.Sign(targetValue - currentValue) * fadeRate * Time.deltaTime,   // 0x159503C / 0x159504C
                0f, 1f);   // 0x1595068
            return true;
        }
    }
}
