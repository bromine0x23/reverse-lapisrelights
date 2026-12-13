// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ServiceTools.Reflect.SimpleMethodReflect
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;

namespace ServiceTools.Reflect
{
    public class SimpleMethodReflect
    {
        public List<string> parameters; // 0x20

        // RVA: 0x17D4B6C
        public static bool IsSimpleMethod(MethodInfo info, object obj)
        {
            if (info == null) return false;
            ParameterInfo[] parameters = info.GetParameters();
            if (parameters.Length < 1) return false;

            foreach (ParameterInfo parameter in parameters)
            {
                Type type = parameter.ParameterType;
                if (!type.IsValueType && type != typeof(string) && type != typeof(Type)) return false;
            }
            return true;
        }

        // RVA: 0x17D4CEC
        public static object Format(string str, Type type)
        {
            if (string.IsNullOrEmpty(str)) return null;
            if (type == typeof(string)) return str;

            if (type.IsArray)
            {
                string[] pieces = str.Split(';');
                Type elementType = type.GetElementType();
                Array array = Array.CreateInstance(elementType, pieces.Length);
                for (int i = 0; i < pieces.Length; i++)
                    array.SetValue(ConvertSimpleType(pieces[i], elementType), i);
                return array;
            }

            if (type == typeof(Type)) return Type.GetType(str);
            return ConvertSimpleType(str, type);
        }

        // RVA: 0x17D4F30
        private static object ConvertSimpleType(object value, Type destinationType)
        {
            if (value == null) return destinationType.IsValueType ? Activator.CreateInstance(destinationType) : null;
            if (destinationType.IsInstanceOfType(value)) return value;

            TypeConverter converter = TypeDescriptor.GetConverter(destinationType);
            if (converter != null && converter.CanConvertFrom(value.GetType()))
                return converter.ConvertFrom(value);

            TypeConverter sourceConverter = TypeDescriptor.GetConverter(value.GetType());
            if (sourceConverter != null && sourceConverter.CanConvertTo(destinationType))
                return sourceConverter.ConvertTo(value, destinationType);

            if (destinationType.IsEnum) return Enum.Parse(destinationType, value.ToString());
            return Convert.ChangeType(value, destinationType);
        }

        // RVA: 0x17D531C / 0x17D5324
        public MethodInfo method { get; private set; }

        // RVA: 0x17D532C / 0x17D5334
        public object methodObject { get; private set; }

        // RVA: 0x17D533C
        public void SetParameter(string str, int parameterIndex)
        {
            if (parameters == null) parameters = new List<string>();
            parameters[parameterIndex] = str;
        }

        // RVA: 0x17D53AC
        public SimpleMethodReflect(MethodInfo method, object methodObject)
        {
            parameters = new List<string>();
            this.method = method;
            this.methodObject = methodObject;
        }

        // RVA: 0x17D55B0
        public object Call()
        {
            if (method == null) return null;

            ParameterInfo[] parameterInfos = method.GetParameters();
            object[] args = new object[parameterInfos.Length];
            for (int i = 0; i < parameterInfos.Length; i++)
            {
                string text = i < parameters.Count ? parameters[i] : null;
                args[i] = Format(text, parameterInfos[i].ParameterType);
            }
            return method.Invoke(methodObject, args);
        }
    }
}
