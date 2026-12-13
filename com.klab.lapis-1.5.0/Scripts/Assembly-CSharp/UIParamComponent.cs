// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIParamComponent
//  来源：dump_model.json + IDA ARM64（smallbatch2.json）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public class UIParamComponent : MonoBehaviour
{
    public List<object> paramList;   // 0x18
    public int index;                // 0x20

    // RVA: 0x173326C
    private void Awake()
    {
        paramList = new List<object>();
    }

    // RVA: 0x17332D4
    public UIParamComponent() : base() { }
}
