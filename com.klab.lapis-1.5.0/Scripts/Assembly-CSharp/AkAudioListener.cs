// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkAudioListener（Wwise 听者组件，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  已还原：全部 13 个方法，以及嵌套 BaseListenerList / DefaultListenerList。
//  依赖：AkGameObj（尚未还原，暂以桩代替）、AkSoundEngine 子集。
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Wwise/AkAudioListener")]
[RequireComponent(typeof(AkGameObj))]
[DisallowMultipleComponent]
[DefaultExecutionOrder(-100)]
public class AkAudioListener : MonoBehaviour
{
    private static readonly DefaultListenerList defaultListeners;   // 0x0
    private ulong akGameObjectID;                                    // 0x18
    private List<AkGameObj> EmittersToStartListeningTo;              // 0x20
    private List<AkGameObj> EmittersToStopListeningTo;               // 0x28
    public bool isDefaultListener;                                   // 0x30
    [SerializeField] public int listenerId;                          // 0x34

    // RVA: 0x163FB74
    public static DefaultListenerList DefaultListeners
    {
        get { return defaultListeners; }
    }

    // RVA: 0x163FBDC
    public void StartListeningToEmitter(AkGameObj emitter)
    {
        EmittersToStartListeningTo.Add(emitter);      // 0x163FC30
        EmittersToStopListeningTo.Remove(emitter);    // 0x163FC58
    }

    // RVA: 0x163FC60
    public void StopListeningToEmitter(AkGameObj emitter)
    {
        EmittersToStartListeningTo.Remove(emitter);   // 0x163FCB4
        EmittersToStopListeningTo.Add(emitter);       // 0x163FCDC
    }

    // RVA: 0x163FCE4
    public void SetIsDefaultListener(bool isDefault)
    {
        if ((isDefaultListener ? 1 : 0) != (isDefault ? 1 : 0))   // 0x163FD2C
        {
            isDefaultListener = isDefault;                        // 0x163FD38

            if (isDefault)
            {
                defaultListeners.Add(this);                       // 0x163FE3C（slot 4）
            }
            else
            {
                defaultListeners.Remove(this);                    // 0x163FE3C（slot 5）
            }
        }
    }

    // RVA: 0x163FE44
    private void Awake()
    {
        AkGameObj akGameObj = GetComponent<AkGameObj>();          // 0x163FE88
        if (akGameObj != null)
        {
            akGameObj.Register();                                 // 0x163FED0
        }

        akGameObjectID = AkSoundEngine.GetAkGameObjectID(gameObject);   // 0x163FF10
    }

    // RVA: 0x163FF28
    private void OnEnable()
    {
        if (isDefaultListener)                                    // 0x163FF60
        {
            defaultListeners.Add(this);                           // 0x163FFEC（slot 4）
        }
    }

    // RVA: 0x1640004
    private void OnDisable()
    {
        if (isDefaultListener)                                    // 0x164003C
        {
            defaultListeners.Remove(this);                        // 0x16400C8（slot 5）
        }
    }

    // RVA: 0x16400E0
    private void Update()
    {
        for (int i = 0; i < EmittersToStartListeningTo.Count; i++)   // 0x1640124
        {
            EmittersToStartListeningTo[i].AddListener(this);         // 0x1640158
        }

        EmittersToStartListeningTo.Clear();                          // 0x164017C

        for (int i = 0; i < EmittersToStopListeningTo.Count; i++)    // 0x164018C
        {
            EmittersToStopListeningTo[i].RemoveListener(this);       // 0x16401C0
        }

        EmittersToStopListeningTo.Clear();                           // 0x16401E8
    }

    // RVA: 0x16401EC
    public ulong GetAkGameObjectID()
    {
        return akGameObjectID;
    }

    // RVA: 0x16401F4
    public void Migrate14()
    {
        Debug.Log("WwiseUnity: AkAudioListener.Migrate14 for " + gameObject.name);   // 0x164029C
        isDefaultListener = listenerId == 0;                                        // 0x16402A0
    }

    // RVA: 0x16402B8
    public AkAudioListener()
    {
        akGameObjectID = ulong.MaxValue;                       // 0x16402F4
        EmittersToStartListeningTo = new List<AkGameObj>();    // 0x164031C
        EmittersToStopListeningTo = new List<AkGameObj>();     // 0x1640338
        isDefaultListener = true;                              // 0x164033C
    }

    // RVA: 0x1640358
    static AkAudioListener()
    {
        defaultListeners = new DefaultListenerList();          // 0x16403B0
    }

    // -------------------------------------------------------------------------
    //  嵌套：听者列表基类
    // -------------------------------------------------------------------------
    public class BaseListenerList
    {
        private readonly List<ulong> listenerIdList;              // 0x10
        private readonly List<AkAudioListener> listenerList;      // 0x18

        // RVA: 0x16403C4
        public List<AkAudioListener> ListenerList
        {
            get { return listenerList; }
        }

        // RVA: 0x16403CC
        public virtual bool Add(AkAudioListener listener)
        {
            if (listener == null)                                  // 0x1640434
            {
                return false;
            }

            if (listenerIdList.Contains(listener.akGameObjectID))  // 0x164045C
            {
                return false;
            }

            listenerIdList.Add(listener.akGameObjectID);           // 0x1640484
            listenerList.Add(listener);                            // 0x16404A0
            return true;
        }

        // RVA: 0x16404BC
        public virtual bool Remove(AkAudioListener listener)
        {
            if (listener == null)                                  // 0x1640524
            {
                return false;
            }

            if (!listenerIdList.Remove(listener.akGameObjectID))   // 0x1640548
            {
                return false;
            }

            listenerList.Remove(listener);                         // 0x1640568
            return true;
        }

        // RVA: 0x164058C
        public ulong[] GetListenerIds()
        {
            return listenerIdList.ToArray();                       // 0x16405DC
        }

        // RVA: 0x16405E4
        public BaseListenerList()
        {
            listenerIdList = new List<ulong>();                    // 0x164063C
            listenerList = new List<AkAudioListener>();            // 0x1640664
        }
    }

    // -------------------------------------------------------------------------
    //  嵌套：默认听者列表
    // -------------------------------------------------------------------------
    public class DefaultListenerList : BaseListenerList
    {
        // RVA: 0x164067C
        public override bool Add(AkAudioListener listener)
        {
            if (!base.Add(listener))                               // 0x16406C0
            {
                return false;
            }

            if (AkSoundEngine.IsInitialized())                     // 0x16406EC
            {
                AkSoundEngine.AddDefaultListener(listener.gameObject);   // 0x164072C
            }

            return true;
        }

        // RVA: 0x1640750
        public override bool Remove(AkAudioListener listener)
        {
            if (!base.Remove(listener))                            // 0x1640794
            {
                return false;
            }

            if (AkSoundEngine.IsInitialized())                     // 0x16407C0
            {
                AkSoundEngine.RemoveDefaultListener(listener.gameObject);   // 0x1640800
            }

            return true;
        }

        // RVA: 0x16403C0
        public DefaultListenerList()
        {
        }
    }
}
