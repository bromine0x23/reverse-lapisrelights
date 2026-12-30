// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  点云手势：PointCloudGesture / PointCloudRegognizer / GestureNormalizer
//  来源：dump_model.json + IDA ARM64（pointcloud.json）
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

public class PointCloudGesture : DiscreteGesture
{
    public List<PointCloudRegognizer.Point> RawPoints = new List<PointCloudRegognizer.Point>(64);
    public List<PointCloudRegognizer.Point> NormalizedPoints = new List<PointCloudRegognizer.Point>(64);
    public PointCloudGestureTemplate RecognizedTemplate;        // 0xC8
    public float MatchDistance;                                 // 0xD0
    public float MatchScore;                                    // 0xD4

    // RVA: 0x153BBB0
    public PointCloudGesture() : base() { }
}

public class PointCloudRegognizer : DiscreteGestureRecognizer<PointCloudGesture>
{
    [System.Serializable] public struct Point
    {
        public int StrokeId;
        public Vector2 Position;

        // RVA: 0x153C934
        public Point(int strokeId, Vector2 pos)
        {
            StrokeId = strokeId;
            Position = pos;
        }

        // RVA: 0x153E198
        public Point(int strokeId, float x, float y)
        {
            StrokeId = strokeId;
            Position = new Vector2(x, y);
        }
    }

    private class NormalizedTemplate
    {
        public PointCloudGestureTemplate Source;          // 0x10
        public List<Point> Points;                        // 0x18

        // RVA: 0x153C940
        public NormalizedTemplate() { }
    }

    private class GestureNormalizer
    {
        private List<Point> normalizedPoints;   // 0x10
        private List<Point> pointBuffer;        // 0x18

        // RVA: 0x153C544
        public GestureNormalizer()
        {
            normalizedPoints = new List<Point>();
            pointBuffer = new List<Point>();
        }

        // RVA: 0x153C900
        public List<Point> Apply(List<Point> inputPoints, int normalizedPointsCount)
        {
            normalizedPoints = Resample(inputPoints, normalizedPointsCount);
            Scale(normalizedPoints);
            TranslateToOrigin(normalizedPoints);
            return normalizedPoints;
        }

        // RVA: 0x153D858
        private List<Point> Resample(List<Point> points, int normalizedPointsCount)
        {
            float interval = PathLength(points) / (normalizedPointsCount - 1);

            normalizedPoints.Clear();
            normalizedPoints.Add(points[0]);

            pointBuffer.Clear();
            pointBuffer.AddRange(points);

            float dist = 0f;

            for (int i = 1; i < pointBuffer.Count; i++)
            {
                Point prev = pointBuffer[i - 1];
                Point curr = pointBuffer[i];

                if (curr.StrokeId == prev.StrokeId)
                {
                    float d = Vector2.Distance(prev.Position, curr.Position);

                    if (dist + d > interval)
                    {
                        float t = (interval - dist) / d;
                        Vector2 pos = Vector2.Lerp(prev.Position, curr.Position, t);
                        Point sample = new Point(prev.StrokeId, pos);

                        normalizedPoints.Add(sample);
                        pointBuffer.Insert(i, sample);
                        dist = 0f;
                    }
                    else
                    {
                        dist += d;
                    }
                }
            }

            if (normalizedPoints.Count == normalizedPointsCount - 1)
                normalizedPoints.Add(pointBuffer[pointBuffer.Count - 1]);

            return normalizedPoints;
        }

        // RVA: 0x153DEDC
        private static float PathLength(List<Point> points)
        {
            float length = 0f;
            for (int i = 1; i < points.Count; i++)
            {
                if (points[i].StrokeId == points[i - 1].StrokeId)
                    length += Vector2.Distance(points[i - 1].Position, points[i].Position);
            }
            return length;
        }

