// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ToLua 委托类型（LuaTableToVar / LuaPushVarObject）
//  来源：Il2CppDumper 元数据
// =============================================================================

using System;

namespace LuaInterface
{
    public static partial class ToLua
    {
        public delegate object LuaTableToVar(IntPtr L, int pos);
        public delegate void LuaPushVarObject(IntPtr L, object o);
    }
}
