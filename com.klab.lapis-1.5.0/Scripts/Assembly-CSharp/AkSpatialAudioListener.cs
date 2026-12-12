// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkSpatialAudioListener（Wwise 空间音频听者组件，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public class AkSpatialAudioListener : MonoBehaviour
{
    private static AkSpatialAudioListener s_SpatialAudioListener;                 // 0x0
    private static readonly SpatialAudioListenerList spatialAudioListeners;        // 0x8
    private AkAudioListener AkAudioListener;                                       // 0x18

    // RVA: 0x1CB5740
    public static AkAudioListener TheSpatialAudioListener
    {
        get
        {
            if (s_SpatialAudioListener != null)   // 0x1CB57CC
            {
                return s_SpatialAudioListener.AkAudioListener;   // 0x1CB5804
            }

            return null;
        }
    }

    // RVA: 0x1CB5818
    public static SpatialAudioListenerList SpatialAudioListeners
    {
        get { return spatialAudioListeners; }
    }

    // RVA: 0x1CB5880
    private void Awake()
    {
        AkAudioListener = GetComponent<AkAudioListener>();   // 0x1CB58C4
    }

    // RVA: 0x1CB58D8
    private void OnEnable()
    {
        spatialAudioListeners.Add(this);   // 0x1CB5948
    }

    // RVA: 0x1CB5A24
    private void OnDisable()
    {
        spatialAudioListeners.Remove(this);   // 0x1CB5A94
    }

    // RVA: 0x1CB5B54
    public AkSpatialAudioListener()
    {
    }

    // RVA: 0x1CB5B5C
    static AkSpatialAudioListener()
    {
        spatialAudioListeners = new SpatialAudioListenerList();   // 0x1CB5BB4
    }

    // -------------------------------------------------------------------------
    public class SpatialAudioListenerList
    {
        private readonly List<AkSpatialAudioListener> listenerList;   // 0x10

        // RVA: 0x1CB5C34
        public List<AkSpatialAudioListener> ListenerList
        {
            get { return listenerList; }
        }

        // RVA: 0x1CB5950
        public bool Add(AkSpatialAudioListener listener)
        {
            if (listener == null || listenerList.Contains(listener))   // 0x1CB59B8 / 0x1CB59D8
            {
                return false;
            }

            listenerList.Add(listener);   // 0x1CB5A00
            Refresh();                    // 0x1CB5A08
            return true;
        }

        // RVA: 0x1CB5A9C
        public bool Remove(AkSpatialAudioListener listener)
        {
            if (listener == null)   // 0x1CB5B04
            {
                return false;
            }

            if (!listenerList.Remove(listener))   // 0x1CB5B24
            {
                return false;
            }

            Refresh();   // 0x1CB5B30
            return true;
        }

        // RVA: 0x1CB5C3C
        private void Refresh()
        {
            if (listenerList.Count == 0)   // 0x1CB5C80
            {
                if (s_SpatialAudioListener != null)   // 0x1CB5CEC
                {
                    AkSoundEngine.UnregisterSpatialAudioListener(
                        s_SpatialAudioListener.gameObject);   // 0x1CB5D50
                }

                s_SpatialAudioListener = null;
                return;
            }

            if (listenerList.Count != 1)   // 0x1CB5C88
            {
                return;
            }

            if (s_SpatialAudioListener != null)   // 0x1CB5CEC
            {
                AkSoundEngine.UnregisterSpatialAudioListener(
                    s_SpatialAudioListener.gameObject);   // 0x1CB5D50
            }

            s_SpatialAudioListener = listenerList[0];   // 0x1CB5D94
            AkSoundEngine.RegisterSpatialAudioListener(
                s_SpatialAudioListener.gameObject);     // 0x1CB5DEC
        }

        // RVA: 0x1CB5BC4
        public SpatialAudioListenerList()
        {
            listenerList = new List<AkSpatialAudioListener>();   // 0x1CB5C1C
        }
    }
}
