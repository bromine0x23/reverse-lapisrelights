// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TwitterKit.Unity.Settings.TwitterSettings
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

namespace TwitterKit.Unity.Settings
{
    public class TwitterSettings : ScriptableObject
    {
        private const string SET_SETTINGS_INFO = "To Set: In the main Unity editor navigate to \'Twitter Kit -> Settings\' (make sure the Inspector tab is open).";
        public const string TWITTER_KIT_SETTINGS_ASSET_NAME = "TwitterKitSettings";
        public const string TWITTER_KIT_SETTINGS_PATH = "Twitter/Resources";
        public const string API_KEY_NOT_SET =
            "Your Twitter App API Key has not been set. To Set: In the main Unity editor navigate to 'Twitter Kit -> Settings' (make sure the Inspector tab is open).";
        public const string API_SECRET_NOT_SET =
            "Your Twitter App API Secret has not been set. To Set: In the main Unity editor navigate to 'Twitter Kit -> Settings' (make sure the Inspector tab is open).";

        private static TwitterSettings instance;                          // 0x0
        private static List<OnChangeCallback> onChangeCallbacks;          // 0x8
        [UnityEngine.SerializeField] private string consumerKey;                                       // 0x18
        [UnityEngine.SerializeField] private string consumerSecret;                                    // 0x20

        public delegate void OnChangeCallback();

        // RVA: 0x19C73B8
        public static TwitterSettings Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = Resources.Load<TwitterSettings>(TWITTER_KIT_SETTINGS_ASSET_NAME);
                    if (instance == null) instance = CreateInstance<TwitterSettings>();
                }
                return instance;
            }
        }

        // RVA: 0x19C74C4
        public static TwitterSettings NullableInstance
        {
            get
            {
                if (instance == null)
                    instance = Resources.Load<TwitterSettings>(TWITTER_KIT_SETTINGS_ASSET_NAME);
                return instance;
            }
        }

        // RVA: 0x19C75FC
        public static string ConsumerKey
        {
            get
            {
                TwitterSettings settings = Instance;
                if (string.IsNullOrEmpty(settings.consumerKey))
                    Debug.LogError(API_KEY_NOT_SET);
                return settings.consumerKey;
            }
            // RVA: 0x19C7668
            set
            {
                Instance.consumerKey = value;
                SettingsChanged();
            }
        }

        // RVA: 0x19C7838
        public static string ConsumerSecret
        {
            get
            {
                TwitterSettings settings = Instance;
                if (string.IsNullOrEmpty(settings.consumerSecret))
                    Debug.LogError(API_SECRET_NOT_SET);
                return settings.consumerSecret;
            }
            // RVA: 0x19C78A4
            set
            {
                Instance.consumerSecret = value;
                SettingsChanged();
            }
        }

        // RVA: 0x19C7954
        public static void RegisterChangeEventCallback(OnChangeCallback callback)
        {
            if (onChangeCallbacks == null) onChangeCallbacks = new List<OnChangeCallback>();
            if (callback != null && !onChangeCallbacks.Contains(callback))
                onChangeCallbacks.Add(callback);
        }

        // RVA: 0x19C79D8
        public static void UnregisterChangeEventCallback(OnChangeCallback callback)
        {
            if (onChangeCallbacks != null && callback != null)
                onChangeCallbacks.Remove(callback);
        }

        // RVA: 0x19C7718
        private static void SettingsChanged()
        {
            if (onChangeCallbacks == null) return;
            OnChangeCallback[] callbacks = onChangeCallbacks.ToArray();
            foreach (OnChangeCallback callback in callbacks) callback?.Invoke();
        }

        // RVA: 0x19C7A5C
        public TwitterSettings()
        {
            consumerKey = string.Empty;
            consumerSecret = string.Empty;
        }

        // RVA: 0x19C7AC8
        static TwitterSettings()
        {
            onChangeCallbacks = new List<OnChangeCallback>();
        }
    }
}
