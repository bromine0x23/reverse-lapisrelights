// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ScrollControl
//  来源：dump_model.json + IDA ARM64（0x194DEC8 / 0x194DF60 / 0x194DFE8）
// =============================================================================

using UnityEngine;
using UnityEngine.EventSystems;

public class ScrollControl : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    public GameObject actorManger;   // 0x18
    private ARActor aR;              // 0x20

    // RVA: 0x194DEC8
    private void Start()
    {
        if (actorManger != null)
        {
            aR = actorManger.GetComponent<ARActor>();
        }
    }

    // RVA: 0x194DF60
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (aR != null)
        {
            aR.AllowRotate = false;
        }
    }

    // RVA: 0x194DFE8
    public void OnEndDrag(PointerEventData eventData)
    {
        if (aR != null)
        {
            aR.AllowRotate = true;
        }
    }

    // RVA: 0x194E074
    public ScrollControl() : base() { }
}
