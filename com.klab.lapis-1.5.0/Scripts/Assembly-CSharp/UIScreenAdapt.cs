// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIScreenAdapt
//  来源：dump_model.json + IDA ARM64（smallbatch7.json）
// =============================================================================

using System;
using UnityEngine;

public class UIScreenAdapt : MonoBehaviour
{
    private float screenBaseWidth;    // 0x18
    private float screenBaseHeight;   // 0x1C
    private float manualHeight;       // 0x20

    // RVA: 0x1736A7C
    private void Awake()
    {
    }

    // RVA: 0x1736A80
    private void Start()
    {
        SetScale();
    }

    // RVA: 0x1736A84
    private void SetScale()
    {
        float screenRatio = Convert.ToSingle(Screen.height) / Screen.width;

        if (screenRatio > screenBaseHeight / screenBaseWidth)
            manualHeight = Mathf.RoundToInt(screenBaseWidth / Screen.width * Screen.height);
        else
            manualHeight = screenBaseHeight;

        Camera cam = GetComponent<Camera>();
        if (cam != null)
            cam.orthographicSize = manualHeight / screenBaseHeight * cam.orthographicSize;
    }

    // RVA: 0x1736C64
    public UIScreenAdapt() : base()
    {
        screenBaseWidth = 1280f;
        screenBaseHeight = 720f;
    }
}
