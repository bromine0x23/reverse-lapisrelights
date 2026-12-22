// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ServiceTools.Reflect.ReflecTool
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using System.Collections.Generic;
using System.Reflection;

namespace ServiceTools.Reflect
{
    public static class ReflecTool
    {
        private const BindingFlags PublicInstance = BindingFlags.Public | BindingFlags.Instance;
        private const BindingFlags NonPublicInstance = BindingFlags.NonPublic | BindingFlags.Instance;

        // RVA: 0x17D3A1C
        public static List<FieldInfo> GetPublicFields(Type type, Type withAttribute)
        {
            List<FieldInfo> result = new List<FieldInfo>();
            if (type == null) return result;
            foreach (FieldInfo field in type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static))
            {
                if (withAttribute == null || HasAttribute(field, withAttribute)) result.Add(field);
            }
            return result;
        }

        // RVA: 0x17D3BC0
        public static List<FieldInfo> GetPrivateFields(Type type, Type withAttribute)
        {
            List<FieldInfo> result = new List<FieldInfo>();
            if (type == null) return result;
            foreach (FieldInfo field in type.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static))
            {
                if (withAttribute == null || HasAttribute(field, withAttribute)) result.Add(field);
            }
            return result;
        }

        // RVA: 0x17D3E40
        public static List<Type> GetBaseClassTypes(Type type, bool includeSelf = false)
        {
            List<Type> result = new List<Type>();
            if (type == null) return result;
            if (includeSelf) result.Add(type);
            for (Type baseType = type.BaseType; baseType != null; baseType = baseType.BaseType)
                result.Add(baseType);
            return result;
        }

        public static bool HasAttribute<T>(MemberInfo field) where T : class
            => field != null && field.IsDefined(typeof(T), true);

        public static T GetAttribute<T>(MemberInfo field) where T : class
            => GetAttribute(field, typeof(T)) as T;

        public static bool HasAttribute<T>(Type type) where T : class
            => HasAttribute(type, typeof(T));

        public static T GetAttribute<T>(Type type) where T : class
            => GetAttribute(type, typeof(T)) as T;

        // RVA: 0x17D3B88
        public static bool HasAttribute(FieldInfo field, Type attribute)
            => field != null && attribute != null && field.IsDefined(attribute, true);

        // RVA: 0x17D3F84
        public static Attribute GetAttribute(MemberInfo field, Type attribute)
            => field == null || attribute == null ? null : Attribute.GetCustomAttribute(field, attribute);

        // RVA: 0x17D4050
        public static bool HasAttribute(Type type, Type attribute)
            => type != null && attribute != null && type.IsDefined(attribute, true);

        // RVA: 0x17D4088
        public static Attribute GetAttribute(Type type, Type attribute)
            => type == null || attribute == null ? null : Attribute.GetCustomAttribute(type, attribute);

        public static T Instantiate<T>() where T : class => (T)Instantiate(typeof(T));

        public static T Instantiate<T>(Type[] parameterTypes, object[] parameters)
            where T : class
            => (T)Instantiate(typeof(T), parameterTypes, parameters);

        // RVA: 0x17D4154
        public static object Instantiate(Type type)
        {
            if (type == null) return null;
            return Activator.CreateInstance(type);
        }

        // RVA: 0x17D41E0
        public static object Instantiate(Type type, Type[] parameterTypes, object[] parameters)
        {
            if (type == null) return null;
            return Activator.CreateInstance(type, parameterTypes, parameters);
        }

        public static List<T> Instantiate<T>(List<Type> types)
            where T : class
        {
            List<T> result = new List<T>();
            if (types == null) return result;
            foreach (Type type in types) result.Add((T)Instantiate(type));
            return result;
        }

        // RVA: 0x17D4218
        public static MemberInfo GetFieldInfoOrPropertyInfo(object targetObj, string field)
        {
            if (targetObj == null) throw new ArgumentNullException(nameof(targetObj));
            if (string.IsNullOrEmpty(field)) throw new ArgumentNullException(nameof(field));

            Type type = targetObj.GetType();
            FieldInfo fieldInfo = type.GetField(field, PublicInstance | BindingFlags.NonPublic | BindingFlags.Static);
            if (fieldInfo != null) return fieldInfo;

            PropertyInfo property = type.GetProperty(field, PublicInstance | BindingFlags.NonPublic | BindingFlags.Static);
            if (property != null) return property;

            property = type.GetProperty(field, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (property != null) return property;

            throw new Exception("Field or property not found: " + field);
        }

        // RVA: 0x17D435C
        public static object GetFieldValue(object targetObj, object fieldInfoOrPropertyInfo)
        {
            if (fieldInfoOrPropertyInfo is FieldInfo field) return field.GetValue(targetObj);
            if (fieldInfoOrPropertyInfo is PropertyInfo property) return property.GetValue(targetObj, null);
            return null;
        }

        // RVA: 0x17D4460
        public static MethodInfo GetMethod(string name, object obj, Type[] types)
        {
            if (obj == null) return null;
            return obj.GetType().GetMethod(name, PublicInstance | BindingFlags.NonPublic | BindingFlags.Static, null, types, null);
        }

        // RVA: 0x17D44A4
        public static Type GetFieldType(object fieldInfoOrPropertyInfo)
        {
            if (fieldInfoOrPropertyInfo is FieldInfo field) return field.FieldType;
            if (fieldInfoOrPropertyInfo is PropertyInfo property) return property.PropertyType;
            return null;
        }

        // RVA: 0x17D4584
        public static void SetFieldValue(object targetObj, object fieldInfoOrPropertyInfo, object toValue)
        {
            if (fieldInfoOrPropertyInfo is FieldInfo field) field.SetValue(targetObj, toValue);
            else if (fieldInfoOrPropertyInfo is PropertyInfo property) property.SetValue(targetObj, toValue, null);
        }

        // RVA: 0x17D4690
        public static object GetPrivateProperty(object instance, string propname)
        {
            if (instance == null) return null;
            PropertyInfo property = instance.GetType().GetProperty(propname, NonPublicInstance);
            return property?.GetValue(instance, null);
        }

        // RVA: 0x17D46E8
        public static object InvokeMethod(object instance, string methodName, object[] param,
            BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
        {
            if (instance == null) return null;
            MethodInfo method = instance.GetType().GetMethod(methodName, flags);
            return method?.Invoke(instance, param);
        }

        public static T GetPrivateField<T>(object instance, string fieldname,
            BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance)
        {
            if (instance == null) return default;
            FieldInfo field = instance.GetType().GetField(fieldname, flags);
            return field == null ? default : (T)field.GetValue(instance);
        }

        // RVA: 0x17D4778
        public static void SetPrivateFiled(object instance, string fieldname, object value,
            BindingFlags flag = 0)
        {
            if (instance == null) return;
            if (flag == 0) flag = NonPublicInstance;
            FieldInfo field = instance.GetType().GetField(fieldname, flag);
            field?.SetValue(instance, value);
        }

        public static List<MemberInfo> GetAllFieldOrProperty<T>(object instance,
            BindingFlags flag = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
        {
            if (instance == null) return new List<MemberInfo>();
            return GetAllFieldOrPropertyWhere(instance.GetType(), member => true, flag);
        }

        // RVA: 0x17D47E4
        public static List<FieldInfo> GetAlFieldInfosWhere(Type t, Func<MemberInfo, bool> where,
            BindingFlags flag = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
        {
            List<FieldInfo> result = new List<FieldInfo>();
            if (t == null) return result;
            foreach (FieldInfo field in t.GetFields(flag))
            {
                if (where == null || where(field)) result.Add(field);
            }
            return result;
        }

        // RVA: 0x17D4910
        public static List<MemberInfo> GetAllFieldOrPropertyWhere(Type t, Func<MemberInfo, bool> where,
            BindingFlags flag = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
        {
            List<MemberInfo> result = new List<MemberInfo>();
            if (t == null) return result;
            foreach (FieldInfo field in t.GetFields(flag))
            {
                if (where == null || where(field)) result.Add(field);
            }
            foreach (PropertyInfo property in t.GetProperties(flag))
            {
                if (where == null || where(property)) result.Add(property);
            }
            return result;
        }

        public static List<MemberInfo> GetAllFieldOrPropertyWhere<T>(object instance,
            Func<MemberInfo, bool> where,
            BindingFlags flag = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
        {
            if (instance == null) return new List<MemberInfo>();
            return GetAllFieldOrPropertyWhere(instance.GetType(), where, flag);
        }

        // RVA: 0x17D4AD4
        public static bool CheckEmptyConstructor(Type t)
            => t != null && t.GetConstructor(Type.EmptyTypes) != null;
    }
}
