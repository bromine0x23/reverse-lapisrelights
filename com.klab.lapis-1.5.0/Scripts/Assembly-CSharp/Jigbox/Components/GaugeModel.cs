// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.GaugeModel
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;

namespace Jigbox.Components
{
    [Serializable]
    public class GaugeModel
    {
        public static readonly int FailedValue; // 0x0

        public enum FillTargetComponent
        {
            RectTransform = 0,
            Image = 1,
        }

        [HideInInspector]
        [SerializeField]
        protected int steps; // 0x10

        [HideInInspector]
        [SerializeField]
        protected int fillMethod; // 0x14

        [HideInInspector]
        [SerializeField]
        protected FillTargetComponent fillTarget; // 0x18

        [HideInInspector]
        [SerializeField]
        protected int fillOrigin; // 0x1C

        public int Steps
        {
            // RVA: 0x1E18270
            get { return steps; }
            // RVA: 0x1E17A78
            set { steps = value < 0 ? 0 : value; }
        }

        public int FillMethod
        {
            // RVA: 0x1E18278
            get { return fillMethod; }
        }

        public FillTargetComponent FillTarget
        {
            // RVA: 0x1E18280
            get { return fillTarget; }
        }

        public int FillOrigin
        {
            // RVA: 0x1E18288
            get { return fillOrigin; }
        }

        protected float StepValue
        {
            // RVA: 0x1E18290
            get { return 1f / steps; }
        }

        // RVA: 0x1E1783C
        public float GetValueFromStep(int step)
        {
            if (steps == 0)
            {
                return FailedValue;
            }

            int clamped = Mathf.Clamp(step, 0, steps);
            if (clamped == steps)
            {
                return 1f;
            }

            return 1f / steps * clamped;
        }

        // RVA: 0x1E17734
        public int GetStepFromValue(float value)
        {
            if (steps == 0)
            {
                return FailedValue;
            }

            value = Mathf.Clamp01(value);
            return GetStepFromValue(value, steps);
        }

        // RVA: 0x1E183D8
        public static float GetValueFromStep(int step, int steps)
        {
            int clamped = Mathf.Clamp(step, 0, steps);
            if (clamped == steps)
            {
                return 1f;
            }

            return 1f / steps * clamped;
        }

        // RVA: 0x1E182A4
        public static int GetStepFromValue(float value, int steps)
        {
            float stepValue = 1f / steps;
            int rounded = Mathf.RoundToInt(value / stepValue);
            float diff = Mathf.Abs(value - stepValue * rounded);
            int best = rounded;

            int lower = rounded - 1;
            if (lower >= 0)
            {
                float lowerDiff = Mathf.Abs(value - stepValue * lower);
                if (lowerDiff < diff)
                {
                    diff = lowerDiff;
                    best = lower;
                }
            }

            int upper = rounded + 1;
            if (upper <= steps)
            {
                float upperDiff = Mathf.Abs(value - stepValue * upper);
                if (upperDiff <= diff)
                {
                    best = upper;
                }
            }

            return best;
        }

        // RVA: 0x1E1847C（仅调用 Object..ctor）
        public GaugeModel()
        {
        }

        // RVA: 0x1E18484
        static GaugeModel()
        {
            FailedValue = 0;
        }
    }
}
