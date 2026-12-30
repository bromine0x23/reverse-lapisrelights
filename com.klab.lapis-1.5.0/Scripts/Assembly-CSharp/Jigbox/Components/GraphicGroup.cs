// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.GraphicGroup
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System.Collections.Generic;
using Jigbox.UIControl;
using UnityEngine;

namespace Jigbox.Components
{
    public class GraphicGroup : GraphicComponentGroup
    {
        protected enum ColorStatus
        {
            None = 0,
            Additive = 1,
            Multiply = 2,
            Through = int.MinValue,
        }

        [SerializeField]
        protected bool ignoreParentGroup; // 0x18

        protected GraphicComponentInfo graphicInfo; // 0x20
        protected Color currentColor;                // 0x28
        protected float currentAlpha;                // 0x38
        protected int colorStatus;                   // 0x3C
        protected Color affectColor;                 // 0x40
        protected float affectAlpha;                 // 0x50
        protected int affectColorStatus;             // 0x54
        protected GraphicGroup parent;               // 0x58
        protected List<GraphicGroup> children;       // 0x60
        protected bool isInvalid;                    // 0x68

        public GraphicComponentInfo GraphicInfo
        {
            // RVA: 0x1E1D698
            get { return graphicInfo; }
        }

        public override bool IsInvalid
        {
            // RVA: 0x1E1D6A0
            get { return isInvalid; }
        }

        public override bool IsInvalidChildren
        {
            // RVA: 0x1E1D6A8
            get { return isInvalid; }
        }

        protected bool IsAffectParent
        {
            // RVA: 0x1E1D6B0
            get { return (Object)parent != null && !ignoreParentGroup; }
        }

        // RVA: 0x1E1D73C
        public void ResetColor()
        {
            if (!IsDifference(0, Color.white, currentAlpha))
            {
                return;
            }

            currentColor = Color.white;
            currentAlpha = 1f;
            colorStatus = 0;

            if (IsAffectParent)
            {
                if ((Object)parent != null && parent.colorStatus == int.MinValue)
                {
                    GraphicGroup notThrough = GetParentGroupNotThrough();
                    affectColorStatus = (Object)notThrough != null ? notThrough.colorStatus : 0;
                    affectColor = (Object)notThrough != null ? notThrough.currentColor : Color.white;
                    affectAlpha = (Object)notThrough != null ? notThrough.currentAlpha : 1f;
                }

                ApplyAffectColor();
            }
            else
            {
                graphicInfo.ResetColor();
            }

            AffectColorToChildren(currentColor, currentAlpha);
        }

        // RVA: 0x1E1DA2C
        public void SetColorAdditive(Color color)
        {
            if (!IsDifference(1, color, currentAlpha))
            {
                return;
            }

            currentColor = color;
            colorStatus = 1;

            if (IsAffectParent)
            {
                Color merged = MergeColor(color, affectColor, affectColorStatus);
                float alpha = currentAlpha * affectAlpha;
                graphicInfo.SetColorAdditive(merged, alpha);
                AffectColorToChildren(merged, alpha);
            }
            else
            {
                graphicInfo.SetColorAdditive(color, currentAlpha);
                AffectColorToChildren(color, currentAlpha);
            }
        }

        // RVA: 0x1E1DB8C
        public void SetColorAdditive(Color color, float alpha)
        {
            if (!IsDifference(1, color, alpha))
            {
                return;
            }

            currentColor = color;
            currentAlpha = alpha;
            colorStatus = 1;

            if (IsAffectParent)
            {
                Color merged = MergeColor(color, affectColor, affectColorStatus);
                float mergedAlpha = currentAlpha * affectAlpha;
                graphicInfo.SetColorAdditive(merged, mergedAlpha);
                AffectColorToChildren(merged, mergedAlpha);
            }
            else
            {
                graphicInfo.SetColorAdditive(color, currentAlpha);
                AffectColorToChildren(color, currentAlpha);
            }
        }

