// Assembly-CSharp 1.5.0 — IDA ARM64
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Oz.GameFramework.Runtime.Resource;
using UnityEngine;
using UnityEngine.UI;

public class EmojiText : Text
{
    private const float ICON_SCALE_OF_DOUBLE_SYMBOLE = 1f;
    private static Dictionary<string, EmojiInfo> m_EmojiIndexDict;
    private AssetRef emojiContent; // 0xF0
    private readonly UIVertex[] m_TempVerts; // 0xF8

    // RVA: 0x174ACC0
    public override float preferredWidth
    {
        get
        {
            return cachedTextGeneratorForLayout.GetPreferredWidth(emojiText, GetGenerationSettings(rectTransform.rect.size)) / pixelsPerUnit;
        }
    }

    // RVA: 0x174AE28
    public override float preferredHeight
    {
        get
        {
            return cachedTextGeneratorForLayout.GetPreferredHeight(emojiText, GetGenerationSettings(rectTransform.rect.size)) / pixelsPerUnit;
        }
    }

    // RVA: 0x174AD8C
    private string emojiText
    {
        get
        {
            return Regex.Replace(text, "\\[[a-z0-9A-Z]+\\]", "%%");
        }
    }

    // RVA: 0x174AEF4
    protected override void OnPopulateMesh(VertexHelper toFill)
    {
        if (font == null)
        {
            return;
        }

        if (m_EmojiIndexDict == null)
        {
            m_EmojiIndexDict = new Dictionary<string, EmojiInfo>();
            emojiContent = ResourceManager.LoadSync("emoji", typeof(TextAsset));
            string[] lines = ((TextAsset)emojiContent.Asset).text.Split('\n');
            if (lines.Length >= 2)
            {
                for (int i = 1; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (string.IsNullOrEmpty(line))
                    {
                        continue;
                    }

                    string[] parts = line.Split('\t');
                    float x = float.Parse(parts[3]);
                    float y = float.Parse(parts[4]);
                    float size = float.Parse(parts[5]);
                    m_EmojiIndexDict.Add(parts[1], new EmojiInfo { x = x, y = y, size = size });
                }
            }
        }

        Dictionary<int, EmojiInfo> emojiIndex = new Dictionary<int, EmojiInfo>();
        if (supportRichText)
        {
            string replaced = text.Replace("\n", "");
            MatchCollection tags = Regex.Matches(replaced, "<.*?>");
            for (int i = 0; i < tags.Count; i++)
            {
                replaced = replaced.Replace(tags[i].Value, "");
            }

            MatchCollection matches = Regex.Matches(replaced, "\\[[a-z0-9A-Z]+\\]");
            int recognizedCount = 0;
            int cumulativeShift = 0;
            for (int i = 0; i < matches.Count; i++)
            {
                EmojiInfo info;
                if (m_EmojiIndexDict.TryGetValue(matches[i].Value, out info))
                {
                    int key = matches[i].Index + recognizedCount - cumulativeShift;
                    emojiIndex.Add(key, info);
                    recognizedCount++;
                    cumulativeShift += matches[i].Length - 1;
                }
            }
        }

        m_DisableFontTextureRebuiltCallback = true;

        Rect rect = rectTransform.rect;
        TextGenerationSettings settings = GetGenerationSettings(rect.size);
        TextGenerator generator = cachedTextGenerator;
        generator.Populate(emojiText, settings);
        Rect rect2 = rectTransform.rect;
        Vector2 pivot = GetTextAnchorPivot(alignment);
        float anchorX = Mathf.Lerp(rect2.xMin, rect2.xMax, pivot.x);
        float anchorY = Mathf.Lerp(rect2.yMin, rect2.yMax, pivot.y);
        IList<UIVertex> verts = generator.verts;
        float invPpu = 1f / pixelsPerUnit;
        toFill.Clear();
        if (verts.Count <= 0)
        {
            m_DisableFontTextureRebuiltCallback = false;
            return;
        }

        Vector2 first = new Vector2(verts[0].position.x, verts[0].position.y) * invPpu;
        Vector2 offset = PixelAdjustPoint(first) - first;
        if (offset != Vector2.zero)
        {
            for (int i = 0; i < verts.Count; i++)
            {
                m_TempVerts[i & 3] = verts[i];
                Vector3 position = m_TempVerts[i & 3].position * invPpu;
                position.x += offset.x;
                position.y += offset.y;
                m_TempVerts[i & 3].position = position;
                if ((i & 3) == 3)
                {
                    toFill.AddUIVertexQuad(m_TempVerts);
                }
            }

            m_DisableFontTextureRebuiltCallback = false;
            return;
        }

        for (int i = 0; i < verts.Count;)
        {
            int index = i / 4;
            EmojiInfo info;
            if (emojiIndex.TryGetValue(index, out info))
            {
                float dx = verts[i + 1].position.x - verts[i].position.x;
                float dy = verts[i + 1].position.y - verts[i + 2].position.y;
                float twice = dx + dx;
                float half = (twice - dy) * 0.5f;
                float width = dx;

                m_TempVerts[3] = verts[i];
                m_TempVerts[2] = verts[i + 1];
                m_TempVerts[1] = verts[i + 2];
                m_TempVerts[0] = verts[i + 3];

                m_TempVerts[0].position += new Vector3(0f, -half, 0f);
                m_TempVerts[1].position += new Vector3(width, -half, 0f);
                m_TempVerts[2].position += new Vector3(width, half, 0f);
                m_TempVerts[3].position += new Vector3(0f, half, 0f);

                m_TempVerts[0].position = m_TempVerts[0].position * invPpu;
                m_TempVerts[1].position = m_TempVerts[1].position * invPpu;
                m_TempVerts[2].position = m_TempVerts[2].position * invPpu;
                m_TempVerts[3].position = m_TempVerts[3].position * invPpu;

                float halfSize = (info.size * 0.015625f) * 0.5f;
                m_TempVerts[0].uv1 = new Vector2(info.x + halfSize, info.y + halfSize);
                m_TempVerts[1].uv1 = new Vector2(info.x - halfSize + info.size, info.y + halfSize);
                m_TempVerts[2].uv1 = new Vector2(info.x - halfSize + info.size, info.y - halfSize + info.size);
                m_TempVerts[3].uv1 = new Vector2(info.x + halfSize, info.y - halfSize + info.size);

                toFill.AddUIVertexQuad(m_TempVerts);
                i += 8;
            }
            else
            {
                m_TempVerts[i & 3] = verts[i];
                m_TempVerts[i & 3].position = m_TempVerts[i & 3].position * invPpu;
                if ((i & 3) == 3)
                {
                    toFill.AddUIVertexQuad(m_TempVerts);
                }

                i++;
            }
        }

        m_DisableFontTextureRebuiltCallback = false;
    }

    // RVA: 0x174C604
    protected override void OnDestroy()
    {
        if (emojiContent != null)
        {
            ResourceManager.Unload(emojiContent);
        }
    }

    // RVA: 0x174C680
    public EmojiText()
    {
        m_TempVerts = new UIVertex[4];
    }

    // RVA: 0x174C700
    static EmojiText()
    {
    }

    private struct EmojiInfo
    {
        public float x;
        public float y;
        public float size;
    }
}
