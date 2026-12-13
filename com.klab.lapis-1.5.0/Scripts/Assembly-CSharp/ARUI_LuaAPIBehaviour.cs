// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ARUI_LuaAPIBehaviour
//  来源：dump_model.json + IDA ARM64（0x162F5F8/0x162F688）
// =============================================================================

using AR;
using UnityEngine;
using UnityEngine.UI;

public class ARUI_LuaAPIBehaviour : UIController
{
    public string TableName;      // 0x20
    public string FunctionName;   // 0x28

    // RVA: 0x162F5F8
    public void Call(Object obj)
    {
        ARRoot.Instance.GetModule<ARLua>().Call<Object>(FunctionName, obj, TableName);
    }

    // RVA: 0x162F688
    public void ToggleChanged(Toggle toggle)
    {
        if (toggle == null) return;

        ARRoot.Instance.GetModule<ARLua>().Call<Toggle, bool>(
            FunctionName, toggle, toggle.isOn, TableName);
    }

    // RVA: 0x162F720
    public ARUI_LuaAPIBehaviour() : base() { }
}
