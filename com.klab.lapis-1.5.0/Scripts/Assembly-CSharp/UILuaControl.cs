// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UILuaControl
//  UI 控件事件转发到 Lua 回调（Toggle/Button/表内函数/普通函数）。
// =============================================================================

using UnityEngine.UI;

public class UILuaControl : UIController
{
    // RVA: 0x172EA04
    public void ToggleChanged(Toggle toggle)
    {
        string name = toggle.name;
        bool isOn = toggle.isOn;
        Kit.Lua.Call<bool>(name, isOn);
    }

    // RVA: 0x172EAA0
    public void ButtonClick(Button button)
    {
        string name = button.name;
        Kit.Lua.Call(name);
    }

    // RVA: 0x172EAF4
    public void CallLuaFuncTable(string tableDfunc)
    {
        string[] parts = tableDfunc.Split(':');
        Kit.Lua.Call(parts[1], parts[0]);
    }

    // RVA: 0x172EBC0
    public void CallLuaFunc(string funcname)
    {
        Kit.Lua.Call(funcname);
    }

    // RVA: 0x172EBFC
    public UILuaControl()
    {
    }
}
