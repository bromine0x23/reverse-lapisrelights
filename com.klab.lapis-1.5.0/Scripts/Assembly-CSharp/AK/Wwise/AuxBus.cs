// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AK.Wwise.AuxBus（AuxBus 包装）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;

namespace AK.Wwise
{
    [Serializable]
    public class AuxBus : BaseType
    {
        public WwiseAuxBusReference WwiseObjectReference;   // 0x20

        // RVA: 0x16293D4
        public override WwiseObjectReference ObjectReference
        {
            get { return WwiseObjectReference; }
            // RVA: 0x16293DC
            set { WwiseObjectReference = value as WwiseAuxBusReference; }
        }

        // RVA: 0x162946C
        public override WwiseObjectType WwiseObjectType
        {
            get { return WwiseObjectType.AuxBus; }
        }

        // RVA: 0x1629474
        public AuxBus()
        {
        }
    }
}
