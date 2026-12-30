// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ScenarioPostion / MapAnimator
//  来源：dump_model.json + IDA ARM64（smallbatch5.json）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public class ScenarioPostion : ReferenceObject
{
    public string Description;   // 0x20

    // RVA: 0x1B86AC4
    public override Color color
    {
        get { return Color.blue; }
    }

    // RVA: 0x1B86ACC
    protected override void OnDrawGizmos()
    {
        Gizmos.color = color;
        Gizmos.DrawSphere(transform.position, 0.05f);
    }

    // RVA: 0x1B86B24
    public ScenarioPostion() : base() { }
}

public abstract class MapAnimator : MonoBehaviour
{
    [System.Serializable] public class AnimClip
    {
        public string Name;      // 0x10
        public Texture2D Data;   // 0x18
        public float Length;     // 0x20

        // RVA: 0x1F85458
        public AnimClip()
        {
            Length = 1f;
        }
    }

    [System.NonSerialized] protected int CurrentIndex;                       // 0x18
    public List<AnimClip> animMaps;                   // 0x20

    public AnimClip Current
    {
        // RVA: 0x1F85368
        get
        {
            if (animMaps.Count < 1) return null;
            return animMaps[CurrentIndex];
        }
    }

    public abstract void SetAnimLength(float length);
    public abstract void SetAnimOffset(float offset);
    public abstract void RandomeAnimOffset();
    public abstract void Play(string ClipName);

    // RVA: 0x1F853E8
    protected MapAnimator() : base()
    {
        animMaps = new List<AnimClip>();
    }
}
