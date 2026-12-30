// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jackpot.Billing.PrePurchaseProduct
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace Jackpot.Billing
{
    public class PrePurchaseProduct
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public string SkuToReplace { get; set; }
        private GoogleIabProrationMode prorationMode; // 0x10

        public GoogleIabProrationMode ProrationMode { get => prorationMode; set => prorationMode = value; }
        public string AccountId { get; set; }
        public string ProfileId { get; set; }

        // RVA: 0x177FFD4
        public PrePurchaseProduct()
        {
        }
    }
}
