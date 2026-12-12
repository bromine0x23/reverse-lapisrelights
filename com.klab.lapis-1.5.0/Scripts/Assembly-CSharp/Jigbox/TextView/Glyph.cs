// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.TextView.Glyph
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（逐指令还原）
//  已还原：字段、构造、属性取值、IsWhiteSpaceOrControl、GetSpec、GetVisibleCharacter、
//          GetVertices(0x1811C08)、GetMirrorVertices(0x1811FF8)、ToString(0x18123F0)。
// =============================================================================

using System;
using ArabicUtils;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.TextView
{
    public class Glyph : IGlyph
    {
        public const int VertexCount = 4;

        public char Character { get; private set; } // 0x10
        protected Color? color;                     // 0x14
        protected float scaleX;                     // 0x28
        protected FontStyle style;                  // 0x2C
        protected Vector3 positionMin;              // 0x30
        protected Vector3 positionMax;              // 0x3C
        protected Vector2[] uv;                     // 0x48
        public float Width { get; private set; }    // 0x50
        public float RawWidth { get; private set; } // 0x54
        public float Height { get; private set; }   // 0x58
        public float RightBearingDiff { get; private set; } // 0x5C

        public float xMin
        {
            // RVA: 0x1811864
            get { return positionMin.x; }
        }

        public float yMin
        {
            // RVA: 0x181186C
            get { return positionMin.y; }
        }

        public float xMax
        {
            // RVA: 0x1811874
            get { return positionMax.x; }
        }

        public float yMax
        {
            // RVA: 0x181187C
            get { return positionMax.y; }
        }

        public bool IsWhiteSpaceOrControl
        {
            // RVA: 0x1810E18
            get { return char.IsControl(Character) || char.IsWhiteSpace(Character); }
        }

        // RVA: 0x1811894
        public Glyph(FontGlyphSpec spec, CharacterInfo info)
        {
            uv = new Vector2[VertexCount];
            Character = spec.Character;
            color = spec.Color;
            style = spec.Style;

            positionMin = new Vector3(info.minX, info.minY, 0f);
            positionMax = new Vector3(info.maxX, info.maxY, 0f);

            uv[0] = info.uvBottomLeft;
            uv[1] = info.uvTopLeft;
            uv[2] = info.uvTopRight;
            uv[3] = info.uvBottomRight;

            scaleX = spec.GlyphScaleX;
            RawWidth = info.advance;
            Width = scaleX * info.advance;

            positionMin.x *= scaleX;
            positionMax.x *= scaleX;

            Height = spec.Size;

            if (ArabicLetter.IsArabic(Character))
            {
                int bearing = info.bearing;
                int glyphWidth = info.glyphWidth;
                int advance = info.advance;
                int bearing2 = info.bearing;

                RightBearingDiff = scaleX * (glyphWidth + bearing - advance + bearing2);
            }
        }

        // RVA: 0x1811B50
        public FontGlyphSpec GetSpec(Font font)
        {
            return new FontGlyphSpec(
                Character,
                font,
                (int)Height,
                style,
                color,
                scaleX);
        }

        // RVA: 0x1811C00
        public char GetVisibleCharacter()
        {
            return Character;
        }

        // RVA: 0x1811C08
        public void GetVertices(ref UIVertex[] vertices, float offsetX, float offsetY, Color color)
        {
            Color actualColor = this.color ?? color;      // 0x1811D18–0x1811D40

            vertices[0] = UIVertex.simpleVert;            // 0x1811C74–0x1811CD4
            vertices[0].position = new Vector3(positionMin.x, positionMin.y, 0f);   // 0x1811CE8–0x1811D04
            vertices[0].color = actualColor;              // 0x1811D5C (0x48)

            vertices[1] = UIVertex.simpleVert;            // 0x1811D60–0x1811DC0
            vertices[1].position = new Vector3(positionMin.x, positionMax.y, 0f);   // 0x1811DD8–0x1811E00

            vertices[2] = UIVertex.simpleVert;            // 0x1811E04–0x1811E44
            vertices[2].position = new Vector3(positionMax.x, positionMax.y, 0f);   // 0x1811E5C–0x1811E84

            vertices[3] = UIVertex.simpleVert;            // 0x1811E88–0x1811EC8
            vertices[3].position = new Vector3(positionMax.x, positionMin.y, 0f);   // 0x1811EE0–0x1811F08

            for (int i = 0; i < VertexCount; i++)         // 0x1811F0C–0x1811FC0
            {
                vertices[i].position = new Vector3(
                    vertices[i].position.x + offsetX,     // 0x1811F24–0x1811F2C
                    vertices[i].position.y + offsetY,     // 0x1811F48–0x1811F50
                    vertices[i].position.z);

                vertices[i].uv0 = uv[i];                  // 0x1811F7C–0x1811F88
                vertices[i].color = vertices[0].color;    // 0x1811FA8–0x1811FBC
            }
        }

        // RVA: 0x1811FF8
        public void GetMirrorVertices(ref UIVertex[] vertices, float offsetX, float offsetY, Color color, float mirrorOffsetX)
        {
            Color actualColor = this.color ?? color;      // 0x181212C–0x1812154

            // 0x18120F0–0x1812100 / 0x181226C–0x1812278
            float mirrorMaxX = mirrorOffsetX - (positionMax.x + offsetX - RightBearingDiff);
            float mirrorMinX = mirrorOffsetX - (positionMin.x + offsetX - RightBearingDiff);

            vertices[0] = UIVertex.simpleVert;            // 0x181206C–0x18120DC
            vertices[0].position = new Vector3(mirrorMaxX, positionMin.y, 0f);   // 0x1812100–0x1812118
            vertices[0].color = actualColor;              // 0x1812170 (0x48)

            vertices[1] = UIVertex.simpleVert;            // 0x1812174–0x18121D4
            vertices[1].position = new Vector3(mirrorMaxX, positionMax.y, 0f);   // 0x18121EC–0x1812210

            vertices[2] = UIVertex.simpleVert;            // 0x1812214–0x1812254
            vertices[2].position = new Vector3(mirrorMinX, positionMax.y, 0f);   // 0x181227C–0x18122A0

            vertices[3] = UIVertex.simpleVert;            // 0x18122A4–0x18122E4
            vertices[3].position = new Vector3(mirrorMinX, positionMin.y, 0f);   // 0x18122FC–0x1812320

            for (int i = 0; i < VertexCount; i++)         // 0x1812324–0x18123B4
            {
                vertices[i].position = new Vector3(
                    vertices[i].position.x,               // x 已在镜像公式中包含 offsetX
                    vertices[i].position.y + offsetY,     // 0x181233C–0x1812344
                    vertices[i].position.z);

                vertices[i].uv0 = uv[i];                  // 0x1812370–0x181237C
                vertices[i].color = vertices[0].color;    // 0x181239C–0x18123B0
            }
        }

        // RVA: 0x18123F0："Glyph: " + Character
        public override string ToString()
        {
            return "Glyph: " + Character.ToString();
        }
    }
}
