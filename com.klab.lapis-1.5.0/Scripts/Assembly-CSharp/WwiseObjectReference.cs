// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  WwiseObjectReference（Wwise 对象引用基类，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  说明：dump 中的 [AkShowOnly] 仅为编辑器展示属性，未还原；序列化字段完整保留。
// =============================================================================

using System;
using UnityEngine;

public abstract class WwiseObjectReference : ScriptableObject
{
    [SerializeField] private string objectName;   // 0x18
    [SerializeField] private uint id;             // 0x20
    [SerializeField] private string guid;         // 0x28

    // RVA: 0x2C77324
    public System.Guid Guid
    {
        get
        {
            if (string.IsNullOrEmpty(guid))        // 0x2C77364
            {
                return System.Guid.Empty;          // 0x2C7739C
            }

            return new System.Guid(guid);          // 0x2C773B0
        }
    }

    // RVA: 0x2C773C8
    public string ObjectName
    {
        get { return objectName; }
    }

    // RVA: 0x2C773D0
    public virtual string DisplayName
    {
        get { return objectName; }
    }

    // RVA: 0x2C773D8
    public uint Id
    {
        get { return id; }
    }

    public abstract WwiseObjectType WwiseObjectType { get; }

    // RVA: 0x2C771D8
    protected WwiseObjectReference()
    {
        objectName = string.Empty;   // 0x2C77228
        guid = string.Empty;         // 0x2C77234
    }
}
