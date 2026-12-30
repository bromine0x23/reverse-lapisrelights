// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaInterface.LuaRIDX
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
    public class LuaRIDX
    {
        public int LUA_RIDX_MAINTHREAD;
        public int LUA_RIDX_GLOBALS;
        public int LUA_RIDX_PRELOAD;
        public int LUA_RIDX_LOADED;

        // RVA: 0x229DC1C
        public LuaRIDX()
        {
            LUA_RIDX_MAINTHREAD = 1;
            LUA_RIDX_GLOBALS = 2;
            LUA_RIDX_PRELOAD = 25;
            LUA_RIDX_LOADED = 26;
        }
    }
}
