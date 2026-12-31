// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaInterface.LuaField
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System;
using System.Globalization;
using System.Reflection;

namespace LuaInterface
{
    public sealed class LuaField
    {
        private FieldInfo field;
        private Type kclass;

        // RVA: 0x2293D10
        [NoToLua]
        public LuaField(FieldInfo info, Type t)
        {
            field = info;
            kclass = t;
        }

        // RVA: 0x2293D48
        public int Get(IntPtr L)
        {
            try
            {
                ToLua.CheckArgsCount(L, 2);
                object target = ToLua.CheckObject(L, 2, kclass);
                object value = field.GetValue(target);
                if (value != null)
                    ToLua.Push(L, value);
                else if (typeof(MulticastDelegate).IsAssignableFrom(field.FieldType))
                    ToLua.Push(L, DelegateFactory.CreateDelegate(field.FieldType, null));
                else
                    LuaDLL.lua_pushnil(L);
                return 1;
            }
            catch (Exception e)
            {
                return LuaDLL.toluaL_exception(L, e);
            }
        }

        // RVA: 0x2294070
        public int Set(IntPtr L)
        {
                        try
                        {
                            int count = LuaDLL.lua_gettop(L);

                            if (count == 3)
                            {
                                object arg0 = ToLua.CheckVarObject(L, 2, kclass);
                                object arg1 = ToLua.ToVarObject(L, 3);
                                if (arg1 != null) arg1 = TypeChecker.ChangeType(arg1, field.FieldType);
                                field.SetValue(arg0, arg1);
                                return 0;
                            }
                            else if (count == 6)
                            {
                                object arg0 = ToLua.CheckVarObject(L, 2, kclass);
                                object arg1 = ToLua.ToVarObject(L, 3);
                                if (arg1 != null) arg1 = TypeChecker.ChangeType(arg1, field.FieldType);
                                BindingFlags arg2 = (BindingFlags)LuaDLL.luaL_checknumber(L, 4);
                                Binder arg3 = (Binder)ToLua.CheckObject(L, 5, typeof(Binder));
                                CultureInfo arg4 = (CultureInfo)ToLua.CheckObject(L, 6, typeof(CultureInfo));                    
                                field.SetValue(arg0, arg1, arg2, arg3, arg4);
                                return 0;
                            }
                            else
                            {
                                return LuaDLL.luaL_throw(L, "invalid arguments to method: LuaField.Set");
                            }
                        }
                        catch (Exception e)
                        {
                            return LuaDLL.toluaL_exception(L, e);
                        }
        }
    }
}
