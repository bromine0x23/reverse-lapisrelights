// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIImageBlink
//  来源：dump_model.json + IDA ARM64（smallbatch7.json）
// =============================================================================

using UnityEngine;
using UnityEngine.UI;

public class UIImageBlink : MonoBehaviour
{
    private Image _image;          // 0x18
    private Material _material;    // 0x20
    public float _smoothTime;      // 0x28
    private float _velocity;       // 0x2C
    private float _blink;          // 0x30

    // RVA: 0x1722DB8
    private void Awake()
    {
        _image = GetComponent<Image>();
        _material = new Material(_image.material);
        _image.material = _material;
    }

    // RVA: 0x1722E70
    public void Blink()
    {
        _blink = 1f;
    }

    // RVA: 0x1722E7C
    private void Update()
    {
        if (_image.material != null)
        {
            _blink = Mathf.SmoothDamp(_blink, 0f, ref _velocity, _smoothTime);
            _image.material.SetFloat("_Blink", _blink);
        }
    }

    // RVA: 0x1722FA4
    public UIImageBlink() : base() { }
}
