// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaInterface.StackTraits
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System;

namespace LuaInterface
{
    public static class StackTraits<T>
    {
        public static Action<IntPtr, T> Push;
        public static Func<IntPtr, int, T> Check;
        public static Func<IntPtr, int, T> To;

        // RVA: 0x21134A4 (CameraState)
        public static void Init(Action<IntPtr, T> push, Func<IntPtr, int, T> check, Func<IntPtr, int, T> to)
        {
            if (push != null) Push = push;
            if (to != null) To = to;
            if (check != null) Check = check;
        }

        // RVA: 0x263D620
        private static Action<IntPtr, T> SelectPush()
        {
            if (TypeTraits<T>.IsValueType)
            {
                return PushValue;
            }

            if (TypeTraits<T>.IsArray)
            {
                return PushArray;
            }

            return PushObject;
        }

        // RVA: 0x263D93C / 0x2113A74
        private static void PushValue(IntPtr L, T o)
        {
            ToLua.PushStruct(L, o);
        }

        // RVA: 0x263D9B4 / 0x2113B54
        private static void PushObject(IntPtr L, T o)
        {
            ToLua.PushObject(L, o);
        }

        // RVA: 0x263DA2C / 0x2113C34
        private static void PushArray(IntPtr L, T array)
        {
            if (array == null) LuaDLL.lua_pushnil(L);
            else ToLua.PushUserData(L, array, LuaStatic.GetArrayMetatable(L));
        }

        // RVA: 0x263DAF8 / 0x2113D28
        private static T DefaultTo(IntPtr L, int pos)
        {
            return (T)ToLua.ToObject(L, pos);
        }

        // RVA: 0x263DBCC / 0x2113E1C
        private static T DefaultCheck(IntPtr L, int stackPos)
        {
            int index = LuaDLL.tolua_rawnetobj(L, stackPos);
            if (index != -1)
            {
                object obj = ObjectTranslator.Get(L).GetObject(index);
                if (obj is T value) return value;
                if (obj != null)
                    LuaDLL.luaL_argerror(L, stackPos, string.Format("{0} expected, got {1}",
                        TypeTraits<T>.GetTypeName(), obj.GetType().FullName));
            }
            else if (!LuaDLL.lua_isnil(L, stackPos))
            {
                LuaDLL.luaL_typerror(L, stackPos, TypeTraits<T>.GetTypeName());
                return default(T);
            }
            if (TypeTraits<T>.IsValueType)
                LuaDLL.luaL_typerror(L, stackPos, TypeTraits<T>.GetTypeName());
            return default(T);
        }

        // RVA: 0x263E0DC
        static StackTraits()
        {
            Push = SelectPush();
            Check = DefaultCheck;
            To = DefaultTo;
        }
    }
}
