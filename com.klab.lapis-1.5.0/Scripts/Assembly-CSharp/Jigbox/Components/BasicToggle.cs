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

        [CompilerGenerated]
        private Func<BasicToggle, bool, bool> valueChangeValidator; // 0x30（<ValueChangeValidator>k__BackingField）

        // dump 中标注 [AuthorizedAccess]；该特性类型尚未还原，此处省略。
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

                Func<BasicToggle, bool, bool> validator = ValueChangeValidator;
                if (validator != null && !validator(this, value))
                {
                    return;
                }

                isOn = value;
                OnUpdateIsOn();

                DelegatableList delegates = OnValueChangedDelegates;
                if (delegates != null && delegates.Count >= 1)
                {
                    delegates.Execute(isOn);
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
            get { return valueChangeValidator; }
            // RVA: 0x22B4058
            set { valueChangeValidator = value; }
        }

        // RVA: 0x22B4060
        public virtual void AddEvent(EventDelegate.Callback<bool> callback)
        {
            onValueChangedDelegates.Add(new ToggleDelegate(callback));
        }

        // dump 中标注 [AuthorizedAccess]；该特性类型尚未还原，此处省略。
        // RVA: 0x22B4140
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
            IToggleValueChangeValidator validator = valueChangeValidationTarget as IToggleValueChangeValidator;
            if (validator != null)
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
            public ToggleDelegate(EventDelegate.Callback<bool> callback) : base(callback)
            {
            }
        }
    }
}
