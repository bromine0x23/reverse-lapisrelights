// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  PointCloudGestureTemplate（点云模板，ScriptableObject）
//  来源：dump_model.json + IDA ARM64（pointcloud.json）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public class PointCloudGestureTemplate : ScriptableObject
{
    [UnityEngine.SerializeField] private List<int> strokeIds;        // 0x18
    [UnityEngine.SerializeField] private List<Vector2> positions;    // 0x20
    [UnityEngine.SerializeField] private int strokeCount;            // 0x28
    [UnityEngine.SerializeField] private Vector2 size;               // 0x2C

    // RVA: 0x153BC48
    public Vector2 Size => size;
    // RVA: 0x153BC50
    public float Width => size.x;
    // RVA: 0x153BC58
    public float Height => size.y;

    // RVA: 0x153BC60
    private void Awake()
    {
        if (positions == null) positions = new List<Vector2>();
        if (strokeIds == null) strokeIds = new List<int>();
    }

    // RVA: 0x153BD00
    public void BeginPoints()
    {
        positions.Clear();
        strokeIds.Clear();
        strokeCount = 0;
        size = Vector2.zero;
    }

    // RVA: 0x153BDA4
    public void AddPoint(int stroke, Vector2 p)
    {
        strokeIds.Add(stroke);
        positions.Add(p);
    }

    // RVA: 0x153BE3C
    public void AddPoint(int stroke, float x, float y)
    {
        AddPoint(stroke, new Vector2(x, y));
    }

    // RVA: 0x153BE84
    public void EndPoints()
    {
        Normalize();

        List<int> unique = new List<int>();
        for (int i = 0; i < strokeIds.Count; i++)
        {
            int id = strokeIds[i];
            if (!unique.Contains(id)) unique.Add(id);
        }

        strokeCount = unique.Count;
    }

    // RVA: 0x153C24C
    public Vector2 GetPosition(int pointIndex)
    {
        return positions[pointIndex];
    }

    // RVA: 0x153C2C4
    public int GetStrokeId(int pointIndex)
    {
        return strokeIds[pointIndex];
    }

    // RVA: 0x153C33C
    public int PointCount => positions.Count;

    // RVA: 0x153C38C
    public int StrokeCount => strokeCount;

    // RVA: 0x153BF90
    public void Normalize()
    {
        Vector2 min = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
        Vector2 max = new Vector2(float.NegativeInfinity, float.NegativeInfinity);

        for (int i = 0; i < positions.Count; i++)
        {
            Vector2 p = positions[i];
            min = new Vector2(Mathf.Min(min.x, p.x), Mathf.Min(min.y, p.y));
            max = new Vector2(Mathf.Max(max.x, p.x), Mathf.Max(max.y, p.y));
        }

        Vector2 delta = max - min;
        float scale = 1f / Mathf.Max(delta.x, delta.y);
        size = delta * scale;

        Vector2 offset = size * -0.5f;
        for (int i = 0; i < positions.Count; i++)
        {
            positions[i] = (positions[i] - min) * scale + offset;
        }
    }

    // RVA: 0x153C248
    private void MakeDirty() { }

    // RVA: 0x153C394
    public PointCloudGestureTemplate() : base()
    {
        size = Vector2.zero;
    }
}
