// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.TextView.InlineImageLayout (+ 嵌套 InlineImagePlacement)
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（逐指令还原）
//  已还原：ctor(0x1817C4C)、Count(0x1817BFC)、Add(0x1817E10)、
//          ClearReservedImages(0x1817F28)、ClearInlineImageGameObjects(0x1817F80)、
//          CancelRequests(0x1817FE8)、Place(0x181823C)、
//          ReleaseAllInlineImageGameObjects(0x1818124)、
//          LoadInlineImageLayout(0x18183E4)、SetLayoutDirty(0x181858C)
//          以及 InlineImagePlacement 的 15 个成员。
//  依赖：InlineImageRepository（本轮仅声明，见该文件）。
// =============================================================================

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Jigbox.TextView
{
    public class InlineImageLayout
    {
        private readonly List<IndividualInlineImageLayout> individualLayouts;   // 0x10
        private readonly HashSet<InlineImagePlacement> reservedImages;          // 0x18
        private readonly HashSet<InlineImagePlacement> requestedImages;         // 0x20
        private readonly HashSet<InlineImagePlacement> placedImages;            // 0x28
        private IInlineImageProvider provider;                                  // 0x30
        private GameObject parentGameObject;                                    // 0x38
        private readonly InlineImageGameObjectPool pool;                        // 0x40
        private const string ObjectName = "Cached Game Object for Inline Image";
        private bool isLayoutDirty;                                             // 0x48

        // RVA: 0x1817BFC：reservedImages.Count
        public int Count
        {
            get { return reservedImages.Count; }
        }

        // RVA: 0x1817C4C
        public InlineImageLayout(GameObject parentGameObject, IInlineImageProvider provider)
        {
            individualLayouts = new List<IndividualInlineImageLayout>();        // 0x181CBC
            placedImages = new HashSet<InlineImagePlacement>();                 // 0x181CE4
            reservedImages = new HashSet<InlineImagePlacement>();               // 0x181CFC
            requestedImages = new HashSet<InlineImagePlacement>();              // 0x181D14

            this.provider = new InlineImageRepository(provider);                // 0x181D34
            this.parentGameObject = parentGameObject;                           // 0x181D38
            pool = new InlineImageGameObjectPool();                             // 0x181D50
            pool.Init(parentGameObject.transform);                              // 0x181D54–0x181D84（内联）
        }

        // RVA: 0x1817E10
        public bool Add(float x, float y, float width, float height, string source, string name)
        {
            return reservedImages.Add(                                          // 0x1817EC0
                new InlineImagePlacement(x, y, width, height, source, name));
        }

        // RVA: 0x1817F28
        public void ClearReservedImages()
        {
            reservedImages.Clear();     // 0x1817F78
        }

        // RVA: 0x1817F80
        public void ClearInlineImageGameObjects()
        {
            CancelRequests();                       // 0x1817FB8
            placedImages.Clear();                   // 0x1817FD0
            ReleaseAllInlineImageGameObjects();     // 0x1817FE0（尾调用）
        }

        // RVA: 0x1817FE8
        public bool CancelRequests()
        {
            int count = individualLayouts.Count;    // 0x1818038

            foreach (IndividualInlineImageLayout layout in individualLayouts)
            {
                layout.Cancel();                    // 0x181806C
            }

            requestedImages.Clear();                // 0x181809C
            individualLayouts.Clear();              // 0x18180BC
            return count > 0;                       // 0x18180B0–0x18180B4
        }

        // RVA: 0x1818124
        private void ReleaseAllInlineImageGameObjects()
        {
            foreach (IndividualInlineImageLayout layout in individualLayouts)
            {
                layout.Cancel();                    // 0x18181A0
            }

            individualLayouts.Clear();              // 0x18181D0
            pool.ReleaseAll();                      // 0x18181DC
        }

        // RVA: 0x181823C
        public void Place()
        {
            if (isLayoutDirty)                      // 0x1818280
            {
                ClearInlineImageGameObjects();      // 0x181828C
                isLayoutDirty = false;              // 0x1818290
            }

            HashSet<InlineImagePlacement> set = new HashSet<InlineImagePlacement>(reservedImages);  // 0x1818298–0x18182BC
            IEnumerable<InlineImagePlacement> current = placedImages.Union(requestedImages);       // 0x18182C4–0x18182D0

            if (set.SetEquals(current))             // 0x18182F0
            {
                return;
            }

            if (set.IsSupersetOf(current))          // 0x181830C
            {
                set.ExceptWith(current);            // 0x1818328
            }
            else
            {
                ClearInlineImageGameObjects();      // 0x1818334
            }

            foreach (InlineImagePlacement image in set)     // 0x1818358–0x1818374
            {
                LoadInlineImageLayout(image);
            }
        }

        // RVA: 0x181858C
        public void SetLayoutDirty()
        {
            isLayoutDirty = true;   // 0x1818590
        }

        // RVA: 0x18183E4
        private void LoadInlineImageLayout(InlineImagePlacement image)
        {
            IndividualInlineImageLayout layout = null;      // 捕获变量（闭包字段 0x20）

            layout = new IndividualInlineImageLayout(
                provider,                                   // 0x181845C
                image.Source,                               // 0x1818460
                pool,                                       // 0x1818464
                gameObject =>                               // b__0 / 0x18185A0
                {
                    gameObject.name = image.Name;           // 0x18185F8
                    RectTransform rectTransform = gameObject.transform as RectTransform;  // 0x1818604–0x1818624
                    rectTransform.sizeDelta = new Vector2(image.Width, image.Height);     // 0x1818634–0x1818658
                    rectTransform.localPosition = new Vector3(image.X, image.Y, 0f);      // 0x1818664–0x1818690
                },
                () =>                                       // b__1 / 0x18186AC
                {
                    individualLayouts.Remove(layout);       // 0x1818700
                    requestedImages.Remove(image);          // 0x1818724
                    placedImages.Add(image);                // 0x1818750
                },
                message =>                                  // b__2 / 0x1818758
                {
                    individualLayouts.Remove(layout);       // 0x18187AC
                    requestedImages.Remove(image);          // 0x18187D8
                });

            individualLayouts.Add(layout);      // 0x1818544
            requestedImages.Add(image);         // 0x1818560
            layout.Load();                      // 0x1818584（尾调用）
        }

        // ---------------------------------------------------------------------
        //  嵌套：图片摆放参数（值语义）
        // ---------------------------------------------------------------------
        internal class InlineImagePlacement
        {
            private float x;        // 0x10  <X>k__BackingField
            private float y;        // 0x14  <Y>k__BackingField
            private float width;    // 0x18  <Width>k__BackingField
            private float height;   // 0x1C  <Height>k__BackingField
            private string source;  // 0x20  <Source>k__BackingField
            private string name;    // 0x28  <Name>k__BackingField

            public float X
            {
                // RVA: 0x18187E0 / setter 0x18187E8
                get { return x; }
                private set { x = value; }
            }

            public float Y
            {
                // RVA: 0x18187F0 / setter 0x18187F8
                get { return y; }
                private set { y = value; }
            }

            public float Width
            {
                // RVA: 0x1818800 / setter 0x1818808
                get { return width; }
                private set { width = value; }
            }

            public float Height
            {
                // RVA: 0x1818810 / setter 0x1818818
                get { return height; }
                private set { height = value; }
            }

            public string Source
            {
                // RVA: 0x1818820 / setter 0x1818828
                get { return source; }
                private set { source = value; }
            }

            public string Name
            {
                // RVA: 0x1818830 / setter 0x1818838
                get { return name; }
                private set { name = value; }
            }

            // RVA: 0x1817EC8
            internal InlineImagePlacement(float x, float y, float width, float height, string source, string name)
            {
                this.x = x;             // 0x1817F04
                this.y = y;             // 0x1817F04
                this.width = width;     // 0x1817F08
                this.height = height;   // 0x1817F08
                this.source = source;   // 0x1817F0C
                this.name = name;       // 0x1817F0C
            }

            // RVA: 0x1818840：六个字段哈希异或（null 字符串按 string.Empty 处理）。
            // 注意：原实现直接对 float 取哈希，故与 Equals 的 1e-05f 容差并不严格一致。
            public override int GetHashCode()
            {
                return x.GetHashCode() ^ y.GetHashCode()
                    ^ width.GetHashCode() ^ height.GetHashCode()
                    ^ (source ?? string.Empty).GetHashCode()
                    ^ (name ?? string.Empty).GetHashCode();
            }

            // RVA: 0x1818968：浮点按 1e-05f 绝对误差比较，字符串按值比较
            public override bool Equals(object other)
            {
                if (other == null)
                {
                    return false;
                }

                InlineImagePlacement placement = other as InlineImagePlacement;   // 0x18189B4–0x18189E0
                if (placement == null)
                {
                    return false;
                }

                return Mathf.Abs(x - placement.x) < 1e-05f        // 0x18189F4–0x1818A24
                    && Mathf.Abs(y - placement.y) < 1e-05f        // 0x1818A28–0x1818A50
                    && Mathf.Abs(width - placement.width) < 1e-05f    // 0x1818A54–0x1818A7C
                    && Mathf.Abs(height - placement.height) < 1e-05f  // 0x1818A80–0x1818AA8
                    && source == placement.source                 // 0x1818AAC–0x1818ABC
                    && name == placement.name;                    // 0x1818AC0–0x1818AE0
            }
        }
    }
}
