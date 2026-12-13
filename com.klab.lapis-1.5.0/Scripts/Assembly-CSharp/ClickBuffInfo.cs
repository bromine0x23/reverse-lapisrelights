// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ClickBuffInfo
//  来源：dump_model.json + IDA ARM64
//        0x20F7B90 / 0x20F7B98 / 0x20F7BA4 / 0x20F7BAC
// =============================================================================

using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickBuffInfo : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private LuaFunction function;   // 0x18
    private LuaTable caller;        // 0x20
    private bool isDestroy;         // 0x28
    private bool isPointerInside;   // 0x29

    // RVA: 0x20F7B90
    public void SetFunction(LuaFunction function, LuaTable caller)
    {
        this.function = function;
        this.caller = caller;
    }

    // RVA: 0x20F7B98
    public void OnPointerEnter(PointerEventData eventData)
    {
        isPointerInside = true;
    }

    // RVA: 0x20F7BA4
    public void OnPointerExit(PointerEventData eventData)
    {
        isPointerInside = false;
    }

    // RVA: 0x20F7BAC
    private void Update()
    {
        if (isDestroy)
        {
            return;
        }

        if (!Input.GetMouseButtonDown(0))
        {
            return;
        }

        if (isPointerInside)
        {
            return;
        }

        if (function == null || caller == null)
        {
            return;
        }

        isDestroy = true;
        function.Call(caller);
        function.Dispose();
        function = null;
        caller = null;
    }

    // RVA: 0x20F7C78
    public ClickBuffInfo() : base() { }
}
