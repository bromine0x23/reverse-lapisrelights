// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.UIControl.SubmitColleague
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;

namespace Jigbox.UIControl
{
    [Serializable]
    public class SubmitColleague
    {
        [SerializeField]
        protected int id; // 0x10

        [SerializeField]
        protected SubmitMediator.SubmitGroup group; // 0x14

        [SerializeField]
        protected float coolTime; // 0x18

        [System.Runtime.CompilerServices.CompilerGenerated]
        private bool isEnable; // 0x1C（<IsEnable>k__BackingField）

        protected Action onAutoUnlock; // 0x20

        public int Id
        {
            // RVA: 0x1ED304C
            get { return id; }
        }

        public SubmitMediator.SubmitGroup Group
        {
            // RVA: 0x1ED3054
            get { return group; }
        }

        public float CoolTime
        {
            // RVA: 0x1ED305C
            get { return coolTime; }
        }

        public bool IsEnable
        {
            // RVA: 0x1ED3064
            get { return isEnable; }
            // RVA: 0x1ED306C
            protected set { isEnable = value; }
        }

        // RVA: 0x1ED3078
        public SubmitColleague(Component target, SubmitMediator.SubmitGroup group = 0, float coolTime = 0f)
        {
            id = target.GetInstanceID();
            this.group = group;
            this.coolTime = coolTime;
        }

        // RVA: 0x1ED30D4
        public SubmitColleague(int id, SubmitMediator.SubmitGroup group = 0, float coolTime = 0f)
        {
            this.id = id;
            this.group = group;
            this.coolTime = coolTime;
        }

        // RVA: 0x1ED311C
        public void GetLock()
        {
            GetLock(group, coolTime);
        }

        // RVA: 0x1ED3128
        public void GetLock(SubmitMediator.SubmitGroup group, float coolTime)
        {
            if (isEnable)
            {
                return;
            }

            isEnable = SubmitMediator.Instance.GetLock(this, group, OnAutoUnlock);
            if (!isEnable)
            {
                return;
            }

            this.group = group;
            this.coolTime = coolTime;
        }

        // RVA: 0x1ED34E4
        public void Unlock()
        {
            if (!isEnable)
            {
                return;
            }

            isEnable = !SubmitMediator.Instance.Unlock(this);
        }

        // RVA: 0x1ED3670
        public void SetAutoUnlockCallback(Action onAutoUnlock)
        {
            this.onAutoUnlock = onAutoUnlock;
        }

        // RVA: 0x1ED3678
        protected void OnAutoUnlock()
        {
            isEnable = false;
            onAutoUnlock?.Invoke();
        }
    }
}
