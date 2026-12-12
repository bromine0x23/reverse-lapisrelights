// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.TextViewOverflowExtension
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（已还原成员）
//  说明：已还原字段、基础属性、Ellipsis 判定、Squeeze/Shrink 判定与构造。
//        CreateFontGlyphSpec/GetEllipsisGlyph/EllipsisOffsetWidth/
//        SetEllipsisParameter/CalculateSqueezedSize/CalculateShrinkedFontSize/
//        RequireCalculate/Unnecessary*/参数类仍待还原。
// =============================================================================

using Jigbox.TextView;
using UnityEngine;

namespace Jigbox.Components
{
    public class TextViewOverflowExtension : MonoBehaviour
    {
        public enum SqueezeAndShrinkCriterionSize
        {
            FirstLineWidth = 0,
            AllLineHeight = 1
        }

        // 说明：构造 (TextViewOverflowExtension overflowExtension, int currentAllTextLineSize)
        //       位于 0x191A130，尚未还原；当前仅声明字段布局。
        public struct AutoLineEllipsisParameter
        {
            public readonly int EllipsisLine;  // 0x0
            public readonly float OffsetWidth; // 0x4

            // RVA: 0x191A130
            public AutoLineEllipsisParameter(TextViewOverflowExtension overflowExtension, int currentAllTextLineSize)
            {
                EllipsisLine = overflowExtension.EllipsisLine - currentAllTextLineSize;   // 0x191A140–0x191A150
                OffsetWidth = overflowExtension.EllipsisOffsetWidth();                     // 0x191A160
            }
        }

        protected static readonly char EllipsisChar = '\u2026'; // 0x2026

        [SerializeField] protected bool ellipsisEnabled;   // 0x18
        [SerializeField] protected bool squeezeEnabled;    // 0x19
        [SerializeField] protected int squeezeMaxSize;     // 0x1C
        [SerializeField] protected int squeezeStepSize;    // 0x20
        [SerializeField] protected bool shrinkEnabled;     // 0x24
        [SerializeField] protected int shrinkMinFontSize;  // 0x28
        [SerializeField] protected SqueezeAndShrinkCriterionSize criterionSize; // 0x2C

        protected float? cachedSqueezedSize;  // 0x30
        protected int? cachedShrinkedSize;    // 0x38
        protected RectTransform rectTransform; // 0x40
        protected float characterSpacing;     // 0x4C
        protected SpacingUnit spacingUnit;    // 0x50
        protected FontGlyphSpec fontGlyphSpec; // 0x58

        public bool EllipsisEnabled
        {
            // RVA: 0x191ED74
            get { return ellipsisEnabled; }
            // RVA: 0x191ED7C
            set { ellipsisEnabled = value; }
        }

        public bool SqueezeEnabled
        {
            // RVA: 0x191ED88
            get { return squeezeEnabled; }
            // RVA: 0x191ED90
            set { squeezeEnabled = value; }
        }

        public int SqueezeMaxSize
        {
            // RVA: 0x191ED9C
            get { return squeezeMaxSize; }
        }

        public int SqueezeStepSize
        {
            // RVA: 0x191EDA4
            get { return squeezeStepSize; }
        }

        public bool ShrinkEnabled
        {
            // RVA: 0x191EDAC
            get { return shrinkEnabled; }
            // RVA: 0x191EDB4
            set { shrinkEnabled = value; }
        }

        public int ShrinkMinFontSize
        {
            // RVA: 0x191EDC0
            get { return shrinkMinFontSize; }
            // RVA: 0x191EDC8
            set { shrinkMinFontSize = value; }
        }

        public virtual SqueezeAndShrinkCriterionSize CriterionSize
        {
            // RVA: 0x191EDD0
            get { return criterionSize; }
        }

        public float SqueezedSize
        {
            // RVA: 0x1913D20
            get { return cachedSqueezedSize ?? 1f; }
        }

        public int ShrinkedSize
        {
            // RVA: 0x1914424
            get { return cachedShrinkedSize ?? 1; }
        }

        public RectTransform RectTransform
        {
            // RVA: 0x191EDD8
            get
            {
                if (rectTransform == null)
                {
                    rectTransform = transform as RectTransform;
                }

                return rectTransform;
            }
        }

        public bool IsEllipsisFlow
        {
            // RVA: 0x191AD24
            get { return EllipsisLine >= 0; }
        }

        public int EllipsisLine { get; private set; } // 0x48

        // RVA: 0x191EE94
        public virtual FontGlyphSpec CreateFontGlyphSpec(Font font, int fontSize, FontStyle fontStyle, Color color, float glyphScaleX)
        {
            fontGlyphSpec = new FontGlyphSpec(EllipsisChar, font, fontSize, fontStyle, color, glyphScaleX);
            return fontGlyphSpec;
        }

