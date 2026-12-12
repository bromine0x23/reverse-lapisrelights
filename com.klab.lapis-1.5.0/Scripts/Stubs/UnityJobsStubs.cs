// =============================================================================
//  Lapis Re:Lights 1.5.0 — Stubs
//  Unity.Collections 最小桩（NativeArray）
//  说明：游戏 APK 中未随 Cpp2IL 输出提供 Unity.Collections 程序集，
//        此处按 dump.cs/IDA 中的使用方式提供编译/验证所需的最小 API。
//        UnityEngine.Jobs.IJobParallelForTransform / TransformAccess 由
//        UnityEngine.CoreModule 提供，无需在此声明。
// =============================================================================

using System;

namespace Unity.Collections
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Parameter)]
    public class ReadOnlyAttribute : Attribute
    {
    }

    public struct NativeArray<T> where T : struct
    {
        public T[] array;

        public NativeArray(T[] data)
        {
            array = data;
        }

        public ref T this[int index]
        {
            get { return ref array[index]; }
        }
    }
}
