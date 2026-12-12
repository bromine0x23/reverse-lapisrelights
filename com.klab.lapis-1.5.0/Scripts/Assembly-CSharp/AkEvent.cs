// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkEvent（Wwise 事件触发器组件，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  说明：dump 中的 [RequireComponent] 参数不可恢复，未还原。
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Wwise/AkEvent")]
public class AkEvent : AkDragDropTriggerHandler
{
    [Serializable]
    public class CallbackData
    {
        public AK.Wwise.CallbackFlags Flags;   // 0x10
        public string FunctionName;            // 0x18
        public GameObject GameObject;          // 0x20

        // RVA: 0x1FD56D8
        public void CallFunction(AkEventCallbackMsg eventCallbackMsg)
        {
            if ((Flags.value & (uint)eventCallbackMsg.type) != 0 && GameObject)   // 0x1FD5728 / 0x1FD5760
            {
                GameObject.SendMessage(FunctionName, eventCallbackMsg);   // 0x1FD5784
            }
        }

        // RVA: 0x1FD5B9C
        public CallbackData()
        {
        }
    }

    public AkActionOnEventType actionOnEventType;        // 0x2C
    public AkCurveInterpolation curveInterpolation;      // 0x30
    public bool enableActionOnEvent;                     // 0x34
    public AK.Wwise.Event data;                          // 0x38
    public bool useCallbacks;                            // 0x40
    public List<CallbackData> Callbacks;                 // 0x48
    public uint playingId;                               // 0x50
    public GameObject soundEmitterObject;                // 0x58
    public float transitionDuration;                     // 0x60
    private AkEventCallbackMsg EventCallbackMsg;         // 0x68
    [SerializeField] private int eventIdInternal;        // 0x70
    [SerializeField] private byte[] valueGuidInternal;   // 0x78
    [SerializeField] private AkEventCallbackData m_callbackDataInternal;   // 0x80

    // RVA: 0x1FD5588
    protected override AK.Wwise.BaseType WwiseType
    {
        get { return data; }
    }

    // RVA: 0x1FD5590
    protected override void Start()
    {
        if (useCallbacks)   // 0x1FD55C4
        {
            EventCallbackMsg = new AkEventCallbackMsg();   // 0x1FD55E4
            EventCallbackMsg.sender = gameObject;          // 0x1FD55FC
        }

        base.Start();   // 0x1FD5610
    }

    // RVA: 0x1FD5620
    private void Callback(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info)
    {
        EventCallbackMsg.type = in_type;   // 0x1FD5668
        EventCallbackMsg.info = in_info;   // 0x1FD5674

        for (int i = 0; i < Callbacks.Count; i++)   // 0x1FD5684
        {
            Callbacks[i].CallFunction(EventCallbackMsg);   // 0x1FD56B4
        }
    }

    // RVA: 0x1FD579C
    public override void HandleEvent(GameObject in_gameObject)
    {
        GameObject gameObjectToUse = in_gameObject;
        if (!useOtherObject || in_gameObject == null)   // 0x1FD57E0 / 0x1FD5814
        {
            gameObjectToUse = gameObject;               // 0x1FD5824
        }

        soundEmitterObject = gameObjectToUse;   // 0x1FD5830

        if (enableActionOnEvent)   // 0x1FD5834
        {
            data.ExecuteAction(gameObjectToUse, actionOnEventType,
                (int)(transitionDuration * 1000f), curveInterpolation);   // 0x1FD5870
            return;
        }

        if (useCallbacks)   // 0x1FD5874
        {
            int flags = 0;   // 0x1FD588C
            for (int i = 0; i < Callbacks.Count; i++)
            {
                CallbackData callbackData = Callbacks[i];
                if (callbackData.GameObject
                    && !string.IsNullOrEmpty(callbackData.FunctionName))   // 0x1FD591C
                {
                    flags |= (int)callbackData.Flags.value;   // 0x1FD5958
                }
            }

            if (flags != 0)   // 0x1FD596C
            {
                playingId = data.Post(gameObjectToUse, (uint)flags,
                    Callback, null);   // 0x1FD59B8
                return;
            }
        }

        playingId = data.Post(gameObjectToUse);   // 0x1FD59D0
    }

    // RVA: 0x1FD59F4
    public void Stop(int _transitionDuration)
    {
        Stop(_transitionDuration, AkCurveInterpolation.AkCurveInterpolation_Linear);   // 0x1FD59F8
    }

    // RVA: 0x1FD59FC
    public void Stop(int _transitionDuration, AkCurveInterpolation _curveInterpolation)
    {
        data.Stop(soundEmitterObject, _transitionDuration, _curveInterpolation);   // 0x1FD5A18
    }

    [Obsolete]
    // RVA: 0x1FD5A28
    public int eventID
    {
        get { return data == null ? 0 : (int)data.Id; }   // 0x1FD5A34
    }

    [Obsolete]
    // RVA: 0x1FD5A3C
    public byte[] valueGuid
    {
        get
        {
            if (data == null)   // 0x1FD5A7C
            {
                return null;
            }

            return data.ObjectReference.Guid.ToByteArray();   // 0x1FD5AE8
        }
    }

    [Obsolete]
    // RVA: 0x1FD5B00
    public AkEventCallbackData m_callbackData
    {
        get { return m_callbackDataInternal; }
    }

    // RVA: 0x1FD5B08
    public AkEvent()
    {
        curveInterpolation = AkCurveInterpolation.AkCurveInterpolation_Linear;   // 0x1FD5B40
        data = new AK.Wwise.Event();                                            // 0x1FD5B60
        Callbacks = new List<CallbackData>();                                   // 0x1FD5B88
    }
}
