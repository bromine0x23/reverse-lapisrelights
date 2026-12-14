// Lapis Re:Lights 1.5.0 | Assembly-CSharp.dll | IDA ARM64: spring-jobs.json
using UnityEngine;

public static class TriAngleUtil
{
    public static readonly float Epsilon;

    // RVA: 0x1455900
    public static float DisPoint2Line(Vector3 point, Vector3 linePoint1, Vector3 linePoint2)
    {
        Vector3 offset = point - linePoint1;
        Vector3 projection = Vector3.Project(offset, linePoint2 - linePoint1);
        float a = Vector3.Magnitude(offset);
        float b = Vector3.Magnitude(projection);
        return Mathf.Sqrt(a * a - b * b);
    }

    // RVA: 0x1455A9C
    public static float DisPoint2Surface(Vector3 point, Plane plane)
    {
        return plane.GetDistanceToPoint(point);
    }

    // RVA: 0x1455AC8
    public static bool IsInTriAngle(Vector3 point, Vector3 a, Vector3 b, Vector3 c, Plane plane)
    {
        Vector3 p = plane.ClosestPointOnPlane(point);
        Vector3 pa = a - p, pb = b - p, pc = c - p;
        Vector3 ab = Vector3.Cross(pa, pb);
        Vector3 bc = Vector3.Cross(pb, pc);
        Vector3 ca = Vector3.Cross(pc, pa);
        return (Vector3.Dot(ab, bc) > 0) & (Vector3.Dot(ab, ca) > 0) & (Vector3.Dot(bc, ca) > 0);
    }

    // RVA: 0x1455D54
    public static float DistancePoint2Line(Vector3 point, Vector3 linePoint1, Vector3 linePoint2)
    {
        float projection = Vector3.Dot(point - linePoint1, (linePoint1 - linePoint2).normalized);
        return Mathf.Sqrt((point - linePoint1).sqrMagnitude - projection * projection);
    }

    // RVA: 0x1455F00
    public static float GetRadius(float p0Radius, float p1Radius, float comp)
    {
        return p0Radius - (p0Radius - p1Radius) * (1f - comp);
    }

    // RVA: 0x1455F18
    public static bool Intersect(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 line0, Vector3 line1)
    {
        Vector2 a = new Vector2(p1.x, p1.z);
        Vector2 b = new Vector2(p2.x, p2.z);
        Vector2 c = new Vector2(p3.x, p3.z);
        Vector2 start = new Vector2(line0.x, line0.z);
        Vector2 end = new Vector2(line1.x, line1.z);
        return FasterLineSegmentIntersection(a, b, start, end)
             | FasterLineSegmentIntersection(b, c, start, end)
             | FasterLineSegmentIntersection(c, a, start, end);
    }

    // RVA: 0x1456128
    public static bool FasterLineSegmentIntersection(Vector2 line1point1, Vector2 line1point2,
        Vector2 line2point1, Vector2 line2point2)
    {
        Vector2 a = line1point2 - line1point1;
        Vector2 b = line2point1 - line2point2;
        Vector2 c = line1point1 - line2point1;
        float d = a.y * b.x - a.x * b.y;
        if (d == 0f) return false;
        float s = b.y * c.x - b.x * c.y;
        float t = a.x * c.y - a.y * c.x;
        if (d > 0f) return t <= d && t >= 0f && s >= 0f && s <= d;
        return t >= d && t <= 0f && s <= 0f && s >= d;
    }

    // RVA: 0x14562A4
    public static void ConstraintAngle(out Vector3 outAngle, ref Vector3 angles, ref Vector3 baseAngles,
        ref Vector3 min, ref Vector3 max)
    {
        outAngle = angles;
        float x = Mathf.DeltaAngle(baseAngles.x, angles.x);
        if (x < min.x) outAngle.x = min.x + baseAngles.x;
        if (x > max.x) outAngle.x = max.x + baseAngles.x;
        float y = Mathf.DeltaAngle(baseAngles.y, angles.y);
        if (y < min.y) outAngle.y = min.y + baseAngles.y;
        if (y > max.y) outAngle.y = max.y + baseAngles.y;
        float z = Mathf.DeltaAngle(baseAngles.z, angles.z);
        if (z < min.z) outAngle.z = min.z + baseAngles.z;
        if (z > max.z) outAngle.z = max.z + baseAngles.z;
    }

    // RVA: 0x1456444
    public static float TruncateAngle(float angle, float baseAngle, float min, float max)
    {
        float delta = Mathf.DeltaAngle(baseAngle, angle);
        if (delta < min) return baseAngle + min;
        if (delta > max) return baseAngle + max;
        return angle;
    }

    // RVA: 0x14564F0
    public static CollisionResult? CheckForRadiusEx(CollisionResult currentResult, Vector3 p1, Vector3 p2,
        Vector3 p3, Vector3 colliderVec, Vector3 colliderSlibVec, float colliderRad, float colliderSlibRad, float rad)
    {
        Plane plane = new Plane(p1, p2, p3);
        Vector3 a = plane.ClosestPointOnPlane(colliderVec);
        Vector3 b = plane.ClosestPointOnPlane(colliderSlibVec);
        float d0 = plane.GetDistanceToPoint(colliderVec);
        float d1 = plane.GetDistanceToPoint(colliderSlibVec);
        float aDist = DistancePoint2Line(a, p2, p3);
        float bDist = DistancePoint2Line(b, p2, p3);
        float comp = bDist / (aDist + bDist);
        float distance = d0 - (d0 - d1) * (1f - comp);
        float radius = GetRadius(colliderRad, colliderSlibRad, comp) + rad;
        if (distance >= radius) return null;
        currentResult.isCross = false;
        currentResult.hitPoint = Vector3.zero;
        currentResult.overDistance = radius - distance;
        currentResult.plane = plane;
        return currentResult;
    }

    // RVA: 0x14567F0
    public static bool IsInTriAngleOnSide(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 colliderVec,
        Vector3 colliderSlibVec, float cRad, float sRad)
    {
        // IDA 0x14567F0：射线方向由 colliderSlibVec - colliderVec 归一化，cRad/sRad 参数未参与计算。
        Vector3 e1 = p2 - p1, e2 = p3 - p1;
        Vector3 direction = (colliderSlibVec - colliderVec).normalized;
        Vector3 h = Vector3.Cross(direction, e2);
        float det = Vector3.Dot(e1, h);
        if (det > -Epsilon && det < Epsilon) return false;
        Vector3 normal = Vector3.Cross(e2, e1);
        float a = Vector3.Dot(colliderVec - p1, normal);
        float b = Vector3.Dot(colliderSlibVec - p1, normal);
        if ((a < 0f && b < 0f) || (a > 0f && b > 0f)) return true;
        float inv = 1f / det;
        Vector3 offset = colliderVec - p1;
        float u = inv * Vector3.Dot(offset, h);
        if (u < 0f || u > 1f) return true;
        Vector3 q = Vector3.Cross(offset, e1);
        float v = inv * Vector3.Dot(direction, q);
        if (v < 0f || u + v > 1f) return true;
        return inv * Vector3.Dot(e2, q) <= Epsilon;
    }

    // RVA: 0x1456C3C
    static TriAngleUtil()
    {
        Epsilon = float.Epsilon; // 0x00000001
    }
}
