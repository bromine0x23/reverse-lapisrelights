// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AR_UILuaControl
//  来源：dump_model.json + IDA ARM64（0x1633A00 / 0x1633AA8 / 0x1633B38 / 0x1633C10）
// =============================================================================

using System;
using AR;
using UnityEngine.UI;

public class AR_UILuaControl : UIController
{
    // RVA: 0x1633A00
    public void ToggleChanged(Toggle toggle)
    {
        string functionName = toggle.name;
        ARLua lua = ARRoot.Instance.GetModule<ARLua>();
        lua.Call(functionName, toggle.isOn);
    }

    // RVA: 0x1633AA8
    public void ButtonClick(Button button)
    {
        string functionName = button.name;
        ARLua lua = ARRoot.Instance.GetModule<ARLua>();
        lua.Call(functionName);
    }

    // RVA: 0x1633B38
    public void CallLuaFuncTable(string tableDfunc)
    {
        string[] parts = tableDfunc.Split(':');
        ARLua lua = ARRoot.Instance.GetModule<ARLua>();
        lua.Call(parts[0], parts[1]);
    }

    // RVA: 0x1633C10
    public void CallLuaFunc(string funcname)
    {
        ARLua lua = ARRoot.Instance.GetModule<ARLua>();
        lua.Call(funcname);
    }

    // RVA: 0x1633C88
    public AR_UILuaControl() : base() { }
}
