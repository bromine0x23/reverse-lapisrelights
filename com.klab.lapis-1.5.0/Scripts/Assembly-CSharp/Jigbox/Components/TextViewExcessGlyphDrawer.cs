using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class TextViewExcessGlyphDrawer : MonoBehaviour
    {
        protected CanvasRenderer canvasRenderer; // 0x18
        protected static Mesh workerMesh;         // 0x0
        protected static VertexHelper vertexHelper; // 0x8

        // RVA: 0x191C368
        protected CanvasRenderer CanvasRenderer
        {
            get
            {
                if (canvasRenderer == null) canvasRenderer = GetComponent<CanvasRenderer>();
                return canvasRenderer;
            }
        }

        // RVA: 0x191C410
        protected static Mesh WorkerMesh
        {
            get
            {
                if (workerMesh == null)
                {
                    workerMesh = new Mesh { name = "TextViewExcessGlyphWorkerMesh" };
                    workerMesh.hideFlags = HideFlags.HideAndDontSave;
                }
                return workerMesh;
            }
        }

        // RVA: 0x191C50C
        protected static VertexHelper VertexHelper
        {
            get
            {
                if (vertexHelper == null) vertexHelper = new VertexHelper();
                return vertexHelper;
            }
        }

        // RVA: 0x191C590
        public static TextViewExcessGlyphDrawer Create(RectTransform parent)
        {
            var go = new GameObject("TextViewExcessGlyphDrawer");
            var drawer = go.AddComponent<TextViewExcessGlyphDrawer>();
            go.AddComponent<CanvasRenderer>();
            drawer.canvasRenderer = go.GetComponent<CanvasRenderer>();
            go.transform.SetParent(parent, false);
            var rect = go.transform as RectTransform;
            if (rect != null) rect.sizeDelta = Vector2.zero;
            go.transform.localPosition = Vector3.zero;
            go.hideFlags = HideFlags.HideAndDontSave;
            return drawer;
        }

        // RVA: 0x191C7A8
        public void AddVertices(UIVertex[] vertices)
        {
            VertexHelper?.AddUIVertexQuad(vertices);
        }

        // RVA: 0x191C7D8
        public void UpdateMaterial(Material material, Texture texture)
        {
            var renderer = CanvasRenderer;
            if (renderer == null) return;
            renderer.materialCount = 1;
            renderer.SetMaterial(material, 0);
            renderer.SetTexture(texture);
        }

        // RVA: 0x191C84C
        public void GenerateMesh(List<IMeshModifier> modifiers, Material material, Texture texture)
        {
            var helper = VertexHelper;
            if (helper == null) return;

            if (helper.currentVertCount < 2)
            {
                WorkerMesh?.Clear();
                gameObject.SetActive(false);
                return;
            }

            gameObject.SetActive(true);
            transform.localPosition = Vector3.zero;
            if (modifiers != null)
            {
                foreach (var modifier in modifiers)
                {
                    if (modifier != null) modifier.ModifyMesh(helper);
                }
            }

            helper.FillMesh(WorkerMesh);
            UpdateMaterial(material, texture);
            CanvasRenderer?.SetMesh(WorkerMesh);
            helper.Clear();
        }

        // RVA: 0x191CAEC
        public virtual void UpdateCull(bool cull)
        {
            if (CanvasRenderer != null) CanvasRenderer.cull = cull;
        }

        // RVA: 0x191CB0C
        public void SetClipRect(Rect clipRect, bool validRect)
        {
            var renderer = CanvasRenderer;
            if (renderer == null) return;
            if (validRect) renderer.EnableRectClipping(clipRect);
            else renderer.DisableRectClipping();
        }

        // RVA: 0x191CB34
        protected virtual void OnDisable()
        {
            if (canvasRenderer != null) canvasRenderer.Clear();
        }

        // RVA: 0x191CBC8
        public TextViewExcessGlyphDrawer() { }
    }
}
