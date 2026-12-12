// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTriggerBase（Wwise 触发器基类，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  已还原：GetAllDerivedTypes、ctor、嵌套 Trigger 委托。
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class AkTriggerBase : MonoBehaviour
{
    public delegate void Trigger(GameObject in_gameObject);

    public Trigger triggerDelegate;   // 0x18

    // RVA: 0x1CBBD4C
    public static Dictionary<uint, string> GetAllDerivedTypes()
    {
        Dictionary<uint, string> derivedTypes = new Dictionary<uint, string>();   // 0x1CBBDAC

        Type baseType = typeof(AkTriggerBase);                    // 0x1CBBDE4
        Type[] types = baseType.Assembly.GetTypes();              // 0x1CBBDF4 / 0x1CBBE10

        for (int i = 0; i < types.Length; i++)                    // 0x1CBBE20
        {
            Type type = types[i];

            if (!type.IsClass)                                    // 0x1CBBE54
            {
                continue;
            }

            if (type.IsSubclassOf(baseType)                       // 0x1CBBE80
                || (baseType.IsAssignableFrom(type) && type != baseType))   // 0x1CBBF0C / 0x1CBBF48
            {
                derivedTypes.Add(AkUtilities.ShortIDGenerator.Compute(type.Name), type.Name);   // 0x1CBBEE4
            }
        }

        // 内置 Unity 消息在 triggerTypes 中也要有映射。
        derivedTypes.Add(AkUtilities.ShortIDGenerator.Compute("Awake"), "Awake");       // 0x1CBBFAC
        derivedTypes.Add(AkUtilities.ShortIDGenerator.Compute("Start"), "Start");       // 0x1CBBFD0
        derivedTypes.Add(AkUtilities.ShortIDGenerator.Compute("Destroy"), "Destroy");   // 0x1CBBFF4

        return derivedTypes;
    }

    // RVA: 0x1CBC168
    protected AkTriggerBase()
    {
    }
}
