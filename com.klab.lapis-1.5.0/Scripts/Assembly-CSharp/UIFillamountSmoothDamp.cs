// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIFillamountSmoothDamp / UITextValueAchieveLimit
//  来源：dump_model.json + IDA ARM64（smallbatch6.json）
// =============================================================================

using UnityEngine;
using UnityEngine.UI;

public class UIFillamountSmoothDamp : MonoBehaviour
{
    public Image followImage;      // 0x18
    public float _smoothTime;      // 0x20
    private float _velocity;       // 0x24
    private Image _image;          // 0x28

    // RVA: 0x17209A8
    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    // RVA: 0x1720A00
    private void Update()
    {
        _image.fillAmount = Mathf.SmoothDamp(_image.fillAmount, followImage.fillAmount, ref _velocity, _smoothTime);
    }

    // RVA: 0x1720AB4
    public UIFillamountSmoothDamp() : base() { }
}
