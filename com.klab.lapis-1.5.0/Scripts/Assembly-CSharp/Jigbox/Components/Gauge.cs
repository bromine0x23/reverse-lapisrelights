// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.Gauge
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using Jigbox.Delegatable;
using UnityEngine;

namespace Jigbox.Components
{
    public class Gauge : MonoBehaviour
    {
        [HideInInspector]
        [SerializeField]
        protected float value = 1f; // 0x18

        [HideInInspector]
        [SerializeField]
        protected UnityEngine.Object target; // 0x20

        [HideInInspector]
        [SerializeField]
        protected RectTransform fillRect; // 0x28

        [HideInInspector]
        [SerializeField]
        protected GaugeModel model; // 0x30

        [HideInInspector]
        [SerializeField]
        protected int currentStep; // 0x38

        [HideInInspector]
        [SerializeField]
        protected DelegatableList onValueChanged; // 0x40

        [HideInInspector]
        [SerializeField]
        protected DelegatableList onStepChanged; // 0x48

        protected GaugeViewBase view;                 // 0x50
        [HideInInspector]
        [SerializeField]
        protected MonoBehaviour valueLimitTarget;    // 0x58
        protected Func<float, float, float> valueLimiter;       // 0x60
        protected Func<int, int, int, int> currentStepLimiter;  // 0x68

        public virtual float Value
        {
            // RVA: 0x1E17604
            get { return value; }
            // RVA: 0x1E1760C
            set
            {
                if (model.Steps != 0)
                {
                    int step = model.GetStepFromValue(value);
                    if (currentStepLimiter != null)
                    {
                        step = currentStepLimiter(model.Steps, currentStep, step);
                    }

                    if (currentStep == step)
                    {
                        return;
                    }

                    currentStep = step;
                    value = model.GetValueFromStep(step);
                }
                else
                {
                    if (valueLimiter != null)
                    {
                        value = valueLimiter(this.value, value);
                    }

                    if (this.value == value)
                    {
                        return;
                    }
                }

                this.value = value;
                UpdateView();
                ExecuteDelegates();
            }
        }

        public int Steps
        {
            // RVA: 0x1E17820
            get { return model.Steps; }
            // RVA: 0x1E17A14
            set
            {
                if (value < 0 || model.Steps == value)
                {
                    return;
                }

                model.Steps = value;
                if (value == 0)
                {
                    return;
                }

                CurrentStep = model.GetStepFromValue(this.value);
            }
        }

        public int CurrentStep
        {
            // RVA: 0x1E17B60
            get { return model.Steps >= 1 ? currentStep : 0; }
            // RVA: 0x1E17A94
            set
            {
                if (model.Steps == 0)
                {
                    return;
                }

                if (currentStepLimiter != null)
                {
                    value = currentStepLimiter(model.Steps, currentStep, value);
                }

                if (currentStep == value)
                {
                    return;
                }

                currentStep = value;
                this.value = model.GetValueFromStep(value);
                UpdateView();
                ExecuteDelegates();
            }
        }

        public DelegatableList OnValueChanged
        {
            // RVA: 0x1E17B90
            get { return onValueChanged; }
        }

        public DelegatableList OnStepChanged
        {
            // RVA: 0x1E17B98
            get { return onStepChanged; }
        }

        public Func<float, float, float> ValueLimiter
        {
            // RVA: 0x1E17BA0
            get { return valueLimiter; }
            // RVA: 0x1E17BA8
            set
            {
                if (valueLimiter == value)
                {
                    return;
                }

                valueLimiter = value;
                if (model.Steps != 0)
                {
                    return;
                }

                Value = Value;
            }
        }

        public Func<int, int, int, int> CurrentStepLimiter
        {
            // RVA: 0x1E17C18
            get { return currentStepLimiter; }
            // RVA: 0x1E17C20
            set
            {
                if (currentStepLimiter == value)
                {
                    return;
                }

                currentStepLimiter = value;
                if (model.Steps < 1)
                {
                    return;
                }

                CurrentStep = currentStep;
            }
        }

        // RVA: 0x1E17C80
        public void AddValueChangedEvent(EventDelegate<float>.Callback callback)
        {
            onValueChanged.Add(new GaugeValueChangedDelegate(callback));
        }

        // RVA: 0x1E17D60
        public void AddStepChangedEvent(EventDelegate<int>.Callback callback)
        {
            onStepChanged.Add(new GaugeStepChangedDelegate(callback));
        }

        // RVA: 0x1E17E40
        public virtual void UpdateView()
        {
            if (view != null)
            {
                view.UpdateView(value);
            }
        }

        // RVA: 0x1E17E60
        protected virtual void CreateView()
        {
            switch (model.FillMethod)
            {
                case 0:
                    if (model.FillTarget == GaugeModel.FillTargetComponent.RectTransform)
                    {
                        view = new HorizontalGaugeView();
                        ((ColumnGaugeView)view).InitView(fillRect, target, model.FillMethod, model.FillOrigin);
                    }
                    else
                    {
                        view = new FilledHorizontalGaugeView();
                    }
                    break;

                case 1:
                    if (model.FillTarget == GaugeModel.FillTargetComponent.RectTransform)
                    {
                        view = new VerticalGaugeView();
                        ((ColumnGaugeView)view).InitView(fillRect, target, model.FillMethod, model.FillOrigin);
                    }
                    else
                    {
                        view = new FilledVerticalGaugeView();
                    }
                    break;

                default:
                    view = new RadialGaugeView();
                    break;
            }

            if (model.FillTarget != GaugeModel.FillTargetComponent.RectTransform)
            {
                view.InitView(target, model.FillMethod, model.FillOrigin);
            }
        }

        // RVA: 0x1E17920
        protected void ExecuteDelegates()
        {
            if (onValueChanged.Count >= 1)
            {
                onValueChanged.Execute(Value);
            }

            if (model.Steps >= 1 && onStepChanged.Count >= 1)
            {
                onStepChanged.Execute(model.Steps >= 1 ? currentStep : 0);
            }
        }

        // RVA: 0x1E17FC8
        protected virtual void Awake()
        {
            if ((UnityEngine.Object)valueLimitTarget == null)
            {
                return;
            }

            IGaugeValueLimiter valueLimiterTarget = valueLimitTarget as IGaugeValueLimiter;
            if (valueLimiterTarget != null)
            {
                ValueLimiter = valueLimiterTarget.LimitValue;
            }

            IGaugeStepLimiter stepLimiterTarget = valueLimitTarget as IGaugeStepLimiter;
            if (stepLimiterTarget != null)
            {
                CurrentStepLimiter = stepLimiterTarget.LimitCurrentStep;
            }
        }

        // RVA: 0x1E181AC
        protected virtual void Start()
        {
            CreateView();
            UpdateView();
        }

        // RVA: 0x1E181E0
        public Gauge()
        {
            value = 1f;
            onValueChanged = new DelegatableList();
            onStepChanged = new DelegatableList();
        }

        public class GaugeValueChangedDelegate : EventDelegate<float>
        {
            // RVA: 0x1E17D00
            public GaugeValueChangedDelegate(EventDelegate<float>.Callback eventDelegate) : base(eventDelegate)
            {
            }
        }

        public class GaugeStepChangedDelegate : EventDelegate<int>
        {
            // RVA: 0x1E17DE0
            public GaugeStepChangedDelegate(EventDelegate<int>.Callback eventDelegate) : base(eventDelegate)
            {
            }
        }
    }
}
