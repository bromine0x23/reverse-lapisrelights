// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  MaterialStateController
//  来源：dump_model.json + IDA ARM64（smallbatch9.json）
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

public class MaterialStateController : ScriptableObject
{
    public MaterialState Default;                                // 0x18
    public List<MaterialState> States;                           // 0x20
    private Dictionary<string, MaterialState> dic;               // 0x28
    public Action<MaterialState, MaterialState> OnStateEnter;    // 0x30

    // RVA: 0x1F85E60
    public MaterialState GetState(string stateName)
    {
        if (string.IsNullOrEmpty(stateName))
            return Default;

        if (dic == null)
        {
            dic = new Dictionary<string, MaterialState>();
            foreach (MaterialState state in States)
                dic[state.StateName] = state;
        }

        MaterialState value = null;
        dic.TryGetValue(stateName, out value);
        return value;
    }

    // RVA: 0x1F88720
    public MaterialStateController() : base()
    {
        Default = new MaterialState();
        Default.StateName = "MaterialDefaultState";
        States = new List<MaterialState>();
    }
}
