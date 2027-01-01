// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.BasicToggle
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.CompilerServices;
using Jigbox.Delegatable;
using UnityEngine;

namespace Jigbox.Components
{
    public class BasicToggle : MonoBehaviour
    {
        [HideInInspector]
        [SerializeField]
        protected bool isOn; // 0x18

        [HideInInspector]
        [SerializeField]
        protected DelegatableList onValueChangedDelegates; // 0x20

        [HideInInspector]
        [SerializeField]
        protected MonoBehaviour valueChangeValidationTarget; // 0x28


        [AuthorizedAccess]
        public virtual bool IsOn
        {
            // RVA: 0x22B3F28
            get { return isOn; }
            // RVA: 0x22B3F30
            set
            {
                if (value == isOn)
                {
                    return;
                }

                if (ValueChangeValidator != null && !ValueChangeValidator(this, value))
                {
                    return;
                }

                isOn = value;
                OnUpdateIsOn();

                if (OnValueChangedDelegates.Count >= 1)
                {
                    OnValueChangedDelegates.Execute(isOn);
                }
            }
        }

        public virtual DelegatableList OnValueChangedDelegates
        {
            // RVA: 0x22B4048
            get { return onValueChangedDelegates; }
        }

        public virtual Func<BasicToggle, bool, bool> ValueChangeValidator
        {
            // RVA: 0x22B4050
            get;
            // RVA: 0x22B4058
            set;
        }

        // RVA: 0x22B4060
        public virtual void AddEvent(EventDelegate<bool>.Callback callback)
        {
            onValueChangedDelegates.Add(new ToggleDelegate(callback));
        }

        // RVA: 0x22B4140
        [AuthorizedAccess]
        protected virtual void OnClick()
        {
            IsOn = !IsOn;
        }

        // RVA: 0x22B417C
        protected virtual void OnUpdateIsOn()
        {
        }

        // RVA: 0x22B4180
        public virtual void UpdateDisplay()
        {
        }

        // RVA: 0x22B4184
        protected virtual void Awake()
        {
            if (valueChangeValidationTarget != null && valueChangeValidationTarget is IToggleValueChangeValidator validator)
            {
                ValueChangeValidator = validator.CanChangeValue;
            }
        }

        // RVA: 0x22B42C4
        public BasicToggle()
        {
            isOn = true;
            onValueChangedDelegates = new DelegatableList();
        }

        public class ToggleDelegate : EventDelegate<bool>
        {
            // RVA: 0x22B40E0
            public ToggleDelegate(EventDelegate<bool>.Callback callback) : base(callback)
            {
            }
        }
    }
}
