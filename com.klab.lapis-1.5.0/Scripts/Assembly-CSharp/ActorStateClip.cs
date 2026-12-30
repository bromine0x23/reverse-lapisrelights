// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ActorStateClip
//  来源：dump_model.json + IDA ARM64（0x163B990 / 0x163B998）
// =============================================================================

using System;
using System.Collections.Generic;
using TimeLine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class ActorStateClip : Clip
{
    public SceneReference Postion;          // 0x38
    public float MoveTime;                  // 0x40
    public eFaceExpression expression;      // 0x44
    public string expressionEffect;         // 0x48
    public bool expressionMouth;            // 0x50
    public SceneReference LookAt;           // 0x58
    public float LookWeight;                // 0x60
    public int EquipAvatar;                 // 0x64
    public int UnequipAvatar;               // 0x68
    public float Size;                      // 0x6C
    public bool SetHeight;                  // 0x70
    public float footheight;                // 0x74
    public string Emoji;                    // 0x78
    public bool IsMarryBerry;               // 0x80
    public List<AnimationClip> PlayAnims;   // 0x88
    public AnimationClip LoopAnimation;     // 0x90

    public override ClipCaps clipCaps
    {
        // RVA: 0x163B990
        get { return ClipCaps.Blending; }
    }

    // RVA: 0x163B998
    public override Playable CreatePlayable(PlayableGraph graph, GameObject go)
    {
        ScriptPlayable<ActorStateBehaviour> playable =
            ScriptPlayable<ActorStateBehaviour>.Create(graph, 0);
        SetContext(playable.GetBehaviour());
        return playable;
    }

    // RVA: 0x163BA74
    public ActorStateClip() : base()
    {
        Postion = new SceneReference();
        MoveTime = 0.5f;
        expression = eFaceExpression.UNKNOWN;
        LookAt = new SceneReference();
        LookWeight = 0.2f;
        Size = 1f;
        footheight = 0.03f;
        PlayAnims = new List<AnimationClip>();
    }
}
