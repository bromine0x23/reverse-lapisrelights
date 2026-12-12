// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.TextView.DefaultInlineImageProvider
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编
//  已还原：Request(0x181101C)、LoadMultipleSprite(0x18110F4)、
//          LoadSimpleSprite(0x18113DC)、Cancel(0x1811574，空实现)、ctor(0x1811578)
// =============================================================================

using System;
using UnityEngine;

namespace Jigbox.TextView
{
    public class DefaultInlineImageProvider : IInlineImageProvider
    {
        private const string MultipleSpriteAnchor = "#";

        // Slot 4 / RVA: 0x181101C
        public void Request(string identifier, IInlineImageReceiver receiver)
        {
            if (identifier.Contains(MultipleSpriteAnchor))       // 0x1811070
            {
                // identifier.Split("#".ToCharArray(), 2)
                string[] parts = identifier.Split(MultipleSpriteAnchor.ToCharArray(), 2);   // 0x1811084–0x1811098
                if (parts.Length <= 1)
                {
                    // 0x18110A4–0x18110AC：长度不足时抛出（数组越界）
                    throw new IndexOutOfRangeException();
                }

                LoadMultipleSprite(identifier, receiver, parts[0], parts[1]);   // 0x18110C8
                return;
            }

            LoadSimpleSprite(identifier, receiver);     // 0x18110E0
        }

        // RVA: 0x18110F4
        private void LoadMultipleSprite(string identifier, IInlineImageReceiver receiver, string resourceName, string spriteName)
        {
            Sprite[] sprites = Resources.LoadAll<Sprite>(resourceName);   // 0x1811150

            for (int i = 0; i < sprites.Length; i++)                     // 0x1811158–0x18111A8
            {
                Sprite sprite = sprites[i];
                if (sprite.name == spriteName)                          // 0x1811188–0x1811198
                {
                    receiver.Send(identifier, sprite);                  // 0x1811314–0x1811398
                    return;
                }
            }

            // 0x18111B0–0x18112B8：new[]{ "Sprite ", resourceName, "#", spriteName, " is not found in Resources." }
            receiver.SendError(
                identifier,
                "Sprite " + resourceName + MultipleSpriteAnchor + spriteName + " is not found in Resources.");   // 0x1811368–0x1811388
        }

        // RVA: 0x18113DC
        private void LoadSimpleSprite(string identifier, IInlineImageReceiver receiver)
        {
            Sprite sprite = Resources.Load<Sprite>(identifier);     // 0x1811428

            if (sprite == null)                                     // 0x1811460
            {
                // 0x1811468–0x1811488："Sprite " + identifier + " is not found in Resources."
                receiver.SendError(
                    identifier,
                    "Sprite " + identifier + " is not found in Resources.");   // 0x181148C–0x181156C
                return;
            }

            receiver.Send(identifier, sprite);                      // 0x18114E0–0x181156C
        }

        // Slot 5 / RVA: 0x1811574：空实现
        public void Cancel(string identifier, IInlineImageReceiver receiver)
        {
        }

        // RVA: 0x1811578
        public DefaultInlineImageProvider()
        {
        }
    }
}
