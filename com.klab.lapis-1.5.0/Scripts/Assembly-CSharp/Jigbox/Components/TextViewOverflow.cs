using Jigbox.TextView;
using UnityEngine;

namespace Jigbox.Components
{
    public class TextViewOverflow
    {
        private int overflowTextLineIndex;   // 0x10
        private int visibleGlyphMinIndex;    // 0x14
        private int visibleGlyphMaxIndex;    // 0x18
        private TextLine[] overflowtextLines; // 0x20
        private bool isEllipsis;             // 0x28

        // RVA: 0x191ED20 / 0x191ED28
        public int OverflowTextLineIndex => overflowTextLineIndex;
        // RVA: 0x191ED30 / 0x191ED38
        public int VisibleGlyphMinIndex => visibleGlyphMinIndex;
        // RVA: 0x191ED40 / 0x191ED48
        public int VisibleGlyphMaxIndex => visibleGlyphMaxIndex;
        // RVA: 0x191ED50 / 0x191ED58
        public TextLine[] OverflowtextLines => overflowtextLines;
        // RVA: 0x191ED60 / 0x191ED68
        public bool IsEllipsis => isEllipsis;

        // RVA: 0x1917CEC
        public TextViewOverflow(int overflowLineIndex, int visibleGlyphMinIndex,
            int visibleGlyphMaxIndex, TextLine[] textLines, bool isEllipsis = false)
        {
            overflowTextLineIndex = overflowLineIndex;
            this.visibleGlyphMinIndex = visibleGlyphMinIndex;
            this.visibleGlyphMaxIndex = visibleGlyphMaxIndex;
            overflowtextLines = textLines;
            this.isEllipsis = isEllipsis;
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
