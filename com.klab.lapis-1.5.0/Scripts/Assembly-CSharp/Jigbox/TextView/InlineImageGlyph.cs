// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.TextView.InlineImageGlyph
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（逐指令还原）
//  说明：内联图片的 IGlyph 实现。xMin/yMin 恒为 0，xMax/yMax 取 Width/Height，
//        IsWhiteSpaceOrControl 恒为 false，GetVisibleCharacter 恒为 '□'(0x25A1)；
//        GetVertices (0x1817A30) 已还原。
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.TextView
{
    public class InlineImageGlyph : IGlyph
    {
        private const char inlineImagePlaceholder = '\u25A1';
        public float Width { get; private set; }   // 0x10
        public float Height { get; private set; }  // 0x14
        public string Source { get; private set; } // 0x18
        public string Name { get; private set; }   // 0x20
        public int OffsetY { get; private set; }   // 0x28

        public float xMin
        {
            // RVA: 0x181797C
            get { return 0f; }
        }

        public float yMin
        {
            // RVA: 0x1817984
            get { return 0f; }
        }

        public float xMax
        {
            // RVA: 0x181798C
            get { return Width; }
        }

        public float yMax
        {
            // RVA: 0x1817994
            get { return Height; }
        }

        public bool IsWhiteSpaceOrControl
        {
            // RVA: 0x181799C
            get { return false; }
        }

        // RVA: 0x18179D4
        public InlineImageGlyph(float width, float height, string source, string name, int offsetY)
        {
            Width = width;
            Height = height;
            Source = source;
            Name = name;
            OffsetY = offsetY;
        }

        // RVA: 0x1817A28
        public char GetVisibleCharacter()
        {
            return inlineImagePlaceholder;
        }

        // RVA: 0x1817A30
        public void GetVertices(ref UIVertex[] vertices, float offsetX, float offsetY, Color color)
        {
            vertices[0].position = new Vector3(0f, 0f, 0f);          // 0x1817A60–0x1817A78
            vertices[1].position = new Vector3(Width, 0f, 0f);       // 0x1817A90–0x1817AAC
            vertices[2].position = new Vector3(Width, Height, 0f);   // 0x1817AC4–0x1817AE4
            vertices[3].position = new Vector3(0f, Height, 0f);      // 0x1817AFC–0x1817B38

            Color32 vertexColor = color;                              // 0x1817BA4（Color32.op_Implicit）

            for (int i = 0; i < 4; i++)                               // 0x1817B3C–0x1817BC8
            {
                vertices[i].position = new Vector3(
                    vertices[i].position.x + offsetX,                 // 0x1817B58–0x1817B60
                    vertices[i].position.y + offsetY,                 // 0x1817B7C–0x1817B84
                    vertices[i].position.z);

                vertices[i].color = vertexColor;                      // 0x1817BC4 (0x48)
            }
        }
    }
}