        // RVA: 0x191F0E0
        public virtual void SetEllipsisParameter(int ellipsisLine, float characterSpacing, SpacingUnit spacingUnit)
        {
            EllipsisLine = ellipsisLine;      // 0x48
            this.characterSpacing = characterSpacing; // 0x4C
            this.spacingUnit = spacingUnit;   // 0x50
        }

        // RVA: 0x191EFC8
        public virtual Glyph GetEllipsisGlyph()
        {
            GlyphCatalog catalog = GlyphCatalog.GetCatalog(fontGlyphSpec.Font);   // 0x191F00C/0x191F030
            return catalog.Get(fontGlyphSpec);                                    // 0x191F048
        }

        // RVA: 0x191F050
        public virtual float EllipsisOffsetWidth()
        {
            Glyph glyph = GetEllipsisGlyph();   // 0x191F068 (vtbl 0x190)

            float offset;
            switch (spacingUnit)                // 0x191F06C (0x50)
            {
                case SpacingUnit.FontSize:      // 0x191F09C
                    offset = fontGlyphSpec.Size * characterSpacing;          // 0x191F0A4–0x191F0B8
                    offset = (int)offset;
                    offset = fontGlyphSpec.GlyphScaleX * offset;             // 0x191F0C0
                    break;

                case SpacingUnit.BeforeCharacterWidth:   // 0x191F080
                    offset = characterSpacing * glyph.Width;                 // 0x191F084–0x191F094
                    offset = (int)offset;
                    break;

                default:                        // 0x191F078
                    offset = 0f;
                    break;
            }

            return offset + glyph.Width;        // 0x191F0C8/0x191F0D0
        }

        // RVA: 0x191F8A0
        public virtual bool IsNeedSqueeze()
        {
            return squeezeEnabled && !cachedSqueezedSize.HasValue;
        }

        // RVA: 0x191F8FC
        public virtual bool IsNeedShrink()
        {
            return shrinkEnabled && !cachedShrinkedSize.HasValue;
        }

        // RVA: 0x1918F18
        public void UnnecessarySqueeze(float glyphScaleX)
        {
            cachedSqueezedSize = glyphScaleX;    // 0x30
        }

        // RVA: 0x1919394
        public void UnnecessaryShrink(int fontSize)
        {
            cachedShrinkedSize = fontSize;       // 0x38
        }

        // RVA: 0x191F898
        public virtual void RequireCalculate()
        {
            cachedSqueezedSize = null;   // 0x191F898 (0x30)
            cachedShrinkedSize = null;   // 0x191F898 (0x38)
        }

        // RVA: 0x191F0F0
        public virtual float CalculateSqueezedSize(ISqueezeParameter parameter)
        {
            switch (CriterionSize)                       // 0x191F12C（vtable slot 4）
            {
                case SqueezeAndShrinkCriterionSize.FirstLineWidth:
                    return CalculateAtFirstLineWidth(parameter as SqueezeFirstLineWidthParameter);  // 0x191F1D8

                case SqueezeAndShrinkCriterionSize.AllLineHeight:
                    return CalculateAtAllLineHeight(parameter as SqueezeAllLineHeightParameter);    // 0x191F200

                default:
                    return 1f;                           // 0x191F1A8
            }
        }

        // RVA: 0x191F48C
        public virtual int CalculateShrinkedFontSize(IShrinkParameter parameter)
        {
            switch (CriterionSize)                       // 0x191F4C8
            {
                case SqueezeAndShrinkCriterionSize.FirstLineWidth:
                    return CalculateAtFirstLineWidth(parameter as ShrinkFirstLineWidthParameter);   // 0x191F564

                case SqueezeAndShrinkCriterionSize.AllLineHeight:
                    return CalculateAtAllLineHeight(parameter as ShrinkAllLineHeightParameter);     // 0x191F58C

                default:
                    return 1;
            }
        }

        // RVA: 0x191F204
        protected float CalculateAtFirstLineWidth(SqueezeFirstLineWidthParameter parameter)
        {
            if (!cachedSqueezedSize.HasValue)            // 0x191F24C
            {
                cachedSqueezedSize = 1f;                 // 0x191F270
            }

            float result;
            if (RectTransform.rect.width < parameter.NecessaryWidth)   // 0x191F2B0
            {
                // 0x191F2D0 常量 -100f：scale 递减、下限 1 - max/100
                result = Mathf.Max(
                    parameter.GlyphScaleX - squeezeStepSize / 100f,
                    1f - squeezeMaxSize / 100f);         // 0x191F30C
            }
            else
            {
                result = parameter.GlyphScaleX;          // 0x191F2AC
            }

            cachedSqueezedSize = result;                 // 0x191F330
            return cachedSqueezedSize.Value;             // 0x191F340
        }

