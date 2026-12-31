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
                instance = NullableInstance;
                if (instance == null) instance = CreateInstance<TwitterSettings>();
                return instance;
            }
        }

        // RVA: 0x19C74C4
        public static TwitterSettings NullableInstance
        {
            get
            {
                if (instance == null)
                    instance = Resources.Load(TWITTER_KIT_SETTINGS_ASSET_NAME) as TwitterSettings;
                return instance;
            }
        }

        // RVA: 0x19C75FC
        public static string ConsumerKey
        {
            get
            {
                return Instance.consumerKey;
            }
            // RVA: 0x19C7668
            set
            {
                if (Instance.consumerKey == value) return;
                Instance.consumerKey = value;
                SettingsChanged();
            }
        }

        // RVA: 0x19C7838
        public static string ConsumerSecret
        {
            get
            {
                return Instance.consumerSecret;
            }
            // RVA: 0x19C78A4
            set
            {
                if (Instance.consumerSecret == value) return;
                Instance.consumerSecret = value;
                SettingsChanged();
            }
        }

        // RVA: 0x19C7954
        public static void RegisterChangeEventCallback(OnChangeCallback callback)
        {
            onChangeCallbacks.Add(callback);
        }

        // RVA: 0x19C79D8
        public static void UnregisterChangeEventCallback(OnChangeCallback callback)
        {
            onChangeCallbacks.Remove(callback);
        }

        // RVA: 0x19C7718
        private static void SettingsChanged()
        {
            // RVA: 0x19C7BA8
            onChangeCallbacks.ForEach(callback => callback());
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
