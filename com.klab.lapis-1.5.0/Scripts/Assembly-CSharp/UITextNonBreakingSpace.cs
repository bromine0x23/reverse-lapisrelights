// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UITextNonBreakingSpace
//  来源：dump_model.json + IDA ARM64（smallbatch7.json）
// =============================================================================

using UnityEngine;
using UnityEngine.UI;

public class UITextNonBreakingSpace : MonoBehaviour
{
    private Text txt;                                      // 0x18
    private static readonly string Non_Breaking_Space = "\u00a0";

    // RVA: 0x1E05D34
    private void Awake()
    {
        txt = GetComponent<Text>();
        txt.RegisterDirtyVerticesCallback(new UnityEngine.Events.UnityAction(OnChangeText));
    }

    // RVA: 0x1E05DD8
    private void OnChangeText()
    {
        if (txt.text.Contains(" "))
            txt.text = txt.text.Replace(" ", Non_Breaking_Space);
    }

    // RVA: 0x1E05EE0
    public UITextNonBreakingSpace() : base() { }

    // RVA: 0x1E05EE8
    static UITextNonBreakingSpace()
    {
    }
}
