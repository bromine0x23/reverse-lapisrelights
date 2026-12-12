// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.UIControl.UnityEventForwarder
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.UIControl
{
    public class UnityEventForwarder : UIBehaviour
    {
        protected List<IUnityEventReceiver> receivers; // 0x18

        // RVA: 0x1ED3C60
        public virtual void AddReceiver(IUnityEventReceiver receiver)
        {
            receivers.Add(receiver);
        }

        // RVA: 0x1ED3CC8
        protected virtual void OnTransformChildrenChanged()
        {
            foreach (IUnityEventReceiver receiver in receivers)
            {
                IHierarchyChangeReceiver hierarchyReceiver = receiver as IHierarchyChangeReceiver;
                if (hierarchyReceiver != null)
                {
                    hierarchyReceiver.OnNoticeChildrenChanged(transform);
                }
            }
        }

        // RVA: 0x1ED3E78
        protected override void OnDestroy()
        {
            foreach (IUnityEventReceiver receiver in receivers)
            {
                IHierarchyChangeReceiver hierarchyReceiver = receiver as IHierarchyChangeReceiver;
                if (hierarchyReceiver != null)
                {
                    hierarchyReceiver.OnNoticeDestroy(transform);
                }
            }
        }

        // RVA: 0x1ED402C
        public UnityEventForwarder()
        {
            receivers = new List<IUnityEventReceiver>();
        }
    }
}
