// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIInputDelEmoji
//  通过正则列表过滤 InputField 中的 emoji/代理对等字符。
// =============================================================================

using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class UIInputDelEmoji : MonoBehaviour
{
    private InputField m_InputField;
    private List<string> m_RegexList;

    // RVA: 0x1723910
    private void Awake()
    {
        m_InputField = gameObject.GetComponent<InputField>();
        if (m_InputField != null)
        {
            m_InputField.onValidateInput = OnValidateInput;
            m_InputField.onValueChanged.AddListener(OnValueChanged);
            m_InputField.onEndEdit.AddListener(OnValueChanged);
        }
    }

    // RVA: 0x1723AB8
    private void OnValueChanged(string str)
    {
        foreach (string regex in m_RegexList)
        {
            str = Regex.Replace(str, regex, "");
        }
        m_InputField.text = str;
    }

    // RVA: 0x1723BA4
    private bool IsEmoji(string s)
    {
        foreach (string regex in m_RegexList)
        {
            if (Regex.IsMatch(s, regex))
            {
                return true;
            }
        }
        return false;
    }

    // RVA: 0x1723C80
    private char OnValidateInput(string txt, int idx, char inChar)
    {
        if (m_RegexList.Count > 0)
        {
            string s = string.Format("{0}", inChar);
            if (IsEmoji(s))
            {
                return '\0';
            }
        }
        return inChar;
    }

    // RVA: 0x1723D30
    public void AddRegex(string str)
    {
        m_RegexList.Add(str);
    }

    // RVA: 0x1723D98
    public void Clear()
    {
        m_RegexList.Clear();
    }

    // RVA: 0x1723DF0
    private void OnDestroy()
    {
        Clear();
    }

    // RVA: 0x1723DF4
    public UIInputDelEmoji()
    {
        m_RegexList = new List<string>();
        m_RegexList.Add("\\p{Cs}");
        m_RegexList.Add("\\p{Co}");
        m_RegexList.Add("\\p{Cn}");
        m_RegexList.Add("[\\u2702-\\u27B0]");
    }
}
