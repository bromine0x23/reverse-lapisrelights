// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  HyperlinkText（全局命名空间，Text 子类超链接文本）
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HyperlinkText : Text
{
    public Text hostText;
    public Text templateText;
    public string hyperlinkText;
    public Color hyperlinkColor;
    public Color outlineColor;
    public object param;
    public Action<object> onClickHyperlink;

    private Text mText;
    private Button mButton;
    private Outline mOutline;

    // RVA: 0x175864C
    protected override void Awake()
    {
        base.Awake();
        if (mText == null)
        {
            mText = GetComponent<Text>();
        }

        if (mButton == null)
        {
            mButton = gameObject.AddComponent<Button>();
            if (mButton != null)
            {
                mButton.onClick.AddListener(OnClickHyperlink);
            }
        }

        if (mOutline == null)
        {
            mOutline = gameObject.AddComponent<Outline>();
        }
    }

    // RVA: 0x1758824
    protected override void Start()
    {
        base.Start();
        GenerateHyperlink();
    }

    // RVA: 0x1758B88
    private new void Destroy()
    {
        if (mButton != null)
        {
            mButton.onClick.RemoveListener(OnClickHyperlink);
        }
    }

    // RVA: 0x1758C64
    private void CalcHyperlinkPos()
    {
        if (hostText == null || mText == null)
        {
            return;
        }

        Rect rect = hostText.rectTransform.rect;
        TextGenerationSettings settings = mText.GetGenerationSettings(new Vector2(rect.size.x, 0f));
        TextGenerator generator = hostText.cachedTextGeneratorForLayout;
        float fullWidth = generator.GetPreferredWidth(hyperlinkText, settings) / hostText.pixelsPerUnit;
        mText.text = "_";
        float oneWidth = mText.preferredWidth;
        int count = Mathf.RoundToInt(fullWidth / oneWidth);
        for (int i = 1; i < count; i++)
        {
            mText.text = mText.text + "_";
        }

        Vector2 offset = Vector2.zero;
        string text = hostText.text;
        int index = text.IndexOf(hyperlinkText);
        if (index >= 1)
        {
            string prefix = hostText.text.Substring(0, index);
            float prefixWidth = generator.GetPreferredWidth(prefix, settings) / hostText.pixelsPerUnit;
            int vertexIndex = (index << 2) | 2;
            UIVertex vertex = generator.verts[vertexIndex];
            offset.x = prefixWidth;
            offset.y = vertex.position.y / hostText.pixelsPerUnit;
        }

        mText.rectTransform.offsetMin = new Vector2(0f, 0f);
        mText.rectTransform.offsetMax = new Vector2(mText.preferredWidth, mText.preferredHeight);
        mText.rectTransform.anchoredPosition = offset;
    }

    // RVA: 0x175884C
    public void GenerateHyperlink()
    {
        if (hostText == null || string.IsNullOrEmpty(hyperlinkText))
        {
            return;
        }

        hostText.rectTransform.sizeDelta = new Vector2(hostText.rectTransform.sizeDelta.x, hostText.preferredHeight);
        if (templateText == null)
        {
            templateText = hostText;
        }

        mText.font = templateText.font;
        mText.fontSize = templateText.fontSize;
        mText.verticalOverflow = VerticalWrapMode.Truncate;
        mText.horizontalOverflow = HorizontalWrapMode.Overflow;
        this.transform.SetParent(hostText.transform);
        mText.rectTransform.pivot = new Vector2(0f, 1f);
        mText.rectTransform.anchorMin = new Vector2(0f, 1f);
        mText.rectTransform.anchorMax = new Vector2(0f, 1f);
        mText.rectTransform.anchoredPosition3D = Vector3.zero;
        mText.rectTransform.localScale = Vector3.one;
        mText.color = hyperlinkColor;
        mOutline.effectColor = outlineColor;
        CalcHyperlinkPos();
    }

    // RVA: 0x1759210
    private void OnClickHyperlink()
    {
        if (onClickHyperlink != null)
        {
            onClickHyperlink(param);
        }
    }

    // RVA: 0x1759274
    public HyperlinkText()
    {
    }
}
