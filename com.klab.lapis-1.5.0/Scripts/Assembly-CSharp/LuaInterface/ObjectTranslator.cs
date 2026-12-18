// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaInterface.ObjectTranslator
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace LuaInterface
{
    public partial class ObjectTranslator
    {
        public readonly Dictionary<object, int> objectsBackMap;
        public readonly LuaObjectPool objects;
        private List<ObjectTranslator.DelayGC> gcList;
        private Action<object, int> removeInvalidObject;
        private static ObjectTranslator _translator;
        public bool LogGC { get; set; }


        // RVA: 0x1F6DF44
        public ObjectTranslator()
        {
            objectsBackMap = new Dictionary<object, int>(257, new CompareObject());
            objects = new LuaObjectPool();
            gcList = new List<DelayGC>();
            LogGC = false;
            _translator = this;
            removeInvalidObject = RemoveObject;
        }

        // RVA: 0x1F6E09C
        public int AddObject(object obj)
        {
                        int index = objects.Add(obj);

                        if (!TypeChecker.IsValueType(obj.GetType()))
                        {
                            objectsBackMap[obj] = index;
                        }

                        return index;
        }

        // RVA: 0x1F6E1BC
        public static ObjectTranslator Get(IntPtr L)
        {
            #if !MULTI_STATE
                        return _translator;
            #else

                        if (LuaState.mainState != null && LuaState.mainState.L == ptr)
                        {
                            return LuaState.mainState;
                        }            

                        LuaState state = null;

                        if (stateMap.TryGetValue(ptr, out state))
                        {
                            return state;
                        }
                        else
                        {
                            return Get(LuaDLL.tolua_getmainstate(ptr));
                        }
            #endif
        }

        // RVA: 0x1F6E224
        private void RemoveObject(object o, int udata)
        {
                        int index = -1;

                        if (objectsBackMap.TryGetValue(o, out index) && index == udata)
                        {
                            objectsBackMap.Remove(o);
                        }
        }

        // RVA: 0x1F6E2D4
        public void RemoveObject(int udata)
        {
                        //只有lua gc才能移除
                        object o = objects.Remove(udata);

                        if (o != null)
                        {
                            if (!TypeChecker.IsValueType(o.GetType()))
                            {
                                RemoveObject(o, udata);
                            }

                            if (LogGC)
                            {
                                Debugger.Log("gc object {0}, id {1}", o, udata);
                            }
                        }
        }

        // RVA: 0x1F6E3F8
        public object GetObject(int udata)
        {
                        return objects.TryGetValue(udata);         
        }

        // RVA: 0x1F6E414
        public void Destroy(int udata)
        {
            object o = objects.Destroy(udata);
            if (o == null) return;
            if (!TypeChecker.IsValueType(o.GetType())) RemoveObject(o, udata);
            if (LogGC) Debugger.Log("destroy object {0}, id {1}", o, udata);
        }

        // RVA: 0x1F6E538
        public void DelayDestroy(int id, float time)
        {
                        UnityEngine.Object obj = (UnityEngine.Object)GetObject(id);

                        if (obj != null)
                        {
                            gcList.Add(new DelayGC(id, obj, time));
                        }            
        }

        // RVA: 0x1F6E6BC
        public bool Getudata(object o, out int index)
        {
                        index = -1;
                        return objectsBackMap.TryGetValue(o, out index);
        }

        // RVA: 0x1F6E734
        public void Destroyudata(int udata)
        {
                        objects.Destroy(udata);
        }

        // RVA: 0x1F6E750
        public void SetBack(int index, object o)
        {
                        objects.Replace(index, o);            
        }

        // RVA: 0x1F6E76C
        private bool RemoveFromGCList(int id)
        {
            int index = gcList.FindIndex(p => p.id == id);
            if (index < 0) return false;
            gcList.RemoveAt(index);
            return true;
        }

        // RVA: 0x1F6E868
        private void DestroyUnityObject(int udata, UnityEngine.Object obj)
        {
            object o = objects.TryGetValue(udata);
            if (object.ReferenceEquals(o, obj))
            {
                RemoveObject(o, udata);
                objects.Destroy(udata);
                if (LogGC)
                {
                    Debugger.Log("destroy object {0}, id {1}", o, udata);
                }
            }
            UnityEngine.Object.Destroy(obj);
        }

        // RVA: 0x1F6E998
        public void Collect()
        {
            if (gcList.Count == 0) return;
            float delta = Time.deltaTime;
            for (int i = gcList.Count - 1; i >= 0; --i)
            {
                float remaining = gcList[i].time - delta;
                if (remaining <= 0f)
                {
                    DestroyUnityObject(gcList[i].id, gcList[i].obj);
                    gcList.RemoveAt(i);
                }
                else gcList[i].time = remaining;
            }
        }

        // RVA: 0x1F6EAF8
        public void StepCollect()
        {
            objects.StepCollect(removeInvalidObject);
        }

        // RVA: 0x1F6EB1C
        public void Dispose()
        {
            objectsBackMap.Clear();
            objects.Clear();
            _translator = null;
        }

        // RVA: 0x1F6EBB4
        static ObjectTranslator()
        {

        }
    }
}
