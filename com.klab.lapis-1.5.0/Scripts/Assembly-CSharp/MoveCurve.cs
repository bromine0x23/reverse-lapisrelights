// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  MoveCurve
//  来源：dump_model.json + IDA ARM64（0x169E5A8 / 0x169E6B4 / 0x169E7D4）
// =============================================================================

using Oz.GameFramework.Runtime.Resource;
using UnityEngine;

[System.Serializable] public class MoveCurve : ScriptableObject
{
    public float duration;              // 0x18
    public AnimationCurve moveCurve;    // 0x20

    // RVA: 0x169E5A8
    public Vector3 Move(Vector3 start, Vector3 end, float time)
    {
        float t = Mathf.InverseLerp(0f, duration, time);
        return Vector3.Lerp(start, end, moveCurve.Evaluate(t));
    }

    // RVA: 0x169E6B4
    public static Vector3 Move(AssetRef curveAsset, Vector3 start, Vector3 end, float time)
    {
        if (curveAsset == null)
        {
            return Vector3.zero;
        }

        MoveCurve curve = (MoveCurve)curveAsset.Asset;
        return curve.Move(start, end, time);
    }

    // RVA: 0x169E7D4
    public static float Duration(AssetRef curveAsset)
    {
        if (curveAsset == null)
        {
            return 0f;
        }

        MoveCurve curve = (MoveCurve)curveAsset.Asset;
        return curve.duration;
    }

    // RVA: 0x169E868
    public MoveCurve() { }
}
