// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  HermiteSpline
//  基于 Transform 控制点的 Catmull-Rom/Hermite 样条插值与编辑器 Gizmos 绘制。
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public class HermiteSpline : MonoBehaviour, ISplineCurve
{
    public bool closed;
    public List<Transform> points;

    // RVA: 0x1808FB4
    public Vector3 Interpolate(float t)
    {
        switch (points.Count)
        {
            case 0:
                return Vector3.zero;
            case 1:
                return points[0].position;
            case 2:
                return Vector3.Lerp(points[0].position, points[1].position, t);
            case 3:
                return points[1].position;
            default:
                return Hermite(t);
        }
    }

    // RVA: 0x18092D4
    public void InsertControlPoint(int index, Transform point)
    {
        if (index < points.Count)
        {
            points.Insert(index, point);
        }
        else
        {
            points.Add(point);
        }
    }

    // RVA: 0x1809370
    public void RemoveControlPoint(int index)
    {
        points.RemoveAt(index);
    }

    // RVA: 0x18093D8
    public void SetControlPoint(int index, Transform point)
    {
        points[index] = point;
    }

    // RVA: 0x180917C
    private Vector3 Hermite(float t)
    {
        int count = points.Count - (closed ? 0 : 3);
        float scaled = count * t;
        int index = Mathf.Min(Mathf.FloorToInt(scaled), count - 1);
        float u = scaled - index;
        Vector3 p0 = GetPointByIndex(index);
        Vector3 p1 = GetPointByIndex(index + 1);
        Vector3 p2 = GetPointByIndex(index + 2);
        Vector3 p3 = GetPointByIndex(index + 3);
        return Interpolate(p0, p1, p2, p3, u);
    }

    // RVA: 0x18094E4
    private Vector3 Interpolate(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float u)
    {
        float u2 = u * u;
        float u3 = u2 * u;
        return 0.5f * ((-a + 3f * b - 3f * c + d) * u3
            + (2f * a - 5f * b + 4f * c - d) * u2
            + (-a + c) * u
            + 2f * b);
    }

    // RVA: 0x1809448
    private Vector3 GetPointByIndex(int i)
    {
        if (i < 0)
        {
            i = points.Count + i;
        }
        i %= points.Count;
        return points[i].position;
    }

    // RVA: 0x1809838
    private void OnDrawGizmos()
    {
        if (points.Count < 1)
        {
            return;
        }
        Vector3 start = Interpolate(0f);
        Gizmos.DrawIcon(start, "spline/start.png");
        Vector3 end = Interpolate(1f);
        Gizmos.DrawIcon(end, "spline/end.png");
        Vector3 prev = start;
        float t = 0f;
        while (t + 0.015625f <= 1f)
        {
            t += 0.015625f;
            Vector3 current = Interpolate(t);
            Gizmos.color = Color.Lerp(Color.green, Color.red, t);
            Gizmos.DrawLine(prev, current);
            prev = current;
        }
    }

    // RVA: 0x18099C0
    public HermiteSpline()
    {
        points = new List<Transform>();
    }
}