        // RVA: 0x191F360
        protected float CalculateAtAllLineHeight(SqueezeAllLineHeightParameter parameter)
        {
            float result;
            if (parameter.NecessaryHeight > RectTransform.rect.height)   // 0x191F3DC
            {
                result = Mathf.Max(
                    parameter.GlyphScaleX - squeezeStepSize / 100f,
                    1f - squeezeMaxSize / 100f);         // 0x191F438
            }
            else
            {
                result = parameter.GlyphScaleX;          // 0x191F3D8
            }

            cachedSqueezedSize = result;                 // 0x191F458
            return cachedSqueezedSize.Value;             // 0x191F46C
        }

        // RVA: 0x191F5A0
        protected int CalculateAtFirstLineWidth(ShrinkFirstLineWidthParameter parameter)
        {
            float width = RectTransform.rect.width;      // 0x191F60C
            int fontSize = parameter.FontSize;           // 0x191F618

            int result;
            if (width < parameter.NecessaryWidth)        // 0x191F620
            {
                int scaled = Mathf.FloorToInt(width / parameter.NecessaryWidth * fontSize);   // 0x191F658
                if (scaled == fontSize)                  // 0x191F670–0x191F678
                {
                    scaled -= 1;
                }

                result = Mathf.Max(scaled, shrinkMinFontSize);   // 0x191F698
            }
            else
            {
                result = fontSize;                       // 0x191F808
            }

            cachedShrinkedSize = result;                 // 0x191F6D4
            return cachedShrinkedSize.Value;             // 0x191F6E8
        }

        // RVA: 0x191F708
        protected int CalculateAtAllLineHeight(ShrinkAllLineHeightParameter parameter)
        {
            float height = RectTransform.rect.height;    // 0x191F774
            int fontSize = parameter.FontSize;           // 0x191F790

            int result;
            if (parameter.NecessaryHeight > height)      // 0x191F784
            {
                if (parameter.LogicalLineHeight > height)    // 0x191F794
                {
                    int scaled = Mathf.FloorToInt(height / parameter.LogicalLineHeight * fontSize);   // 0x191F7CC
                    if (scaled == fontSize)              // 0x191F7E4–0x191F7EC
                    {
                        scaled -= 1;
                    }

                    result = Mathf.Max(scaled, shrinkMinFontSize);   // 0x191F840
                }
                else
                {
                    result = Mathf.Max(fontSize - 1, shrinkMinFontSize);   // 0x191F834/0x191F840
                }
            }
            else
            {
                result = fontSize;                       // 0x191F808
            }

            cachedShrinkedSize = result;                 // 0x191F864
            return cachedShrinkedSize.Value;             // 0x191F878
        }

        // ---------------------------------------------------------------------
        //  嵌套参数类型（标记接口 + 4 个参数类）
        // ---------------------------------------------------------------------
        public interface ISqueezeParameter
        {
        }

        public interface IShrinkParameter
        {
        }

        public class SqueezeFirstLineWidthParameter : ISqueezeParameter
        {
            public float GlyphScaleX { get; set; }      // 0x10
            public float NecessaryWidth { get; set; }   // 0x14

            // RVA: 0x1918F88
            public SqueezeFirstLineWidthParameter(float glyphScaleX, float necessaryWidth)
            {
                GlyphScaleX = glyphScaleX;
                NecessaryWidth = necessaryWidth;
            }
        }

        public class SqueezeAllLineHeightParameter : ISqueezeParameter
        {
            public float GlyphScaleX { get; set; }      // 0x10
            public float NecessaryHeight { get; set; }  // 0x14

            // RVA: 0x19190B4
            public SqueezeAllLineHeightParameter(float glyphScaleX, float necessaryHeight)
            {
                GlyphScaleX = glyphScaleX;
                NecessaryHeight = necessaryHeight;
            }
        }

        public class ShrinkFirstLineWidthParameter : IShrinkParameter
        {
            public int FontSize { get; set; }           // 0x10
            public float NecessaryWidth { get; set; }   // 0x14

            // RVA: 0x1919404
            public ShrinkFirstLineWidthParameter(int fontSize, float necessaryWidth)
            {
                FontSize = fontSize;
                NecessaryWidth = necessaryWidth;
            }
        }

        public class ShrinkAllLineHeightParameter : IShrinkParameter
        {
            public int FontSize { get; set; }           // 0x10
            public float NecessaryHeight { get; set; }  // 0x14
            public float LogicalLineHeight { get; set; }// 0x18

            // RVA: 0x1919440
            public ShrinkAllLineHeightParameter(int fontSize, float necessaryHeight, float logicalLineHeight)
            {
                FontSize = fontSize;
                NecessaryHeight = necessaryHeight;
                LogicalLineHeight = logicalLineHeight;
            }
        }

        // RVA: 0x191F958
        public TextViewOverflowExtension()
        {
            squeezeMaxSize = 50;
            squeezeStepSize = 1;
            shrinkEnabled = true;
            shrinkMinFontSize = 1;
        }

        // RVA: 0x191F978
        static TextViewOverflowExtension()
        {
        }
    }
}
