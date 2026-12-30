// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UITypewriter
//  来源：dump_model.json + IDA ARM64（0x189AA7C / 0x189AAD4 / 0x189AC44）
//  说明：Typewrite 的迭代器状态机按 MoveNext 语义还原为 for 循环。
// =============================================================================

using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class UITypewriter : MonoBehaviour
{
    private float _speed;           // 0x18
    private string _content;        // 0x20
    private Text _text;             // 0x28
    private Coroutine _coroutine;   // 0x30
    private StringBuilder _builder; // 0x38

    // RVA: 0x189AA7C
    private void Awake()
    {
        _text = GetComponent<Text>();
    }

    // RVA: 0x189AAD4
    public void Play(string text, float speed = 10f)
    {
        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
        }

        _speed = speed;
        _content = text;

        _builder = new StringBuilder(_content.Length);
        _coroutine = StartCoroutine(Typewrite());
    }

    // RVA: 0x189AB94 / MoveNext 0x189AC44
    private IEnumerator Typewrite()
    {
        char[] charArray = _content.ToCharArray();

        for (int i = 0; i < charArray.Length; i++)
        {
            _builder.Append(charArray[i]);
            _text.text = _builder.ToString();

            if (_speed > 0f)
            {
                yield return new WaitForSeconds(1f / _speed);
            }
            else
            {
                yield return null;
            }
        }
    }

    // RVA: 0x189AC30
    public UITypewriter() : base()
    {
        _speed = 10f;
    }
}
