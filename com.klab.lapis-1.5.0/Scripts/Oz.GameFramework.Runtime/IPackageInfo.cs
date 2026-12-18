// =============================================================================
//  Lapis Re:Lights 1.5.0 — Oz.GameFramework.Runtime.dll
//  Oz.GameFramework.Runtime.IPackageInfo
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

namespace Oz.GameFramework.Runtime
{
    public interface IPackageInfo
    {
        public abstract bool HasFlag(ePackageFlag flag);
        public abstract void AddFlag(ePackageFlag flag);
        public abstract void RemoveFlag(ePackageFlag flag);
        public abstract string GetFilePath();
        public abstract string Name { get; }
        public abstract ulong Size { get; }
        public abstract string Hash { get; }
        public abstract int Flags { get; }
    }
}
