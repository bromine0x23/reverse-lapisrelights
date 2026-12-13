// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ARGestures（AR 手势模块）— 方法体
//  来源：dump_model.json + IDA ARM64（argestures.json）
//  说明：Module 依赖 ScenarioKit 闭包，本批以 Module 桩验证；行为标 [推断]。
// =============================================================================

using AR;
using UnityEngine;

public partial class ARGestures : Module
{
    public oper Operation;          // 0x20
    private Vector3 moveOffset;     // 0x24
    public RectTransform rect;      // 0x30
    public Camera WorldCamera;      // 0x38
    public Camera UICamera;         // 0x40
    public PlaceOnPlane PlaceOnPlane; // 0x48
    private ARActor arActor;        // 0x50

    // RVA: 0x162CB4C
    public override void Init()
    {
        base.Init();
        arActor = ARRoot.Instance.GetModule<ARActor>();
    }

    // RVA: 0x162CBC8
    public override void RegistEvent()
    {
        base.RegistEvent();

        if (arActor == null) return;

        DragRecognizer drag = GetComponent<DragRecognizer>();
        if (drag != null) drag.OnGesture += OnDrag;

        PinchRecognizer pinch = GetComponent<PinchRecognizer>();
        if (pinch != null) pinch.OnGesture += OnPinch;

        TapRecognizer tap = GetComponent<TapRecognizer>();
        if (tap != null) tap.OnGesture += OnTap;
    }

    // RVA: 0x162CDA8
    public override void UnRegistEvent()
    {
        base.UnRegistEvent();
    }

    // RVA: 0x162CDB0 [推断]
    private void OnDrag(DragGesture gesture)
    {
        if (arActor == null) return;

        switch (gesture.State)
        {
            case GestureRecognitionState.Started:
                arActor.MoveStart(GetWorldPos(gesture.Position));
                Operation = oper.move;
                break;

            case GestureRecognitionState.InProgress:
                if (Operation == oper.move)
                    arActor.Move(GetWorldPos(gesture.Position));
                break;

            case GestureRecognitionState.Ended:
            case GestureRecognitionState.Failed:
                Operation = oper.none;
                break;
        }
    }

    // RVA: 0x162D0F4
    public Vector3 GetWorldPos(Vector2 screenPos)
    {
        Ray ray = WorldCamera.ScreenPointToRay(screenPos);
        Vector3 pos = ray.GetPoint(-ray.origin.y / ray.direction.y);
        pos.y -= 1f;
        return pos;
    }

    // RVA: 0x162D1E8
    private void Update()
    {
        if (FingerGestures.Touches.Count == 0)
            Operation = oper.none;
    }

    // RVA: 0x162D2D0 [推断]
    private void OnPinch(PinchGesture gesture)
    {
        if (arActor == null) return;

        if (gesture.State == GestureRecognitionState.Started)
            Operation = oper.scale;
        else if (gesture.State == GestureRecognitionState.InProgress && Operation == oper.scale)
            arActor.Scale(gesture.Delta);
        else if (gesture.State == GestureRecognitionState.Ended
                 || gesture.State == GestureRecognitionState.Failed)
            Operation = oper.none;
    }

    // RVA: 0x162D424 [推断]
    private void OnTap(TapGesture gesture)
    {
        if (gesture.State != GestureRecognitionState.Recognized) return;
        if (arActor == null) return;

        if (rect != null && UICamera != null
            && RectTransformUtility.RectangleContainsScreenPoint(rect, gesture.Position, UICamera))
            return;

        if (PlaceOnPlane != null && PlaceOnPlane.gameObject != null
            && PlaceOnPlane.gameObject.activeSelf)
        {
            arActor.Move(GetWorldPos(gesture.Position));
        }
    }
}
