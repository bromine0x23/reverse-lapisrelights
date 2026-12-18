// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ARGestures（AR 手势模块）— 方法体
//  来源：dump_model.json + IDA ARM64（argestures.json）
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

        GetComponent<DragRecognizer>().Raycaster = FingerGestures.Instance.GetComponent<ScreenRaycaster>();
        GetComponent<PinchRecognizer>().Raycaster = FingerGestures.Instance.GetComponent<ScreenRaycaster>();
        GetComponent<TapRecognizer>().Raycaster = FingerGestures.Instance.GetComponent<ScreenRaycaster>();
    }

    // RVA: 0x162CDA8
    public override void UnRegistEvent()
    {
        base.UnRegistEvent();
    }

    // RVA: 0x162CDB0
    private void OnDrag(DragGesture gesture)
    {
        if (FingerGestures.Touches.Count == 0)
            Operation = oper.none;

        if (FingerGestures.Touches.Count == 1)
        {
            if (Operation == oper.move) return;
            if (gesture.State == GestureRecognitionState.Started)
                Operation = oper.rotate;
            else
                arActor.Rotate(gesture.DeltaMove);
        }
        else if (FingerGestures.Touches.Count == 2)
        {
            if (Operation == oper.rotate || Operation == oper.scale) return;
            if (gesture.State == GestureRecognitionState.Started)
            {
                Operation = oper.move;
                arActor.MoveStart(GetWorldPos(gesture.Position));
            }
            else if (RectTransformUtility.RectangleContainsScreenPoint(rect, gesture.Position, UICamera))
                arActor.Move(GetWorldPos(gesture.Position));
        }
    }

    // RVA: 0x162D0F4
    public Vector3 GetWorldPos(Vector2 screenPos)
    {
        Ray ray = WorldCamera.ScreenPointToRay(screenPos);
        Vector3 pos = ray.GetPoint(-ray.origin.z / ray.direction.z);
        pos.y -= 1f;
        return pos;
    }

    // RVA: 0x162D1E8
    private void Update()
    {
        if (FingerGestures.Touches.Count == 0)
            Operation = oper.none;
    }

    // RVA: 0x162D2D0
    private void OnPinch(PinchGesture gesture)
    {
        if (FingerGestures.Touches.Count == 0)
            Operation = oper.none;
        else if (Operation == oper.rotate)
            return;

        if (gesture.State == GestureRecognitionState.Started)
            Operation = oper.scale;
        if (gesture.State == GestureRecognitionState.Ended)
            Operation = oper.none;
        if (gesture.State == GestureRecognitionState.InProgress)
            arActor.Scale(gesture.Delta);
    }

    // RVA: 0x162D424
    private void OnTap(TapGesture gesture)
    {
        if (PlaceOnPlane && PlaceOnPlane.spawnedObject && PlaceOnPlane.spawnedObject.activeSelf)
            return;
        if (gesture.Fingers.Count == 2 && PlaceOnPlane)
            PlaceOnPlane.DoPut(gesture.Position);
    }

    // RVA: 0x162D560
    public ARGestures() : base() { }
}