        // RVA: 0x1E1DCF0
        public void SetColorMultiply(Color color)
        {
            if (!IsDifference(2, color, currentAlpha))
            {
                return;
            }

            currentColor = color;
            colorStatus = 2;

            if (IsAffectParent)
            {
                Color merged = MergeColor(color, affectColor, affectColorStatus);
                float alpha = currentAlpha * affectAlpha;
                graphicInfo.SetColorMultiply(merged, alpha);
                AffectColorToChildren(merged, alpha);
            }
            else
            {
                graphicInfo.SetColorMultiply(color, currentAlpha);
                AffectColorToChildren(color, currentAlpha);
            }
        }

        // RVA: 0x1E1DE50
        public void SetColorMultiply(Color color, float alpha)
        {
            if (!IsDifference(2, color, alpha))
            {
                return;
            }

            currentColor = color;
            currentAlpha = alpha;
            colorStatus = 2;

            if (IsAffectParent)
            {
                Color merged = MergeColor(color, affectColor, affectColorStatus);
                float mergedAlpha = currentAlpha * affectAlpha;
                graphicInfo.SetColorMultiply(merged, mergedAlpha);
                AffectColorToChildren(merged, mergedAlpha);
            }
            else
            {
                graphicInfo.SetColorMultiply(color, currentAlpha);
                AffectColorToChildren(color, currentAlpha);
            }
        }

        // RVA: 0x1E1DFB4
        public void SetThrough()
        {
            if ((Object)parent == null || colorStatus == int.MinValue)
            {
                return;
            }

            currentColor = Color.white;
            currentAlpha = 1f;
            colorStatus = int.MinValue;

            if (IsAffectParent)
            {
                GraphicGroup notThrough = GetParentGroupNotThrough();
                if ((Object)notThrough != null)
                {
                    bool affectParent = notThrough.IsAffectParent;
                    affectColorStatus = notThrough.colorStatus;
                    affectColor = notThrough.currentColor;

                    if (affectParent)
                    {
                        affectColor = MergeColor(affectColor, parent.affectColor, parent.affectColorStatus);
                        affectAlpha = notThrough.currentAlpha * notThrough.affectAlpha;
                    }
                    else
                    {
                        affectAlpha = notThrough.currentAlpha;
                    }
                }
                else
                {
                    affectColorStatus = 0;
                    affectColor = Color.white;
                    affectAlpha = 1f;
                }

                ApplyAffectColor();
                AffectColorToChildren(affectColor, affectAlpha);
            }
            else
            {
                graphicInfo.ResetColor();
                AffectColorToChildren(currentColor, currentAlpha);
            }
        }

        // RVA: 0x1E1E1FC
        public void SetThroughInChildren()
        {
            foreach (GraphicGroup child in children)
            {
                child.SetThrough();
                child.SetThroughInChildren();
            }
        }

        // RVA: 0x1E1E2FC
        public void FindGraphicComponents()
        {
            FindGraphicComponents(this);
        }

        // RVA: 0x1E1E4D0
        public void FindGraphicComponentsInChildren()
        {
            foreach (GraphicGroup group in GetAllGroup(this))
            {
                FindGraphicComponents(group);
            }
        }

        // RVA: 0x1E1E710
        protected virtual void Affect(Color color, float alpha)
        {
            int status = parent.colorStatus;
            if (status == int.MinValue)
            {
                GraphicGroup notThrough = GetParentGroupNotThrough();
                status = (Object)notThrough != null ? notThrough.colorStatus : 0;
            }

            if (!IsDifferenceAffect(status, color, alpha))
            {
                return;
            }

            affectColor = color;
            affectAlpha = alpha;
            affectColorStatus = status;

            Color merged = MergeColor(currentColor, color, status);
            float mergedAlpha = currentAlpha * affectAlpha;

            if (colorStatus > 0)
            {
                if (colorStatus == 1)
                {
                    graphicInfo.SetColorAdditive(merged, mergedAlpha);
                }
                else if (colorStatus == 2)
                {
                    graphicInfo.SetColorMultiply(merged, mergedAlpha);
                }
            }
            else if (colorStatus == int.MinValue || colorStatus == 0)
            {
                ApplyAffectColor();
            }

            if (colorStatus == int.MinValue)
            {
                AffectColorToChildren(affectColor, affectAlpha);
            }
            else
            {
                AffectColorToChildren(merged, mergedAlpha);
            }
        }

