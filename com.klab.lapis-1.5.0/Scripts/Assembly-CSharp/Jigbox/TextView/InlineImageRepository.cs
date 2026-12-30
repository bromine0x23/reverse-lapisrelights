// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.TextView.InlineImageRepository (+ 嵌套 RequestKey)
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编
//  已还原：ctor(0x1817D8C)、Request(0x1818DB0)、Cancel(0x1818F8C)、
//          Send(Sprite)(0x1819128)、Send(Texture)(0x181932C)、SendError(0x1819534)、
//          RequestKey(ctor 0x1818F60)
//  未逐指令：RequestKey.Equals(0x181974C)/GetHashCode(0x18197FC)（按 Identifier 推断）
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Jigbox.TextView
{
    public class InlineImageRepository : IInlineImageProvider, IInlineImageReceiver
    {
        private IInlineImageProvider originalProvider;                                                                  // 0x10
        private Dictionary<RequestKey, HashSet<IInlineImageReceiver>> requests;                                          // 0x18

        // RVA: 0x1817D8C
        public InlineImageRepository(IInlineImageProvider provider)
        {
            originalProvider = provider;    // 0x1817DD4
            requests = new Dictionary<RequestKey, HashSet<IInlineImageReceiver>>();  // 0x1817DFC
        }

        // Slot 4 / RVA: 0x1818DB0
        public void Request(string identifier, IInlineImageReceiver receiver)
        {
            RequestKey key = new RequestKey(identifier);    // 0x1818DF4–0x1818E0C

            if (requests.ContainsKey(key))                  // 0x1818E28
            {
                requests[key].Add(receiver);                // 0x1818E48–0x1818E6C
                return;
            }

            HashSet<IInlineImageReceiver> receivers = new HashSet<IInlineImageReceiver>();  // 0x1818E90
            receivers.Add(receiver);                        // 0x1818EAC
            requests.Add(key, receivers);                   // 0x1818ECC

            // 0x1818ED4–0x1818F58：原 provider 以 (identifier, this) 发起请求
            originalProvider.Request(key.Identifier, this);
        }

        // Slot 5 / RVA: 0x1818F8C
        public void Cancel(string identifier, IInlineImageReceiver receiver)
        {
            RequestKey key = new RequestKey(identifier);    // 0x1818FD0–0x1818FE8

            if (!requests.ContainsKey(key))                 // 0x1819004
            {
                return;
            }

            HashSet<IInlineImageReceiver> receivers = requests[key];   // 0x1819024
            if (!receivers.Contains(receiver))              // 0x1819040
            {
                return;
            }

            receivers.Remove(receiver);                     // 0x181905C
            if (receivers.Count != 0)                       // 0x1819060–0x1819064
            {
                return;
            }

            // 0x1819078–0x18190F8：无人订阅后取消原请求
            originalProvider.Cancel(key.Identifier, this);
            requests.Remove(key);                           // 0x1819120
        }

        // Slot 6 / RVA: 0x1819128
        public void Send(string identifier, Sprite sprite)
        {
            RequestKey key = new RequestKey(identifier);    // 0x1819198

            if (!requests.ContainsKey(key))                 // 0x18191B4
            {
                return;
            }

            foreach (IInlineImageReceiver receiver in requests[key])   // 0x18191D4–0x1819208
            {
                receiver.Send(key.Identifier, sprite);      // 0x1819274–0x1819288
            }

            requests.Remove(key);                           // 0x18192B8
        }

        // Slot 7 / RVA: 0x181932C
        public void Send(string identifier, Texture texture)
        {
            RequestKey key = new RequestKey(identifier);    // 0x181939C

            if (!requests.ContainsKey(key))                 // 0x18193B8
            {
                return;
            }

            foreach (IInlineImageReceiver receiver in requests[key])   // 0x18193D8–0x181940C
            {
                receiver.Send(key.Identifier, texture);     // 0x181947C–0x1819490
            }

            requests.Remove(key);                           // 0x18194C0
        }

        // Slot 8 / RVA: 0x1819534
        public void SendError(string identifier, string errorMessage)
        {
            RequestKey key = new RequestKey(identifier);    // 0x18195A4

            if (!requests.ContainsKey(key))                 // 0x18195C0
            {
                return;
            }

            foreach (IInlineImageReceiver receiver in requests[key])   // 0x18195E0–0x1819614
            {
                receiver.SendError(key.Identifier, errorMessage);  // 0x1819684–0x1819694
            }

            requests.Remove(key);                           // 0x18196C8
        }

        internal class RequestKey
        {
            public string Identifier { get; private set; }   // 0x10

            // RVA: 0x1818F60
            public RequestKey(string identifier)
            {
                Identifier = identifier;    // 0x1818F7C
            }

            // RVA: 0x181974C（非逐指令：按 Identifier 值相等推断）
            public override bool Equals(object obj)
            {
                RequestKey other = obj as RequestKey;
                return other != null && Identifier == other.Identifier;
            }

            // RVA: 0x18197FC（非逐指令：按 Identifier 哈希推断）
            public override int GetHashCode()
            {
                return (Identifier ?? string.Empty).GetHashCode();
            }
        }
    }
}
