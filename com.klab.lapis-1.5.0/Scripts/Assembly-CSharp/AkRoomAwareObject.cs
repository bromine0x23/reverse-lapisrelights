// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkRoomAwareObject（房间感知对象，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
[DisallowMultipleComponent]
public class AkRoomAwareObject : MonoBehaviour
{
    private static readonly Dictionary<Collider, AkRoomAwareObject> ColliderToRoomAwareObjectMap;   // 0x0
    public Collider m_Collider;                                            // 0x18
    internal readonly AkRoom.PriorityList roomPriorityList;                // 0x20

    // RVA: 0x159EDD4
    public static AkRoomAwareObject GetAkRoomAwareObjectFromCollider(Collider collider)
    {
        AkRoomAwareObject roomAwareObject;
        if (ColliderToRoomAwareObjectMap.TryGetValue(collider, out roomAwareObject))   // 0x159EE54
        {
            return roomAwareObject;
        }

        return null;   // 0x159EE68
    }

    // RVA: 0x159F21C
    private void Awake()
    {
        m_Collider = GetComponent<Collider>();   // 0x159F264

        if (m_Collider != null)                  // 0x159F29C
        {
            ColliderToRoomAwareObjectMap.Add(m_Collider, this);   // 0x159F2EC
        }
    }

    // RVA: 0x159F300
    private void OnEnable()
    {
        AkRoomAwareManager.RegisterRoomAwareObject(this);   // 0x159F358

        for (int i = 0; i < roomPriorityList.Count; i++)    // 0x159F36C
        {
            roomPriorityList[i].TryEnter(this);             // 0x159F38C
        }
    }

    // RVA: 0x159F3AC
    private void OnDisable()
    {
        for (int i = 0; i < roomPriorityList.Count; i++)    // 0x159F3F0
        {
            roomPriorityList[i].Exit(this);                 // 0x159F410
        }

        AkRoomAwareManager.UnregisterRoomAwareObject(this); // 0x159F448
        SetGameObjectInRoom(null);                          // 0x159F45C
    }

    // RVA: 0x159F560
    private void OnDestroy()
    {
        ColliderToRoomAwareObjectMap.Remove(m_Collider);   // 0x159F5DC
    }

    // RVA: 0x159F14C
    public void SetGameObjectInHighestPriorityActiveAndEnabledRoom()
    {
        SetGameObjectInRoom(roomPriorityList.GetHighestPriorityActiveAndEnabledRoom());   // 0x159F178
    }

    // RVA: 0x159F460
    private void SetGameObjectInRoom(AkRoom room)
    {
        ulong roomID = room == null ? AkRoom.INVALID_ROOM_ID : room.GetID();   // 0x159F4DC / 0x159F520
        AkSoundEngine.SetGameObjectInRoom(gameObject, roomID);                  // 0x159F558
    }

    // RVA: 0x159EE78
    public void EnteredRoom(AkRoom room)
    {
        roomPriorityList.Add(room);   // 0x159EE80
    }

    // RVA: 0x159DF70
    public void ExitedRoom(AkRoom room)
    {
        roomPriorityList.Remove(room);   // 0x159DF78
    }

    // RVA: 0x159F694
    public AkRoomAwareObject()
    {
        roomPriorityList = new AkRoom.PriorityList();   // 0x159F6E0
    }

    // RVA: 0x159F6F8
    static AkRoomAwareObject()
    {
        ColliderToRoomAwareObjectMap = new Dictionary<Collider, AkRoomAwareObject>();   // 0x159F75C
    }
}
