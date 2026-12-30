// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jackpot.SceneTransitionSupport
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace Jackpot
{
    public static class SceneTransitionSupport
    {
        private const string SceneParameterPrefix = "SceneTransitionSupport.Scene.";
        private const string PrevSceneKey = "SceneTransitionSupport.PrevScene";
        private const string PrevSceneNameKey = "SceneTransitionSupport.PrevSceneName";

        // RVA: 0x1EA18C0
        public static void ChangeScene(this ISceneTransitionSupport self, string sceneName, IMemory parameter = null)
        {
                        ChangeSceneCore(sceneName, parameter);
        }

        // RVA: 0x1EA194C
        public static AsyncOperation ChangeSceneAsync(this ISceneTransitionSupport self, string sceneName, IMemory parameter = null)
        {
                        return ChangeSceneAsyncCore(sceneName, parameter);
        }

        // RVA: 0x1EA19D8
        public static IMemory GetSceneParameter(this ISceneTransitionSupport self, string sceneName = null)
        {
                        return GetSceneParameterCore(sceneName);
        }

        // RVA: 0x1EA1AF4
        public static void StoreSceneParameter(this ISceneTransitionSupport self, string sceneName, IMemory parameter)
        {
                        StoreSceneParameterCore(sceneName, parameter);
        }

        // RVA: 0x1EA1D44
        public static void DeleteSceneParameter(this ISceneTransitionSupport self, string sceneName = null)
        {
                        if (string.IsNullOrEmpty(sceneName))
                        {
                            sceneName = SceneManager.GetActiveScene().name;
                        }

                        ApplicationCache.Instance.Remove(SceneParameterKey(sceneName));
        }

        // RVA: 0x1EA1E84
        public static string GetPrevSceneName(this ISceneTransitionSupport self)
        {
                        return GetSceneParameterCore(null).Get<string>("SceneTransitionSupport.PrevSceneName");
        }

        // RVA: 0x1EA1FBC
        public static int GetPrevScene(this ISceneTransitionSupport self)
        {
                        return GetSceneParameterCore(null).Get<int>("SceneTransitionSupport.PrevScene");
        }

        public static void ChangeScene<TParam>(this ISceneTransitionSupport self, string sceneName, TParam parameter) where TParam : IMemory
        {
            ChangeSceneCore(sceneName, parameter);
        }

        public static AsyncOperation ChangeSceneAsync<TParam>(this ISceneTransitionSupport self, string sceneName, TParam parameter) where TParam : IMemory
        {
            return ChangeSceneAsyncCore(sceneName, parameter);
        }

        public static TParam GetSceneParameter<TParam>(this ISceneTransitionSupport self, string sceneName = null) where TParam : IMemory
        {
            return (TParam)GetSceneParameterCore(sceneName);
        }

        public static void StoreSceneParameter<TParam>(this ISceneTransitionSupport self, string sceneName, TParam parameter) where TParam : IMemory
        {
            StoreSceneParameterCore(sceneName, parameter);
        }

        // RVA: 0x1EA18CC
        private static void ChangeSceneCore(string sceneName, IMemory parameter = null)
        {
                        StoreSceneParameterCore(sceneName, parameter);
                        SceneManager.LoadScene(sceneName);
        }

        // RVA: 0x1EA1958
        private static AsyncOperation ChangeSceneAsyncCore(string sceneName, IMemory parameter = null)
        {
                        StoreSceneParameterCore(sceneName, parameter);
                        return SceneManager.LoadSceneAsync(sceneName);
        }

        // RVA: 0x1EA19E0
        private static IMemory GetSceneParameterCore(string sceneName = null)
        {
                        if (string.IsNullOrEmpty(sceneName))
                        {
                            sceneName = SceneManager.GetActiveScene().name;
                        }

                        IMemory memory = ApplicationCache.Instance.Get<IMemory>(SceneParameterKey(sceneName));
                        if (memory == null)
                        {
                            memory = new Memory();
                        }

                        return memory;
        }

        // RVA: 0x1EA1B00
        private static void StoreSceneParameterCore(string sceneName, IMemory parameter)
        {
                        if (parameter == null)
                        {
                            parameter = GetSceneParameterCore(sceneName);
                        }

                        parameter.Set("SceneTransitionSupport.PrevScene", SceneManager.GetActiveScene().buildIndex);
                        parameter.Set("SceneTransitionSupport.PrevSceneName", SceneManager.GetActiveScene().name);
                        ApplicationCache.Instance.Set(SceneParameterKey(sceneName), parameter);
        }

        // RVA: 0x1EA1E28
        private static string SceneParameterKey(string sceneName)
        {
                        ValidateSceneName(sceneName);
                        return "SceneTransitionSupport.Scene." + sceneName;
        }

        // RVA: 0x1EA20F4
        private static void ValidateSceneName(string sceneName)
        {
                        if (string.IsNullOrEmpty(sceneName) || sceneName.Trim().Length == 0)
                        {
                            throw new ArgumentException("scene name is not valid");
                        }
        }
    }
}
