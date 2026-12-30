// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaInterface.TypeTraits
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System;

namespace LuaInterface
{
    public static class TypeTraits<T>
    {
        // .cctor RVA: 0x296F050
        public static Func<IntPtr, int, bool> Check = DefaultCheck;
        public static Type type = typeof(T);
        public static bool IsValueType = type.IsValueType;
        public static bool IsArray = type.IsArray;
        private static string typeName = string.Empty;
        private static int nilType = -1;
        private static int metaref = -1;

        // RVA: 0x296D498
        public static void Init(Func<IntPtr, int, bool> check)
        {
            if (check != null) Check = check;
        }

        // RVA: 0x296D594
        public static string GetTypeName()
        {
            if (typeName == string.Empty) typeName = LuaMisc.GetTypeName(type);
            return typeName;
        }

        // RVA: 0x296D8AC / 0x18E7208
        public static int GetLuaReference(IntPtr L)
        {
            if (metaref <= 0)
            {
                metaref = LuaStatic.GetMetaReference(L, type);
                if (metaref > 0) LuaState.Get(L).OnDestroy += () => metaref = -1;
            }

            return metaref;
        }

        // RVA: 0x296DEC4
        private static bool DefaultCheck(IntPtr L, int pos)
        {
            switch (LuaDLL.lua_type(L, pos))
            {
                case LuaTypes.LUA_TNIL: return IsNilType();
                case LuaTypes.LUA_TUSERDATA: return IsUserData(L, pos);
                case LuaTypes.LUA_TTABLE: return IsUserTable(L, pos);
                default: return false;
            }
        }

        // RVA: 0x296E244
        private static bool IsNilType()
        {
            if (nilType == -1)
                nilType = !IsValueType || (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>)) ? 1 : 0;
            return nilType != 0;
        }

        // RVA: 0x296E8B4
        private static bool IsUserData(IntPtr L, int pos)
        {
            int index = LuaDLL.tolua_rawnetobj(L, pos);
            if (index == -1) return false;
            object obj = ObjectTranslator.Get(L).GetObject(index);
            return obj == null ? !IsValueType : obj is T;
        }

        // RVA: 0x296EAD4
        private static bool IsUserTable(IntPtr L, int pos)
        {
            if (type == typeof(LuaTable)) return true;
            if (type.IsArray) return !type.GetElementType().IsArray && type.GetArrayRank() < 2;
            return LuaDLL.tolua_isvptrtable(L, pos) && IsUserData(L, pos);
        }
    }
}
