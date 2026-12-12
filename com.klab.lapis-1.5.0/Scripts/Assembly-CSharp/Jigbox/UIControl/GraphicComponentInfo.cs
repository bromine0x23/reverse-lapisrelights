// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.UIControl.GraphicComponentInfo（含全部 6 个嵌套信息类）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System.Collections.Generic;
using Jigbox.Components;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Jigbox.UIControl
{
    public class GraphicComponentInfo
    {
        protected HierarchyChangeDetector hierarchyChangeDetector;  // 0x10
        protected List<UIBehaviourInfo> behavioursInfo;             // 0x18
        protected bool cachedValidOwn;                              // 0x20

        // RVA: 0x1ECDB8C
        public GraphicComponentInfo()
        {
            behavioursInfo = new List<UIBehaviourInfo>();
        }

        // RVA: 0x1ECDC00
        public void FindGraphicComponents(GameObject target, bool isValidOwn = true)
        {
            cachedValidOwn = isValidOwn;

            if ((Object)hierarchyChangeDetector == null)
            {
                hierarchyChangeDetector = target.GetComponent<HierarchyChangeDetector>();
                if ((Object)hierarchyChangeDetector != null)
                {
                    hierarchyChangeDetector.AddHierarchyChangedCallback(UpdateBehavioursInfoIfNeeded);
                }
            }

            List<UIBehaviour> components = new List<UIBehaviour>();
            target.GetComponentsInChildren(true, components);

            if (!isValidOwn)
            {
                for (int i = 0; i < components.Count; i++)
                {
                    if ((Object)target == (Object)components[i].gameObject)
                    {
                        components.RemoveAt(i);
                        break;
                    }
                }
            }

            List<GameObject> invalidObjects = new List<GameObject>();
            List<GameObject> invalidAlphaObjects = new List<GameObject>();
            GetInvalidGraphics(target, invalidObjects, invalidAlphaObjects);

            foreach (UIBehaviour component in components)
            {
                if (IsExistsInfo(component))
                {
                    continue;
                }

                Graphic graphic = component as Graphic;
                if (graphic != null)
                {
                    GraphicInfo info = new GraphicInfo(graphic);
                    if (invalidObjects.Contains(component.gameObject))
                    {
                        info.IsValid = false;
                    }
                    if (invalidAlphaObjects.Contains(component.gameObject))
                    {
                        info.IsValidAlpha = false;
                    }
                    behavioursInfo.Add(info);
                    continue;
                }

                Shadow shadow = component as Shadow;
                if (shadow != null)
                {
                    ShadowInfo info = new ShadowInfo(shadow);
                    if (invalidObjects.Contains(component.gameObject))
                    {
                        info.IsValid = false;
                    }
                    if (invalidAlphaObjects.Contains(component.gameObject))
                    {
                        info.IsValidAlpha = false;
                    }
                    behavioursInfo.Add(info);
                    continue;
                }

                IGradation gradation = component as IGradation;
                if (gradation != null)
                {
                    GradationStartColorInfo start = new GradationStartColorInfo(gradation);
                    GradationEndColorInfo end = new GradationEndColorInfo(gradation);

                    if (invalidObjects.Contains(component.gameObject))
                    {
                        start.IsValid = false;
                        end.IsValid = false;
                    }
                    if (invalidAlphaObjects.Contains(component.gameObject))
                    {
                        start.IsValidAlpha = false;
                        end.IsValidAlpha = false;
                    }

                    behavioursInfo.Add(start);
                    behavioursInfo.Add(end);
                }
            }

            List<UIBehaviourInfo> removeInfos = new List<UIBehaviourInfo>();
            foreach (UIBehaviourInfo info in behavioursInfo)
            {
                GraphicInfo graphicInfo = info as GraphicInfo;
                if (graphicInfo != null)
                {
                    if (!components.Contains(graphicInfo.Graphic))
                    {
                        removeInfos.Add(info);
                    }
                    continue;
                }

                ShadowInfo shadowInfo = info as ShadowInfo;
                if (shadowInfo != null)
                {
                    if (!components.Contains(shadowInfo.Shadow))
                    {
                        removeInfos.Add(info);
                    }
                    continue;
                }

                GradationInfo gradationInfo = info as GradationInfo;
                if (gradationInfo != null)
                {
                    bool found = false;
                    foreach (UIBehaviour component in components)
                    {
                        IGradation gradation = component as IGradation;
                        if (gradation != null && gradation == gradationInfo.Gradation)
                        {
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                    {
                        removeInfos.Add(info);
                    }
                }
            }

            foreach (UIBehaviourInfo info in removeInfos)
            {
                behavioursInfo.Remove(info);
            }
        }

        // RVA: 0x1ECF104
        public void RegisterColor()
        {
            UpdateBehavioursInfoIfNeeded();

            foreach (UIBehaviourInfo info in behavioursInfo)
            {
                info.DefaultColor = info.Color;
            }
        }

        // RVA: 0x1ECF2D0
        public void ResetColor()
        {
            UpdateBehavioursInfoIfNeeded();

            foreach (UIBehaviourInfo info in behavioursInfo)
            {
                if (!info.IsValid)
                {
                    continue;
                }

                Color current = info.Color;
                info.Color = ConvertValidAlpha(current, info.DefaultColor, info.IsValidAlpha);
            }
        }

        // RVA: 0x1ECF418
        public void SetColor(Color color)
        {
            UpdateBehavioursInfoIfNeeded();

            foreach (UIBehaviourInfo info in behavioursInfo)
            {
                if (!info.IsValid || (Object)info.Graphic == null)
                {
                    continue;
                }

                Color current = info.Color;
                info.Color = ConvertValidAlpha(current, color, info.IsValidAlpha);
            }
        }

        // RVA: 0x1ECF5D0
        public void SetColorAdditive(Color color)
        {
            Color additive = ConvertAdditiveColor(color);
            UpdateBehavioursInfoIfNeeded();

            foreach (UIBehaviourInfo info in behavioursInfo)
            {
                if (!info.IsValid)
                {
                    continue;
                }

                GradationInfo gradationInfo = info as GradationInfo;
                if (gradationInfo != null && gradationInfo.IsAdditive)
                {
                    continue;
                }

                Color current = info.Color;
                Color sum = ColorAdditive(info.DefaultColor, additive);
                Color setColor = ClampRgb(sum);
                info.Color = ConvertValidAlpha(current, setColor, info.IsValidAlpha);
            }
        }

        // RVA: 0x1ECF928
        public void SetColorAdditive(Color color, float alpha)
        {
            Color additive = ConvertAdditiveColor(color);
            UpdateBehavioursInfoIfNeeded();

            foreach (UIBehaviourInfo info in behavioursInfo)
            {
                if (!info.IsValid)
                {
                    continue;
                }

                GradationInfo gradationInfo = info as GradationInfo;
                if (gradationInfo != null && gradationInfo.IsAdditive)
                {
                    continue;
                }

                Color current = info.Color;
                Color sum = ColorAdditive(info.DefaultColor, additive);
                Color setColor = ClampRgb(sum);
                setColor.a = alpha;
                info.Color = ConvertValidAlpha(current, setColor, info.IsValidAlpha);
            }
        }

        // RVA: 0x1ECFBC0
        public void SetColorMultiply(Color color)
        {
            Color multiply = ConvertMultiplyColor(color);
            UpdateBehavioursInfoIfNeeded();

            foreach (UIBehaviourInfo info in behavioursInfo)
            {
                if (!info.IsValid)
                {
                    continue;
                }

                GradationInfo gradationInfo = info as GradationInfo;
                if (gradationInfo != null && gradationInfo.IsMultiple)
                {
                    continue;
                }

                Color current = info.Color;
                Color setColor = ColorMultiply(info.DefaultColor, multiply);
                info.Color = ConvertValidAlpha(current, setColor, info.IsValidAlpha);
            }
        }

        // RVA: 0x1ECFF64
        public void SetColorMultiply(Color color, float alpha)
        {
            Color multiply = ConvertMultiplyColor(color);
            UpdateBehavioursInfoIfNeeded();

            foreach (UIBehaviourInfo info in behavioursInfo)
            {
                if (!info.IsValid)
                {
                    continue;
                }

                GradationInfo gradationInfo = info as GradationInfo;
                if (gradationInfo != null && gradationInfo.IsMultiple)
                {
                    continue;
                }

                Color current = info.Color;
                Color setColor = ColorMultiply(info.DefaultColor, multiply);
                setColor.a = alpha;
                info.Color = ConvertValidAlpha(current, setColor, info.IsValidAlpha);
            }
        }

        // RVA: 0x1ED0244（迭代器）
        public IEnumerable<Graphic> GetGraphics()
        {
            UpdateBehavioursInfoIfNeeded();
            for (int i = 0; i < behavioursInfo.Count; i++)
            {
                Graphic graphic = behavioursInfo[i].Graphic;
                if ((Object)graphic != null)
                {
                    yield return graphic;
                }
            }
        }

        // RVA: 0x1ED02FC（迭代器）
        public IEnumerable<UIBehaviourInfo> GetGraphicInfo()
        {
            UpdateBehavioursInfoIfNeeded();
            for (int i = 0; i < behavioursInfo.Count; i++)
            {
                yield return behavioursInfo[i];
            }
        }

        // RVA: 0x1ECF830
        public static Color ConvertAdditiveColor(Color color)
        {
            Color result = color;
            result.r = color.r * color.a;
            result.g = color.g * color.a;
            result.b = color.b * color.a;
            result.a = 0f;
            return result;
        }

        // RVA: 0x1ECFE28
        public static Color ConvertMultiplyColor(Color color)
        {
            Color result = color;
            result.r = color.a * (1f - color.r);
            result.g = color.a * (1f - color.g);
            result.b = color.a * (1f - color.b);
            result.a = 0f;
            return result;
        }

        // RVA: 0x1ECF900
        public static Color ColorAdditive(Color src1, Color src2)
        {
            Color result = src1;
            result.r = src1.r + src2.r;
            result.g = src1.g + src2.g;
            result.b = src1.b + src2.b;
            result.a = src1.a + src2.a;
            return result;
        }

        // RVA: 0x1ECFB88
        public static Color ColorAdditive(Color src1, Color src2, float alpha)
        {
            Color result = ColorAdditive(src1, src2);
            result.a = alpha;
            return result;
        }

        // RVA: 0x1ECFF08
        public static Color ColorMultiply(Color src1, Color src2)
        {
            Color result = src1;
            result.r = src1.r - src1.r * src2.r;
            result.g = src1.g - src1.g * src2.g;
            result.b = src1.b - src1.b * src2.b;
            result.a = src1.a - src1.a * src2.a;
            return result;
        }

        // RVA: 0x1ED01D4
        public static Color ColorMultiply(Color src1, Color src2, float alpha)
        {
            Color result = ColorMultiply(src1, src2);
            result.a = alpha;
            return result;
        }

        // RVA: 0x1ECE744
        protected static void GetInvalidGraphics(GameObject target, List<GameObject> invalidObjects, List<GameObject> invalidAlphaObjects)
        {
            GraphicComponentGroup[] groups = target.GetComponentsInChildren<GraphicComponentGroup>(true);
            if (groups.Length == 0)
            {
                return;
            }

            List<Graphic> graphics = new List<Graphic>();
            foreach (GraphicComponentGroup group in groups)
            {
                graphics.Clear();

                if (!group.IsInvalidChildren)
                {
                    group.GetComponentsInChildren(true, graphics);

                    if (!group.IsInvalid)
                    {
                        for (int i = 0; i < graphics.Count; i++)
                        {
                            if ((Object)graphics[i].gameObject == (Object)group.gameObject)
                            {
                                graphics.RemoveAt(i);
                                break;
                            }
                        }
                    }

                    foreach (Graphic graphic in graphics)
                    {
                        if (!invalidObjects.Contains(graphic.gameObject))
                        {
                            invalidObjects.Add(graphic.gameObject);
                        }
                    }
                }

                if (group.IsInvalid && !invalidObjects.Contains(group.gameObject))
                {
                    invalidObjects.Add(group.gameObject);
                }

                if (group.IsInvalidControlAlpha && !invalidAlphaObjects.Contains(group.gameObject))
                {
                    invalidAlphaObjects.Add(group.gameObject);
                }
            }
        }

        // RVA: 0x1ECEB64
        protected bool IsExistsInfo(UIBehaviour component)
        {
            foreach (UIBehaviourInfo info in behavioursInfo)
            {
                GraphicInfo graphicInfo = info as GraphicInfo;
                if (graphicInfo != null)
                {
                    if ((Object)graphicInfo.Graphic == component)
                    {
                        return true;
                    }
                    continue;
                }

                ShadowInfo shadowInfo = info as ShadowInfo;
                if (shadowInfo != null)
                {
                    if ((Object)shadowInfo.Shadow == component)
                    {
                        return true;
                    }
                    continue;
                }

                GradationInfo gradationInfo = info as GradationInfo;
                if (gradationInfo != null)
                {
                    IGradation gradation = component as IGradation;
                    if (gradation != null && gradation == gradationInfo.Gradation)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // RVA: 0x1ECF214
        protected void UpdateBehavioursInfoIfNeeded()
        {
            if ((Object)hierarchyChangeDetector != null && hierarchyChangeDetector.IsHierarchyDirty)
            {
                FindGraphicComponents(hierarchyChangeDetector.gameObject, cachedValidOwn);
            }
        }

        // RVA: 0x1ED03B4
        protected virtual Color ConvertValidAlpha(Color color, Color setColor, bool validAlpha)
        {
            Color result = setColor;
            result.a = validAlpha ? color.a : setColor.a;
            return result;
        }

        private static Color ClampRgb(Color color)
        {
            Color result = color;
            result.r = Mathf.Min(result.r, 1f);
            result.g = Mathf.Min(result.g, 1f);
            result.b = Mathf.Min(result.b, 1f);
            return result;
        }

        public class UIBehaviourInfo
        {
            [System.Runtime.CompilerServices.CompilerGenerated]
            private Graphic graphic;        // 0x10
            [System.Runtime.CompilerServices.CompilerGenerated]
            private Color defaultColor;     // 0x18
            [System.Runtime.CompilerServices.CompilerGenerated]
            private Color color;            // 0x28
            [System.Runtime.CompilerServices.CompilerGenerated]
            private bool isValid;           // 0x38
            [System.Runtime.CompilerServices.CompilerGenerated]
            private bool isValidAlpha;      // 0x39

            public Graphic Graphic
            {
                // RVA: 0x1ED0D68
                get { return graphic; }
                // RVA: 0x1ED0D70
                protected set { graphic = value; }
            }

            public Color DefaultColor
            {
                // RVA: 0x1ED0D78
                get { return defaultColor; }
                // RVA: 0x1ED0D84
                set { defaultColor = value; }
            }

            public virtual Color Color
            {
                // RVA: 0x1ED0D90
                get { return color; }
                // RVA: 0x1ED0D9C
                set { color = value; }
            }

            public bool IsValid
            {
                // RVA: 0x1ED0DA8
                get { return isValid; }
                // RVA: 0x1ED0DB0
                set { isValid = value; }
            }

            public bool IsValidAlpha
            {
                // RVA: 0x1ED0DBC
                get { return isValidAlpha; }
                // RVA: 0x1ED0DC4
                set { isValidAlpha = value; }
            }

            // RVA: 0x1ED0B34（仅调用 Object..ctor）
            protected UIBehaviourInfo()
            {
            }
        }

        public class GraphicInfo : UIBehaviourInfo
        {
            // RVA: 0x1ECEEA8
            public GraphicInfo(Graphic graphic)
            {
                Graphic = graphic;
                DefaultColor = graphic.color;
                IsValid = true;
                IsValidAlpha = true;
            }

            public override Color Color
            {
                // RVA: 0x1ED0CD4
                get { return Graphic.color; }
                // RVA: 0x1ED0CF8
                set { Graphic.color = value; }
            }
        }

        public class ShadowInfo : UIBehaviourInfo
        {
            [System.Runtime.CompilerServices.CompilerGenerated]
            private Shadow shadow; // 0x40

            public Shadow Shadow
            {
                // RVA: 0x1ED0D1C
                get { return shadow; }
                // RVA: 0x1ED0D24
                private set { shadow = value; }
            }

            // RVA: 0x1ECEF00
            public ShadowInfo(Shadow shadow)
            {
                Shadow = shadow;
                DefaultColor = shadow.effectColor;
                IsValid = true;
                IsValidAlpha = true;
            }

            public override Color Color
            {
                // RVA: 0x1ED0D2C
                get { return Shadow.effectColor; }
                // RVA: 0x1ED0D4C
                set { Shadow.effectColor = value; }
            }
        }

        public abstract class GradationInfo : UIBehaviourInfo
        {
            [System.Runtime.CompilerServices.CompilerGenerated]
            private IGradation gradation; // 0x40

            public IGradation Gradation
            {
                // RVA: 0x1ED0A20
                get { return gradation; }
                // RVA: 0x1ED0A28
                private set { gradation = value; }
            }

            protected abstract Color EffectColor { get; set; }

            public bool IsAdditive
            {
                // RVA: 0x1ECF844
                get { return Gradation.Type == ColorEffectType.Additive; }
            }

            public bool IsMultiple
            {
                // RVA: 0x1ECFE4C
                get { return Gradation.Type == ColorEffectType.Multiple; }
            }

            // RVA: 0x1ED09EC
            public GradationInfo(IGradation gradation)
            {
                Gradation = gradation;
                IsValid = true;
                IsValidAlpha = true;
            }

            public override Color Color
            {
                // RVA: 0x1ED0A30
                get { return EffectColor; }
                // RVA: 0x1ED0A3C
                set
                {
                    if (Gradation.Type != ColorEffectType.None)
                    {
                        value.a = DefaultColor.a;
                    }

                    EffectColor = value;
                }
            }
        }

        public class GradationStartColorInfo : GradationInfo
        {
            // RVA: 0x1ECEF44
            public GradationStartColorInfo(IGradation gradation) : base(gradation)
            {
                DefaultColor = gradation.StartColor;
            }

            protected override Color EffectColor
            {
                // RVA: 0x1ED0B3C
                get { return Gradation.StartColor; }
                // RVA: 0x1ED0BF0
                set { Gradation.StartColor = value; }
            }
        }

        public class GradationEndColorInfo : GradationInfo
        {
            // RVA: 0x1ECF024
            public GradationEndColorInfo(IGradation gradation) : base(gradation)
            {
                DefaultColor = gradation.EndColor;
            }

            protected override Color EffectColor
            {
                // RVA: 0x1ED0854
                get { return Gradation.EndColor; }
                // RVA: 0x1ED0908
                set { Gradation.EndColor = value; }
            }
        }
    }
}
