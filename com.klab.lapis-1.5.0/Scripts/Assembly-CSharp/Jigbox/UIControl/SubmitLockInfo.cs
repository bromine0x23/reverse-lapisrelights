// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.UIControl.SubmitLockInfo
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;

namespace Jigbox.UIControl
{
    public class SubmitLockInfo
    {
        protected SubmitColleague colleague; // 0x10
        protected float unlockedTime;        // 0x18
        protected Action autoUnlockCallback; // 0x20

        public int Id
        {
            // RVA: 0x1ED3694
            get { return colleague.Id; }
        }

        public SubmitMediator.SubmitGroup Group
        {
            // RVA: 0x1ED36B0
            get { return colleague.Group; }
        }

        protected float CoolTime
        {
            // RVA: 0x1ED36CC
            get { return colleague.CoolTime; }
        }

        public bool IsWaitCoolTime
        {
            // RVA: 0x1ED36E8
            get { return unlockedTime > 0f; }
        }

        public bool IsElapsedCoolTime
        {
            // RVA: 0x1ED36F8
            get { return unlockedTime + colleague.CoolTime <= Time.realtimeSinceStartup; }
        }

        // RVA: 0x1ED3738
        public SubmitLockInfo(SubmitColleague colleague, Action autoUnlockCallback)
        {
            this.colleague = colleague;
            this.autoUnlockCallback = autoUnlockCallback;
        }

        // RVA: 0x1ED3774
        public void Unlock()
        {
            unlockedTime = Time.realtimeSinceStartup;
        }

        // RVA: 0x1ED379C
        public void AutoUnlock()
        {
            autoUnlockCallback();
        }
    }
}
