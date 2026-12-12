// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  PurchasedProduct.Isset（字段设置标记）
//  来源：Il2CppDumper 元数据
// =============================================================================

using System;

namespace Jackpot.Billing
{
    public partial class PurchasedProduct
    {
        [Serializable]
        public struct Isset
        {
            public bool Id;              // 0x0
            public bool Type;            // 0x1
            public bool Receipt;         // 0x2
            public bool SignedData;      // 0x3
            public bool Signature;       // 0x4
            public bool OrderId;         // 0x5
            public bool PackageName;     // 0x6
            public bool PurchaseTime;    // 0x7
            public bool PurchaseToken;   // 0x8
            public bool AutoRenewing;    // 0x9
            public bool Acknowledged;    // 0xA
        }
    }
}
