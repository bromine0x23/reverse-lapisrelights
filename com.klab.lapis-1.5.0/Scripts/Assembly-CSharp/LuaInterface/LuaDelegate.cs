// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaInterface.LuaDelegate
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System;
using System.Runtime.CompilerServices;
using System.Reflection;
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
    public class LuaDelegate
    {
        public LuaFunction func;
        public LuaTable self;
        public MethodInfo method;

        // RVA: 0x22928E4
        public LuaDelegate(LuaFunction func)
        {
                        this.func = func;
        }

        // RVA: 0x2292910
        public LuaDelegate(LuaFunction func, LuaTable self)
        {
                        this.func = func;
                        this.self = self;
        }

        // RVA: 0x2292948
        public virtual void Dispose()
        {
            method = null;
            if (func != null)
            {
                func.Dispose(1);
                func = null;
            }
            if (self != null)
            {
                self.Dispose(1);
                self = null;
            }
        }

        // RVA: 0x22929D0
        public override bool Equals(object o)
        {
            if (o == null) return func == null && self == null;
            var other = o as LuaDelegate;
            return other != null && other.func == func && other.self == self && other.func != null;
        }

        // RVA: 0x2292AE8
        private static bool CompareLuaDelegate(LuaDelegate a, LuaDelegate b)
        {
                        if (System.Object.ReferenceEquals(a, b))
                        {
                            return true;
                        }

                        object l = a;
                        object r = b;

                        if (l == null && r != null)
                        {
                            return b.func == null && b.self == null;
                        }

                        if (l != null && r == null)
                        {
                            return a.func == null && a.self == null;
                        }

                        if (a.func != b.func || a.self != b.self)
                        {
                            return false;
                        }

                        return a.func != null;
        }

        // RVA: 0x2292AE4
        public static bool operator ==(LuaDelegate a, LuaDelegate b)
        {
            return CompareLuaDelegate(a, b);
        }

        // RVA: 0x2292BAC
        public static bool operator !=(LuaDelegate a, LuaDelegate b)
        {
            return !CompareLuaDelegate(a, b);
        }

        // RVA: 0x2292BC8
        public override int GetHashCode()
        {
                        return RuntimeHelpers.GetHashCode(this);            
        }
    }
}
