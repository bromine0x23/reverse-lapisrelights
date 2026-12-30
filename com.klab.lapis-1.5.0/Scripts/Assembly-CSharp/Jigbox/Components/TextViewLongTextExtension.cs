using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class TextViewLongTextExtension : MonoBehaviour
    {
        public static readonly int DivideLengthLimit;   // 0x0
        protected static readonly int DefaultDivideLength; // 0x4

        [UnityEngine.SerializeField] protected int divideLength;                          // 0x18
        protected List<TextViewExcessGlyphDrawer> drawers;   // 0x20
        protected List<IMeshModifier> modifiers;             // 0x28
        protected Material cachedTextViewMaterial;           // 0x30
        protected Texture cachedTextViewTexture;             // 0x38
        protected int characterCount;                        // 0x40
        protected int drawerIndex;                           // 0x44
        protected Rect? cachedClipRect;                      // 0x48
        protected bool? cachedValidClip;                     // 0x5C

        // RVA: 0x191CD54
        public int DivideLength => divideLength;

        // RVA: 0x191CD5C
        public virtual bool SetLength(int length)
        {
            if (divideLength >= length) return false;

            int total = drawers.Count * divideLength;
            while (total < length)
            {
                var drawer = TextViewExcessGlyphDrawer.Create(transform as RectTransform);
                if (cachedClipRect.HasValue && cachedValidClip.HasValue)
                    drawer.SetClipRect(cachedClipRect.Value, cachedValidClip.Value);
                drawers.Add(drawer);
                total += divideLength;
            }
            return true;
        }

        // RVA: 0x191CEEC
        public virtual void UpdateMaterial(Material material, Texture texture)
        {
            cachedTextViewMaterial = material;
            cachedTextViewTexture = texture;
            foreach (var drawer in drawers) drawer.UpdateMaterial(material, texture);
        }

        // RVA: 0x191CFFC
        public virtual void UpdateCull(bool cull)
        {
            foreach (var drawer in drawers) drawer.UpdateCull(cull);
        }

        // RVA: 0x191D10C
        public virtual void SetClipRect(Rect clipRect, bool validClip)
        {
            cachedClipRect = clipRect;
            cachedValidClip = validClip;
            foreach (var drawer in drawers) drawer.SetClipRect(clipRect, validClip);
        }

        // RVA: 0x191D2A0
        public virtual void BeginFill()
        {
            characterCount = 0;
            modifiers = new List<IMeshModifier>(GetComponents<IMeshModifier>());
        }

        // RVA: 0x191D2F8
        public virtual void AddUIVertexQuad(UIVertex[] vertices)
        {
            if (drawers == null || drawerIndex >= drawers.Count) return;
            drawers[drawerIndex].AddVertices(vertices);

            characterCount++;
            if (characterCount < divideLength) return;

            drawers[drawerIndex].GenerateMesh(modifiers, cachedTextViewMaterial, cachedTextViewTexture);
            characterCount = 0;
            drawerIndex++;
        }

        // RVA: 0x191D3E0
        public virtual void EndFill()
        {
            for (int i = drawerIndex; i < drawers.Count; i++)
            {
                drawers[i].GenerateMesh(modifiers, cachedTextViewMaterial, cachedTextViewTexture);
            }
        }

        // RVA: 0x191D484
        protected virtual void OnEnable()
        {
            drawers = new List<TextViewExcessGlyphDrawer>(
                GetComponentsInChildren<TextViewExcessGlyphDrawer>(true));
        }

        // RVA: 0x191D4DC
        public TextViewLongTextExtension()
        {
            divideLength = DefaultDivideLength;
            drawers = new List<TextViewExcessGlyphDrawer>();
            modifiers = new List<IMeshModifier>();
        }

        // RVA: 0x191D5A4
        static TextViewLongTextExtension()
        {
            DivideLengthLimit = 16000;
            DefaultDivideLength = 3000;
        }
    }
}
