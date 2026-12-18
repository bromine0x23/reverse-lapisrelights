// =============================================================================
//  Lapis Re:Lights 1.5.0 — Unity.Collections / Unity.Jobs / UnityEngine.Jobs 最小桩
//  仅提供 SpringManager/SpringJobMgr 编译与运行所需的表面。
// =============================================================================

using System;
using UnityEngine;

namespace Unity.Collections
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Parameter)]
    public class ReadOnlyAttribute : Attribute
    {
    }

    public enum Allocator
    {
        Invalid = 0,
        None = 1,
        Temp = 2,
        TempJob = 3,
        Persistent = 4,
    }

    public enum NativeArrayOptions { UninitializedMemory = 0, ClearMemory = 1 }

    public struct NativeArray<T> where T : unmanaged
    {
        internal T[] array;

        public NativeArray(T[] data) : this(data.Length, Allocator.Persistent)
        {
            data.CopyTo(array, 0);
        }

        public NativeArray(int length, Allocator allocator, NativeArrayOptions options = NativeArrayOptions.ClearMemory)
        {
            // 指针由持有 NativeArray 的管理器/作业使用，整个数组生命周期内地址固定。
            array = GC.AllocateArray<T>(length, pinned: true);
        }

        public int Length
        {
            get { return array == null ? 0 : array.Length; }
        }

        public bool IsCreated
        {
            get { return array != null; }
        }

        public ref T this[int index]
        {
            get { return ref array[index]; }
        }

        public void Dispose()
        {
            array = null;
        }
    }
}

namespace Unity.Collections.LowLevel.Unsafe
{
    public static unsafe class NativeArrayUnsafeUtility
    {
        public static void* GetUnsafePtr<T>(NativeArray<T> data) where T : unmanaged
        {
            fixed (T* ptr = data.array) return ptr;
        }

        public static void* GetUnsafeReadOnlyPtr<T>(NativeArray<T> data) where T : unmanaged => GetUnsafePtr(data);
    }
}

namespace UnityEngine.Jobs
{
    public struct TransformAccess
    {
        public Vector3 position;
        public Quaternion rotation;
        public Matrix4x4 localToWorldMatrix;
    }

    public interface IJobParallelForTransform
    {
        void Execute(int index, TransformAccess transform);
    }

    public class TransformAccessArray : IDisposable
    {
        public bool isCreated;

        public TransformAccessArray(Transform[] transforms)
        {
            isCreated = true;
        }

        public int length
        {
            get { return 0; }
        }

        public void Dispose()
        {
            isCreated = false;
        }
    }
}

namespace Unity.Jobs
{
    public interface IJob
    {
        void Execute();
    }

    public struct JobHandle
    {
        public bool IsCompleted
        {
            get { return true; }
        }

        public void Complete() { }

        public static void ScheduleBatchedJobs() { }
    }

    public static class IJobExtensions
    {
        public static JobHandle Schedule<T>(this T job) where T : struct, IJob
        {
            return default(JobHandle);
        }
    }

    public static class IJobParallelForTransformExtensions
    {
        public static JobHandle Schedule<T>(this T job, UnityEngine.Jobs.TransformAccessArray array, JobHandle dependency)
            where T : struct, UnityEngine.Jobs.IJobParallelForTransform
        {
            return default(JobHandle);
        }
    }
}
