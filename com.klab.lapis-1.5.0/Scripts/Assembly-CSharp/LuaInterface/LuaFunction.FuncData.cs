// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaFunction.FuncData（调用栈位置）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

namespace LuaInterface
{
    public partial class LuaFunction
    {
        protected struct FuncData
        {
            public int oldTop;     // 0x0
            public int stackPos;   // 0x4

            // RVA: 0x2295618
            public FuncData(int top, int stack)
            {
                oldTop = top;
                stackPos = stack;
            }
        }
    }
}
