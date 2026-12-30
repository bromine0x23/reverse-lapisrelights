using System;
using System.Collections.Generic;
using Jigbox.Delegatable;
using UnityEngine;

namespace Jigbox.Components
{
    public class ToggleGroup : MonoBehaviour, IToggleValueChangeValidator
    {
        public class ToggleGroupDelegate : EventDelegate<int>
        {
            // RVA: 0x1924C4C
            public ToggleGroupDelegate(EventDelegate<int>.Callback callback) : base(callback) { }
        }

        [UnityEngine.SerializeField] protected List<BasicToggle> toggles = new List<BasicToggle>();                          // 0x18
        [UnityEngine.SerializeField] protected BasicToggle activeToggle;                                                    // 0x20
        [UnityEngine.SerializeField] protected DelegatableList onActiveToggleChangedDelegates = new DelegatableList();      // 0x28
        protected IInstanceProvider<BasicToggle> toggleProvider;                               // 0x30
        protected IInstanceDisposer<BasicToggle> toggleDisposer = new ToggleInstanceDisposer(); // 0x38

        // RVA: 0x1924AF0
        public virtual BasicToggle ActiveToggle => activeToggle;

        // RVA: 0x1924AF8
        public virtual int ActiveToggleIndex => toggles.IndexOf(activeToggle);

        // RVA: 0x1924B54
        public virtual DelegatableList OnActiveToggleChangedDelegates => onActiveToggleChangedDelegates;

        // RVA: 0x1924B5C
        public virtual int Count => toggles.Count;

        // RVA: 0x1924BAC / 0x1924BB4
        public virtual IInstanceProvider<BasicToggle> ToggleProvider
        {
            get => toggleProvider;
            set => toggleProvider = value;
        }

        // RVA: 0x1924BBC / 0x1924BC4
        public virtual IInstanceDisposer<BasicToggle> ToggleDisposer
        {
            get => toggleDisposer;
            set => toggleDisposer = value;
        }

        // RVA: 0x1924BCC
        public virtual void AddEvent(EventDelegate<int>.Callback callback)
        {
            onActiveToggleChangedDelegates.Add(new ToggleGroupDelegate(callback));
        }

        // RVA: 0x1924CAC
        public virtual void Add(BasicToggle toggle, Action<BasicToggle> callback = null)
        {
            toggle.IsOn = false;
            SetToggleUnderControl(toggle);
            toggles.Add(toggle);

            if (callback != null)
            {
                callback(toggle);
                return;
            }
            toggle.transform.SetParent(transform, false);
        }

        // RVA: 0x1924DA4
        public virtual void Add()
        {
            if (toggleProvider == null) return;

            BasicToggle toggle = toggleProvider.Generate();
            if (toggle == null) return;

            toggle.IsOn = false;
            SetToggleUnderControl(toggle);
            toggles.Add(toggle);
        }

        // RVA: 0x1924EE8
        public virtual void Clear(Action<BasicToggle> callback = null)
        {
            var removed = new List<BasicToggle>(toggles);
            foreach (var toggle in toggles) UnsetToggleUnderControl(toggle);
            toggles.Clear();
            activeToggle = null;

            foreach (var toggle in removed)
            {
                if (callback != null) callback(toggle);
                else toggleDisposer.Dispose(toggle);
            }
        }

        // RVA: 0x19250D0
        public virtual void SetActive(int index)
        {
            if (index < 0) return;
            if (index >= toggles.Count) return;
            if (toggles[index] == activeToggle) return;

            activeToggle = toggles[index];
            for (int i = 0; i < toggles.Count; i++)
                toggles[i].IsOn = i == index;

            if (onActiveToggleChangedDelegates.Count >= 1)
                onActiveToggleChangedDelegates.Execute(index);
        }

        // RVA: 0x1925270
        public virtual void SetActive(BasicToggle toggle)
        {
            for (int i = 0; i < toggles.Count; i++)
            {
                if (toggles[i] == toggle)
                {
                    SetActive(i);
                    return;
                }
            }
        }

        // RVA: 0x1925368
        protected virtual void OnChangeValue(BasicToggle toggle)
        {
            if (toggle.IsOn) SetActive(toggle);
        }

        // RVA: 0x19253C4
        protected virtual void SetToggleUnderControl(BasicToggle toggle)
        {
            toggle.OnValueChangedDelegates.Add(this, "OnChangeValue", new object[] { toggle });
            if (toggle.ValueChangeValidator != null) return;
            toggle.ValueChangeValidator = CanChangeValue;
        }

        // RVA: 0x1925510
        protected virtual void UnsetToggleUnderControl(BasicToggle toggle)
        {
            toggle.OnValueChangedDelegates.Remove(this, "OnChangeValue", Array.Empty<object>());
            if (toggle.ValueChangeValidator == CanChangeValue)
                toggle.ValueChangeValidator = null;
        }

        // RVA: 0x19256B0
        protected virtual void Start()
        {
            if (activeToggle != null)
            {
                for (int i = 0; i < toggles.Count; i++)
                    toggles[i].IsOn = toggles[i] == activeToggle;
            }
            else
            {
                for (int i = 0; i < toggles.Count; i++)
                    SetToggleUnderControl(toggles[i]);
            }
        }

        // RVA: 0x1925848
        public virtual bool CanChangeValue(BasicToggle toggle, bool newValue)
            => toggle != activeToggle || newValue;

        // RVA: 0x19258D4
        public ToggleGroup() { }
    }
}
