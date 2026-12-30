// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  DynamicReference
//  来源：dump_model.json + IDA ARM64（smallbatch8.json）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public class DynamicReference : MonoBehaviour
{
    public List<DynamicRef> refs;   // 0x18

    // RVA: 0x1745830
    private void OnValidate()
    {
        Sync2Root();
    }

    // RVA: 0x1745A08
    private void Awake()
    {
        Sync2Root();
    }

    // RVA: 0x1745834
    public void Sync2Root()
    {
        if (ReferenceRoot.Instance == null) return;

        foreach (DynamicRef reference in refs)
        {
            if (string.IsNullOrEmpty(reference.DynamicName)) continue;
            ReferenceRoot.Instance.DynamicNameDic[reference.DynamicName] = reference.TargetGUID;
        }
    }

    // RVA: 0x1745A0C
    public DynamicReference() : base()
    {
        refs = new List<DynamicRef>();
    }
}
