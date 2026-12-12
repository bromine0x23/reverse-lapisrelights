// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaObjectPool.PoolNode（对象池节点）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

namespace LuaInterface
{
    public partial class LuaObjectPool
    {
        private class PoolNode
        {
            public int index;    // 0x10
            public object obj;   // 0x18

            // RVA: 0x229CDE8
            public PoolNode(int index, object obj)
            {
                this.index = index;
                this.obj = obj;
            }
        }
    }
}
