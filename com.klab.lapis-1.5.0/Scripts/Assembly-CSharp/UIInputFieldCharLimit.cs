// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIInputFieldCharLimit
//  来源：dump_model.json + IDA ARM64（smallbatch7.json）
// =============================================================================

using UnityEngine;
using UnityEngine.UI;

public class UIInputFieldCharLimit : MonoBehaviour
{
    public InputField Input_Field;   // 0x18
    public int MaxLimitChar;         // 0x20

    // RVA: 0x1723EDC
    private void Start()
    {
        Input_Field.onValidateInput = onValidateInput;
        Input_Field.onValueChanged.AddListener(new UnityEngine.Events.UnityAction<string>(Start_b__2_0));
    }

    // RVA: 0x1723FC4
    private char onValidateInput(string text, int charIndex, char addedChar)
    {
        string value = text + addedChar;
        return value.Length > MaxLimitChar * 6 ? '\0' : addedChar;
    }

    // RVA: 0x172403C
    // 原编译器生成名 <Start>b__2_0
    private void Start_b__2_0(string p0)
    {
        if (Input_Field.text != null && Input_Field.text.Length > MaxLimitChar)
            Input_Field.text = Input_Field.text.Substring(0, 6);
    }

    // RVA: 0x172402C
    public UIInputFieldCharLimit() : base()
    {
        MaxLimitChar = 6;
    }
}
