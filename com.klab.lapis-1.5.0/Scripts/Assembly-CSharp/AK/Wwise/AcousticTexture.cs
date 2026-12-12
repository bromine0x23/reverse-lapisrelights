// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AK.Wwise.AcousticTexture（声学材质包装）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;

namespace AK.Wwise
{
    [Serializable]
    public class AcousticTexture : BaseType
    {
        public WwiseAcousticTextureReference WwiseObjectReference;   // 0x20

        // RVA: 0x1629324
        public override WwiseObjectReference ObjectReference
        {
            get { return WwiseObjectReference; }
            // RVA: 0x162932C
            set { WwiseObjectReference = value as WwiseAcousticTextureReference; }
        }

        // RVA: 0x16293BC
        public override WwiseObjectType WwiseObjectType
        {
            get { return WwiseObjectType.AcousticTexture; }
        }

        // RVA: 0x16293C4
        public AcousticTexture()
        {
        }
    }
}
