// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.TextView
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（已还原成员）
//  说明：Jigbox 文本渲染引擎（主类元数据 128 个方法）。
//        已还原：属性/字段、RequireProcess、ParseText/CreateTextSource/
//        CreateLogicalLines/CreateRequestGlyphSpecs/CreateGlyphs、
//        RequestFontAndCreateGlyph（含 Squeeze/Shrink 与 RectTransform 检查）、
//        CalculateLayout（model 全阶段门控）、GetPreferredWidth/Height、
//        CachePreferredSize、Repopulate/UpdateLayoutedGlyph 等。
// =============================================================================

using System;
using System.Collections.Generic;
using Jigbox.Delegatable;
using Jigbox.TextView;
using Jigbox.TextView.HorizontalLayout;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public partial class TextView : MaskableGraphic
    {
        public const int UnlimitedVisibleLength = -1;
        public const float DefaultGlyphScaleX = 1f;

        protected static Action<TextView> onInitialize; // 0x8
        protected static Font defaultFont; // 0x10
        private static UIVertex[] verticesToFill = new UIVertex[4];

        private Jigbox.TextView.Markup.MarkupParser markupParser; // 0xC0
        private TextSource textSource;            // 0xC8
        private WorkflowModel model = new WorkflowModel(); // 0xD0
        private PreferredSizeMeasurer measurer;   // 0xD8
        private List<List<SplitDenyGlyphSpecs>> logicalLines = new List<List<SplitDenyGlyphSpecs>>(); // 0xE0
        private List<LineRenderingElements> assembledLogicalLines = new List<LineRenderingElements>(); // 0xE8
        private List<FontGlyphSpec> allGlyphSpecs = new List<FontGlyphSpec>(); // 0xF0
        private List<TextLine> allTextLines = new List<TextLine>(); // 0xF8
        private float offsetY;                    // 0x100
        private float visibleStartLineOffsetY;    // 0x104
        [System.NonSerialized] private bool isNeedRefreshTextSource = true; // 0x108
        private bool isNecessaryCheckSqueezeAndShrink; // 0x109
        private bool hasDimensionChangedLayoutRebuilt; // 0x10A
        private bool? dimensionChangedAfterFirstUpdate = false; // 0x10B
        private bool isSkipRecalculate;            // 0x10D
        private bool hasDimensionChangedAfterBatched; // 0x10E
        private Vector2 lastSize = Vector2.zero;  // 0x110
        private Vector2 lastPivot = Vector2.zero; // 0x118
        private bool isPropertiesUpdating;        // 0x120
        // RVA: 0x1913DCC / 0x1913DD4
        public bool WillUpdateVertices { get; set; }    // 0x121
        private bool enableMirror;                // 0x122
        [SerializeField] private ExtensibilityProvider extensibilityProvider; // 0x128
        [SerializeField] private MonoBehaviour inlineImageProvider; // 0x130
        [SerializeField] private Font font;              // 0x138
        [SerializeField] private int fontSize = 24;      // 0x140
        [UnityEngine.SerializeField] private TextAlign alignment;              // 0x144
        private TextAlign viewAlignment;          // 0x148
        [UnityEngine.SerializeField] private TextVerticalAlign verticalAlignment; // 0x14C
        [UnityEngine.SerializeField] private TextJustify justify;              // 0x150
        [SerializeField] private string text = string.Empty; // 0x158
        [SerializeField] private float characterSpacing;  // 0x160
        [SerializeField] private SpacingUnit spacingUnit;  // 0x164
        [SerializeField] private bool trimLineTailSpacing; // 0x168
        [SerializeField] private bool isLineHeightFixed; // 0x169
        [SerializeField] private float lineHeight = 1.5f; // 0x16C
        [SerializeField] private int visibleLength = -1;  // 0x170
        [UnityEngine.SerializeField] private HorizontalWrapMode horizontalOverflow;               // 0x174
        [UnityEngine.SerializeField] private VerticalWrapMode verticalOverflow = VerticalWrapMode.Truncate; // 0x178
        [SerializeField] private bool treatNewLineAsLineBreak = true; // 0x17C
        [SerializeField] private TextLineBreakRule lineBreakRule; // 0x180
        [SerializeField] private bool useBurasage;             // 0x184
        [SerializeField] private TextViewOverflowExtension overflowExtensionComponent; // 0x188
        [UnityEngine.SerializeField] private TextViewLayoutElement layoutElement; // 0x190
        private InlineImageLayout inlineImageLayout; // 0x198
        private HorizontalLayout horizontalLayout = new HorizontalLayout(); // 0x1A0
        [HideInInspector, SerializeField] protected TextViewLongTextExtension longTextExtension; // 0x1A8
        [SerializeField] private bool isBold;             // 0x1B0
        [SerializeField] private bool isItalic;           // 0x1B1
        [SerializeField] private TextLanguageType languageType; // 0x1B4
        private int maxIndex;                     // 0x1B8
        private int visibleMinIndex;              // 0x1BC
        private int visibleMaxIndex;              // 0x1C0
        [SerializeField] private int visibleLineStart;   // 0x1C4
        [UnityEngine.SerializeField] protected DelegatableList onOverflowTextLines = new DelegatableList(); // 0x1C8
        [UnityEngine.SerializeField] protected DelegatableList onTextParseError = new DelegatableList();    // 0x1D0

        // RVA: 0x1914748
        protected static TextAlign GetArabicAlign(TextAlign align)
        {
            if (align == TextAlign.Left) return TextAlign.Right;
            return align == TextAlign.Right ? TextAlign.Left : align;
        }

        // RVA: 0x19168EC
        public void AddOverflowEvent(EventDelegate<TextViewOverflow>.Callback callback)
        {
            onOverflowTextLines.Add(new TextOverflowDelegate(callback));
        }

        // RVA: 0x19169D4
        public void AddTextParseErrorEvent(EventDelegate<string>.Callback callback)
        {
            onTextParseError.Add(new TextParseErrorDelegate(callback));
        }

        // RVA: 0x1916B20
        public static void SetDefaultFont(Font font)
        {
            defaultFont = font;
        }

        // RVA: 0x1916B8C
        public override Texture mainTexture
        {
            get
            {
                if (font != null && font.material != null && font.material.mainTexture != null)
                    return font.material.mainTexture;
                return m_Material != null ? m_Material.mainTexture : s_WhiteTexture;
            }
        }

        // RVA: 0x19168E4
        public DelegatableList OnOverflowTextLines => onOverflowTextLines;

        // RVA: 0x19169CC
        public DelegatableList OnTextParseError => onTextParseError;

        // RVA: 0x1916D54
        protected override void OnEnable()
        {
            base.OnEnable();
            if (font == null && defaultFont != null) font = defaultFont;
            TextViewObserver.Register(this);
            if (TextViewObserver.Instance.AlreadyBatched) ForceUpdate();
        }

        // RVA: 0x1916FF8
        protected override void OnDisable()
        {
            base.OnDisable();
            if (inlineImageLayout != null && inlineImageLayout.CancelRequests())
                RequireProcess(WorkflowProcess.InlineImagePlacement, false);
        }

        // RVA: 0x1917110
        protected override void OnDestroy()
        {
            base.OnDestroy();
            TextViewObserver.Unregister(this);
        }

        // RVA: 0x191725C
        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();
            isNecessaryCheckSqueezeAndShrink = true;
            if (CanvasUpdateRegistry.IsRebuildingLayout())
            {
                hasDimensionChangedLayoutRebuilt = true;
                if (!dimensionChangedAfterFirstUpdate.HasValue)
                {
                    isSkipRecalculate = true;
                    model.RequireProcess(WorkflowProcess.GlyphPlacement, true);
                    CalculateLayout(false);
                    if (!dimensionChangedAfterFirstUpdate.HasValue) return;
                }
                dimensionChangedAfterFirstUpdate = true;
                InlineImageLayout.ClearReservedImages();
                InlineImageLayout.ClearInlineImageGameObjects();
            }
            else if (TextViewObserver.Instance.AlreadyBatched)
            {
                InlineImageLayout.ClearReservedImages();
                InlineImageLayout.ClearInlineImageGameObjects();
                hasDimensionChangedAfterBatched = true;
            }
        }

        // RVA: 0x19173DC
        protected override void UpdateMaterial()
        {
            base.UpdateMaterial();
            if (IsActive() && longTextExtension != null)
                longTextExtension.UpdateMaterial(materialForRendering, mainTexture);
        }

        // RVA: 0x19174D8
        protected virtual void OnCullStateChanged(bool cull)
        {
            if (longTextExtension != null) longTextExtension.UpdateCull(cull);
            if (!cull) SetVerticesDirty();
        }

        // RVA: 0x191759C
        public override void SetClipRect(Rect clipRect, bool validRect)
        {
            base.SetClipRect(clipRect, validRect);
            if (longTextExtension != null) longTextExtension.SetClipRect(clipRect, validRect);
        }

        // RVA: 0x19176A0
        public override void Cull(Rect clipRect, bool validRect)
        {
            if (dimensionChangedAfterFirstUpdate == true)
                canvasRenderer.transform.position += Vector3.zero;
            base.Cull(clipRect, validRect);
        }

        // RVA: 0x1917828
        public void BeginUpdateProperties()
        {
            isPropertiesUpdating = true;
        }

        // RVA: 0x1917834
        public void EndUpdateProperties()
        {
            if (!isPropertiesUpdating) return;
            if (TextViewObserver.Instance.AlreadyBatched) ForceUpdate();
            isPropertiesUpdating = false;
        }

        // RVA: 0x1917C0C
        private void OnOverflowTextLine(int line, TextLine[] remain, bool isEllipsis)
        {
            if (onOverflowTextLines.Count < 1) return;
            onOverflowTextLines.Execute<TextViewOverflow>(
                new TextViewOverflow(line, visibleMinIndex, visibleMaxIndex, remain, isEllipsis));
        }

        // RVA: 0x191A72C
        private void FillVertices(VertexHelper vertexHelper)
        {
            float y = -offsetY - visibleStartLineOffsetY;
            int limit = longTextExtension != null ? longTextExtension.DivideLength : int.MaxValue;
            if (longTextExtension != null)
            {
                longTextExtension.SetLength(horizontalLayout.DisplayableElementEndIndex);
                longTextExtension.BeginFill();
            }
            float mirrorOffset = 0f;
            if (enableMirror)
            {
                float halfOffset = rectTransform.rect.width * (0.5f - rectTransform.pivot.x);
                mirrorOffset = halfOffset + halfOffset;
            }
            int count = 0;
            foreach (IHorizontalLayoutedElement element in horizontalLayout)
            {
                var glyph = element as HorizontalLayoutedGlyph;
                if (glyph == null || glyph.GlyphPlacement.Glyph.IsWhiteSpaceOrControl) continue;
                if (enableMirror)
                    glyph.GetMirrorVertices(ref verticesToFill, y, color, mirrorOffset);
                else
                    glyph.GetVertices(ref verticesToFill, y, color);
                if (count < limit) vertexHelper.AddUIVertexQuad(verticesToFill);
                else longTextExtension.AddUIVertexQuad(verticesToFill);
                count++;
            }
            if (longTextExtension != null) longTextExtension.EndFill();
            if (horizontalLayout.OverflowLine.HasValue && horizontalLayout.OverflowRemainText != null)
            {
                bool ellipsis = overflowExtensionComponent != null && overflowExtensionComponent.IsEllipsisFlow;
                OnOverflowTextLine(horizontalLayout.OverflowLine.Value, horizontalLayout.OverflowRemainText, ellipsis);
            }
        }

        // RVA: 0x191AD34
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (font == null) return;
            if (model.CanExecuteProcess(WorkflowProcess.FontTextureUVUpdate))
            {
                UpdateGlyph();
                model.ProcessExecuted(WorkflowProcess.FontTextureUVUpdate);
            }
            if (dimensionChangedAfterFirstUpdate == true || hasDimensionChangedAfterBatched) return;
            if (model.CanExecuteProcess(WorkflowProcess.Rendering))
            {
                FillVertices(vh);
                model.ProcessExecuted(WorkflowProcess.Rendering);
            }
            dimensionChangedAfterFirstUpdate = null;
        }

        // RVA: 0x191BEC0
        public void UpdateText()
        {
            if (IsActive()) StartCoroutine(ChangeText());
        }

        // RVA: 0x191BF0C, MoveNext: 0x191C238
        private System.Collections.IEnumerator ChangeText()
        {
            yield return new WaitForEndOfFrame();
            Text = text + " ";
        }

        public Font Font
        {
            // RVA: 0x1913FDC
            get { return font; }
            // RVA: 0x1913FE4
            set
            {
                if (font != value)                                 // 0x1914050
                {
                    TextViewObserver.Unregister(this);             // 0x191407C
                    font = value;                                  // 0x1914084
                    TextViewObserver.Register(this);               // 0x1914088
                    RequireSqueezeAndShrink();                     // 0x191409C（vtable slot 68）
                    SetMaterialDirty();                            // 0x19140B0（vtable slot 29）
                    RequireProcessByUpdateProperty(new[] { WorkflowProcess.LogicalLinesCreate });   // 0x19140D8–0x19140FC
                }
            }
        }

        // RVA: 0x1913EEC / 0x1913EF4
        public MonoBehaviour InlineImageProvider
        {
            get { return inlineImageProvider; }
            set
            {
                if (inlineImageProvider != value)            // 0x1913F60 Unity Object.op_Inequality
                {
                    inlineImageProvider = value;             // 0x1913F68 (0x130)
                    inlineImageLayout = null;                // 0x1913F6C (0x198)
                    RequireProcessByUpdateProperty(new[] { WorkflowProcess.InlineImagePlacement }); // 0x1913F70–0x1913FB8
                }
            }
        }

        // RVA: 0x1915360
        private InlineImageLayout InlineImageLayout
        {
            get
            {
                if (inlineImageLayout == null)              // 0x1915398
                {
                    IInlineImageProvider imageProvider = inlineImageProvider as IInlineImageProvider; // 0x19153A4
                    if (imageProvider == null)
                    {
                        imageProvider = new DefaultInlineImageProvider();   // 0x19153D4
                    }

                    inlineImageLayout = new InlineImageLayout(gameObject, imageProvider);   // 0x191540C
                }

                return inlineImageLayout;
            }
        }

        public string Text
        {
            // RVA: 0x19148E0
            get { return text; }
            // RVA: 0x19148E8
            set
            {
                if (text != value)
                {
                    text = value;
                    isNeedRefreshTextSource = true;
                    RequireSqueezeAndShrink();
                    RequireProcessByUpdateProperty(new[] { WorkflowProcess.TextParse });
                }
            }
        }

        private bool IsNeedRefreshTextSource
        {
            // RVA: 0x1913DA4
            get { return textSource == null || markupParser == null || isNeedRefreshTextSource; }
        }

        public ExtensibilityProvider ExtensibilityProvider
        {
            // RVA: 0x1913DE0
            get { return extensibilityProvider; }
            // RVA: 0x1913DE8
            set
            {
                if (extensibilityProvider == value) return;
                extensibilityProvider = value;
                isNeedRefreshTextSource = true;
                RequireSqueezeAndShrink();
                RequireProcessByUpdateProperty(new[] { WorkflowProcess.TextParse });
            }
        }

        public TextAlign Alignment
        {
            // RVA: 0x191453C
            get { return alignment; }
            // RVA: 0x1914544
            set
            {
                if (alignment == value) return;
                viewAlignment = languageType == TextLanguageType.Arabic &&
                    !model.IsNecessaryProcess(WorkflowProcess.LogicalLinesCreate) && GetHasArabic()
                    ? GetArabicAlign(value) : value;
                alignment = value;
                RequireProcessByUpdateProperty(new[] { WorkflowProcess.TextLinesPositionXCalculate });
            }
        }

        public TextVerticalAlign VerticalAlignment
        {
            // RVA: 0x1914760
            get { return verticalAlignment; }
            // RVA: 0x1914768
            set
            {
                if (verticalAlignment == value) return;
                verticalAlignment = value;
                RequireProcessByUpdateProperty(new[] { WorkflowProcess.CurrentOffsetYCalculate });
            }
        }

        public TextJustify Justify
        {
            // RVA: 0x1914820
            get { return justify; }
            // RVA: 0x1914828
            set
            {
                if (justify == value) return;
                justify = value;
                RequireProcessByUpdateProperty(new[] { WorkflowProcess.TextLinesPositionXCalculate });
            }
        }

        public float LineHeight
        {
            // RVA: 0x1914D18
            get { return lineHeight; }
            // RVA: 0x1914D20
            set
            {
                if (lineHeight == value) return;
                lineHeight = value;
                RequireProcessByUpdateProperty(new[] { EllipsisEnabled ? WorkflowProcess.GlyphPlacement : WorkflowProcess.LinesOffsetYCalculate });
            }
        }

        public HorizontalWrapMode HorizontalOverflow
        {
            // RVA: 0x1914F0C
            get { return horizontalOverflow; }
            // RVA: 0x1914F14
            set
            {
                if (horizontalOverflow == value) return;
                horizontalOverflow = value;
                RequireProcessByUpdateProperty(new[] { WorkflowProcess.GlyphPlacement });
            }
        }

        public VerticalWrapMode VerticalOverflow
        {
            // RVA: 0x1914FCC
            get { return verticalOverflow; }
            // RVA: 0x1914FD4
            set
            {
                if (verticalOverflow == value) return;
                verticalOverflow = value;
                RequireProcessByUpdateProperty(new[] { EllipsisEnabled ? WorkflowProcess.GlyphPlacement : WorkflowProcess.DisplayableElementIndexCalculate });
            }
        }

        public bool UseBurasage
        {
            // RVA: 0x1915294
            get { return useBurasage; }
            // RVA: 0x191529C
            set
            {
                if (useBurasage == value) return;
                useBurasage = value;
                RequireProcessByUpdateProperty(new[] { WorkflowProcess.GlyphPlacement });
            }
        }

        public bool IsBold
        {
            // RVA: 0x1915464
            get { return isBold; }
            // RVA: 0x191546C
            set
            {
                if (isBold == value) return;
                isBold = value;
                isNeedRefreshTextSource = true;
                RequireProcessByUpdateProperty(new[] { WorkflowProcess.TextParse });
            }
        }

        public bool IsItalic
        {
            // RVA: 0x1915538
            get { return isItalic; }
            // RVA: 0x1915540
            set
            {
                if (isItalic == value) return;
                isItalic = value;
                isNeedRefreshTextSource = true;
                RequireProcessByUpdateProperty(new[] { WorkflowProcess.TextParse });
            }
        }

        public bool EllipsisEnabled
        {
            // RVA: 0x191562C
            get { return overflowExtensionComponent != null && overflowExtensionComponent.EllipsisEnabled; }
            // RVA: 0x19156C4
            set
            {
                if (overflowExtensionComponent == null || overflowExtensionComponent.EllipsisEnabled == value) return;
                overflowExtensionComponent.EllipsisEnabled = value;
                RequireProcess(WorkflowProcess.LogicalLinesCreate, true);
            }
        }

        public bool SqueezeEnabled
        {
            // RVA: 0x1915798
            get { return overflowExtensionComponent != null && overflowExtensionComponent.SqueezeEnabled; }
            // RVA: 0x1915830
            set
            {
                if (overflowExtensionComponent == null || overflowExtensionComponent.SqueezeEnabled == value) return;
                overflowExtensionComponent.SqueezeEnabled = value;
                RequireProcess(WorkflowProcess.LogicalLinesCreate, true);
                overflowExtensionComponent.RequireCalculate();
            }
        }

        public bool ShrinkEnabled
        {
            // RVA: 0x1915918
            get { return overflowExtensionComponent != null && overflowExtensionComponent.ShrinkEnabled; }
            // RVA: 0x19159B0
            set
            {
                if (overflowExtensionComponent == null || overflowExtensionComponent.ShrinkEnabled == value) return;
                overflowExtensionComponent.ShrinkEnabled = value;
                RequireProcess(WorkflowProcess.LogicalLinesCreate, true);
                overflowExtensionComponent.RequireCalculate();
            }
        }

        public TextLanguageType LanguageType
        {
            // RVA: 0x1915A98
            get { return languageType; }
            // RVA: 0x1915AA0
            set
            {
                if (languageType == value) return;
                languageType = value;
                isNeedRefreshTextSource = true;
                RequireProcessByUpdateProperty(new[] { WorkflowProcess.TextParse });
            }
        }

        public int MaxIndex
        {
            // RVA: 0x1915B60
            get { EarlyUpdateIfNeeded(); return maxIndex; }
        }

        public int VisibleMinIndex
        {
            // RVA: 0x1915C34
            get { EarlyUpdateIfNeeded(); return visibleMinIndex; }
        }

        public int VisibleMaxIndex
        {
            // RVA: 0x1915C58
            get { EarlyUpdateIfNeeded(); return visibleMaxIndex; }
        }

        public int VisibleLength
        {
            // RVA: 0x1914E4C
            get { return visibleLength; }
            // RVA: 0x1914E54
            set
            {
                if (visibleLength == value) return;
                visibleLength = value;
                RequireProcessByUpdateProperty(new[] { WorkflowProcess.DisplayableElementIndexCalculate });
            }
        }

        public int FontSize
        {
            // RVA: 0x1914344
            get { return overflowExtensionComponent == null || !overflowExtensionComponent.ShrinkEnabled || overflowExtensionComponent.IsNeedShrink() ? fontSize : overflowExtensionComponent.ShrinkedSize; }
            // RVA: 0x1914470
            set
            {
                if (fontSize == value) return;
                fontSize = value;
                RequireSqueezeAndShrink();
                RequireProcessByUpdateProperty(new[] { WorkflowProcess.LogicalLinesCreate });
            }
        }

        public float LineGap
        {
            // RVA: 0x1915428
            get { return FontSize * 0.5f * (lineHeight - 1f); }
        }

        public bool IsLineHeightFixed
        {
            // RVA: 0x1914C4C
            get { return isLineHeightFixed; }
            // RVA: 0x1914C54
            set
            {
                if (isLineHeightFixed == value) return;
                isLineHeightFixed = value;
                RequireProcessByUpdateProperty(new[] { WorkflowProcess.LinesOffsetYCalculate });
            }
        }

        public int VisibleLineStart
        {
            // RVA: 0x1915C7C
            get { return visibleLineStart; }
            // RVA: 0x1915C84
            set
            {
                int newValue = Math.Max(value, 0);
                if (newValue == visibleLineStart)
                {
                    return;
                }

                visibleLineStart = newValue;

                if (overflowExtensionComponent != null &&
                    overflowExtensionComponent.EllipsisEnabled)
                {
                    RequireProcessByUpdateProperty(new[]
                    {
                        WorkflowProcess.GlyphPlacement
                    });
                }
                else
                {
                    RequireProcessByUpdateProperty(new[]
                    {
                        WorkflowProcess.DisplayableElementIndexCalculate,
                        WorkflowProcess.CurrentOffsetYCalculate
                    });
                }
            }
        }

        public bool TreatNewLineAsLineBreak
        {
            // RVA: 0x1915100
            get { return treatNewLineAsLineBreak; }
            // RVA: 0x1915108
            set
            {
                if (treatNewLineAsLineBreak != value)
                {
                    treatNewLineAsLineBreak = value;
                    isNeedRefreshTextSource = true;
                    RequireProcessByUpdateProperty(new[] { WorkflowProcess.TextParse });
                }
            }
        }

        public float GlyphScaleX
        {
            // RVA: 0x1913C34
            get
            {
                if (overflowExtensionComponent == null)
                {
                    return 1f;
                }

                if (!overflowExtensionComponent.SqueezeEnabled)
                {
                    return 1f;
                }

                if (overflowExtensionComponent.IsNeedSqueeze())
                {
                    return 1f;
                }

                return overflowExtensionComponent.SqueezedSize;
            }
        }

        public float CharacterSpacing
        {
            // RVA: 0x19149C4
            get { return characterSpacing; }
            // RVA: 0x19149CC
            set
            {
                if (characterSpacing == value) return;
                characterSpacing = value;
                RequireSqueezeAndShrink();
                RequireProcessByUpdateProperty(new[] { WorkflowProcess.LogicalLinesCreate });
            }
        }

        public SpacingUnit SpacingUnit
        {
            // RVA: 0x1914A98
            get { return spacingUnit; }
            // RVA: 0x1914AA0
            set
            {
                if (spacingUnit == value) return;
                spacingUnit = value;
                RequireSqueezeAndShrink();
                RequireProcessByUpdateProperty(new[] { WorkflowProcess.LogicalLinesCreate });
            }
        }

        public bool TrimLineTailSpacing
        {
            // RVA: 0x1914B6C
            get { return trimLineTailSpacing; }
            // RVA: 0x1914B74
            set
            {
                if (trimLineTailSpacing == value) return;
                trimLineTailSpacing = value;
                RequireSqueezeAndShrink();
                RequireProcessByUpdateProperty(new[] { WorkflowProcess.Shrink });
            }
        }

        public TextLineBreakRule LineBreakRule
        {
            // RVA: 0x19151D4
            get { return lineBreakRule; }
            // RVA: 0x19151DC
            set
            {
                if (lineBreakRule == value) return;
                lineBreakRule = value;
                RequireProcessByUpdateProperty(new[] { WorkflowProcess.GlyphPlacement });
            }
        }

        public FontStyle DefaultFontStyle
        {
            // RVA: 0x191560C
            get
            {
                if (isItalic)
                {
                    return isBold ? FontStyle.BoldAndItalic : FontStyle.Italic;
                }

                return isBold ? FontStyle.Bold : FontStyle.Normal;
            }
        }

        // RVA: 0x191AE94
        public float GetPreferredWidth(PreferredWidthType type = PreferredWidthType.FirstLine)
        {
            if (Font == null)
            {
                return 0f;
            }

            ForceUpdate();                                   // 0x191AF20

            if (measurer == null)
            {
                measurer = new PreferredSizeMeasurer(this); // 0x191AF48
            }

            measurer.CalculatePreferredWidth(assembledLogicalLines, type);   // 0x191AF64
            return measurer.PreferredWidth;                  // 0x191AF80
        }

        // RVA: 0x1918FC0
        public float GetPreferredHeight(PreferredHeightType type = PreferredHeightType.AllLine)
        {
            if (Font == null)
            {
                return 0f;
            }

            ForceUpdate();

            if (measurer == null)
            {
                measurer = new PreferredSizeMeasurer(this);
            }

            measurer.CalculatePreferredHeight(allTextLines, type);
            return measurer.PreferredHeight;
        }

        // RVA: 0x191B060
        public float GetPreferredHeight(bool isHeightDependingOnVisibleLength)
        {
            if (Font == null)
            {
                return 0f;
            }

            ForceUpdate();

            if (measurer == null)
            {
                measurer = new PreferredSizeMeasurer(this);
            }

            measurer.CalculatePreferredHeight(
                allTextLines,
                isHeightDependingOnVisibleLength
                    ? PreferredHeightType.Visibled
                    : PreferredHeightType.AllLine);

            return measurer.PreferredHeight;
        }

        // RVA: 0x19177E4 (vtable slot 66)
        public virtual void RequireProcess(WorkflowProcess process, bool requireLowerProcesses = true)
        {
            if (model != null)
            {
                model.RequireProcess(process, requireLowerProcesses);   // 0x1917804
            }

            SetVerticesDirty();   // 0x1917820 经 vtable 0x2F0（Graphic.SetVerticesDirty）
        }

        // RVA: 0x19178BC
        protected virtual void RequireProcessByUpdateProperty(params WorkflowProcess[] processes)
        {
            for (int i = 0; i < processes.Length; i++)
            {
                model.RequireProcess(processes[i], true);
            }

            SetVerticesDirty();

            if (TextViewObserver.Instance != null &&
                TextViewObserver.Instance.AlreadyBatched &&
                !isPropertiesUpdating)
            {
                ForceUpdate();
            }
        }

        // RVA: 0x1917EE8
        private void CreateTextSource()
        {
            if (!IsNeedRefreshTextSource)
            {
                return;
            }

            if (markupParser == null)
            {
                markupParser = CreateMarkupParser();

                if (markupParser == null)
                {
                    throw new NullReferenceException();
                }
            }

            markupParser.TreatNewLineAsLineBreak = treatNewLineAsLineBreak;
            textSource = markupParser.ParseTextSource(text, languageType);
            VisibleLineStart = 0;
            isNeedRefreshTextSource = false;

            if (textSource.HasError)
            {
                TextParseError();
            }
        }

        // RVA: 0x1915EB0
        public void ParseText()
        {
            OnInitializeIfNeeded();

            if (model.CanExecuteProcess(WorkflowProcess.TextParse))
            {
                CreateTextSource();
                model.ProcessExecuted(WorkflowProcess.TextParse);
            }
        }

        // RVA: 0x1917FA0
        private void CreateLogicalLines()
        {
            if (textSource == null || string.IsNullOrEmpty(text))
            {
                if (logicalLines != null)
                {
                    logicalLines.Clear();
                }

                return;
            }

            TextSourceCompilerProperty compilerProperty = new TextSourceCompilerProperty(this);

            TextSourceCompiler compiler;
            if (extensibilityProvider == null)
            {
                compiler = new TextSourceCompiler(compilerProperty);
            }
            else
            {
                compiler = extensibilityProvider.CreateTextSourceCompiler(compilerProperty);
            }

            logicalLines = compiler.Compile(textSource);

            if (compilerProperty.ModifyAlign.HasValue)
            {
                alignment = compilerProperty.ModifyAlign.Value;
            }

            if (languageType == TextLanguageType.Arabic)
            {
                bool hasArabic = GetHasArabic();
                TextAlign viewAlign = alignment;

                if (hasArabic)
                {
                    if (viewAlign == TextAlign.Left)
                    {
                        viewAlign = TextAlign.Right;
                    }
                    else if (viewAlign == TextAlign.Right)
                    {
                        viewAlign = TextAlign.Left;
                    }
                }

                viewAlignment = viewAlign;
                enableMirror = hasArabic;
            }
            else
            {
                enableMirror = false;
                viewAlignment = alignment;
            }
        }

        // RVA: 0x191994C
        private void CreateAllTextLines(float width)
        {
            GlyphCatalog catalog = GlyphCatalog.GetCatalog(font);
            LineRenderingElementsAssembly.AssembleOption assembleOption =
                new LineRenderingElementsAssembly.AssembleOption(this);

            allTextLines.Clear();

            // 1) 补齐 assembledLogicalLines 与 logicalLines 的差值（0x1919A20–0x1919ABC）
            for (int i = assembledLogicalLines.Count; i < logicalLines.Count; i++)
            {
                LineRenderingElements elements = LineRenderingElementsAssembly.Assemble(
                    logicalLines[i], catalog, assembleOption);

                assembledLogicalLines.Add(elements);
            }

            // 2) 每行做自动断行后加入 allTextLines（0x1919AD8–0x1919BC4）
            foreach (LineRenderingElements elements in assembledLogicalLines)
            {
                List<TextLine> lines = AutoLineBreakRule.Apply(
                    elements,
                    width,
                    Jigbox.TextView.LineBreakRule.GetLineBreakRule(lineBreakRule),
                    useBurasage,
                    null);

                for (int i = 1; i < lines.Count; i++)
                {
                    lines[i].IsAutoLineBreak = true;   // TextLine 0x21
                }

                allTextLines.AddRange(lines);
            }

            // 3) 标记最后一行（0x1919BDC–0x1919C08）
            if (allTextLines.Count > 0)
            {
                allTextLines[allTextLines.Count - 1].IsLastLine = true;   // TextLine 0x20
            }

            // 4) 计算 maxIndex（0x1919C10–0x1919C84）
            maxIndex = 0;
            for (int i = allTextLines.Count - 1; i >= 0; i--)
            {
                int value = allTextLines[i].MaxIndex();
                if (value == -1)
                {
                    continue;
                }

                maxIndex = value;
                break;
            }

            visibleMinIndex = 0;
            visibleMaxIndex = maxIndex;
        }

        // RVA: 0x1918174
        private void CreateRequestGlyphSpecs()
        {
            allGlyphSpecs.Clear();

            foreach (List<SplitDenyGlyphSpecs> logicalLine in logicalLines)
            {
                foreach (SplitDenyGlyphSpecs splitDenyGlyphSpecs in logicalLine)
                {
                    foreach (IGlyphSpecGroup glyphSpecGroup in splitDenyGlyphSpecs.Groups)
                    {
                        foreach (MainGlyphPlacementSpec main in glyphSpecGroup.Mains)
                        {
                            if (main.GlyphSpec is FontGlyphSpec fontGlyphSpec)
                            {
                                allGlyphSpecs.Add(fontGlyphSpec);
                            }
                            else if (main.GlyphSpec is ImageGlyphSpec imageGlyphSpec)
                            {
                                allGlyphSpecs.Add(imageGlyphSpec.SizeBaseGlyphSpec);
                            }
                        }

                        if (glyphSpecGroup.RubiesCount >= 1)
                        {
                            allGlyphSpecs.AddRange(glyphSpecGroup.Rubies);
                        }
                    }
                }
            }

            if (overflowExtensionComponent != null && overflowExtensionComponent.EllipsisEnabled)
            {
                FontStyle fontStyle = isBold
                    ? (isItalic ? FontStyle.BoldAndItalic : FontStyle.Bold)
                    : (isItalic ? FontStyle.Italic : FontStyle.Normal);

                allGlyphSpecs.Add(overflowExtensionComponent.CreateFontGlyphSpec(
                    font,
                    FontSize,
                    fontStyle,
                    color,
                    GlyphScaleX));
            }
        }

        // RVA: 0x191B15C
        public bool CreateGlyphs()
        {
            assembledLogicalLines.Clear();
            return GlyphCatalog.GetCatalog(font).CreateGlyphs(allGlyphSpecs);
        }

        // RVA: 0x191AF88 (vtable slot 71)
        protected virtual void CachePreferredSize()
        {
            if (layoutElement == null)          // 0x191AFE8
            {
                return;
            }

            if (measurer == null)               // 0x191AFF8
            {
                return;
            }

            if (measurer.HasCache)              // 0x191B004
            {
                return;
            }

            measurer.CalculatePreferredWidth(assembledLogicalLines, layoutElement.PreferredWidthType);   // 0x191B030
            measurer.CalculatePreferredHeight(allTextLines, layoutElement.PreferredHeightType);          // 0x191B058
        }

        // RVA: 0x191AE70
        private void UpdateGlyph()
        {
            horizontalLayout.UpdateGlyph(font);
        }

        // RVA: 0x1914670
        protected bool GetHasArabic()
        {
            TextRun[] textRuns = textSource.TextRuns;

            for (int i = 0; i < textRuns.Length; i++)
            {
                if (textRuns[i] is ArabicTextCharacters)
                {
                    return true;
                }
            }

            return false;
        }

        // RVA: 0x1917A6C
        protected virtual Jigbox.TextView.Markup.MarkupParser CreateMarkupParser()
        {
            if (extensibilityProvider != null)
            {
                return extensibilityProvider.CreateMarkupParser();
            }

            return new Jigbox.TextView.Markup.MarkupParser();
        }

        // RVA: 0x1917D48
        private void TextParseError()
        {
            if (onTextParseError.Count >= 1)
            {
                onTextParseError.Execute<string>(textSource.ErrorMessage);
            }
            else
            {
                Debug.LogError(textSource.ErrorMessage);
            }
        }

        // RVA: 0x1916AB4
        public static void SetInitializer(Action<TextView> onInitialize)
        {
            TextView.onInitialize = onInitialize;
        }

        public bool AlreadyCalculatedLayout
        {
            // RVA: 0x1913D74
            get { return !model.IsNecessaryProcess(WorkflowProcess.GlyphPlacement); }
        }

        // RVA: 0x1917E04
        private void OnInitializeIfNeeded()
        {
            if (model.CanExecuteProcess(WorkflowProcess.Initialize))
            {
                model.ProcessExecuted(WorkflowProcess.Initialize);

                if (onInitialize != null)
                {
                    onInitialize(this);
                }
            }
        }

        // RVA: 0x1917054
        protected override void Awake()
        {
            base.Awake();
            model.RequireProcess(WorkflowProcess.TextParse, true);
            onCullStateChanged.AddListener(OnCullStateChanged);
        }

        // RVA: 0x1917180
        public override void SetVerticesDirty()
        {
            base.SetVerticesDirty();
            WillUpdateVertices = true;
            if (layoutElement != null && !CanvasUpdateRegistry.IsRebuildingLayout())
                SetLayoutDirty();
            model.RequireProcess(WorkflowProcess.Rendering, true);
        }

        // RVA: 0x1917B24
        private TextLine[] SplitTextLines(int startLine, List<TextLine> textLines)
        {
            List<TextLine> splitted = new List<TextLine>();      // 0x1917B80

            for (int i = startLine; i < textLines.Count; i++)    // 0x1917B8C–0x1917BE0
            {
                splitted.Add(textLines[i]);                      // 0x1917BCC
            }

            return splitted.ToArray();                           // 0x1917C04
        }

        // RVA: 0x191B1F4
        private void CreateHorizontalLayoutedElements()
        {
            horizontalLayout.Clear();                                  // 0x191B250

            foreach (TextLine line in allTextLines)                    // 0x191B254
            {
                GlyphPlacement[] glyphs = line.PlacedGlyphs;            // 0x191B2B8
                if (glyphs == null || glyphs.Length < 1)
                {
                    continue;
                }

                for (int i = 0; i < glyphs.Length; i++)
                {
                    GlyphPlacement placement = glyphs[i];

                    if (placement.Glyph is InlineImageGlyph)            // 0x191B2E4–0x191B314
                    {
                        horizontalLayout.Add(new HorizontalLayoutedImage(placement));   // 0x1816E18
                    }
                    else
                    {
                        horizontalLayout.Add(new HorizontalLayoutedGlyph(placement));   // 0x1816690
                    }
                }
            }
        }

        // RVA: 0x191B590
        private void CalculateTextLinesPositionX()
        {
            HorizontalAlignmentCalculator.Apply(
                allTextLines,
                alignment,                                              // 0x191B5E0 (0x148)
                justify,                                                // 0x191B5E4 (0x150)
                rectTransform.rect.width);                              // 0x191B610

            float xMin = rectTransform.rect.xMin;                       // 0x191B650

            foreach (TextLine line in allTextLines)
            {
                line.LineX += xMin;                                     // 0x191B688–0x191B690
            }
        }

        // RVA: 0x19198B0
        private void RefreshInlineImageIfNeeded()
        {
            if (viewAlignment == TextAlign.Center)                  // 0x19198BC–0x19198C8
            {
                if (rectTransform.pivot.x == 0.5f)                  // 0x19198E0–0x19198EC
                {
                    InlineImageLayout.SetLayoutDirty();             // 0x1919920–0x1919938
                    return;
                }
            }

            if (verticalAlignment == TextVerticalAlign.Center)      // 0x19198F0–0x19198F8
            {
                if (rectTransform.pivot.y == 0.5f)                  // 0x1919910–0x191991C
                {
                    InlineImageLayout.SetLayoutDirty();             // 0x1919920–0x1919938
                }
            }
        }

        // RVA: 0x191A490
        private void PlacementInlineImage()
        {
            InlineImageLayout layout = InlineImageLayout;           // 0x191A4D8
            layout.ClearReservedImages();                           // 0x191A4E4

            foreach (IHorizontalLayoutedElement element in horizontalLayout)   // 0x191A4F4–0x191A51C
            {
                HorizontalLayoutedImage image = element as HorizontalLayoutedImage;
                if (image == null)
                {
                    continue;
                }

                InlineImageGlyph glyph = (InlineImageGlyph)image.GlyphPlacement.Glyph;   // 0x191A554–0x191A5AC（castclass）
                if (glyph.Source == null)                           // 0x191A590
                {
                    continue;
                }

                float x = image.OffsetX + image.GlyphPlacement.X;   // 0x191A5AC–0x191A5F4
                float y = image.OffsetY - image.GlyphPlacement.Y - offsetY - visibleStartLineOffsetY; // 0x191A5C8–0x191A5F8

                layout.Add(                                         // 0x191A608
                    x, y,
                    glyph.Width, glyph.Height,                      // 0x191A5E8
                    glyph.Source, glyph.Name);                      // 0x191A5E0
            }

            layout.Place();                                         // 0x191A6AC
        }

        // RVA: 0x191969C
        private void CheckRecalculateByRectTransform()
        {
            if (isSkipRecalculate)                                          // 0x19196E8
            {
                isSkipRecalculate = false;
                return;
            }

            Vector2 size = rectTransform.rect.size;                          // 0x191971C
            Vector2 pivot = rectTransform.pivot;                             // 0x191973C

            if (hasDimensionChangedLayoutRebuilt)                            // 0x191974C
            {
                hasDimensionChangedLayoutRebuilt = false;
                dimensionChangedAfterFirstUpdate = null;                     // 0x1919758 (strh wzr)
                lastSize = size;                                             // 0x1919760
                lastPivot = pivot;                                           // 0x1919768
                model.RequireProcess(WorkflowProcess.GlyphPlacement, true); // 0x1919780
                RefreshInlineImageIfNeeded();                                // 0x1919788
                SetVerticesDirty();                                          // 0x191979C (vtable 0x2F0)
                return;
            }

            if (lastSize != size)                                            // 0x19197E0 Vector2.op_Inequality
            {
                lastSize = size;                                             // 0x19197EC
                lastPivot = pivot;                                           // 0x19197F4
                model.RequireProcess(WorkflowProcess.GlyphPlacement, true); // 0x191980C
                RefreshInlineImageIfNeeded();                                // 0x1919814
                return;
            }

            if (lastPivot != pivot)                                          // 0x1919850
            {
                lastPivot = pivot;                                           // 0x191985C
                model.RequireProcess(WorkflowProcess.LinesOffsetYCalculate, true);       // 0x1919874 (6)
                model.RequireProcess(WorkflowProcess.TextLinesPositionXCalculate, true); // 0x191988C (5)
            }
        }

        // RVA: 0x1919D14
        private void CreateTextLinesIncludeEllipsis(float width)
        {
            int ellipsisLine = overflowExtensionComponent.EllipsisLine;      // 0x1919D7C (0x48)
            int firstVisible = -1;                                          // w22
            int skipped = 0;                                                // w23

            // 从省略号行向前找非自动换行的起点（0x1919D88–0x1919DD4）
            for (int i = ellipsisLine; i >= 0; i--)
            {
                TextLine line = allTextLines[i];
                if (!line.IsAutoLineBreak)                                  // 0x1919DB4 (0x21)
                {
                    if (firstVisible == -1)
                    {
                        firstVisible = i;                                   // 0x1919DC0
                    }
                    else
                    {
                        skipped++;                                          // 0x1919DC4
                    }
                }
            }

            int span = allTextLines.Count - firstVisible;                   // 0x1919DDC
            for (int k = 0; k < span; k++)
            {
                allTextLines.RemoveAt(allTextLines.Count - 1);              // 0x1919E08
            }

            int processed = 0;                                              // w24
            foreach (LineRenderingElements logicalLine in assembledLogicalLines)   // 0x1919E24 (0xE8)
            {
                if (processed < skipped)                                    // 0x1919E7C
                {
                    processed++;
                    continue;
                }

                Jigbox.TextView.LineBreakRule rule = Jigbox.TextView.LineBreakRule.GetLineBreakRule(lineBreakRule);   // 0x1919EB4 (0x180)

                TextViewOverflowExtension.AutoLineEllipsisParameter? ellipsis = new TextViewOverflowExtension.AutoLineEllipsisParameter(
                    overflowExtensionComponent, allTextLines.Count);         // 0x1919EF4/0x1919F10

                List<TextLine> lines = AutoLineBreakRule.Apply(
                    logicalLine, width, rule, useBurasage, ellipsis);        // 0x1919F3C

                for (int i = 1; i < lines.Count; i++)                        // 0x1919F50
                {
                    lines[i].IsAutoLineBreak = true;                         // 0x1919F78 (0x21)
                }

                allTextLines.AddRange(lines);                                // 0x1919FA8
            }

            // 重算 maxIndex → visibleMaxIndex（0x1919FB0–0x191A080）
            maxIndex = 0;
            for (int i = allTextLines.Count - 1; i >= 0; i--)
            {
                int value = allTextLines[i].MaxIndex();                      // 0x191A04C
                if (value == -1)
                {
                    continue;                                               // 0x191A058
                }

                maxIndex = value;
                break;
            }

            AddEllipsisGlyphPlacement();
            visibleMinIndex = 0;
            visibleMaxIndex = maxIndex;                                      // 0x191A074/0x191A080
        }

        // RVA: 0x191A178
        protected virtual void AddEllipsisGlyphPlacement()
        {
            int index = overflowExtensionComponent.EllipsisLine;
            TextLine line = allTextLines[index];
            GlyphPlacement[] placements = line.PlacedGlyphs;
            float x = 0f;
            int next = 0;
            if (placements.Length > 0)
            {
                var last = placements[placements.Length - 1];
                foreach (var placement in placements)
                {
                    float edge = placement.X + placement.Glyph.Width;
                    if (edge > x) x = edge;
                }
                if (spacingUnit == SpacingUnit.BeforeCharacterWidth)
                    x += (int)(characterSpacing * last.Glyph.Width);
                else if (spacingUnit == SpacingUnit.FontSize)
                    x += (int)(characterSpacing * FontSize) * GlyphScaleX;
                next = last.Index + 1;
            }
            else
            {
                for (int i = index; i >= 0; i--)
                {
                    int max = allTextLines[i].MaxIndex();
                    if (max == -1) continue;
                    next = max + 1;
                    break;
                }
            }
            line.AddGlyphPlacement(new GlyphPlacement(overflowExtensionComponent.GetEllipsisGlyph(),
                x, 0f, next, true, null));
        }

        // RVA: 0x191B718
        private void PickUpDisplayableHorizontalLayoutedElements()
        {
            int startLine = Math.Max(visibleLineStart, 0);                        // 0x191B770–0x191B798
            if (startLine >= allTextLines.Count)                                  // 0x191B7AC
            {
                return;
            }

            int elementStart = 0;
            if (visibleLength >= 1)                                               // 0x191B7B4
            {
                for (int i = 0; i < startLine; i++)                               // 0x191B7C4–0x191B808
                {
                    elementStart += allTextLines[i].PlacedGlyphs.Length;
                }
            }

            visibleMinIndex = allTextLines[startLine].MinIndex();                 // 0x191B838
            visibleStartLineOffsetY = 0f;                                         // 0x191B844

            if (visibleLength >= 1)                                               // 0x191B83C
            {
                visibleStartLineOffsetY = rectTransform.rect.yMax                 // 0x191B8A0–0x191B8CC
                    - allTextLines[startLine].CalculateHeightUpperBaseLine(FontSize, isLineHeightFixed, -1);
            }

            horizontalLayout.DisplayableElementStartIndex = elementStart;          // 0x191B8EC
            horizontalLayout.ClearOverflowText();                                 // 0x191B8FC
            visibleMaxIndex = 0;                                                  // 0x191B904

            int glyphCount = 0;
            bool stop = false;
            int lastLineIndex = startLine;      // w20（0x191BA1C）
            int lastLineGlyphs = 0;             // w25（0x191BA14）

            for (int lineIndex = startLine; lineIndex < allTextLines.Count; lineIndex++)   // 0x191B924
            {
                TextLine line = allTextLines[lineIndex];

                bool overflown = verticalOverflow == VerticalWrapMode.Truncate    // 0x191B950
                    && rectTransform.rect.yMin > line.LineY - visibleStartLineOffsetY;  // 0x191B990

                bool ellipsisLine = overflowExtensionComponent != null             // 0x191B9C0
                    && overflowExtensionComponent.EllipsisLine == lineIndex - 1;   // 0x191B9DC

                if (overflown || ellipsisLine)                                    // → 0x191BA4C
                {
                    if (overflowExtensionComponent != null
                        && overflowExtensionComponent.EllipsisEnabled                 // 0x191BA80 (0x18)
                        && lineIndex - 1 >= 0                                         // 0x191BA88
                        && overflowExtensionComponent.EllipsisLine < 0)                // 0x191BA94
                    {
                        overflowExtensionComponent.SetEllipsisParameter(
                            lineIndex - 1, characterSpacing, spacingUnit);            // 0x191BAA8

                        model.RequireProcess(WorkflowProcess.EllipsisCalculate, true); // 0x191BAC4
                        return;                                                       // 0x191BAC8
                    }

                    horizontalLayout.SetOverflowText(                              // 0x191BAF0
                        lineIndex, SplitTextLines(lineIndex, allTextLines));       // 0x191BAD8
                }

                int maxIndex = line.MaxIndex();                                   // 0x191B9F0
                if (maxIndex != -1)
                {
                    visibleMaxIndex = maxIndex;                                   // 0x191B9FC
                }

                if (!stop)                                                        // 0x191BA00
                {
                    lastLineIndex = lineIndex;                                    // 0x191BA1C
                    lastLineGlyphs = line.PlacedGlyphs.Length;                    // 0x191BA14
                    glyphCount += lastLineGlyphs;                                 // 0x191BA20
                    stop = visibleLength >= 0 && maxIndex >= visibleLength;        // 0x191BA34
                }

                if (overflown || ellipsisLine)
                {
                    break;
                }

                if (lineIndex == allTextLines.Count - 1)
                {
                    // 循环自然结束后由下方统一收尾
                }
            }

            int elementEnd = elementStart + glyphCount;                           // 0x191BAF8

            if (visibleLength != -1)                                              // 0x191BAFC
            {
                elementEnd = elementEnd - lastLineGlyphs                         // 0x191BB3C
                    + allTextLines[lastLineIndex].GetPlacedGlyphCountAtVisibleIndex(visibleLength); // 0x191BB38
            }

            horizontalLayout.DisplayableElementEndIndex = elementEnd;              // 0x191BB54
        }

        // RVA: 0x191BB80
        private float CalculateCurrentOffsetY()
        {
            float height = Mathf.Max(rectTransform.rect.height, 0f);   // 0x191BBEC–0x191BC20
            float pivotY = rectTransform.pivot.y;                      // 0x191BC3C
            float yMin = horizontalLayout.yMin;                        // 0x191BC50
            float layoutHeight = horizontalLayout.Height;              // 0x191BC64

            float value = height * pivotY + yMin - layoutHeight - visibleStartLineOffsetY; // 0x191BC68–0x191BC80

            switch (verticalAlignment)
            {
                case TextVerticalAlign.Top:                                   // 0x191BD08
                    return 0f;
                case TextVerticalAlign.Center:                                // 0x191BD10
                    return value * 0.5f;
                case TextVerticalAlign.Bottom:                                // 0x191BD18
                    return value;
                default:
                    Debug.LogWarning("unknown vertical alignment: " + (int)verticalAlignment); // 0x191BCD0–0x191BD04
                    return 0f;
            }
        }

        // RVA: 0x191B444
        private void CalculateLinesOffsetY()
        {
            float y = rectTransform.rect.yMax;                                  // 0x191B4B4
            float lineGap = (FontSize * 0.5f) * (lineHeight - 1f);              // 0x191B4CC–0x191B4E8

            for (int i = 0; i < allTextLines.Count; i++)
            {
                TextLine line = allTextLines[i];
                float upper = line.CalculateHeightUpperBaseLine(FontSize, isLineHeightFixed, -1);  // 0x191B534
                float under = line.CalculateHeightUnderBaseLine(font, upper, isLineHeightFixed, -1);      // 0x191B550

                line.LineY = y - upper;                                          // 0x191B554/0x191B558
                y = line.LineY - (lineGap + under);                              // 0x191B560/0x191B564
            }
        }

        // RVA: 0x19179C4
        protected virtual void RequireSqueezeAndShrink()
        {
            if (overflowExtensionComponent != null)          // 0x1917A28
            {
                if (overflowExtensionComponent.ShrinkEnabled    // 0x1917A38 (0x24)
                    || overflowExtensionComponent.SqueezeEnabled)   // 0x1917A40 (0x19)
                {
                    overflowExtensionComponent.RequireCalculate();  // 0x1917A58（vtable slot 11）
                }
            }
        }

        // RVA: 0x191BD34
        public void Repopulate()
        {
            if (!CanvasUpdateRegistry.IsRebuildingGraphics()      // 0x191BD8C
                && !CanvasUpdateRegistry.IsRebuildingLayout())    // 0x191BDB0
            {
                return;
            }

            if (canvasRenderer.cull)                              // 0x191BDCC
            {
                UpdateGlyph();                                    // 0x191BDE0
                return;
            }

            bool necessary = model.IsNecessaryProcess(WorkflowProcess.Rendering);   // 0x191BDF4
            model.RequireProcess(WorkflowProcess.FontTextureUVUpdate, true);        // 0x191BE14

            if (!necessary)                                       // 0x191BE18
            {
                UpdateGeometry();                                 // 0x191BE40（vtable slot 41）
            }
        }

        // RVA: 0x191BE48
        public void UpdateLayoutedGlyph()
        {
            if (canvasRenderer.cull)                              // 0x191BE68
            {
                if (AlreadyCalculatedLayout)                      // 0x191BE74
                {
                    UpdateGlyph();                                // 0x191BE88
                }

                return;
            }

            RequireProcess(WorkflowProcess.FontTextureUVUpdate, true);   // 0x191BEAC（vtable slot 66）
        }

        // RVA: 0x1916084
        public void CalculateLayout(bool isPlacedGlyph = false)
        {
            // 0x19160F0：需要计算省略号时走带省略号的排版分支
            if (model.CanExecuteProcess(WorkflowProcess.EllipsisCalculate))
            {
                float ellipsisWidth = horizontalOverflow == HorizontalWrapMode.Wrap
                    ? Mathf.Max(0f, rectTransform.rect.width)    // 0x1916198–0x19161F4
                    : float.MaxValue;                             // 0x1916100（常量 0x300DDE0 = float.MaxValue）

                CreateTextLinesIncludeEllipsis(ellipsisWidth);   // 0x19161FC
                CreateHorizontalLayoutedElements();              // 0x1916204

                if (measurer != null)                            // 0x1916208
                {
                    measurer.InvalidateCache();                  // 0x1916214
                }

                model.RequireProcess(WorkflowProcess.LinesOffsetYCalculate, true);         // 0x191622C (6)
                model.RequireProcess(WorkflowProcess.TextLinesPositionXCalculate, true);   // 0x1916244 (5)
                model.ProcessExecuted(WorkflowProcess.EllipsisCalculate);                  // 0x1916258 (8)
            }
            else
            {
                CheckRecalculateByRectTransform();               // 0x1916110

                if (model.CanExecuteProcess(WorkflowProcess.GlyphPlacement))   // 0x1916124 (9)
                {
                    if (overflowExtensionComponent != null)      // 0x191615C
                    {
                        overflowExtensionComponent.SetEllipsisParameter(-1, 0f, 0);   // 0x1916180（slot 8）
                    }

                    float width = horizontalOverflow == HorizontalWrapMode.Wrap
                        ? Mathf.Max(0f, rectTransform.rect.width)  // 0x1916260–0x19162BC
                        : float.MaxValue;                           // 0x1916190

                    CreateAllTextLines(width);                     // 0x19162C4
                    CreateHorizontalLayoutedElements();            // 0x19162CC

                    model.ProcessExecuted(WorkflowProcess.GlyphPlacement);   // 0x19162E0 (9)

                    if (measurer != null)                          // 0x19162E4
                    {
                        measurer.InvalidateCache();                // 0x19162F0
                    }

                    isPlacedGlyph = true;                          // 0x19162F4
                }
            }

            // 0x19162F8：行 Y 偏移
            if (model.CanExecuteProcess(WorkflowProcess.LinesOffsetYCalculate))   // 0x1916308 (6)
            {
                CalculateLinesOffsetY();                         // 0x1916314

                int elementIndex = 0;
                foreach (TextLine line in allTextLines)          // 0x1916318–0x1916434
                {
                    GlyphPlacement[] glyphs = line.PlacedGlyphs;
                    for (int i = 0; i < glyphs.Length; i++)
                    {
                        horizontalLayout.GetElementAtIndex(elementIndex)
                            .TextLineOffsetY = line.LineY;       // 0x1916400（接口 slot 6 setter，值取 [line+0x18]）
                        elementIndex++;
                    }
                }

                model.RequireProcess(WorkflowProcess.DisplayableElementIndexCalculate, true);   // 0x191644C (4)
                model.RequireProcess(WorkflowProcess.CurrentOffsetYCalculate, true);           // 0x1916464 (3)
                model.ProcessExecuted(WorkflowProcess.LinesOffsetYCalculate);                   // 0x1916478 (6)
            }

            // 0x191647C：行 X 对齐与 Justify 偏移
            if (model.CanExecuteProcess(WorkflowProcess.TextLinesPositionXCalculate))   // 0x191648C (5)
            {
                CalculateTextLinesPositionX();                   // 0x1916498

                int elementIndex = 0;
                foreach (TextLine line in allTextLines)          // 0x191649C–0x191663C
                {
                    GlyphPlacement[] glyphs = line.PlacedGlyphs;
                    for (int i = 0; i < glyphs.Length; i++)
                    {
                        GlyphPlacement placement = glyphs[i];
                        IHorizontalLayoutedElement element = horizontalLayout.GetElementAtIndex(elementIndex);

                        element.TextLineOffsetX = line.LineX;             // 0x1916594（接口 slot 4 setter，值取 [line+0x1C]）
                        element.JustifyShiftOffsetX = placement.JustifyShiftOffsetX;   // 0x1916604（接口 slot 8 setter，值取 [placement+0x30]）
                        elementIndex++;
                    }
                }

                model.RequireProcess(WorkflowProcess.DisplayableElementIndexCalculate, true);   // 0x1916654 (4)
                model.ProcessExecuted(WorkflowProcess.TextLinesPositionXCalculate);            // 0x1916668 (5)
            }

            // 0x191666C：可见元素索引
            if (model.CanExecuteProcess(WorkflowProcess.DisplayableElementIndexCalculate))   // 0x191667C (4)
            {
                model.ProcessExecuted(WorkflowProcess.EllipsisCalculate);   // 0x1916694 (8)
                PickUpDisplayableHorizontalLayoutedElements();                 // 0x191669C

                if (model.CanExecuteProcess(WorkflowProcess.EllipsisCalculate))   // 0x19166B0
                {
                    CalculateLayout(isPlacedGlyph);                                 // 0x19166C0：递归一次
                    return;
                }

                model.ProcessExecuted(WorkflowProcess.DisplayableElementIndexCalculate);   // 0x19166D8 (4)
            }

            // 0x19166DC：当前可见偏移
            if (model.CanExecuteProcess(WorkflowProcess.CurrentOffsetYCalculate))   // 0x19166EC (3)
            {
                offsetY = CalculateCurrentOffsetY();             // 0x19166F8
                model.ProcessExecuted(WorkflowProcess.CurrentOffsetYCalculate);   // 0x1916710 (3)
            }

            // 0x1916714：内联图片定位
            if (model.CanExecuteProcess(WorkflowProcess.InlineImagePlacement))   // 0x1916724 (2)
            {
                if (!CanvasUpdateRegistry.IsRebuildingGraphics())                   // 0x1916750
                {
                    PlacementInlineImage();                                          // 0x191675C
                    model.ProcessExecuted(WorkflowProcess.InlineImagePlacement);  // 0x1916770 (2)
                }
            }

            CachePreferredSize();                                // 0x1916784（slot 71 虚调用）

            // 0x1916788：顶点/字体纹理更新
            if (isPlacedGlyph)
            {
                model.ProcessExecuted(WorkflowProcess.FontTextureUVUpdate);   // 0x19167BC (1)
            }
            else if (model.CanExecuteProcess(WorkflowProcess.FontTextureUVUpdate))   // 0x191679C
            {
                UpdateGlyph();                                                   // 0x19167A8
                model.ProcessExecuted(WorkflowProcess.FontTextureUVUpdate);   // 0x19167BC
            }

            // 0x19167C0：批处理后的尺寸变化
            bool hasChangedAfterBatched = hasDimensionChangedAfterBatched;
            isPropertiesUpdating = false;                        // 0x19167C4

            if (hasChangedAfterBatched)
            {
                SetVerticesDirty();                              // 0x19167DC
                hasDimensionChangedAfterBatched = false;         // 0x19167E0
            }
        }

        // RVA: 0x1915F10
        public bool RequestFontAndCreateGlyph()
        {
            CheckSqueezeAndShrinkByRectTransform();                         // 0x1915F20

            if (model.CanExecuteProcess(WorkflowProcess.LogicalLinesCreate))   // 0x1915F34 (14)
            {
                CreateLogicalLines();                                       // 0x1915F40
                model.ProcessExecuted(WorkflowProcess.LogicalLinesCreate);
            }

            if (model.CanExecuteProcess(WorkflowProcess.RequestGlyphSpecsCreate))   // 0x1915F68 (13)
            {
                CreateRequestGlyphSpecs();                                  // 0x1915F74
                model.ProcessExecuted(WorkflowProcess.RequestGlyphSpecsCreate);
            }

            if (model.CanExecuteProcess(WorkflowProcess.CreateGlyph))    // 0x1915F9C (12)
            {
                if (!CreateGlyphs())                                        // 0x1915FA8
                {
                    return false;                                           // 0x191606C
                }

                model.ProcessExecuted(WorkflowProcess.CreateGlyph);

                if (AlreadyCalculatedLayout)                                // 0x1915FC8
                {
                    UpdateGlyph();                                          // 0x1915FD4
                }
            }

            if (model.CanExecuteProcess(WorkflowProcess.Squeeze))        // 0x1915FE8 (11)
            {
                bool squeezed = SqueezeIfNeeded();                          // 0x1915FF4

                if (squeezed)
                {
                    model.RequireProcess(WorkflowProcess.LogicalLinesCreate, true);   // 0x1916054
                    return true;                                            // 0x1916070 (w19 = 1)
                }

                model.ProcessExecuted(WorkflowProcess.Squeeze);          // 0x1916010
            }

            if (model.CanExecuteProcess(WorkflowProcess.Shrink))         // 0x1916024 (10)
            {
                bool shrinked = ShrinkIfNeeded();                           // 0x1916030

                if (shrinked)
                {
                    model.RequireProcess(WorkflowProcess.LogicalLinesCreate, true);   // 0x1916054
                    return true;
                }

                model.ProcessExecuted(WorkflowProcess.Shrink);           // 0x1916068
            }

            return false;                                                   // 0x191606C
        }

        // RVA: 0x1918C2C
        private bool SqueezeIfNeeded()
        {
            if (overflowExtensionComponent == null)                         // 0x1918C9C
            {
                return false;
            }

            if (!overflowExtensionComponent.SqueezeEnabled)                 // 0x1918CAC (0x19)
            {
                return false;
            }

            if (logicalLines == null || logicalLines.Count == 0)            // 0x1918CB4
            {
                overflowExtensionComponent.UnnecessarySqueeze(1f);          // 0x1918E24
                return false;
            }

            float glyphScaleX = GlyphScaleX;                                // 0x1918CC8

            TextViewOverflowExtension.ISqueezeParameter parameter;

            switch (overflowExtensionComponent.CriterionSize)               // 0x1918CE0 (slot 4)
            {
                case TextViewOverflowExtension.SqueezeAndShrinkCriterionSize.FirstLineWidth:
                    if (assembledLogicalLines.Count == 0)                   // 0x1918CFC
                    {
                        LineRenderingElementsAssembly.AssembleOption assembleOption =
                            new LineRenderingElementsAssembly.AssembleOption(this);   // 0x1918D1C
                        LineRenderingElements elements = LineRenderingElementsAssembly.Assemble(
                            logicalLines[0],
                            GlyphCatalog.GetCatalog(font),                  // 0x1918D70
                            assembleOption);                                // 0x1918DAC
                        assembledLogicalLines.Add(elements);                // 0x1918DC8
                    }

                    parameter = new TextViewOverflowExtension.SqueezeFirstLineWidthParameter(
                        glyphScaleX, assembledLogicalLines[0].Width);       // 0x1918DF4/0x1918E18
                    break;

                case TextViewOverflowExtension.SqueezeAndShrinkCriterionSize.AllLineHeight:
                    model.ProcessExecuted(WorkflowProcess.Squeeze);      // 0x1918E58 (11)
                    model.ProcessExecuted(WorkflowProcess.Shrink);       // 0x1918E6C (10)

                    parameter = new TextViewOverflowExtension.SqueezeAllLineHeightParameter(
                        glyphScaleX, GetPreferredHeight(PreferredHeightType.AllLine));   // 0x1918E74/0x1918E9C

                    model.RequireProcess(WorkflowProcess.Shrink, true);  // 0x1918EB4 (10)
                    break;

                default:
                    parameter = null;                                       // 0x1918EBC
                    break;
            }

            float squeezedSize = overflowExtensionComponent.CalculateSqueezedSize(parameter);   // 0x1918ED4 (slot 9)
            return !Mathf.Approximately(glyphScaleX, squeezedSize);        // 0x1918F0C
        }

        // RVA: 0x19190EC
        private bool ShrinkIfNeeded()
        {
            if (overflowExtensionComponent == null)                         // 0x191915C
            {
                return false;
            }

            if (!overflowExtensionComponent.ShrinkEnabled)                  // 0x191916C (0x24)
            {
                return false;
            }

            if (logicalLines == null || logicalLines.Count == 0)            // 0x1919174
            {
                overflowExtensionComponent.UnnecessaryShrink(fontSize);     // 0x19192E8
                return false;
            }

            int currentFontSize = FontSize;                                 // 0x1919188

            TextViewOverflowExtension.IShrinkParameter parameter;

            switch (overflowExtensionComponent.CriterionSize)               // 0x19191A4 (slot 4)
            {
                case TextViewOverflowExtension.SqueezeAndShrinkCriterionSize.FirstLineWidth:
                    if (assembledLogicalLines.Count == 0)                   // 0x19191BC
                    {
                        LineRenderingElementsAssembly.AssembleOption assembleOption =
                            new LineRenderingElementsAssembly.AssembleOption(this);   // 0x19191E0
                        LineRenderingElements elements = LineRenderingElementsAssembly.Assemble(
                            logicalLines[0],
                            GlyphCatalog.GetCatalog(font),                  // 0x1919234
                            assembleOption);                                // 0x1919270
                        assembledLogicalLines.Add(elements);                // 0x191928C
                    }

                    parameter = new TextViewOverflowExtension.ShrinkFirstLineWidthParameter(
                        currentFontSize, assembledLogicalLines[0].Width);   // 0x19192B8/0x19192E0
                    break;

                case TextViewOverflowExtension.SqueezeAndShrinkCriterionSize.AllLineHeight:
                    model.ProcessExecuted(WorkflowProcess.Shrink);       // 0x191931C (10)

                    float necessaryHeight = GetPreferredHeight(PreferredHeightType.AllLine);          // 0x1919328
                    float logicalLineHeight = GetPreferredHeight(PreferredHeightType.AllLogicalLine); // 0x1919338

                    parameter = new TextViewOverflowExtension.ShrinkAllLineHeightParameter(
                        currentFontSize, necessaryHeight, logicalLineHeight);   // 0x1919360
                    break;

                default:
                    parameter = null;                                       // 0x1919368
                    break;
            }

            int shrinkedFontSize = overflowExtensionComponent.CalculateShrinkedFontSize(parameter);   // 0x1919380 (slot 10)
            return shrinkedFontSize != currentFontSize;                     // 0x1919388
        }

        // RVA: 0x1919480
        private void CheckSqueezeAndShrinkByRectTransform()
        {
            if (!isNecessaryCheckSqueezeAndShrink)                          // 0x19194C4 (0x109)
            {
                return;
            }

            isNecessaryCheckSqueezeAndShrink = false;                       // 0x19194CC

            if (overflowExtensionComponent == null)                         // 0x1919500
            {
                return;
            }

            if (!overflowExtensionComponent.SqueezeEnabled
                && !overflowExtensionComponent.ShrinkEnabled)               // 0x1919510/0x191951C
            {
                return;
            }

            if (Mathf.Approximately(GlyphScaleX, 1f)                        // 0x1919558
                && fontSize == FontSize                                     // 0x191956C
                && overflowExtensionComponent.CriterionSize
                    == TextViewOverflowExtension.SqueezeAndShrinkCriterionSize.FirstLineWidth)   // 0x1919584
            {
                float textWidth = assembledLogicalLines.Count > 0
                    ? assembledLogicalLines[0].Width                         // 0x19195B0
                    : 0f;                                                    // 0x19195BC

                if (Mathf.Max(0f, rectTransform.rect.width) >= textWidth)   // 0x1919618
                {
                    return;
                }
            }

            overflowExtensionComponent.RequireCalculate();                  // 0x1919630 (slot 11)
            RequireProcessByUpdateProperty(new[] { WorkflowProcess.LogicalLinesCreate });   // 0x1919670 (slot 67)
        }

        // RVA: 0x1915DF4
        // 已还原：font 判空 → ParseText → CreateGlyph 循环 → CalculateLayout(false)。
        private void ForceUpdate()
        {
            if (font == null)
            {
                return;
            }

            ParseText();

            while (model.IsNecessaryProcess(WorkflowProcess.CreateGlyph))
            {
                // 原实现直接循环；当 allGlyphSpecs 为空时 CreateGlyphs 返回 false，
                // CreateGlyph 标志不会被清除而会死循环。这里在失败时退出。
                if (!RequestFontAndCreateGlyph())
                {
                    break;
                }
            }

            CalculateLayout(false);
        }

        // RVA: 0x1915B84
        private void EarlyUpdateIfNeeded()
        {
            if (Font == null)
            {
                maxIndex = 0;
                visibleMinIndex = 0;
                visibleMaxIndex = 0;
                return;
            }

            if (model.IsNecessaryProcess(WorkflowProcess.DisplayableElementIndexCalculate))
            {
                ForceUpdate();
            }
        }
    }
}
