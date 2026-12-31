// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaInterface.LuaProperty
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System;
using System.Globalization;
using System.Reflection;

namespace LuaInterface
{
    public sealed class LuaProperty
    {
        private PropertyInfo property;
        private Type kclass;

        // RVA: 0x229D4F8
        [NoToLua]
        public LuaProperty(PropertyInfo prop, Type t)
        {
            property = prop;
            kclass = t;
        }

        // RVA: 0x229D530
        public int Get(IntPtr L)
        {
            int count = LuaDLL.lua_gettop(L);
            if (count != 3 && count != 6)
                return LuaDLL.luaL_throw(L, "invalid arguments to method: LuaInterface.LuaProperty.Get");

            object target = ToLua.CheckVarObject(L, 2, kclass);
            object value;
            if (count == 3)
                value = property.GetValue(target, ToLua.CheckObjectArray(L, 3));
            else
            {
                BindingFlags flags = (BindingFlags)LuaDLL.luaL_checknumber(L, 3);
                Binder binder = (Binder)ToLua.CheckObject(L, 4, typeof(Binder));
                object[] indices = ToLua.CheckObjectArray(L, 5);
                CultureInfo culture = (CultureInfo)ToLua.CheckObject(L, 6, typeof(CultureInfo));
                value = property.GetValue(target, flags, binder, indices, culture);
            }
            ToLua.Push(L, value);
            return 1;
        }

        // RVA: 0x229D820
        public int Set(IntPtr L)
        {
            int count = LuaDLL.lua_gettop(L);
            if (count != 4 && count != 7)
                return LuaDLL.luaL_throw(L, "invalid arguments to method: LuaInterface.LuaProperty.Set");

            object target = ToLua.CheckVarObject(L, 2, kclass);
            object value = ToLua.ToVarObject(L, 3);
            if (value != null) value = TypeChecker.ChangeType(value, property.PropertyType);
            if (count == 4)
                property.SetValue(target, value, ToLua.CheckObjectArray(L, 4));
            else
            {
                BindingFlags flags = (BindingFlags)LuaDLL.luaL_checknumber(L, 4);
                Binder binder = (Binder)ToLua.CheckObject(L, 5, typeof(Binder));
                object[] indices = ToLua.CheckObjectArray(L, 6);
                CultureInfo culture = (CultureInfo)ToLua.CheckObject(L, 7, typeof(CultureInfo));
                property.SetValue(target, value, flags, binder, indices, culture);
            }
            return 0;
        }
    }
}
