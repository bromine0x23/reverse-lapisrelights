// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Oz.Timeline.EventMarker
//  来源：libil2cpp.so (ARM64) Hex-Rays 伪代码 + Il2CppDumper 元数据
//        get_id    : new PropertyName(EventName ?? string.Empty)
//        get_flags : TriggerInEditMode (+ Retroactive) (+ TriggerOnce)
// =============================================================================

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Oz.Timeline
{
    [System.Serializable] public class EventMarker : Marker, INotification, INotificationOptionProvider
    {
        [SerializeField] private bool m_Retroactive;
        [SerializeField] private bool m_EmitOnce;
        [SerializeField] private string m_EventName;
        [SerializeField] private EventData m_EventData;

        // RVA: 0x13D75B4 / 0x13D75BC
        public bool Retroactive { get => m_Retroactive; set => m_Retroactive = value; }
        // RVA: 0x13D75C8 / 0x13D75D0
        public bool EmitOnce { get => m_EmitOnce; set => m_EmitOnce = value; }
        // RVA: 0x13D75DC / 0x13D75E4
        public string EventName { get => m_EventName; set => m_EventName = value; }
        // RVA: 0x13D75EC / 0x13D75F4
        public EventData EventData { get => m_EventData; set => m_EventData = value; }

        // RVA: 0x13D75FC
        PropertyName INotification.id
        {
            get { return new PropertyName(EventName ?? string.Empty); }
        }

        // RVA: 0x13D7674
        NotificationFlags INotificationOptionProvider.flags
        {
            get
            {
                NotificationFlags flags = Retroactive
                    ? NotificationFlags.TriggerInEditMode | NotificationFlags.Retroactive
                    : NotificationFlags.TriggerInEditMode;
                if (EmitOnce)
                {
                    flags |= NotificationFlags.TriggerOnce;
                }
                return flags;
            }
        }

        // RVA: 0x13D769C
        public EventMarker()
        {
        }
    }
}