        // RVA: 0x153DB48
        private static void Scale(List<Point> points)
        {
            Vector2 min = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
            Vector2 max = new Vector2(float.NegativeInfinity, float.NegativeInfinity);

            for (int i = 0; i < points.Count; i++)
            {
                Vector2 p = points[i].Position;
                min = new Vector2(Mathf.Min(min.x, p.x), Mathf.Min(min.y, p.y));
                max = new Vector2(Mathf.Max(max.x, p.x), Mathf.Max(max.y, p.y));
            }

            float scale = 1f / Mathf.Max(max.x - min.x, max.y - min.y);
            for (int i = 0; i < points.Count; i++)
            {
                Point p = points[i];
                p.Position = (p.Position - min) * scale;
                points[i] = p;
            }
        }

        // RVA: 0x153DDB4
        private static void TranslateToOrigin(List<Point> points)
        {
            Vector2 centroid = Centroid(points);
            for (int i = 0; i < points.Count; i++)
            {
                Point p = points[i];
                p.Position -= centroid;
                points[i] = p;
            }
        }

        // RVA: 0x153E05C
        private static Vector2 Centroid(List<Point> points)
        {
            Vector2 sum = Vector2.zero;
            for (int i = 0; i < points.Count; i++) sum += points[i].Position;
            return sum / points.Count;
        }
    }

    public float MinDistanceBetweenSamples;   // 0x70
    public float MaxMatchDistance;            // 0x74
    public List<PointCloudGestureTemplate> Templates;   // 0x78
    private GestureNormalizer normalizer;               // 0x80
    private List<NormalizedTemplate> normalizedTemplates; // 0x88
    private static bool[] matched;
    private PointCloudGesture debugLastGesture;                 // 0x90
    private NormalizedTemplate debugLastMatchedTemplate;        // 0x98

    private const int NormalizedPointCount = 32;
    private const float gizmoSphereRadius = 0.01f;

    // RVA: 0x153C408
    protected override void Awake()
    {
        base.Awake();
        normalizer = new GestureNormalizer();
        normalizedTemplates = new List<NormalizedTemplate>();
        foreach (PointCloudGestureTemplate template in Templates) AddTemplate(template);
    }

    // RVA: 0x153C79C
    private NormalizedTemplate FindNormalizedTemplate(PointCloudGestureTemplate template)
    {
        // RVA: 0x153C860 / 0x153D7D0（闭包构造器和谓词）
        return normalizedTemplates.Find(t => t.Source == template);
    }

    // RVA: 0x153C868
    private List<Point> Normalize(List<Point> points)
    {
        return new List<Point>(normalizer.Apply(points, NormalizedPointCount));
    }

    // RVA: 0x153C5D8
    public bool AddTemplate(PointCloudGestureTemplate template)
    {
        if (FindNormalizedTemplate(template) != null)
        {
            Debug.LogWarning("The PointCloud template " + template.name + " is already present in the list");
            return false;
        }

        List<Point> points = new List<Point>();
        for (int i = 0; i < template.PointCount; i++)
            points.Add(new Point(template.GetStrokeId(i), template.GetPosition(i)));

        NormalizedTemplate nt = new NormalizedTemplate();
        nt.Source = template;
        nt.Points = Normalize(points);
        normalizedTemplates.Add(nt);
        return true;
    }

    // RVA: 0x153C948
    protected override void OnBegin(PointCloudGesture gesture, FingerGestures.IFingerList touches)
    {
        gesture.StartPosition = touches.GetAverageStartPosition();
        gesture.Position = touches.GetAveragePosition();
        gesture.RawPoints.Clear();
        gesture.RawPoints.Add(new Point(0, gesture.Position));
    }

    // RVA: 0x153CAAC
    private bool RecognizePointCloud(PointCloudGesture gesture)
    {
        debugLastGesture = gesture;
        gesture.RecognizedTemplate = null;
        gesture.MatchDistance = gesture.MatchScore = 0f;
        gesture.NormalizedPoints.Clear();
        if (gesture.RawPoints.Count < 2) return false;
        gesture.NormalizedPoints.AddRange(normalizer.Apply(gesture.RawPoints, NormalizedPointCount));

        float bestDistance = float.PositiveInfinity;
        for (int i = 0; i < normalizedTemplates.Count; i++)
        {
            NormalizedTemplate t = normalizedTemplates[i];
            float d = GreedyCloudMatch(gesture.NormalizedPoints, t.Points);
            if (d < bestDistance)
            {
                bestDistance = d;
                gesture.RecognizedTemplate = t.Source;
                debugLastMatchedTemplate = t;
            }
        }

        if (gesture.RecognizedTemplate != null)
        {
            gesture.MatchDistance = bestDistance;
            gesture.MatchScore = Mathf.Max((MaxMatchDistance - bestDistance) / MaxMatchDistance, 0f);
        }
        return gesture.MatchScore > 0f;
    }

