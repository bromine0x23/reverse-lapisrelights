// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.MarqueeTransitionProperty
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;

namespace Jigbox.Components
{
    [Serializable]
    public class MarqueeTransitionProperty
    {
        [SerializeField]
        [HideInInspector]
        private RectTransform viewport; // 0x10
        [SerializeField]
        [HideInInspector]
        private MarqueeScrollType scrollType; // 0x18
        [SerializeField]
        [HideInInspector]
        private float speed; // 0x1C
        [SerializeField]
        [HideInInspector]
        private float startDelay; // 0x20
        [SerializeField]
        [HideInInspector]
        private float interval; // 0x24
        [SerializeField]
        [HideInInspector]
        private float loopStartDelay; // 0x28
        [SerializeField]
        [HideInInspector]
        private float startPositionRate; // 0x2C
        [SerializeField]
        [HideInInspector]
        private float endPositionRate; // 0x30
        [SerializeField]
        [HideInInspector]
        private bool isLoop; // 0x34
        protected IMarqueeViewProperty viewProperty; // 0x38

        public virtual MarqueeScrollType ScrollType
        {
            // RVA: 0x1C136E0
            get { return scrollType; }
            // RVA: 0x1C136E8
            set { scrollType = value; }
        }

        public virtual float Speed
        {
            // RVA: 0x1C136F0
            get { return speed; }
            // RVA: 0x1C136F8
            set { speed = value; }
        }

        public virtual float StartDelay
        {
            // RVA: 0x1C13700
            get { return startDelay; }
            // RVA: 0x1C13708
            set { startDelay = value; }
        }

        public virtual bool HasStartDelay
        {
            // RVA: 0x1C13710
            get { return StartDelay > 0f; }
        }

        public virtual float Interval
        {
            // RVA: 0x1C13734
            get { return interval; }
            // RVA: 0x1C1373C
            set { interval = value; }
        }

        public virtual bool HasInterval
        {
            // RVA: 0x1C13744
            get { return Interval > 0f; }
        }

        public virtual float LoopStartDelay
        {
            // RVA: 0x1C13768
            get { return loopStartDelay; }
            // RVA: 0x1C13770
            set { loopStartDelay = value; }
        }

        public virtual bool HasLoopDelay
        {
            // RVA: 0x1C13778
            get { return LoopStartDelay > 0f; }
        }

        public virtual float StartPositionRate
        {
            // RVA: 0x1C137A0
            get { return startPositionRate; }
            // RVA: 0x1C137A8
            set { startPositionRate = value; }
        }

        public virtual float EndPositionRate
        {
            // RVA: 0x1C137B0
            get { return endPositionRate; }
            // RVA: 0x1C137B8
            set { endPositionRate = value; }
        }

        public virtual bool IsLoop
        {
            // RVA: 0x1C137C0
            get { return isLoop; }
            // RVA: 0x1C137C8
            set { isLoop = value; }
        }

        public virtual RectTransform Viewport
        {
            // RVA: 0x1C137D4
            get { return viewport; }
            // RVA: 0x1C137DC
            set { viewport = value; }
        }

        public virtual RectTransform Container
        {
            // RVA: 0x1C137E4
            get { return viewProperty.Container; }
        }

        public virtual Vector2 ViewportSize
        {
            // RVA: 0x1C13898
            get { return viewport.rect.size; }
        }

        public float Length
        {
            // RVA: 0x1C132E8
            get { return viewProperty.Length; }
        }

        // RVA: 0x1C138DC
        public virtual void SetMarqueeViewProperty(IMarqueeViewProperty property)
        {
            viewProperty = property;
        }

        // RVA: 0x1C138E4（仅调用 Object..ctor）
        public MarqueeTransitionProperty()
        {
        }
    }
}
