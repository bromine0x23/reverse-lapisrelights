// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.TextView.InlineImageReciver（原文拼写即 Reciver）
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（逐指令还原）
//  ctor(0x1816FD8)、Send(Sprite)(0x1818B04)、Send(Texture)(0x1818C2C)、
//  SendError(0x1818D14)、Validate(0x1818BEC) 均已还原。
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.TextView
{
    public class InlineImageReciver : IInlineImageReceiver
    {
        private readonly string identifier;                        // 0x10
        private readonly InlineImageGameObjectPool pool;           // 0x18
        private readonly Action<GameObject> onInitializeGameObject; // 0x20
        private readonly Action onCompleteLayout;                  // 0x28
        private readonly Action<string> onError;                   // 0x30
        private bool firstSendCalling;                             // 0x38

        // RVA: 0x1816FD8
        public InlineImageReciver(
            string identifier,
            InlineImageGameObjectPool pool,
            Action<GameObject> onInitializeGameObject,
            Action onCompleteLayout,
            Action<string> onError)
        {
            this.identifier = identifier;                           // 0x1817014
            this.pool = pool;                                       // 0x1817014
            this.onInitializeGameObject = onInitializeGameObject;   // 0x1817018
            this.onCompleteLayout = onCompleteLayout;               // 0x1817018
            this.onError = onError;                                 // 0x181701C
            firstSendCalling = true;                                // 0x181700C
        }

        // Slot 7 / RVA: 0x1818B04
        public virtual void Send(string identifier, Sprite sprite)
        {
            if (!Validate(identifier))      // 0x1818B44–0x1818B5C
            {
                return;
            }

            Image image = pool.Take<Image>();          // 0x1818B60–0x1818B78
            image.sprite = sprite;                     // 0x1818B88
            onInitializeGameObject(image.gameObject);  // 0x1818B8C–0x1818BB4
            firstSendCalling = false;                  // 0x1818BBC
            onCompleteLayout();                        // 0x1818BC4–0x1818BD4
        }

        // Slot 8 / RVA: 0x1818C2C
        public virtual void Send(string identifier, Texture texture)
        {
            if (!Validate(identifier))      // 0x1818C6C–0x1818C84
            {
                return;
            }

            RawImage rawImage = pool.Take<RawImage>();  // 0x1818C88–0x1818CA0
            rawImage.texture = texture;                // 0x1818CB0
            onInitializeGameObject(rawImage.gameObject); // 0x1818CB4–0x1818CDC
            firstSendCalling = false;                  // 0x1818CE4
            onCompleteLayout();                        // 0x1818CEC–0x1818CFC
        }

        // Slot 9 / RVA: 0x1818D14
        public virtual void SendError(string identifier, string errorMessage)
        {
            if (!Validate(identifier))      // 0x1818D54–0x1818D6C
            {
                return;
            }

            Action<string> action = onError;    // 0x1818D70
            firstSendCalling = false;           // 0x1818D74
            action(errorMessage);               // 0x1818D94–0x1818D98
        }

        // RVA: 0x1818BEC：identifier == this.identifier && firstSendCalling
        protected bool Validate(string identifier)
        {
            if (identifier != this.identifier)  // 0x1818C00–0x1818C10
            {
                return false;
            }

            return firstSendCalling;            // 0x1818C1C
        }
    }
}
