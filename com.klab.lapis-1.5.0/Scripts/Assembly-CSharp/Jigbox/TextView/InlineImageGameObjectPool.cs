// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.TextView.InlineImageGameObjectPool
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（逐指令还原）
//  Init / Bring / ReleaseAll / Take<T> / Release<T> / CreateObject<T> 与嵌套
//  Pool<T> 均已还原；SetAlpha 的目标虚方法无法从间接调用解析，见方法内说明。
// =============================================================================

using System;
using System.Collections.Generic;
using Jigbox.UIControl;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.TextView
{
    public class InlineImageGameObjectPool
    {
        protected Transform parent;                            // 0x10
        protected readonly Pool<Image> imagePool;              // 0x18
        protected readonly Pool<RawImage> rawImagePool;        // 0x20

        // RVA: 0x18178C4
        public InlineImageGameObjectPool()
        {
            imagePool = new Pool<Image>();          // 0x1817918
            rawImagePool = new Pool<RawImage>();    // 0x1817940
        }

        // RVA: 0x1817258
        public void Init(Transform parent)
        {
            this.parent = parent;   // 0x1817258
            Bring();                // 0x181725C（尾调用）
        }

        // RVA: 0x13D31D4（共享泛型）
        public T Take<T>() where T : MaskableGraphic
        {
            if (typeof(T) == typeof(Image))
            {
                if (!imagePool.IsAvailableTake)                  // 0x13D327C
                {
                    imagePool.Bring(CreateObject<T>() as Image);  // 0x13D3294–0x13D32C8
                }

                return (T)(object)imagePool.Take();               // 0x13D32CC–0x13D3374
            }

            if (!rawImagePool.IsAvailableTake)                    // 0x13D32D8
            {
                rawImagePool.Bring(CreateObject<T>() as RawImage); // 0x13D32F0–0x13D332C
            }

            return (T)(object)rawImagePool.Take();                 // 0x13D3330–0x13D3374
        }

        // RVA: 0x146CC08（共享泛型）
        public void Release<T>(T instance) where T : MaskableGraphic
        {
            if (instance is Image)              // 0x146CC54
            {
                imagePool.Release(instance as Image);        // 0x146CC80–0x146CCA4
            }
            else
            {
                rawImagePool.Release(instance as RawImage);  // 0x146CC74–0x146CCA4
            }
        }

        // RVA: 0x1817744
        public void ReleaseAll()
        {
            imagePool.ReleaseAll();      // 0x181775C
            rawImagePool.ReleaseAll();   // 0x181777C（尾调用）
        }

        // RVA: 0x1817260
        private void Bring()
        {
            foreach (Transform child in parent)     // 0x18172B8 Transform.GetEnumerator
            {
                // 0x18173F8–0x1817434
                MaskableGraphic graphic = child.gameObject.GetComponent<MaskableGraphic>();
                if (graphic == null)
                {
                    continue;
                }

                // 0x181744C–0x181749C
                if (child.gameObject.GetComponent<InlineImageColorChangeFilter>() == null)
                {
                    child.gameObject.AddComponent<InlineImageColorChangeFilter>();
                }

                // 0x18174A4–0x18174F8：Image / RawImage 分派
                if (graphic is Image)
                {
                    ResetRectTransform(child.transform as RectTransform);   // 0x1817584
                    imagePool.Bring(graphic as Image);                      // 0x18175EC
                }
                else if (graphic is RawImage)
                {
                    ResetRectTransform(child.transform as RectTransform);   // 0x1817524
                    rawImagePool.Bring(graphic as RawImage);                // 0x18175C8
                }
            }
        }

        // RVA: 0x13D3038（共享泛型）
        private T CreateObject<T>() where T : MaskableGraphic
        {
            // 0x13D30C4–0x13D311C：GameObject("", new Type[] { typeof(T) })
            GameObject gameObject = new GameObject(string.Empty, new Type[] { typeof(T) });
            gameObject.hideFlags |= HideFlags.DontSaveInEditor;    // 0x13D312C–0x13D313C（orr #4）
            gameObject.transform.SetParent(parent, false);         // 0x13D315C（worldPositionStays = false）
            ResetRectTransform(gameObject.transform as RectTransform);  // 0x13D3168–0x13D3180
            gameObject.AddComponent<InlineImageColorChangeFilter>();     // 0x13D3194
            return gameObject.GetComponent<T>();                   // 0x13D31B4（尾调用）
        }

        // RVA: 0x1817788
        private static void ResetRectTransform(RectTransform rectTransform)
        {
            rectTransform.anchorMin = new Vector2(0f, 1f);   // 0x1817820
            rectTransform.anchorMax = new Vector2(0f, 1f);   // 0x181784C
            rectTransform.pivot = new Vector2(0f, 0f);       // 0x1817874
            rectTransform.localScale = new Vector3(1f, 1f, 1f); // 0x1817894/0x18178A8
        }

        protected class Pool<T> : ObjectPool<T> where T : MaskableGraphic
        {
            // RVA: 0x2B2C9FC（共享泛型）
            public override T Take()
            {
                T component = base.Take();
                SetAlpha(component, true);   // 0x2B2CA38–0x2B2CA48
                return component;
            }

            // RVA: 0x2B2CA60（共享泛型）
            public override void Release(T instance)
            {
                base.Release(instance);      // 0x2B2CA84–0x2B2CA90
                SetAlpha(instance, false);   // 0x2B2CAB0–0x2B2CABC（尾调用）
            }

            // RVA: 0x2B2CAC4（共享泛型）
            public override void ReleaseAll()
            {
                // 0x2B2CB04–0x2B2CB4C：List<T> list = new List<T>(); list.AddRange(used);
                List<T> list = new List<T>();
                list.AddRange(used);

                foreach (T component in list)    // 0x2B2CB80–0x2B2CBF8
                {
                    free.Push(component);        // 0x2B2CB98–0x2B2CBB8
                    used.Remove(component);      // 0x2B2CBBC–0x2B2CBD8
                    SetAlpha(component, false);  // 0x2B2CBDC–0x2B2CBF8
                }
            }

            // RVA: 0x2B2CD14（共享泛型）
            // 反汇编：对 component 连续两次虚调用
            //   klass+0x290（无参数）
            //   klass+0x2A0（单个 float，值 = isActive ? 1f : 0f）
            // 两个目标虚方法无法从间接调用静态解析。此处按“池取出=不透明、
            // 归还=透明”的语义推断为 Graphic 的颜色 alpha 切换（推断，非逐指令）。
            private void SetAlpha(T component, bool isActive)
            {
                Graphic graphic = component as Graphic;
                if (graphic == null)
                {
                    return;
                }

                Color color = graphic.color;
                color.a = isActive ? 1f : 0f;
                graphic.color = color;
            }

            // RVA: 0x2B2CD70（共享泛型）
            public Pool()
            {
            }
        }
    }
}
