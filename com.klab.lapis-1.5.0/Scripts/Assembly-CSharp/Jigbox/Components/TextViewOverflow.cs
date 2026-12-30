using Jigbox.TextView;
using UnityEngine;

namespace Jigbox.Components
{
    public class TextViewOverflow
    {
        // RVA: 0x191ED20 / 0x191ED28
        public int OverflowTextLineIndex { get; private set; }
        // RVA: 0x191ED30 / 0x191ED38
        public int VisibleGlyphMinIndex { get; private set; }
        // RVA: 0x191ED40 / 0x191ED48
        public int VisibleGlyphMaxIndex { get; private set; }
        // RVA: 0x191ED50 / 0x191ED58
        public TextLine[] OverflowtextLines { get; private set; }
        // RVA: 0x191ED60 / 0x191ED68
        public bool IsEllipsis { get; private set; }

        // RVA: 0x1917CEC
        public TextViewOverflow(int overflowLineIndex, int visibleGlyphMinIndex,
            int visibleGlyphMaxIndex, TextLine[] textLines, bool isEllipsis = false)
        {
            OverflowTextLineIndex = overflowLineIndex;
            VisibleGlyphMinIndex = visibleGlyphMinIndex;
            VisibleGlyphMaxIndex = visibleGlyphMaxIndex;
            OverflowtextLines = textLines;
            IsEllipsis = isEllipsis;
        }
    }

    public sealed class TextViewOverflowExtensionMultiLine : TextViewOverflowExtension
    {
        // RVA: 0x191FA5C
        public override SqueezeAndShrinkCriterionSize CriterionSize
            => SqueezeAndShrinkCriterionSize.AllLineHeight;

        // RVA: 0x191FA64
        public TextViewOverflowExtensionMultiLine() { }
    }
}
