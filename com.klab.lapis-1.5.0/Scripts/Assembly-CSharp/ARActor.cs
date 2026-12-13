// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ARActor（AR 场景对象操作模块）
//  来源：dump_model.json + IDA ARM64（aractor.json）
// =============================================================================

using UnityEngine;

public class ARActor : Module
{
    public SceneReference actorRef;   // 0x20
    public bool AllowMove;            // 0x28
    public bool AllowRotate;          // 0x29
    public bool AllowScale;           // 0x2A
    public RangeFloat Size;           // 0x2C
    private Vector3 moveOffset;       // 0x34

    // RVA: 0x162B844
    public GameObject ActorGO => actorRef.Resolve<Transform>().gameObject;

    // RVA: 0x162B8B8
    public void MoveStart(Vector3 worldpostion)
    {
        if (!AllowMove) return;
        Transform t = actorRef.Resolve<Transform>();
        moveOffset = t.position - worldpostion;
    }

    // RVA: 0x162B9C0
    public void Move(Vector3 worldpostion)
    {
        if (!AllowMove) return;
        Transform t = actorRef.Resolve<Transform>();
        t.position = worldpostion + moveOffset;
    }

    // RVA: 0x162BADC
    public void Rotate(Vector2 screenDelta)
    {
        if (!AllowRotate) return;
        Transform t = actorRef.Resolve<Transform>();
        Vector3 euler = t.rotation.eulerAngles;
        t.rotation = Quaternion.Euler(euler.x, euler.y - screenDelta.x * 0.5f, euler.z);
    }

    // RVA: 0x162BC38
    public void Scale(float Delta)
    {
        if (!AllowScale) return;
        Transform t = actorRef.Resolve<Transform>();
        float value = Mathf.Clamp(Size.start + Delta * 0.001f, Size.start, Size.end);
        t.localScale = new Vector3(value, value, value);
    }

    // RVA: 0x162BDB4
    public ARActor() : base()
    {
        Size = new RangeFloat(0.5f, 2f);
    }
}
