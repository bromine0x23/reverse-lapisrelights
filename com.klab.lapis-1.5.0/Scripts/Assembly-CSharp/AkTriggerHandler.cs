// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTriggerHandler（Wwise 触发器处理器基类，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  已还原：Awake/Start/OnDestroy/DoDestroy/RegisterTriggers/UnregisterTriggers/
//          ctor/cctor。
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class AkTriggerHandler : MonoBehaviour
{
    public const int AWAKE_TRIGGER_ID = 1151176110;
    public const int START_TRIGGER_ID = 1281810935;
    public const int DESTROY_TRIGGER_ID = -358577003;
    public const int ON_ENABLE_TRIGGER_ID = -320808462;
    public const int MAX_NB_TRIGGERS = 32;

    public static Dictionary<uint, string> triggerTypes;   // 0x0
    private bool didDestroy;                               // 0x18
    public List<int> triggerList;                          // 0x20
    public bool useOtherObject;                            // 0x28

    public abstract void HandleEvent(GameObject in_gameObject);

    // RVA: 0x1CBCAC4
    protected virtual void Awake()
    {
        RegisterTriggers(triggerList, new AkTriggerBase.Trigger(HandleEvent));   // 0x1CBCB38
    }

    // RVA: 0x1CBCF90
    protected virtual void Start()
    {
        if (triggerList.Contains(START_TRIGGER_ID))   // 0x1CBCFE0
        {
            HandleEvent(null);                        // 0x1CBD000（虚调用 slot 4）
        }
    }

    // RVA: 0x1CBD014
    protected virtual void OnDestroy()
    {
        if (didDestroy)   // 0x1CBD018
        {
            return;
        }

        DoDestroy();      // 0x1CBD020
    }

    // RVA: 0x1CBD024
    public void DoDestroy()
    {
        UnregisterTriggers(triggerList, new AkTriggerBase.Trigger(HandleEvent));   // 0x1CBD090
        didDestroy = true;                                                         // 0x1CBD098
    }

    // RVA: 0x1CBCB40
    protected void RegisterTriggers(List<int> in_triggerList, AkTriggerBase.Trigger in_delegate)
    {
        foreach (int trigger in in_triggerList)   // 0x1CBCBBC
        {
            // 四个内置 ID 由 Unity 消息直接驱动，不注册触发器组件。
            switch (trigger)
            {
                case AWAKE_TRIGGER_ID:       // 0x1CBCC1C
                case START_TRIGGER_ID:       // 0x1CBCC2C
                case DESTROY_TRIGGER_ID:     // 0x1CBCC30
                case ON_ENABLE_TRIGGER_ID:   // 0x1CBCC40
                    continue;
            }

            string typeName;
            if (!triggerTypes.TryGetValue((uint)trigger, out typeName))   // 0x1CBCC88
            {
                continue;
            }

            Type type = Type.GetType(typeName + ",Assembly-CSharp");   // 0x1CBCCC8
            if (type == null)
            {
                type = Type.GetType(typeName);                         // 0x1CBCCD8
            }

            AkTriggerBase triggerBase = (AkTriggerBase)GetComponent(type);   // 0x1CBCCE8
            if (triggerBase == null)                                        // 0x1CBCD58
            {
                triggerBase = (AkTriggerBase)gameObject.AddComponent(type); // 0x1CBCDCC
            }

            triggerBase.triggerDelegate = (AkTriggerBase.Trigger)Delegate.Combine(
                triggerBase.triggerDelegate, in_delegate);                  // 0x1CBCE20
        }
    }

    // RVA: 0x1CBD0AC
    protected void UnregisterTriggers(List<int> in_triggerList, AkTriggerBase.Trigger in_delegate)
    {
        foreach (int trigger in in_triggerList)   // 0x1CBD180
        {
            switch (trigger)
            {
                case AWAKE_TRIGGER_ID:       // 0x1CBD198
                case START_TRIGGER_ID:       // 0x1CBD1A8
                case DESTROY_TRIGGER_ID:     // 0x1CBD1B0
                case ON_ENABLE_TRIGGER_ID:   // 0x1CBD1B4
                    continue;
            }

            string typeName;
            if (!triggerTypes.TryGetValue((uint)trigger, out typeName))   // 0x1CBD1FC
            {
                continue;
            }

            Type type = Type.GetType(typeName + ",Assembly-CSharp");   // 0x1CBD23C
            if (type == null)
            {
                type = Type.GetType(typeName);                         // 0x1CBD24C
            }

            AkTriggerBase triggerBase = (AkTriggerBase)GetComponent(type);   // 0x1CBD25C
            if (triggerBase != null)                                        // 0x1CBD2C8
            {
                triggerBase.triggerDelegate = (AkTriggerBase.Trigger)Delegate.Remove(
                    triggerBase.triggerDelegate, in_delegate);              // 0x1CBD2E0

                if (triggerBase.triggerDelegate == null)                    // 0x1CBD2E4
                {
                    Destroy(triggerBase);                                   // 0x1CBD334
                }
            }
        }
    }

    // RVA: 0x1CBD428
    protected AkTriggerHandler()
    {
        triggerList = new List<int>();        // 0x1CBD47C
        triggerList.Add(START_TRIGGER_ID);    // 0x1CBD49C
    }

    // RVA: 0x1CBD4BC
    static AkTriggerHandler()
    {
        triggerTypes = AkTriggerBase.GetAllDerivedTypes();   // 0x1CBD4EC
    }
}
