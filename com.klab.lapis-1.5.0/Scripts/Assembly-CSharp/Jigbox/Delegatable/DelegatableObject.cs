// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Delegatable.DelegatableObject
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编 / IsilDump
//  已还原：Callback、BindingFlags、Target/MethodName、Clear、ctor、
//          Parameters(0x1CAB9E4)、ParametersInfo(0x1CAC0D8)、IsValid(0x1CAB114)、
//          Execute()(0x1CAC110)、Execute(object[])(0x1CACCD4)、Execute<T>、
//          SetEvent×3、Executes×3、ToString(0x1CADE04)、ToStringTrimNameSpace(0x1CAA6E8)、
//          AddMethodParameter(0x1CAD5A4)、Equals(0x1CAD720)、GetHashCode(0x1CADD18)、
//          FindCallback(0x1CABA1C)。
//  验证：Execute/IsValid/Equals/ToString 已有运行时用例；FindCallback 的 target/methodInfo
//        分支受 Cpp2IL UnityEngine.Object 运算符桩（op_Equality 恒真）限制，未做运行时断言。
// =============================================================================

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Jigbox.Delegatable
{
    [System.Serializable] public class DelegatableObject
    {
        public delegate void Callback();

        public static readonly BindingFlags ReflectionBindingFlag; // 0x0

        [UnityEngine.SerializeField] private Object target;            // 0x10
        [UnityEngine.SerializeField] private string methodName;        // 0x18
        [UnityEngine.SerializeField] private ArgumentParameter[] parameters; // 0x20
        [System.NonSerialized] private bool isCached;            // 0x28
        [System.NonSerialized] private Callback callback;        // 0x30
        [System.NonSerialized] private IEventDelegate eventDelegate; // 0x38
        [System.NonSerialized] private MethodInfo methodInfo;    // 0x40
        [System.NonSerialized] private ParameterInfo[] parametersInfo; // 0x48
        [System.NonSerialized] private object[] args;            // 0x50

        public Object Target
        {
            // RVA: 0x1CAB8D4
            get { return target; }
            // RVA: 0x1CAB8DC
            set
            {
                if (target != value)
                {
                    isCached = false;
                    methodName = null;
                    parameters = null;
                    args = null;
                    callback = null;
                    eventDelegate = null;
                    methodInfo = null;
                    parametersInfo = null;
                    target = value;
                }
            }
        }

        public string MethodName
        {
            // RVA: 0x1CAB998
            get { return methodName; }
            // RVA: 0x1CAB9A0
            set
            {
                if (methodName != value)
                {
                    isCached = false;
                    methodName = value;
                    parameters = null;
                    parametersInfo = null;
                    args = null;
                    eventDelegate = null;
                    methodInfo = null;
                    callback = null;
                }
            }
        }

        public ArgumentParameter[] Parameters
        {
            // RVA: 0x1CAB9E4
            get
            {
                if (!isCached)          // 0x1CAB9F0
                {
                    isCached = true;     // 0x1CABA04
                    FindCallback();      // 0x1CABA08
                }

                return parameters;       // 0x1CABA0C
            }
        }

        public ParameterInfo[] ParametersInfo
        {
            // RVA: 0x1CAC0D8
            get
            {
                if (!isCached)          // 0x1CAC0E4
                {
                    isCached = true;     // 0x1CAC0F8
                    FindCallback();      // 0x1CAC0FC
                }

                return parametersInfo;   // 0x1CAC100
            }
        }

        // RVA: 0x1CA859C
        public DelegatableObject()
        {
        }

        // RVA: 0x1CAC110
        public bool Execute()
        {
            if (!isCached)
            {
                isCached = true;
                FindCallback();
            }

            if (callback != null)
            {
                callback();
                return true;
            }

            if (methodInfo == null)
            {
                return false;
            }

            if (parameters != null && parameters.Length != 0)
            {
                if (args == null)
                {
                    args = new object[parameters.Length];
                }

                for (int i = 0; i < parameters.Length; i++)
                {
                    args[i] = parameters[i].Value;
                }
            }

            if (eventDelegate != null)
            {
                eventDelegate.Invoke(args);
            }
            else
            {
                methodInfo.Invoke(target, args);
            }

            if (parameters != null)
            {
                for (int i = 0; i < parameters.Length; i++)
                {
                    if (parametersInfo[i].IsIn || parametersInfo[i].IsOut)
                    {
                        parameters[i].Value = args[i];
                    }
                }
            }

            return true;
        }

        // RVA: 0x1CACCD4
        public bool Execute(object[] args)
        {
            if (!isCached)
            {
                isCached = true;
                FindCallback();
            }

            if (callback != null)
            {
                callback();
                return true;
            }

            if (methodInfo == null)
            {
                return false;
            }

            int count = parameters != null ? parameters.Length : 0;

            if (count != args.Length)
            {
                return Execute();
            }

            for (int i = 0; i < count; i++)
            {
                System.Type parameterType = parametersInfo[i].ParameterType;
                System.Type argumentType = args[i].GetType();

                if (parameterType != argumentType &&
                    !parameterType.IsAssignableFrom(argumentType))
                {
                    return Execute();
                }
            }

            object[] invokeArgs = count == 0 ? null : args;

            if (eventDelegate != null)
            {
                eventDelegate.Invoke(invokeArgs);
            }
            else
            {
                methodInfo.Invoke(target, invokeArgs);
            }

            return true;
        }

        // RVA: 0x1CAB28C
        public void SetEvent(Callback callback)
        {
            Clear();

            this.callback = callback;
            isCached = true;

            if (callback != null)
            {
                target = callback.Target as MonoBehaviour;

                MethodInfo method = callback.Method;
                if (method != null)
                {
                    methodName = method.Name;
                }
            }
        }

        // RVA: 0x1CAAE58
        public void SetEvent(Object target, string methodName, object[] args)
        {
            isCached = false;
            this.methodName = methodName;
            parametersInfo = null;
            this.args = null;
            eventDelegate = null;
            methodInfo = null;
            callback = null;
            this.target = target;

            if (args != null)
            {
                parameters = new ArgumentParameter[args.Length];

                for (int i = 0; i < args.Length; i++)
                {
                    parameters[i] = new ArgumentParameter();
                    parameters[i].Value = args[i];
                }
            }

            if (parameters != null)
            {
                isCached = true;
                FindCallback();

                if (parameters.Length != args.Length)
                {
                    for (int i = 0; i < args.Length; i++)
                    {
                        parameters[i].Value = args[i];
                    }
                }
            }
        }

        // RVA: 0x1CA8604
        public void SetEvent(IEventDelegate eventDelegate)
        {
            Clear();

            target = eventDelegate.Target;
            methodInfo = eventDelegate.Method;
            methodName = methodInfo.Name;
            parametersInfo = methodInfo.GetParameters();
            parameters = new ArgumentParameter[parametersInfo.Length];

            for (int i = 0; i < parametersInfo.Length; i++)
            {
                parameters[i] = new ArgumentParameter();
                parameters[i].Type = parametersInfo[i].ParameterType;
            }

            this.eventDelegate = eventDelegate;
            isCached = true;
        }

        // RVA: 0x1CAA830
        public static void Executes(List<DelegatableObject> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                list[i].Execute();
            }
        }

        // RVA: 0x1CAA994
        public static void Executes(List<DelegatableObject> list, object[] args)
        {
            for (int i = 0; i < list.Count; i++)
            {
                list[i].Execute(args);
            }
        }

        // RVA: 0x146C5CC (Executes<T> shared implementation)
        public static void Executes<T>(List<DelegatableObject> list, T parameter)
        {
            for (int i = 0; i < list.Count; i++)
            {
                list[i].Execute(parameter);
            }
        }

        // RVA: 0x26963E4 (Execute<T> shared implementation for reference types)
        public bool Execute<T>(T data)
        {
            if (!isCached)
            {
                isCached = true;
                FindCallback();
            }

            if (callback != null)
            {
                callback();
                return true;
            }

            if (methodInfo == null)
            {
                return false;
            }

            int count = parameters != null ? parameters.Length : 0;
            System.Type dataType = data.GetType();

            if (count != 0)
            {
                if (args == null)
                {
                    args = new object[count];
                }

                for (int i = 0; i < count; i++)
                {
                    System.Type parameterType = parametersInfo[i].ParameterType;

                    args[i] = parameterType == dataType ||
                              parameterType.IsAssignableFrom(dataType)
                        ? (object)data
                        : parameters[i].Value;
                }
            }

            object[] invokeArgs = count == 0 ? null : args;

            try
            {
                if (eventDelegate != null)
                {
                    eventDelegate.Invoke(invokeArgs);
                }
                else
                {
                    methodInfo.Invoke(target, invokeArgs);
                }
            }
            catch (Exception exception)
            {
                // 原实现会拼接 target/method/参数类型生成诊断信息后 LogError。
                Debug.LogError(exception.Message);
                return false;
            }

            for (int i = 0; i < count; i++)
            {
                if (parametersInfo[i].IsIn || parametersInfo[i].IsOut)
                {
                    parameters[i].Value = args[i];
                }
            }

            return true;
        }

        public bool IsValid
        {
            // RVA: 0x1CAB114
            get
            {
                if (!isCached)
                {
                    isCached = true;
                    FindCallback();
                }

                if (callback != null || eventDelegate != null)
                {
                    return true;
                }

                if (target != null)
                {
                    return !string.IsNullOrEmpty(methodName);
                }

                return false;
            }
        }

        // RVA: 0x1CAD720
        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            if (obj is Callback otherCallback)
            {
                return callback == otherCallback;
            }

            if (obj is DelegatableObject other)
            {
                if (target != other.target)
                {
                    return false;
                }

                if (methodName != other.methodName)
                {
                    return false;
                }

                if (parameters == null && other.parameters == null)
                {
                    return true;
                }

                if (parameters == null || other.parameters == null)
                {
                    return false;
                }

                if (parameters.Length != other.parameters.Length)
                {
                    return false;
                }

                for (int i = 0; i < parameters.Length; i++)
                {
                    System.Type mine = parameters[i].Type;
                    System.Type theirs = other.parameters[i].Type;

                    if (mine != theirs &&
                        !mine.IsAssignableFrom(theirs) &&
                        !theirs.IsAssignableFrom(mine))
                    {
                        return false;
                    }
                }

                return true;
            }

            IEventDelegate eventDelegate = obj as IEventDelegate;
            return this.eventDelegate != null && this.eventDelegate.Equals(eventDelegate);
        }

        // RVA: 0x1CADD18
        public override int GetHashCode()
        {
            int hash = base.GetHashCode();

            hash ^= target != null ? target.GetHashCode() : 0;
            hash ^= !string.IsNullOrEmpty(methodName) ? methodName.GetHashCode() : 0;

            return hash;
        }

        // RVA: 0x1CABA1C
        protected void FindCallback()
        {
            if (callback != null)
            {
                MonoBehaviour callbackTarget = callback.Target as MonoBehaviour;

                if (callbackTarget == target && callback.Method.Name == methodName)
                {
                    return;
                }
            }

            if (target == null || string.IsNullOrEmpty(methodName))
            {
                return;
            }

            System.Type targetType = target.GetType();
            int count = parameters != null ? parameters.Length : 0;
            System.Type[] types = new System.Type[count];
            bool useParameterTypes = true;

            for (int i = 0; i < count; i++)
            {
                System.Type parameterType = parameters[i].Type;

                if (parameterType == typeof(void))
                {
                    useParameterTypes = false;
                    break;
                }

                types[i] = parameterType;
            }

            if (useParameterTypes)
            {
                methodInfo = targetType.GetMethod(
                    methodName,
                    ReflectionBindingFlag,
                    null,
                    types,
                    null);
            }
            else
            {
                methodInfo = targetType.GetMethod(methodName, ReflectionBindingFlag);
            }

            if (methodInfo == null)
            {
                return;
            }

            if (methodInfo.ReturnType != typeof(void))
            {
                return;
            }

            parametersInfo = methodInfo.GetParameters();
            int parameterCount = parametersInfo.Length;
            callback = null;

            if (parameters != null && parameters.Length == parameterCount)
            {
                for (int i = 0; i < parameterCount; i++)
                {
                    parameters[i].Type = parametersInfo[i].ParameterType;
                }

                return;
            }

            if (parameterCount == 0)
            {
                try
                {
                    Callback created = (Callback)Delegate.CreateDelegate(
                        typeof(Callback),
                        target,
                        methodName);

                    parameters = null;
                    callback = created;
                    methodInfo = null;
                    args = null;
                }
                catch (Exception exception)
                {
                    Debug.LogError(exception);
                }
            }

            parameters = new ArgumentParameter[parameterCount];
            args = null;

            for (int i = 0; i < parameterCount; i++)
            {
                parameters[i] = new ArgumentParameter();
                parameters[i].Type = parametersInfo[i].ParameterType;
            }
        }

        // RVA: 0x1CADE04
        public override string ToString()
        {
            if (target != null)                                  // 0x1CADE6C
            {
                StringBuilder builder = new StringBuilder();     // 0x1CADE8C
                ToStringTrimNameSpace(builder, target.GetType());   // 0x1CADED0

                if (string.IsNullOrEmpty(methodName))            // 0x1CADEE0
                {
                    builder.Append("/[delegate]");               // 0x1CADEFC
                }
                else
                {
                    builder.AppendFormat("/{0}", methodName);    // 0x1CADF40
                }

                if (!isCached)                                   // 0x1CADF44
                {
                    isCached = true;
                    FindCallback();                              // 0x1CADF58
                }

                AddMethodParameter(builder, parametersInfo);     // 0x1CADF80
                return builder.ToString();                       // 0x1CADF9C
            }

            if (callback != null)                                // 0x1CADF0C
            {
                return "Lambda -> " + callback.Method.DeclaringType;   // 0x1CADF18 / 0x1CAE064
            }

            if (eventDelegate != null)                           // 0x1CADFA0
            {
                return "Lambda -> " + eventDelegate.Method.DeclaringType;   // 0x1CAE02C / 0x1CAE064
            }

            return "[delegate]";                                 // 0x1CAE000
        }

        // RVA: 0x1CAA6E8
        public static void ToStringTrimNameSpace(StringBuilder builder, Type type)
        {
            string fullName = type.ToString();      // 0x1CAA734（slot 3 = Object.ToString）
            builder.Length = 0;                     // 0x1CAA74C
            builder.Append(fullName);               // 0x1CAA75C

            int index = fullName.LastIndexOf(".");  // 0x1CAA778
            if (index != -1)                        // 0x1CAA77C
            {
                builder.Remove(0, index + 1);       // 0x1CAA7A0
            }
        }

        // RVA: 0x1CAD5A4
        public static void AddMethodParameter(StringBuilder builder, ParameterInfo[] parameters)
        {
            if (parameters == null || parameters.Length == 0)   // 0x1CAD5E8/0x1CAD5F0
            {
                return;
            }

            builder.Append('(');                                // 0x1CAD604

            StringBuilder typeName = new StringBuilder();       // 0x1CAD620

            for (int i = 0; i < parameters.Length; i++)         // 0x1CAD628–0x1CAD6D0
            {
                if (i != 0)                                     // 0x1CAD640
                {
                    builder.Append(',');
                }

                ToStringTrimNameSpace(typeName, parameters[i].ParameterType);   // 0x1CAD66C/0x1CAD69C
                builder.Append(typeName.ToString());            // 0x1CAD6C0
            }

            builder.Append(')');                                // 0x1CAD6F4
        }

        // RVA: 0x1CAB97C
        protected void Clear()
        {
            target = null;
            methodName = null;
            isCached = false;
            parameters = null;
            parametersInfo = null;
            args = null;
            eventDelegate = null;
            methodInfo = null;
            callback = null;
        }

        // RVA: 0x1CAE06C
        static DelegatableObject()
        {
            ReflectionBindingFlag =
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        }
    }
}
