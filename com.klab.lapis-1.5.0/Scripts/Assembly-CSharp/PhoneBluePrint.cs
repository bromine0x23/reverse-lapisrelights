// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  PhoneBluePrint
//  Phone 场景 Blueprint：资源加载完成时转发 Lua LoadAssetsComplate 回调。
// =============================================================================

using UnityEngine;

public class PhoneBluePrint : Blueprint
{
    // RVA: 0x19B6750
    public override void RegistEvent()
    {
        base.RegistEvent();
        Kit.Events.LoadAssetsComplate.AddEventListener(loadComplate);
    }

    // RVA: 0x19B6810
    private void loadComplate(object obj)
    {
        Kit.Lua.Call("LoadAssetsComplate");
    }

    // RVA: 0x19B687C
    public override void UnRegistEvent()
    {
        base.UnRegistEvent();
        Kit.Events.LoadAssetsComplate.RemoveEventListener(loadComplate);
    }

    // RVA: 0x19B693C
    public PhoneBluePrint()
    {
    }
}
