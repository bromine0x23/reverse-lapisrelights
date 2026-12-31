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
        // RVA: 0x172403C
        Input_Field.onValueChanged.AddListener(_ =>
        {
            string text = Input_Field.text;
            if (text.Length > MaxLimitChar)
                Input_Field.text = text.Substring(0, 6);
        });
    }

    // RVA: 0x1723FC4
    private char onValidateInput(string text, int charIndex, char addedChar)
    {
        string value = text + addedChar;
        return value.Length > MaxLimitChar * 6 ? '\0' : addedChar;
    }

    // RVA: 0x172402C
    public UIInputFieldCharLimit() : base()
    {
        MaxLimitChar = 6;
    }
}
