using System;
using System.Collections.Generic;
using UnityEngine;

namespace Jigbox.Components
{
    [DisallowMultipleComponent]
    public abstract class ButtonSoundBase : MonoBehaviour, IButtonExtendComponent
    {
        [HideInInspector, SerializeField] protected List<SoundEntry> entries; // 0x18

        // RVA: 0x1E0F748
        public List<SoundEntry> Entries => entries;

        // RVA: 0x1E0F750
        public void NoticeEvent(InputEventType type)
        {
            foreach (var entry in entries)
            {
                if (entry.Type != type) continue;
                PlaySound(entry.EventName);
            }
        }

        // RVA: 0x1E0FAC4
        protected virtual void Awake()
        {
            foreach (var entry in entries)
            {
                // 提前解析并缓存静态字段路径对应的音效名。
                _ = entry.EventName;
            }
        }

        // RVA: 0x1E0FBB8
        protected ButtonSoundBase()
        {
            entries = new List<SoundEntry>();
        }

        public abstract System.Type SoundDefinitionClass { get; }
        protected abstract void PlaySound(string eventName);

        [System.Serializable] public class SoundEntry
        {
            [UnityEngine.SerializeField] private InputEventType type; // 0x10
            [UnityEngine.SerializeField] protected string fieldPath;  // 0x18
            [System.NonSerialized] protected string eventName;  // 0x20
            [System.NonSerialized] protected bool isCached;     // 0x28

            // RVA: 0x1E0FC28
            public InputEventType Type => type;
            // RVA: 0x1E0FC30
            public string FieldPath => fieldPath;

            // RVA: 0x1E0F874
            public string EventName
            {
                get
                {
                    if (!string.IsNullOrEmpty(eventName)) return eventName;
                    if (isCached || string.IsNullOrEmpty(fieldPath)) return string.Empty;
                    isCached = true;
                    int index = fieldPath.LastIndexOf("/");
                    if (index == -1) return string.Empty;
                    string typeName = fieldPath.Substring(0, index).Replace('/', '.');
                    string fieldName = fieldPath.Substring(index + 1);
                    System.Type type = System.Type.GetType(typeName + ", Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")
                        ?? System.Type.GetType(typeName);
                    if (type == null) return string.Empty;
                    var field = type.GetField(fieldName, System.Reflection.BindingFlags.Public
                        | System.Reflection.BindingFlags.Static);
                    if (field == null) return string.Empty;
                    if (field.FieldType != typeof(string)) return string.Empty;
                    eventName = field.GetValue(null) as string;
                    return eventName;
                }
            }

            // RVA: 0x1E0FC38
            public SoundEntry(InputEventType type)
            {
                this.type = type;
            }

            // RVA: 0x1E0FC64
            public SoundEntry(InputEventType type, string fieldPath)
            {
                this.type = type;
                this.fieldPath = fieldPath;
            }
        }
    }
}
