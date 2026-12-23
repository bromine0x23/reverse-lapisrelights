// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TextView 嵌套事件委托（TextOverflowDelegate / TextParseErrorDelegate）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using Jigbox.Delegatable;

namespace Jigbox.Components
{
    public partial class TextView
    {
        public class TextOverflowDelegate : EventDelegate<TextViewOverflow>
        {
            // RVA: 0x191696C
            public TextOverflowDelegate(EventDelegate<TextViewOverflow>.Callback callback) : base(callback)
            {
            }
        }

        public class TextParseErrorDelegate : EventDelegate<string>
        {
            // RVA: 0x1916A54
            public TextParseErrorDelegate(EventDelegate<string>.Callback callback) : base(callback)
            {
            }
        }
    }
}
