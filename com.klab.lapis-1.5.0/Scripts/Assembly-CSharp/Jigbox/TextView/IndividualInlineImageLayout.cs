// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.TextView.IndividualInlineImageLayout
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（逐指令还原）
//  ctor(0x1816F24)、Load(0x1817034)、Cancel(0x18170FC) 均已还原。
// =============================================================================

using System;
using UnityEngine;

namespace Jigbox.TextView
{
    public class IndividualInlineImageLayout
    {
        public readonly string Identifier;              // 0x10
        private readonly IInlineImageProvider provider; // 0x18
        private readonly IInlineImageReceiver receiver; // 0x20

        // RVA: 0x1816F24
        public IndividualInlineImageLayout(
            IInlineImageProvider provider,
            string identifier,
            InlineImageGameObjectPool pool,
            Action<GameObject> onInitializeGameObject,
            Action onCompleteLayout,
            Action<string> onError)
        {
            Identifier = identifier;        // 0x1816F88 (0x10)
            this.provider = provider;       // 0x1816F88 (0x18)

            receiver = new InlineImageReciver(      // 0x1816F90–0x1816FBC
                identifier, pool, onInitializeGameObject, onCompleteLayout, onError);
        }

        // RVA: 0x1817034
        public void Load()
        {
            provider.Request(Identifier, receiver);  // 0x18170D8–0x18170F4
        }

        // RVA: 0x18170FC
        public void Cancel()
        {
            provider.Cancel(Identifier, receiver);   // 0x18171A4–0x18171BC
        }
    }
}
