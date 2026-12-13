// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaInterface.LuaEvent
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
    public class LuaEvent : IDisposable
    {
        protected LuaState luaState;
        protected bool beDisposed;
        private LuaTable self;
        private LuaFunction _add;
        private LuaFunction _remove;
        private int count = 1;
        private bool IsAlive = true;
        private int reference = -1;
        private string name;

        // RVA: 0x2293154
        public LuaEvent(LuaTable table)
        {
                        self = table;
                        luaState = table.GetLuaState();
                        self.AddRef();

                        _add = self.GetLuaFunction("Add");
                        _remove = self.GetLuaFunction("Remove");
                        //_call = self.GetLuaFunction("__call");            
        }

        // RVA: 0x2293210
        public void Dispose()
        {
                        --count;

                        if (count > 0)
                        {
                            return;
                        }

                        IsAlive = false;
                        Dispose(true);            
        }

        // RVA: 0x229327C
        private void Clear()
        {
                        //_call = null;
                        _add = null;
                        _remove = null;
                        self = null;            
                        luaState = null;
        }

        // RVA: 0x229328C
        public void Dispose(bool disposeManagedResources)
        {
                        if (!beDisposed)
                        {
                            beDisposed = true;   

                            if (reference > 0 && luaState != null)
                            {
                                luaState.CollectRef(reference, name, !disposeManagedResources);
                            }

                            reference = -1;
                            luaState = null;
                            count = 0;
                        }            
        }

        // RVA: 0x229334C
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

        // RVA: 0x22933F4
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
