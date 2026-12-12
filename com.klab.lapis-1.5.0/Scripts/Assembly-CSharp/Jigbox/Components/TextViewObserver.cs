// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.TextViewObserver (+ 嵌套 SerializableTextViewList)
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（逐指令还原）
//  已还原：Instance、AlreadyBatched、Register(0x1914280)、Unregister(0x1914120)、
//          GetTextViewList(0x191D61C)、CleanEmptyViewList(0x191D844)、
//          cctor(0x191D9F0)、OnFontRebuilt(0x191DAA0)、IsUseFont(0x191DCF4)、
//          CreateGlyphOnFontRebuilt(0x191DE38)、RequireCreateGlyph(0x191DFB8)、
//          WillRenderCanvases(0x191E044)、DirtyAllTextView(0x191E2EC)、
//          DirtyHasRenderedUnexpectedly(0x191E434)、FrameEndObservation(0x191E5DC)、
//          OnEnable(0x191E678)、LateUpdate(0x191E728)、OnDisable(0x191EAB0)、
//          OnDestroy(0x191EAE0)、SerializableTextViewList（字段/ctor/getters/Add/Remove）
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using Jigbox.TextView;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public sealed class TextViewObserver : MonoBehaviour
    {
        private static TextViewObserver instance;                                   // 0x0
        [SerializeField] private List<SerializableTextViewList> allTextViews;      // 0x18
        private bool hasFontRebuilt;                                               // 0x20
        private bool isOwnUpdating;                                                // 0x21
        private bool hasUnexpectedRender;                                          // 0x22
        private bool alreadyBatched;                                               // 0x23
        private Coroutine frameEndObserver;                                        // 0x28
        private readonly WaitForEndOfFrame cachedWaitForEndOfFrame;                // 0x30

        // RVA: 0x1916EB4
        public static TextViewObserver Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject gameObject = new GameObject("TextViewObserver");
                    gameObject.hideFlags = (HideFlags)0x35;
                    instance = gameObject.AddComponent<TextViewObserver>();
                }

                return instance;
            }
        }

        // RVA: 0x191D608 / 0x191D610
        public bool AlreadyBatched
        {
            get { return alreadyBatched; }
            private set { alreadyBatched = value; }
        }

        // RVA: 0x1914280
        public static void Register(TextView textView)
        {
            if (textView.Font == null)                  // 0x19142E8（get_Font 被内联为 [0x138]）
            {
                return;
            }

            Instance.GetTextViewList(textView.Font).Add(textView);   // 0x191431C–0x191433C
        }

        // RVA: 0x1914120
        public static void Unregister(TextView textView)
        {
            if (textView.Font == null)                  // 0x191418C
            {
                instance.CleanEmptyViewList();          // 0x19141C4–0x19141D4（直接读静态字段）
                return;
            }

            instance.GetTextViewList(textView.Font).Remove(textView);   // 0x1914250–0x1914278
        }

        // RVA: 0x191D61C
        private SerializableTextViewList GetTextViewList(Font font)
        {
            SerializableTextViewList result = null;     // x21

            foreach (SerializableTextViewList textViews in allTextViews)   // 0x191D66C–0x191D6FC
            {
                if (textViews.Font == font)             // 0x191D6C4–0x191D6D8
                {
                    result = textViews;
                }
            }

            if (result == null)                         // 0x191D700
            {
                result = new SerializableTextViewList(font);   // 0x191D71C
                allTextViews.Add(result);                      // 0x191D738
            }

            return result;
        }

        // RVA: 0x191D844
        internal void CleanEmptyViewList()
        {
            for (int i = allTextViews.Count - 1; i >= 0; i--)   // 0x191D880–0x191D93C
            {
                if (allTextViews[i].Font == null)               // 0x191D8C0–0x191D8F8
                {
                    allTextViews.Remove(allTextViews[i]);       // 0x191D928
                }
            }
        }

        // RVA: 0x191D9F0
        static TextViewObserver()
        {
            Font.textureRebuilt += OnFontRebuilt;             // 0x191DA5C
            Canvas.willRenderCanvases += WillRenderCanvases;  // 0x191DA9C
        }

        // RVA: 0x191DAA0
        private static void OnFontRebuilt(Font font)
        {
            if (instance == null)                   // 0x191DADC–0x191DB38
            {
                return;
            }

            if (!instance.IsUseFont(font))          // 0x191DB48
            {
                return;
            }

            GlyphCatalog.GetCatalog(font).Clear();  // 0x191DB78–0x191DB84

            SerializableTextViewList textViews = instance.GetTextViewList(font);   // 0x191DB90

            if (CanvasUpdateRegistry.IsRebuildingGraphics()      // 0x191DBC0
                || CanvasUpdateRegistry.IsRebuildingLayout())    // 0x191DBE4
            {
                if (!instance.CreateGlyphOnFontRebuilt(textViews))   // 0x191DBF0
                {
                    return;
                }

                for (int i = 0; i < textViews.Count; i++)            // 0x191DC0C–0x191DC48
                {
                    if (textViews[i].isActiveAndEnabled)             // 0x191DC28
                    {
                        textViews[i].Repopulate();                   // 0x191DC34
                    }
                }
            }
            else if (instance.AlreadyBatched)                        // 0x191DC50
            {
                if (!instance.CreateGlyphOnFontRebuilt(textViews))   // 0x191DC5C
                {
                    return;
                }

                for (int i = 0; i < textViews.Count; i++)            // 0x191DC78–0x191DCB4
                {
                    if (textViews[i].isActiveAndEnabled)
                    {
                        textViews[i].UpdateLayoutedGlyph();          // 0x191DCA0
                    }
                }
            }
            else if (instance.isOwnUpdating)                         // 0x191DCBC
            {
                instance.hasFontRebuilt = true;                      // 0x191DCC8
            }
            else
            {
                instance.RequireCreateGlyph(textViews);              // 0x191DCEC
            }
        }

        // RVA: 0x191E044
        private static void WillRenderCanvases()
        {
            if (instance == null)              // 0x191E0E4
            {
                return;
            }

            if (!instance.AlreadyBatched)      // 0x191E0F0
            {
                instance.hasUnexpectedRender = true;   // 0x191E214 (0x22)
                return;
            }

            foreach (SerializableTextViewList textViews in instance.allTextViews)   // 0x191E0F8–0x191E1B8
            {
                for (int i = 0; i < textViews.Count; i++)
                {
                    TextView textView = textViews[i];       // 0x191E148
                    if (textView != null)                   // 0x191E174
                    {
                        textView.WillUpdateVertices = false; // 0x191E180 (0x121)
                    }
                }
            }
        }

        // RVA: 0x191DCF4
        private bool IsUseFont(Font font)
        {
            foreach (SerializableTextViewList textViews in allTextViews)   // 0x191DD3C–0x191DDCC
            {
                if (textViews.Font == font)     // 0x191DDA8
                {
                    return true;
                }
            }

            return false;
        }

        // RVA: 0x191DFB8
        private void RequireCreateGlyph(SerializableTextViewList textViews)
        {
            for (int i = 0; i < textViews.Count; i++)     // 0x191DFD4–0x191E02C
            {
                TextView textView = textViews[i];
                textView.RequireProcess(
                    WorkflowProcess.CreateGlyph,          // w1 = 0xC
                    !textView.AlreadyCalculatedLayout);   // w2 = ~AlreadyCalculatedLayout & 1
            }
        }

        // RVA: 0x191DE38
        private bool CreateGlyphOnFontRebuilt(SerializableTextViewList textViews)
        {
            for (int i = 0; i < textViews.Count; i++)     // 0x191DE54–0x191DECC
            {
                TextView textView = textViews[i];

                if (textView.isActiveAndEnabled)          // 0x191DE7C
                {
                    if (!textView.CreateGlyphs())         // 0x191DE88
                    {
                        return false;                     // 0x191DED8
                    }
                }
                else
                {
                    textView.RequireProcess(
                        WorkflowProcess.CreateGlyph,
                        !textView.AlreadyCalculatedLayout);   // 0x191DE94–0x191DEB8
                }
            }

            return true;                                  // 0x191DED0
        }

        // RVA: 0x191E2EC
        private void DirtyAllTextView()
        {
            foreach (SerializableTextViewList textViews in allTextViews)   // 0x191E330–0x191E3C4
            {
                for (int i = 0; i < textViews.Count; i++)
                {
                    textViews[i].RequireProcess(WorkflowProcess.TextParse, true);   // w1 = 0xF
                }
            }
        }

        // RVA: 0x191E434
        private void DirtyHasRenderedUnexpectedly()
        {
            foreach (SerializableTextViewList textViews in allTextViews)   // 0x191E47C–0x191E55C
            {
                for (int i = 0; i < textViews.Count; i++)
                {
                    TextView textView = textViews[i];        // 0x191E4D4
                    if (textView != null && textView.WillUpdateVertices)   // 0x191E500–0x191E510
                    {
                        textView.SetVerticesDirty();          // 0x191E524（vtable 0x2F0）
                    }
                }
            }
        }

        // RVA: 0x191E5DC（迭代器体在 <FrameEndObservation>d__26.MoveNext，0x191EC44）
        private IEnumerator FrameEndObservation()
        {
            while (true)
            {
                yield return cachedWaitForEndOfFrame;   // 0x191EC80–0x191EC8C
                AlreadyBatched = false;                 // 0x191EC7C
            }
        }

        // RVA: 0x191E678
        private void OnEnable()
        {
            if (!Application.isPlaying)     // 0x191E6B0
            {
                return;
            }

            DontDestroyOnLoad(gameObject);  // 0x191E6F4

            if (frameEndObserver == null)   // 0x191E6FC
            {
                frameEndObserver = StartCoroutine(FrameEndObservation());   // 0x191E704–0x191E718
            }
        }

        // RVA: 0x191E728
        private void LateUpdate()
        {
            bool unexpected = hasUnexpectedRender;   // 0x191E774
            isOwnUpdating = true;                    // 0x191E77C

            if (unexpected)                          // 0x191E780
            {
                DirtyHasRenderedUnexpectedly();      // 0x191E788
                hasUnexpectedRender = false;         // 0x191E78C
            }

            // 阶段 1：逐列表 ParseText（列表长度变化时重跑该列表）0x191E790–0x191E878
            for (int listIndex = 0; listIndex < allTextViews.Count; listIndex++)
            {
                SerializableTextViewList textViews = allTextViews[listIndex];
                int count;

                do
                {
                    count = textViews.Count;                 // 0x191E7D8

                    for (int i = 0; i < textViews.Count; i++)
                    {
                        TextView textView = textViews[i];    // 0x191E7F8
                        if (textView != null && textView.isActiveAndEnabled)
                        {
                            textView.ParseText();            // 0x191E848
                        }
                    }
                } while (count != textViews.Count);          // 0x191E86C
            }

            // 阶段 2：字体构建 + 字体重建重试  0x191E884–0x191E9E0
            foreach (SerializableTextViewList textViews in allTextViews)
            {
                do
                {
                    hasFontRebuilt = false;                  // 0x191E8B8

                    for (int i = 0; i < textViews.Count; i++)
                    {
                        TextView textView = textViews[i];    // 0x191E8E4
                        if (textView == null)                // 0x191E910
                        {
                            continue;
                        }

                        if (!textView.isActiveAndEnabled)    // 0x191E928
                        {
                            continue;
                        }

                        while (textView.RequestFontAndCreateGlyph())   // 0x191E930–0x191E934
                        {
                        }

                        if (hasFontRebuilt)                  // 0x191E938
                        {
                            break;
                        }
                    }

                    if (hasFontRebuilt)                      // 0x191E944
                    {
                        RequireCreateGlyph(textViews);       // 0x191E950
                    }
                } while (hasFontRebuilt);                    // 0x191E958
            }

            // 阶段 3：计算布局  0x191E95C–0x191E9D0
            foreach (SerializableTextViewList textViews in allTextViews)
            {
                for (int i = 0; i < textViews.Count; i++)
                {
                    TextView textView = textViews[i];        // 0x191E96C
                    if (textView != null && textView.isActiveAndEnabled)
                    {
                        textView.CalculateLayout(false);     // 0x191E9BC
                    }
                }
            }

            isOwnUpdating = false;                       // 0x191E9FC

            if (frameEndObserver != null)                // 0x191E9F8
            {
                AlreadyBatched = true;                   // 0x191EA08
            }
        }

        // RVA: 0x191EAB0
        private void OnDisable()
        {
            if (frameEndObserver != null)    // 0x191EAB4
            {
                StopCoroutine(frameEndObserver);   // 0x191EACC
                frameEndObserver = null;           // 0x191EAD0
            }
        }

        // RVA: 0x191EAE0
        private void OnDestroy()
        {
            if (instance == this)   // 0x191EB74 (UnityEngine.Object.op_Equality)
            {
                instance = null;    // 0x191EB9C
            }
        }

        // RVA: 0x191EBB0
        public TextViewObserver()
        {
            allTextViews = new List<SerializableTextViewList>();   // 推断：字段初始化（0x18）
            cachedWaitForEndOfFrame = new WaitForEndOfFrame();      // 推断：readonly 字段（0x30）
        }

        // ---------------------------------------------------------------------
        //  嵌套：按字体分组的 TextView 列表
        // ---------------------------------------------------------------------
        [Serializable]
        private class SerializableTextViewList
        {
            [SerializeField] private Font font;             // 0x10
            [SerializeField] private List<TextView> textViewList;    // 0x18
            private HashSet<TextView> textViewHashSet;      // 0x20

            // RVA: 0x191ED18
            public Font Font
            {
                get { return font; }
            }

            // RVA: 0x191DF68
            public int Count
            {
                get { return textViewList.Count; }
            }

            // RVA: 0x191DEF0
            public TextView this[int i]
            {
                get { return textViewList[i]; }
            }

            // RVA: 0x191E240
            public SerializableTextViewList(Font font)
            {
                textViewList = new List<TextView>();        // 0x191E2A0
                textViewHashSet = new HashSet<TextView>();  // 0x191E2D0
                this.font = font;                           // 0x191E2D8
            }

            // RVA: 0x191D7AC
            public void Add(TextView textView)
            {
                if (textViewHashSet.Add(textView))          // 0x191D800
                {
                    textViewList.Add(textView);             // 0x191D82C
                }
            }

            // RVA: 0x191D958
            public void Remove(TextView textView)
            {
                if (textViewHashSet.Remove(textView))       // 0x191D9AC
                {
                    textViewList.Remove(textView);          // 0x191D9D8
                }
            }
        }
    }
}
