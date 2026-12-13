// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UITextValueAchieveLimit
//  来源：dump_model.json + IDA ARM64（smallbatch6.json）
// =============================================================================

using UnityEngine;
using UnityEngine.UI;

public class UITextValueAchieveLimit : MonoBehaviour
{
    private Text text;         // 0x18
    public int limitValue;     // 0x20

    // RVA: 0x1E063EC
    private void Awake()
    {
        text = GetComponent<Text>();
        text.RegisterDirtyVerticesCallback(new UnityEngine.Events.UnityAction(OnChangeText));
    }

    // RVA: 0x1E06490
    private void OnChangeText()
    {
        if (text.text.Length > limitValue)
            text.text = text.text.Substring(0, limitValue - 1) + "...";
    }

    // RVA: 0x1E06568
    public UITextValueAchieveLimit() : base() { }
}
