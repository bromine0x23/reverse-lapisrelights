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
        Image image = transform.GetComponent<Image>();
        if (image == null)
        {
            return;
        }

        image.fillAmount = 0f;
        DOTween.To(() => image.fillAmount, value => image.fillAmount = value, 1f, 0.5f)
            .SetEase(Ease.Linear)
            .OnStart(OnTweenStart)
            .OnComplete(OnTweenComplete);
    }

    private void OnTweenStart()
    {
        if (onStartTween != null)
        {
            onStartTween();
        }
    }

    private void OnTweenComplete()
    {
        if (onEndTween != null)
        {
            Image image = transform.GetComponent<Image>();
            if (image != null && image.fillAmount == 1f)
            {
                onEndTween();
                image.fillAmount = 1f;
            }
        }
    }

    // RVA: 0x19D3678
    public UIDlgLongTip() : base() { }
}