        // RVA: 0x1E1E9B4
        protected virtual bool IsDifference(int status, Color color, float alpha)
        {
            if (colorStatus != status || !ColorEquals(currentColor, color))
            {
                return true;
            }

            return currentAlpha != alpha;
        }

        // RVA: 0x1E1EA20
        protected virtual bool IsDifferenceAffect(int status, Color color, float alpha)
        {
            if (affectColorStatus != status || !ColorEquals(affectColor, color))
            {
                return true;
            }

            return affectAlpha != alpha;
        }

        // RVA: 0x1E1EA8C
        protected virtual void SearchParentGroup()
        {
            Transform current = transform.parent;
            while ((Object)current != null)
            {
                GraphicGroup group = current.GetComponent<GraphicGroup>();
                if ((Object)group != null)
                {
                    parent = group;
                    break;
                }

                current = current.parent;
            }

            if ((Object)parent != null)
            {
                parent.children.Add(this);
            }
        }

        // RVA: 0x1E1EC40
        protected virtual void AffectColorToChildren(Color color, float alpha)
        {
            foreach (GraphicGroup child in children)
            {
                if (!child.ignoreParentGroup)
                {
                    child.Affect(color, alpha);
                }
            }
        }

        // RVA: 0x1E1ED90
        protected virtual Color MergeColor(Color src1, Color src2, int status)
        {
            if (status == 2)
            {
                return GraphicComponentInfo.ColorMultiply(src1, GraphicComponentInfo.ConvertMultiplyColor(src2));
            }

            if (status == 1)
            {
                return GraphicComponentInfo.ColorAdditive(src1, GraphicComponentInfo.ConvertAdditiveColor(src2));
            }

            return src1;
        }

        // RVA: 0x1E1D98C
        protected GraphicGroup GetParentGroupNotThrough()
        {
            GraphicGroup group = parent;
            while ((Object)group != null && group.colorStatus == int.MinValue && group.IsAffectParent)
            {
                group = group.parent;
            }

            return group;
        }

        // RVA: 0x1E1E300
        protected static void FindGraphicComponents(GraphicGroup group)
        {
            foreach (GraphicGroup child in group.children)
            {
                child.isInvalid = true;
            }

            group.graphicInfo.FindGraphicComponents(group.gameObject, true);

            foreach (GraphicGroup child in group.children)
            {
                child.isInvalid = false;
            }
        }

        // RVA: 0x1E1E5BC
        protected static List<GraphicGroup> GetAllGroup(GraphicGroup group)
        {
            List<GraphicGroup> groups = new List<GraphicGroup>();
            groups.Add(group);

            foreach (GraphicGroup child in group.children)
            {
                groups.AddRange(GetAllGroup(child));
            }

            return groups;
        }

        // RVA: 0x1E1EE74
        protected virtual void Awake()
        {
            if ((Object)parent != null)
            {
                return;
            }

            SearchParentGroup();
            if ((Object)parent != null)
            {
                return;
            }

            GraphicGroup[] groups = GetComponentsInChildren<GraphicGroup>(true);
            foreach (GraphicGroup group in groups)
            {
                if ((Object)group != this && (Object)group.parent == null)
                {
                    group.SearchParentGroup();
                }
            }

            foreach (GraphicGroup group in groups)
            {
                FindGraphicComponents(group);
            }
        }

        // RVA: 0x1E1F048
        protected virtual void OnDestroy()
        {
            if ((Object)parent != null)
            {
                parent.children.Remove(this);
            }
        }

        // RVA: 0x1E1F0F0
        public GraphicGroup()
        {
            graphicInfo = new GraphicComponentInfo();
            currentColor = Color.white;
            currentAlpha = 1f;
            affectColor = Color.white;
            affectAlpha = 1f;
            children = new List<GraphicGroup>();
        }

        private void ApplyAffectColor()
        {
            switch (affectColorStatus)
            {
                case 0:
                case int.MinValue:
                    graphicInfo.ResetColor();
                    break;
                case 1:
                    graphicInfo.SetColorAdditive(affectColor, affectAlpha);
                    break;
                case 2:
                    graphicInfo.SetColorMultiply(affectColor, affectAlpha);
                    break;
            }
        }

        private static bool ColorEquals(Color a, Color b)
        {
            return a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a;
        }
    }
}
