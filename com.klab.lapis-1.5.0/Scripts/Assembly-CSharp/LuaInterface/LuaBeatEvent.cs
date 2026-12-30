// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaInterface.LuaBeatEvent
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
    public class LuaBeatEvent : IDisposable
    {
        protected LuaState luaState;
        protected bool beDisposed;
        private LuaTable self;
        private LuaFunction _add;
        private LuaFunction _remove;

        // RVA: 0x2288BD8
        public LuaBeatEvent(LuaTable table)
        {
                        self = table;
                        luaState = table.GetLuaState();
                        self.AddRef();

                        _add = self.GetLuaFunction("Add");
                        _remove = self.GetLuaFunction("Remove");
        }

        // RVA: 0x2288C94
        public void Dispose()
        {
            self.Dispose();
            _add.Dispose();
            _remove.Dispose();
            Clear();
        }

        // RVA: 0x2288D00
        private void Clear()
        {
            _add = _remove = null;
            self = null;
            luaState = null;
        }

        // RVA: 0x2288D10
        public void Dispose(bool disposeManagedResources)
        {
            if (beDisposed) return;
            beDisposed = true;
            if (_add != null)
            {
                _add.Dispose(disposeManagedResources);
                _add = null;
            }
            if (_remove != null)
            {
                _remove.Dispose(disposeManagedResources);
                _remove = null;
            }
            if (self != null) self.Dispose(disposeManagedResources);
            Clear();
        }

        // RVA: 0x2288DD0
        public void Add(LuaFunction func, LuaTable obj)
        {
                        if (func == null)
                        {
                            return;
                        }

                        _add.BeginPCall();
                        _add.Push(self);
                        _add.Push(func);
                        _add.Push(obj);
                        _add.PCall();
                        _add.EndPCall();
        }

        // RVA: 0x2288EB4
        public void Remove(LuaFunction func, LuaTable obj)
        {
                        if (func == null)
                        {
                            return;
                        }

                        _remove.BeginPCall();
                        _remove.Push(self);
                        _remove.Push(func);
                        _remove.Push(obj);
                        _remove.PCall();
                        _remove.EndPCall();
        }
    }
}
