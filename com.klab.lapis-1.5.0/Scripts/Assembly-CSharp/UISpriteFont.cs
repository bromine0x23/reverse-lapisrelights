// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UISpriteFont
//  以 Sprite 字符拼出文本的 UI 字体组件。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

public class UISpriteFont : MonoBehaviour
{
    public enum AlignMode
    {
        Left = 0,
        Right = 1,
        Center = 2,
    }

    public AlignMode Align;          // 0x18
    public GameObject RootNum;       // 0x20
    public string PreFix;            // 0x28
    private List<InactiveImage> m_images; // 0x30
    public Sprite[] Sprites;         // 0x38
    public string m_RefreshFont;     // 0x40

    // RVA: 0x1E03200（<>c__DisplayClass6_0..ctor 0x1E032C0 / <GetSprite>b__0 0x1E03B30）
    private Sprite GetSprite(string k)
    {
        return Array.Find(Sprites, x => x.name == PreFix + k);
    }

    // RVA: 0x1E032C8
    public void Create()
    {
    }

    // RVA: 0x1E032CC
    [ContextMenu("RefreshFont")]
    private void RefreshFont()
    {
        SetText(m_RefreshFont);
    }

    // RVA: 0x1E032D4
    public void SetText(string text)
    {
        int widthSum = 0;
        for (int i = 0; i < text.Length; i++)
        {
            string key = text[i].ToString();
            if (m_images.Count <= i)
            {
                GameObject go = Oz.Utility.GameObjectUtil.NewGameObject(i.ToString(), RootNum);
                InactiveImage image = go.AddComponent<InactiveImage>();
                image.maskable = false;
                m_images.Add(image);
            }

            InactiveImage current = m_images[i];
            current.sprite = GetSprite(key);
            current.gameObject.SetActive(true);
            current.SetNativeSize();

            if (i != 0)
            {
                widthSum += (int)current.rectTransform.rect.width / 2;
            }
            current.transform.localPosition = new Vector3(widthSum, 0f, 0f);
            if (i < text.Length - 1)
            {
                widthSum += (int)current.rectTransform.rect.width / 2;
            }
        }

        for (int i = text.Length; i < m_images.Count; i++)
        {
            m_images[i].gameObject.SetActive(false);
        }

        if (Align == AlignMode.Center)
        {
            float offset = (float)(widthSum / 2);
            for (int i = 0; i < text.Length; i++)
            {
                Transform transform = m_images[i].transform;
                transform.localPosition -= new Vector3(offset, 0f, 0f);
            }
        }
        else if (Align == AlignMode.Right)
        {
            for (int i = 0; i < text.Length; i++)
            {
                Transform transform = m_images[i].transform;
                float offset = (float)widthSum +
                    m_images[text.Length - 1].rectTransform.rect.width * 0.5f;
                transform.localPosition -= new Vector3(offset, 0f, 0f);
            }
        }
        else if (Align == AlignMode.Left)
        {
            for (int i = 0; i < text.Length; i++)
            {
                Transform transform = m_images[i].transform;
                float offset = m_images[0].rectTransform.rect.width * 0.5f;
                transform.localPosition += new Vector3(offset, 0f, 0f);
            }
        }
    }

    // RVA: 0x1E03AA8
    public UISpriteFont() : base()
    {
        Align = AlignMode.Center;
        PreFix = string.Empty;
        m_images = new List<InactiveImage>();
    }
}
