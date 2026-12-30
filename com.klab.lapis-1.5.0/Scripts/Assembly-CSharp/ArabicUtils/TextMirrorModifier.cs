// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ArabicUtils.TextMirrorModifier
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ArabicUtils
{
    public class TextMirrorModifier : BaseMeshEffect
    {
        protected static List<UIVertex> cachedVerticesStream; // 0x0
        [UnityEngine.SerializeField] protected bool isEnable;                              // 0x20
        protected RectTransform rectTransform;                // 0x28

        // RVA: 0x288C100 / 0x288C108
        public bool IsEnable
        {
            get => isEnable;
            set
            {
                if (isEnable == value) return;
                isEnable = value;
                if (graphic != null) graphic.SetVerticesDirty();
            }
        }

        // RVA: 0x288C208
        public RectTransform RectTransform
        {
            get
            {
                if (rectTransform == null) rectTransform = transform as RectTransform;
                return rectTransform;
            }
        }

        // RVA: 0x288C2B4
        public override void ModifyMesh(VertexHelper vertexHelper)
        {
            if (!isEnable || vertexHelper == null) return;

            cachedVerticesStream.Clear();
            vertexHelper.GetUIVertexStream(cachedVerticesStream);

            RectTransform rect = RectTransform;
            if (rect == null)
            {
                vertexHelper.Clear();
                vertexHelper.AddUIVertexTriangleStream(cachedVerticesStream);
                cachedVerticesStream.Clear();
                return;
            }

            float pivotX = rect.pivot.x;
            float width = rect.rect.width;
            float mirror = (1f - 2f * pivotX) * width;

            for (int i = 0; i + 5 < cachedVerticesStream.Count; i += 6)
            {
                for (int j = 0; j < 6; j++)
                {
                    UIVertex vertex = cachedVerticesStream[i + j];
                    Vector3 position = vertex.position;
                    position.x = mirror - position.x;
                    vertex.position = position;
                    cachedVerticesStream[i + j] = vertex;
                }
            }

            vertexHelper.Clear();
            vertexHelper.AddUIVertexTriangleStream(cachedVerticesStream);
            cachedVerticesStream.Clear();
        }

        // RVA: 0x288C83C
        public TextMirrorModifier()
        {
            isEnable = true;
        }

        // RVA: 0x288C84C
        static TextMirrorModifier()
        {
            cachedVerticesStream = new List<UIVertex>();
        }
    }
}
