// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkAmbient（Wwise 环境音/多位置事件组件，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Wwise/AkAmbient")]
public class AkAmbient : AkEvent
{
    public static Dictionary<uint, AkMultiPosEvent> multiPosEventTree;   // 0x0

    public AkMultiPositionType MultiPositionType;          // 0x88
    public MultiPositionTypeLabel multiPositionTypeLabel;  // 0x8C
    public AkAmbientLargeModePositioner[] LargeModePositions;   // 0x90
    [UnityEngine.SerializeField] public List<Vector3> multiPositionArray;               // 0x98

    // RVA: 0x163C640
    private void OnEnable()
    {
        if (multiPositionTypeLabel != MultiPositionTypeLabel.MultiPosition_Mode)   // 0x163C684
        {
            return;
        }

        AkAmbientLargeModePositioner[] positioners =
            gameObject.GetComponents<AkAmbientLargeModePositioner>();   // 0x163C6A8

        for (int i = 0; i < positioners.Length; i++)   // 0x163C6C4
        {
            positioners[i].enabled = false;            // 0x163C6E0
        }

        AkMultiPosEvent eventPosList;
        if (multiPosEventTree.TryGetValue(data.Id, out eventPosList))   // 0x163C74C
        {
            if (!eventPosList.list.Contains(this))                      // 0x163C774
            {
                eventPosList.list.Add(this);                            // 0x163C79C
            }
        }
        else
        {
            eventPosList = new AkMultiPosEvent();                       // 0x163C7BC
            eventPosList.list.Add(this);                                // 0x163C7E0
            multiPosEventTree.Add(data.Id, eventPosList);               // 0x163C834
        }

        AkPositionArray positions = BuildMultiDirectionArray(eventPosList);   // 0x163C83C
        AkSoundEngine.SetMultiplePositions(eventPosList.list[0].gameObject, positions,
            (ushort)positions.Count, MultiPositionType);                       // 0x163C8BC
    }

    // RVA: 0x163C8E4
    public AkPositionArray BuildMultiDirectionArray(AkMultiPosEvent eventPosList)
    {
        AkPositionArray positions = new AkPositionArray((uint)eventPosList.list.Count);   // 0x163C95C

        for (int i = 0; i < eventPosList.list.Count; i++)   // 0x163C96C
        {
            AkAmbient ambient = eventPosList.list[i];       // 0x163C990
            positions.Add(ambient.transform.position,
                ambient.transform.forward,
                ambient.transform.up);                      // 0x163CA68
        }

        return positions;   // 0x163CA7C
    }

    // RVA: 0x163CAA4
    protected override void Start()
    {
        base.Start();   // 0x163CAE4

        switch (multiPositionTypeLabel)   // 0x163CAE8
        {
            case MultiPositionTypeLabel.Simple_Mode:   // 0
                AkAmbientLargeModePositioner[] positioners =
                    gameObject.GetComponents<AkAmbientLargeModePositioner>();   // 0x163CB14
                for (int i = 0; i < positioners.Length; i++)
                {
                    positioners[i].enabled = true;   // 0x163CB4C
                }
                break;

            case MultiPositionTypeLabel.Large_Mode:    // 1
                AkAmbientLargeModePositioner[] largePositioners =
                    gameObject.GetComponents<AkAmbientLargeModePositioner>();   // 0x163CB8C
                for (int i = 0; i < largePositioners.Length; i++)
                {
                    largePositioners[i].enabled = false;   // 0x163CBC4
                }

                AkPositionArray positions = BuildAkPositionArray();   // 0x163CBDC
                AkSoundEngine.SetMultiplePositions(gameObject, positions,
                    (ushort)positions.Count, MultiPositionType);      // 0x163CC40
                break;
        }
    }

    // RVA: 0x163CC54
    private AkPositionArray BuildAkPositionArray()
    {
        List<AkAmbientLargeModePositioner> validPositions =
            new List<AkAmbientLargeModePositioner>();   // 0x163CCC4

        for (int i = 0; i < LargeModePositions.Length; i++)   // 0x163CCEC
        {
            AkAmbientLargeModePositioner positioner = LargeModePositions[i];   // 0x163CD08
            if (positioner != null && !validPositions.Contains(positioner))    // 0x163CD2C / 0x163CD58
            {
                validPositions.Add(positioner);   // 0x163CD80
            }
        }

        AkPositionArray positions = new AkPositionArray((uint)validPositions.Count);   // 0x163CDB8

        for (int i = 0; i < validPositions.Count; i++)   // 0x163CDCC
        {
            positions.Add(validPositions[i].Position,
                validPositions[i].Forward,
                validPositions[i].Up);   // 0x163CE7C
        }

        return positions;
    }

    // RVA: 0x163CED0
    private void OnDisable()
    {
        if (multiPositionTypeLabel != MultiPositionTypeLabel.MultiPosition_Mode)   // 0x163CF0C
        {
            return;
        }

        AkMultiPosEvent eventPosList = multiPosEventTree[data.Id];   // 0x163CF68

        if (eventPosList.list.Count == 1)   // 0x163CF80
        {
            multiPosEventTree.Remove(data.Id);   // 0x163CFE0
        }
        else
        {
            eventPosList.list.Remove(this);      // 0x163D004

            AkPositionArray positions = BuildMultiDirectionArray(eventPosList);   // 0x163D00C
            AkSoundEngine.SetMultiplePositions(eventPosList.list[0].gameObject, positions,
                (ushort)positions.Count, MultiPositionType);                      // 0x163D090
        }
    }

    // RVA: 0x163D098
    public override void HandleEvent(GameObject in_gameObject)
    {
        if (multiPositionTypeLabel != MultiPositionTypeLabel.MultiPosition_Mode)   // 0x163D0DC
        {
            base.HandleEvent(in_gameObject);   // 0x163D17C
            return;
        }

        AkMultiPosEvent eventPosList = multiPosEventTree[data.Id];   // 0x163D138
        if (eventPosList.eventIsPlaying)   // 0x163D148
        {
            return;
        }

        GameObject go = eventPosList.list[0].gameObject;   // 0x163D1B0
        eventPosList.eventIsPlaying = true;                // 0x163D188
        soundEmitterObject = go;                           // 0x163D1C0

        if (enableActionOnEvent)   // 0x163D1C4
        {
            data.ExecuteAction(go, actionOnEventType,
                (int)(transitionDuration * 1000f), curveInterpolation);   // 0x163D1F8
        }
        else
        {
            playingId = data.Post(go, 1u,
                new AkCallbackManager.EventCallback(eventPosList.FinishedPlaying), null);   // 0x163D240
        }
    }

    // RVA: 0x163D250
    public void OnDrawGizmosSelected()
    {
        Gizmos.DrawIcon(transform.position, "WwiseAudioSpeaker.png", false);   // 0x163D2B8
    }

    // RVA: 0x163D32C
    public AkAmbient()
    {
        MultiPositionType = AkMultiPositionType.MultiPositionType_MultiSources;   // 0x163D334（写入 1）
    }

    // RVA: 0x163D33C
    static AkAmbient()
    {
        multiPosEventTree = new Dictionary<uint, AkMultiPosEvent>();   // 0x163D3A0
    }
}