    // RVA: 0x153CC7C
    private float GreedyCloudMatch(List<Point> points, List<Point> refPoints)
    {
        float minDistance = float.PositiveInfinity;
        int step = Mathf.FloorToInt(Mathf.Abs(Mathf.Sqrt(points.Count)));

        for (int i = 0; i < points.Count; i += step)
        {
            float d1 = CloudDistance(points, refPoints, i);
            float d2 = CloudDistance(refPoints, points, i);
            minDistance = Mathf.Min(minDistance, d1, d2);
        }

        return minDistance;
    }

    // RVA: 0x153CE2C
    private static float CloudDistance(List<Point> points1, List<Point> points2, int startIndex)
    {
        int count = points1.Count;
        ResetMatched(count);

        float sum = 0f;
        int i = startIndex;

        do
        {
            int index = -1;
            float min = float.PositiveInfinity;

            for (int j = 0; j < count; j++)
            {
                if (matched[j]) continue;

                float d = Vector2.Distance(points1[i].Position, points2[j].Position);
                if (d < min)
                {
                    min = d;
                    index = j;
                }
            }

            matched[index] = true;
            sum += min;
            i = (i + 1) % points1.Count;
        }
        while (i != startIndex);

        return sum;
    }

    // RVA: 0x153D080
    private static void ResetMatched(int count)
    {
        if (matched.Length < count) matched = new bool[count];
        for (int i = 0; i < count; i++) matched[i] = false;
    }

    // RVA: 0x153D1B4
    protected override GestureRecognitionState OnRecognize(PointCloudGesture gesture, FingerGestures.IFingerList touches)
    {
        if (touches.Count != RequiredFingerCount)
            return touches.Count < RequiredFingerCount && RecognizePointCloud(gesture)
                ? GestureRecognitionState.Recognized
                : GestureRecognitionState.Failed;

        gesture.Position = touches.GetAveragePosition();
        Vector2 delta = gesture.Position - gesture.RawPoints[gesture.RawPoints.Count - 1].Position;
        if (Vector2.SqrMagnitude(delta) > MinDistanceBetweenSamples * MinDistanceBetweenSamples)
            gesture.RawPoints.Add(new Point(0, gesture.Position));
        return GestureRecognitionState.InProgress;
    }

    // RVA: 0x153D45C
    public override string GetDefaultEventMessageName() { return "OnCustomGesture"; }

    // RVA: 0x153D4A4
    public void OnDrawGizmosSelected()
    {
        if (debugLastMatchedTemplate != null)
        {
            Gizmos.color = Color.yellow;
            DrawNormalizedPointCloud(debugLastMatchedTemplate.Points, 15f);
        }
        if (debugLastGesture != null)
        {
            Gizmos.color = Color.green;
            DrawNormalizedPointCloud(debugLastGesture.NormalizedPoints, 15f);
        }
    }

    // RVA: 0x153D524
    private void DrawNormalizedPointCloud(List<Point> points, float scale)
    {
        if (points.Count == 0) return;
        Gizmos.DrawWireSphere(scale * points[0].Position, gizmoSphereRadius);
        for (int i = 1; i < points.Count; i++)
        {
            Gizmos.DrawLine(scale * points[i - 1].Position, scale * points[i].Position);
            Gizmos.DrawWireSphere(scale * points[i].Position, gizmoSphereRadius);
        }
    }

    // RVA: 0x153D710
    public PointCloudRegognizer() : base()
    {
        MinDistanceBetweenSamples = 5f;
        MaxMatchDistance = 3.5f;
    }

    // RVA: 0x153D76C
    static PointCloudRegognizer()
    {
        matched = new bool[NormalizedPointCount];
    }
}
