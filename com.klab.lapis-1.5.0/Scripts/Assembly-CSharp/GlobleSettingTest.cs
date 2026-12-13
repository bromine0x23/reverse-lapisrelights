// Assembly-CSharp 1.5.0 — TypeDef 7294，IDA ARM64
using System.Collections.Generic;
using SeanLib.Core;
using SeanLib.PostProcessV2;
using UnityEngine;

[ExecuteInEditMode]
public class GlobleSettingTest : MonoBehaviour
{
    [InspectorPlus.ReadOnly]
    public List<string> ShowDic = new List<string>();
    public string Key;
    public bool ToggleHDR;
    public Vector2 resolution = new Vector2(1920f, 1080f);

    // RVA: 0x1931F28
    [InspectorPlus.Button(Editor = true)]
    public void Enable()
    {
        GlobleSetting.Enable(Key);
        Show();
    }

    // RVA: 0x1932140
    [InspectorPlus.Button(Editor = true)]
    public void Disable()
    {
        GlobleSetting.Disable(Key);
        Show();
    }

    // RVA: 0x1931F9C
    [InspectorPlus.Button(Editor = true)]
    public void Show()
    {
        ShowDic.Clear();
        foreach (var pair in GlobleSetting.SettingEnable)
        {
            ShowDic.Add(pair.Key + ":" + pair.Value.ToString());
        }
    }

    // RVA: 0x19321B4
    private void OnEnable() => Show();

    // RVA: 0x19321B8
    [InspectorPlus.Button(Editor = true)]
    public void SetResolution()
    {
        GlobleSetting.SetResolution(new Resolution
        {
            width = (int)resolution.x,
            height = (int)resolution.y,
            refreshRate = Screen.currentResolution.refreshRate
        });
    }

    // RVA: 0x1932294
    private void OnValidate() => GlobleSetting.HDR = ToggleHDR;

    // RVA: 0x1932304
    public GlobleSettingTest() : base() { }
}
