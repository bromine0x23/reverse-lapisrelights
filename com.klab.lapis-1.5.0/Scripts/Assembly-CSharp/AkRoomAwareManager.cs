// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkRoomAwareManager（房间感知对象登记与更新调度，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public static class AkRoomAwareManager
{
    private static readonly HashSet<AkRoomAwareObject> m_RoomAwareObjects;        // 0x0
    private static readonly HashSet<AkRoomAwareObject> m_RoomAwareObjectToUpdate; // 0x8

    // RVA: 0x159ECA0
    public static void RegisterRoomAwareObject(AkRoomAwareObject roomAwareObject)
    {
        m_RoomAwareObjects.Add(roomAwareObject);              // 0x159ED14
        RegisterRoomAwareObjectForUpdate(roomAwareObject);   // 0x159ED24
    }

    // RVA: 0x159ED2C
    public static void UnregisterRoomAwareObject(AkRoomAwareObject roomAwareObject)
    {
        m_RoomAwareObjects.Remove(roomAwareObject);          // 0x159EDA4
        m_RoomAwareObjectToUpdate.Remove(roomAwareObject);   // 0x159EDCC
    }

    // RVA: 0x159DF88
    public static void RegisterRoomAwareObjectForUpdate(AkRoomAwareObject roomAwareObject)
    {
        m_RoomAwareObjectToUpdate.Add(roomAwareObject);   // 0x159E004
    }

    // RVA: 0x159E0E8
    public static void ObjectEnteredRoom(Collider collider, AkRoom room)
    {
        if (!collider)   // 0x159E150
        {
            return;
        }

        AkRoomAwareObject roomAwareObject = AkRoomAwareObject.GetAkRoomAwareObjectFromCollider(collider);   // 0x159E178
        ObjectEnteredRoom(roomAwareObject, room);   // 0x159E1B8
    }

    // RVA: 0x159DC2C
    public static void ObjectEnteredRoom(AkRoomAwareObject roomAwareObject, AkRoom room)
    {
        if (!roomAwareObject || !room)   // 0x159DC90 / 0x159DCB8
        {
            return;
        }

        if (room.TryEnter(roomAwareObject))   // 0x159DCCC
        {
            // 汇编中 EnteredRoom 被内联为 PriorityList.Add（0x159DCE4）。
            roomAwareObject.EnteredRoom(room);
            RegisterRoomAwareObjectForUpdate(roomAwareObject);   // 0x159DD18
        }
    }

    // RVA: 0x159E240
    public static void ObjectExitedRoom(Collider collider, AkRoom room)
    {
        if (!collider)   // 0x159E2A4
        {
            return;
        }

        AkRoomAwareObject roomAwareObject = AkRoomAwareObject.GetAkRoomAwareObjectFromCollider(collider);   // 0x159E2D0
        ObjectExitedRoom(roomAwareObject, room);   // 0x159E310
    }

    // RVA: 0x159EE90
    public static void ObjectExitedRoom(AkRoomAwareObject roomAwareObject, AkRoom room)
    {
        if (!roomAwareObject || !room)   // 0x159EEF4 / 0x159EF1C
        {
            return;
        }

        room.Exit(roomAwareObject);   // 0x159EF30
        // 汇编中 ExitedRoom 被内联为 PriorityList.Remove（0x159EF44）。
        roomAwareObject.ExitedRoom(room);
        RegisterRoomAwareObjectForUpdate(roomAwareObject);   // 0x159EF78
    }

    // RVA: 0x159EF90
    public static void UpdateRoomAwareObjects()
    {
        foreach (AkRoomAwareObject roomAwareObject in m_RoomAwareObjects)   // 0x159EFF8
        {
            if (m_RoomAwareObjectToUpdate.Contains(roomAwareObject))        // 0x159F078
            {
                roomAwareObject.SetGameObjectInHighestPriorityActiveAndEnabledRoom();   // 0x159F088
            }
        }

        m_RoomAwareObjectToUpdate.Clear();   // 0x159F0D8
    }

    // RVA: 0x159F180
    static AkRoomAwareManager()
    {
        m_RoomAwareObjects = new HashSet<AkRoomAwareObject>();        // 0x159F1E8
        m_RoomAwareObjectToUpdate = new HashSet<AkRoomAwareObject>(); // 0x159F208
    }
}
