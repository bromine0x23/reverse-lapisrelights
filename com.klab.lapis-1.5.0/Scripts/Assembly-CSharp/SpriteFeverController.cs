// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SpriteFeverController / Phone_CompleteController
//  来源：dump_model.json + IDA ARM64
//        SpriteFeverController:     0x1D7060C / 0x1D70610 / 0x1D70614
//        Phone_CompleteController:  0x19B70CC / 0x19B718C / 0x19B724C
// =============================================================================

using UnityEngine;

public class SpriteFeverController : MonoBehaviour
{
    public Transform effectBeginL;          // 0x18
    public Transform effectEndL;            // 0x20
    public Transform effectTrailL;          // 0x28
    public Transform effectBeginR;          // 0x30
    public Transform effectEndR;            // 0x38
    public Transform effectTrailR;          // 0x40
    public Transform effectFullL;           // 0x48
    public Transform effectFullR;           // 0x50
    public SpriteRenderer feverMaterialL;   // 0x58
    public SpriteRenderer feverMaterialR;   // 0x60
    public SpriteRenderer hitCenter;        // 0x68
    public SpriteRenderer hitCenterFever;   // 0x70

    // RVA: 0x1D7060C
    private void Awake()
    {
    }

    // RVA: 0x1D70610
    public void SetFever(float feverValue)
    {
    }

    // RVA: 0x1D70614
    public void PlayFeverEffect(bool enable)
    {
    }

    // RVA: 0x1D70618
    public SpriteFeverController() : base() { }
}

public class Phone_CompleteController : UIController
{
    public string callback;   // 0x20

    // RVA: 0x19B70CC
    public override void RegistEvent()
    {
        base.RegistEvent();
        Kit.Events.OnComplete.AddEventListener(OnComplete);
    }

    // RVA: 0x19B718C
    public override void UnRegistEvent()
    {
        base.UnRegistEvent();
        Kit.Events.OnComplete.RemoveEventListener(OnComplete);
    }

    // RVA: 0x19B724C
    public virtual void OnComplete(object obj)
    {
        Kit.Lua.Call(callback);
    }

    // RVA: 0x19B7288
    public Phone_CompleteController() : base()
    {
        callback = "OnComplete";
    }
}
