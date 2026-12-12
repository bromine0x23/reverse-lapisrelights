// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.UIControl.ObjectPool<T>
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（逐指令还原）
//  字段：free(实例+0x10)、used(实例+0x18)
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

namespace Jigbox.UIControl
{
    public class ObjectPool<T>
    {
        protected Stack<T> free;      // 0x10
        protected HashSet<T> used;    // 0x18

        // Slot 4
        public virtual Stack<T> Free
        {
            // RVA: 0x2111F18
            get { return free; }
        }

        // Slot 5
        public virtual HashSet<T> Used
        {
            // RVA: 0x2111F20
            get { return used; }
        }

        // Slot 6
        public virtual int PoolCount
        {
            // RVA: 0x2111F28：free.Count + used.Count
            get { return free.Count + used.Count; }
        }

        // Slot 7
        public virtual bool IsAvailableTake
        {
            // RVA: 0x2111F90：free.Count != 0
            get { return free.Count != 0; }
        }

        // Slot 8
        // RVA: 0x2111FC8：free.Push(instance)
        public virtual void Bring(T instance)
        {
            free.Push(instance);
        }

        // Slot 9
        // RVA: 0x2111FF0
        public virtual T Take()
        {
            if (free.Count == 0)
            {
                // 0x21120B8: StringLiteral_12171
                Debug.LogError("it's not found that available instance in pool, use Bring methods.");
                return default(T);
            }

            T instance = free.Pop();    // 0x2112054–0x2112064
            used.Add(instance);         // 0x2112068–0x211208C
            return instance;
        }

        // Slot 10
        // RVA: 0x21120E4
        public virtual void Release(T instance)
        {
            if (used.Contains(instance))    // 0x2112124–0x2112140
            {
                used.Remove(instance);      // 0x2112148–0x2112164
                free.Push(instance);        // 0x2112168–0x2112190
            }
            else
            {
                // 0x21121B8: StringLiteral_19503
                Debug.LogError("it's not found that instance in an used instance list.");
            }
        }

        // Slot 11
        // RVA: 0x21121D8
        public virtual void ReleaseAll()
        {
            foreach (T instance in used)    // 0x2112224–0x21122B0
            {
                free.Push(instance);        // 0x211226C–0x2112288
            }

            used.Clear();                   // 0x2112348–0x2112360
        }

        // RVA: 0x21123B4
        public ObjectPool()
        {
            free = new Stack<T>();      // 0x2112408
            used = new HashSet<T>();    // 0x2112448
        }
    }
}
