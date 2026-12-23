// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Case.PairBase（谓词/回调配对基类）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

namespace Jackpot
{
    internal static partial class Case
    {
        internal class PairBase<TPredicate, TCallback>
        {
            public TPredicate Predicate { get; private set; }
            public TCallback Callback { get; private set; }

            // RVA: 0x2211EF0（泛型共享）
            public PairBase(TPredicate predicate, TCallback callback)
            {
                Predicate = predicate;
                Callback = callback;
            }
        }
    }
}
