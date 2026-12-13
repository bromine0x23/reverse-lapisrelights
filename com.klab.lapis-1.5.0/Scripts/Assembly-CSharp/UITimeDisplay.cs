// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UITimeDisplay
//  来源：dump_model.json + IDA ARM64（smallbatch7.json）
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.UI;

public class UITimeDisplay : MonoBehaviour
{
    private bool bActive;      // 0x18
    private float endTime;     // 0x1C
    private float startTime;   // 0x20
    public Text label;         // 0x28
    private int realTime;      // 0x30

    // RVA: 0x1E06570
    private void Start()
    {
    }

    // RVA: 0x1E06574
    private void Update()
    {
        if (bActive)
        {
            int seconds = (int)(endTime - Time.time);
            if (realTime != seconds)
            {
                realTime = seconds;
                TimeSpan span = new TimeSpan(0, 0, seconds);
                label.text = string.Format("{0}:{1}", span.Minutes, span.Seconds.ToString("00"));
            }
        }

        if (Time.time >= endTime)
            bActive = false;
    }

    // RVA: 0x1E066D8
    public void Refresh(float delayTime)
    {
        bActive = true;
        startTime = Time.time + 1f;
        endTime = startTime + delayTime;
        realTime = 0;
    }

    // RVA: 0x1E06724
    public UITimeDisplay() : base() { }
}
