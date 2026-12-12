// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.UIControl.IHierarchyChangeReceiver
//  来源：Il2CppDumper 元数据（接口无方法体）
// =============================================================================

using UnityEngine;

namespace Jigbox.UIControl
{
    public interface IHierarchyChangeReceiver : IUnityEventReceiver
    {
        void OnNoticeChildrenChanged(Transform child);

        void OnNoticeDestroy(Transform child);
    }
}
