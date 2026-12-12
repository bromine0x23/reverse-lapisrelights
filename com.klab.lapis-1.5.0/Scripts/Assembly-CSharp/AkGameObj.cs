// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkGameObj（Wwise 游戏对象组件，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  已还原：全部 18 个方法。
//  依赖：AkGameObjListenerList、AkGameObjPositionData /
//        AkGameObjPositionOffsetData / AkGameObjPosOffsetData、
//        AkTriggerHandler、AkGameObjEnvironmentData —— 均已还原。
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Wwise/AkGameObj")]
[DisallowMultipleComponent]
[ExecuteInEditMode]
[DefaultExecutionOrder(-100)]
public class AkGameObj : MonoBehaviour
{
    [SerializeField] private AkGameObjListenerList m_listeners;   // 0x18
    public bool isEnvironmentAware;                                // 0x20
    [SerializeField] private bool isStaticObject;                  // 0x21
    private Collider m_Collider;                                   // 0x28
    private AkGameObjEnvironmentData m_envData;                    // 0x30
    private AkGameObjPositionData m_posData;                       // 0x38
    public AkGameObjPositionOffsetData m_positionOffsetData;       // 0x40
    private bool isRegistered;                                     // 0x48
    [HideInInspector][SerializeField] private AkGameObjPosOffsetData m_posOffsetData;   // 0x50
    private const int AK_NUM_LISTENERS = 8;
    [HideInInspector][SerializeField] private int listenerMask;    // 0x58

    // RVA: 0x1FD4A60
    public bool IsUsingDefaultListeners
    {
        get { return m_listeners.useDefaultListeners; }
    }

    // RVA: 0x1FD4A7C
    public List<AkAudioListener> ListenerList
    {
        get { return m_listeners.ListenerList; }
    }

    // RVA: 0x1FD8A64（虚调用 AkGameObjListenerList.Add，slot 4）
    internal void AddListener(AkAudioListener listener)
    {
        m_listeners.Add(listener);
    }

    // RVA: 0x1FD8A84（虚调用 AkGameObjListenerList.Remove，slot 5）
    internal void RemoveListener(AkAudioListener listener)
    {
        m_listeners.Remove(listener);
    }

    // RVA: 0x1FD8AA4
    public AKRESULT Register()
    {
        if (isRegistered)                       // 0x1FD8AD8
        {
            return AKRESULT.AK_Success;
        }

        isRegistered = true;                    // 0x1FD8AFC
        return AkSoundEngine.RegisterGameObj(gameObject, gameObject.name);   // 0x1FD8B5C
    }

    // RVA: 0x1FD8B64
    private void SetPosition()
    {
        Vector3 position = GetPosition();       // 0x1FD8BB8（slot 0x170）
        Vector3 forward = GetForward();         // 0x1FD8BD4（slot 0x180）
        Vector3 upward = GetUpward();           // 0x1FD8BF0（slot 0x190）

        if (m_posData != null)                  // 0x1FD8C04
        {
            // 位置/朝向/上方向均未变化时跳过原生调用。
            if (m_posData.position == position
                && m_posData.forward == forward
                && m_posData.up == upward)
            {
                return;                         // 0x1FD8D08
            }

            m_posData.position = position;      // 0x1FD8D14
            m_posData.forward = forward;        // 0x1FD8D24
            m_posData.up = upward;              // 0x1FD8D38
        }

        AkSoundEngine.SetObjectPosition(gameObject, position, forward, upward);   // 0x1FD8DA0
    }

    // RVA: 0x1FD8DC8
    private void Awake()
    {
        if (!isStaticObject)                    // 0x1FD8E00
        {
            m_posData = new AkGameObjPositionData();   // 0x1FD8E24
        }

        m_Collider = GetComponent<Collider>();  // 0x1FD8E3C

        if (Register() != AKRESULT.AK_Success)  // 0x1FD8E4C
        {
            return;
        }

        SetPosition();                          // 0x1FD8E54

        if (isEnvironmentAware)                 // 0x1FD8E58
        {
            m_envData = new AkGameObjEnvironmentData();   // 0x1FD8E78

            if (m_Collider)                     // 0x1FD8EA8（Object.op_Implicit）
            {
                m_envData.AddAkEnvironment(m_Collider, m_Collider);   // 0x1FD8EBC
            }

            m_envData.UpdateAuxSend(gameObject, transform.position);  // 0x1FD8EF8
        }

        m_listeners.Init(this);                 // 0x1FD8F14
    }

    // RVA: 0x1FD93A0（空方法）
    private void CheckStaticStatus()
    {
    }

    // RVA: 0x1FD93A4
    private void OnEnable()
    {
        enabled = !isStaticObject;              // 0x1FD93B4
    }

    // RVA: 0x1FD93B8
    private void OnDestroy()
    {
        AkTriggerHandler[] triggerHandlers = gameObject.GetComponents<AkTriggerHandler>();   // 0x1FD9410

        for (int i = 0; i < triggerHandlers.Length; i++)   // 0x1FD9424
        {
            if (triggerHandlers[i].triggerList.Contains(AkTriggerHandler.DESTROY_TRIGGER_ID))   // 0x1FD945C
            {
                triggerHandlers[i].DoDestroy();   // 0x1FD946C
            }
        }

        if (AkSoundEngine.IsInitialized())       // 0x1FD94A8
        {
            AkSoundEngine.UnregisterGameObj(gameObject);   // 0x1FD94F0
        }
    }

    // RVA: 0x1FD9518
    private void Update()
    {
        if (m_envData != null)                   // 0x1FD9530
        {
            m_envData.UpdateAuxSend(gameObject, transform.position);   // 0x1FD9564
        }

        if (!isStaticObject)                     // 0x1FD956C
        {
            SetPosition();                       // 0x1FD9590
        }
    }

    // RVA: 0x1FD9598
    public virtual Vector3 GetPosition()
    {
        if (m_positionOffsetData != null)        // 0x1FD95F4
        {
            Quaternion rotation = transform.rotation;                       // 0x1FD95F8
            Vector3 offset = rotation * m_positionOffsetData.positionOffset; // 0x1FD965C
            return transform.position + offset;                             // 0x1FD96E4
        }

        return transform.position;               // 0x1FD9700
    }

    // RVA: 0x1FD9708
    public virtual Vector3 GetForward()
    {
        return transform.forward;
    }

    // RVA: 0x1FD972C
    public virtual Vector3 GetUpward()
    {
        return transform.up;
    }

    // RVA: 0x1FD9750
    private void OnTriggerEnter(Collider other)
    {
        if (isEnvironmentAware && m_envData != null)   // 0x1FD9754 / 0x1FD975C
        {
            m_envData.AddAkEnvironment(other, m_Collider);   // 0x1FD9760
        }
    }

    // RVA: 0x1FD9768
    private void OnTriggerExit(Collider other)
    {
        if (isEnvironmentAware && m_envData != null)   // 0x1FD976C / 0x1FD9774
        {
            m_envData.RemoveAkEnvironment(other, m_Collider);   // 0x1FD9780
        }
    }

    // RVA: 0x1FD99A8
    public AkGameObj()
    {
        m_listeners = new AkGameObjListenerList();   // 0x1FD99F8
        isEnvironmentAware = true;                   // 0x1FD99FC
        listenerMask = 1;                            // 0x1FD9A00
    }
}
