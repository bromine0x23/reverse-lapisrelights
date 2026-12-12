// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.UIControl.SubmitMediator
//  来源：Il2CppDumper 元数据 + IDA 反汇编
//
//  说明：全局单例，维护“提交锁”列表；无触摸达到 AutoUnlockTime 后自动解锁。
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Jigbox.UIControl
{
    public class SubmitMediator : MonoBehaviour
    {
        protected static readonly float AutoUnlockTime; // 0x0
        private static SubmitMediator instance;          // 0x8

        protected List<SubmitLockInfo> lockList; // 0x18
        protected float noneInputDeltaTime;      // 0x20

        public enum SubmitGroup
        {
            _1 = 0,
            _2 = 1,
            _3 = 2,
            _4 = 3,
            _5 = 4,
            _6 = 5,
            _7 = 6,
            _8 = 7,
            _9 = 8,
            _10 = 9,
        }

        public static SubmitMediator Instance
        {
            // RVA: 0x1ED3210
            get
            {
                if ((UnityEngine.Object)instance == null)
                {
                    GameObject gameObject = new GameObject("SubmitMediator");
                    instance = gameObject.AddComponent<SubmitMediator>();
                    gameObject.hideFlags = (HideFlags)53;
                }

                return instance;
            }
        }

        public int LockCount
        {
            // RVA: 0x1ED37B8
            get { return lockList.Count; }
        }

        // RVA: 0x1ED335C
        public bool GetLock(SubmitColleague colleague, SubmitGroup group, Action autoUnlockCallback)
        {
            if (autoUnlockCallback == null)
            {
                return false;
            }

            foreach (SubmitLockInfo info in lockList)
            {
                if (info.Group == group)
                {
                    return false;
                }
            }

            lockList.Add(new SubmitLockInfo(colleague, autoUnlockCallback));
            return true;
        }

        // RVA: 0x1ED356C
        public bool Unlock(SubmitColleague colleague)
        {
            for (int i = 0; i < lockList.Count; i++)
            {
                SubmitLockInfo info = lockList[i];
                if (info.Id != colleague.Id || info.Group != colleague.Group)
                {
                    continue;
                }

                info.Unlock();
                if (info.IsElapsedCoolTime)
                {
                    lockList.RemoveAt(i);
                }

                return true;
            }

            return false;
        }

        // RVA: 0x1ED3808
        protected virtual void Update()
        {
            List<SubmitLockInfo> removeList = null;

            foreach (SubmitLockInfo info in lockList)
            {
                if (info.IsWaitCoolTime && info.IsElapsedCoolTime)
                {
                    if (removeList == null)
                    {
                        removeList = new List<SubmitLockInfo>();
                    }

                    removeList.Add(info);
                }
            }

            if (UnityEngine.Input.touchCount == 0)
            {
                noneInputDeltaTime += Time.deltaTime;
                if (noneInputDeltaTime >= AutoUnlockTime)
                {
                    foreach (SubmitLockInfo info in lockList)
                    {
                        if (!info.IsWaitCoolTime)
                        {
                            if (removeList == null)
                            {
                                removeList = new List<SubmitLockInfo>();
                            }

                            info.AutoUnlock();
                            removeList.Add(info);
                        }
                    }

                    noneInputDeltaTime = 0f;
                }
            }
            else
            {
                noneInputDeltaTime = 0f;
            }

            if (removeList != null)
            {
                foreach (SubmitLockInfo info in removeList)
                {
                    lockList.Remove(info);
                }
            }
        }

        // RVA: 0x1ED3B9C
        public SubmitMediator()
        {
            lockList = new List<SubmitLockInfo>();
        }

        // RVA: 0x1ED3C0C
        static SubmitMediator()
        {
            AutoUnlockTime = 0.5f;
        }
    }
}
