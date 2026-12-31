// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIDlgLongTip
//  来源：dump_model.json + IDA ARM64（0x19D34F8 / 0x19D3680 / 0x19D3694）
// =============================================================================

using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UIDlgLongTip : MonoBehaviour
{
    public Action onEndTween;      // 0x18
    public Action onStartTween;    // 0x20

    // RVA: 0x19D34F8
    private void Start()
    {
        transform.GetComponent<Image>().fillAmount = 0f;
        // RVA: 0x19D3680
        transform.GetComponent<Image>().DOFillAmount(1f, 0.5f)
            .SetEase(Ease.Linear)
            .OnStart(() => onStartTween?.Invoke());
        // RVA: 0x19D3694
        transform.GetComponent<Image>().DOFillAmount(1f, 0.5f)
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                if (onEndTween != null && transform.GetComponent<Image>().fillAmount == 1f)
                {
                    onEndTween();
                    transform.GetComponent<Image>().fillAmount = 1f;
                }
            });
    }

    // RVA: 0x19D3678
    public UIDlgLongTip() : base() { }
}
