// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkRoom（Wwise 房间组件，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  说明：dump 中的 [Tooltip]/[Range] 等编辑器属性未还原。
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Wwise/AkRoom")]
[RequireComponent(typeof(Collider))]
[DisallowMultipleComponent]
public class AkRoom : AkTriggerHandler
{
    public static ulong INVALID_ROOM_ID;              // 0x0
    private static int roomCount;                    // 0x8

    public int priority;                              // 0x2C
    public AK.Wwise.AuxBus reverbAuxBus;              // 0x30
    public float reverbLevel;                         // 0x38
    public float wallOcclusion;                       // 0x3C
    public AK.Wwise.Event roomToneEvent;              // 0x40
    public float roomToneAuxSend;                     // 0x48
    private List<AkRoomAwareObject> roomAwareObjectsEntered;                 // 0x50
    private List<AkRoomAwareObject> roomAwareObjectsDetectedWhileDisabled;   // 0x58

    // RVA: 0x159CF98
    public static int RoomCount
    {
        get { return roomCount; }
        // RVA: 0x159D000
        private set { roomCount = value; }
    }

    // RVA: 0x159CE68
    public static ulong GetAkRoomID(AkRoom room)
    {
        if (room == null)   // 0x159CECC
        {
            return INVALID_ROOM_ID;
        }

        return room.GetID();   // 0x159CF18
    }

    // RVA: 0x159D06C
    public bool TryEnter(AkRoomAwareObject roomAwareObject)
    {
        if (!roomAwareObject)   // 0x159D0D4
        {
            return false;
        }

        if (isActiveAndEnabled)   // 0x159D0E4
        {
            if (!roomAwareObjectsEntered.Contains(roomAwareObject))   // 0x159D104
            {
                roomAwareObjectsEntered.Add(roomAwareObject);         // 0x159D120
            }

            return true;
        }

        if (!roomAwareObjectsDetectedWhileDisabled.Contains(roomAwareObject))   // 0x159D148
        {
            roomAwareObjectsDetectedWhileDisabled.Add(roomAwareObject);         // 0x159D164
        }

        return false;   // 0x159D168
    }

    // RVA: 0x159D180
    public void Exit(AkRoomAwareObject roomAwareObject)
    {
        if (!roomAwareObject)   // 0x159D1E8
        {
            return;
        }

        roomAwareObjectsEntered.Remove(roomAwareObject);                 // 0x159D204
        roomAwareObjectsDetectedWhileDisabled.Remove(roomAwareObject);  // 0x159D224
    }

    // RVA: 0x159CF20
    public ulong GetID()
    {
        return AkSoundEngine.GetAkGameObjectID(gameObject);   // 0x159CF94
    }

    // RVA: 0x159D23C
    private void OnEnable()
    {
        AkRoomParams roomParams = new AkRoomParams();                 // 0x159D28C

        roomParams.Up = transform.up;                                 // 0x159D2B0
        roomParams.Front = transform.forward;                         // 0x159D2D0
        roomParams.ReverbAuxBus = reverbAuxBus.Id;                    // 0x159D2EC
        roomParams.ReverbLevel = reverbLevel;                         // 0x159D2F8
        roomParams.WallOcclusion = wallOcclusion;                     // 0x159D304
        roomParams.RoomGameObj_AuxSendLevelToSelf = roomToneAuxSend;  // 0x159D310
        roomParams.RoomGameObj_KeepRegistered = roomToneEvent.IsValid();   // 0x159D330

        RoomCount = RoomCount + 1;                                    // 0x159D3E8
        AkSoundEngine.SetRoom(GetID(), roomParams, name);             // 0x159D434
        AkRoomManager.RegisterRoomUpdate(this);                       // 0x159D43C

        for (int i = 0; i < roomAwareObjectsDetectedWhileDisabled.Count; i++)   // 0x159D45C
        {
            AkRoomAwareManager.ObjectEnteredRoom(roomAwareObjectsDetectedWhileDisabled[i], this);   // 0x159D4A0
        }

        roomAwareObjectsDetectedWhileDisabled.Clear();                // 0x159D4D4
    }

    // RVA: 0x159DD30
    private void OnDisable()
    {
        for (int i = 0; i < roomAwareObjectsEntered.Count; i++)       // 0x159DD94
        {
            AkRoomAwareObject roomAwareObject = roomAwareObjectsEntered[i];   // 0x159DDF0
            roomAwareObject.roomPriorityList.Remove(this);                    // 0x159DDC4
            AkRoomAwareManager.RegisterRoomAwareObjectForUpdate(roomAwareObject);   // 0x159DE08
            roomAwareObjectsDetectedWhileDisabled.Add(roomAwareObject);             // 0x159DE40
        }

        roomAwareObjectsEntered.Clear();                              // 0x159DE64
        AkRoomManager.RegisterRoomUpdate(this);                       // 0x159DE6C

        RoomCount = RoomCount - 1;                                    // 0x159DF24
        AkSoundEngine.RemoveRoom(GetID());                            // 0x159DF6C
    }

    // RVA: 0x159E074
    private void OnTriggerEnter(Collider in_other)
    {
        AkRoomAwareManager.ObjectEnteredRoom(in_other, this);   // 0x159E0E4
    }

    // RVA: 0x159E1CC
    private void OnTriggerExit(Collider in_other)
    {
        AkRoomAwareManager.ObjectExitedRoom(in_other, this);    // 0x159E23C
    }

    // RVA: 0x159E324
    public override void HandleEvent(GameObject in_gameObject)
    {
        if (roomToneEvent.IsValid())   // 0x159E36C
        {
            AkSoundEngine.PostEventOnRoom(roomToneEvent.Id, GetID());   // 0x159E3C4
        }
    }

    // RVA: 0x159E48C
    public AkRoom()
    {
        reverbAuxBus = new AK.Wwise.AuxBus();             // 0x159E4E4
        reverbLevel = 1.0f;                               // 0x159E4E8
        wallOcclusion = 1.0f;                             // 0x159E4E8
        roomToneEvent = new AK.Wwise.Event();             // 0x159E508
        roomAwareObjectsEntered = new List<AkRoomAwareObject>();                 // 0x159E530
        roomAwareObjectsDetectedWhileDisabled = new List<AkRoomAwareObject>();   // 0x159E548
    }

    // RVA: 0x159E584
    static AkRoom()
    {
        INVALID_ROOM_ID = ulong.MaxValue;   // 0x159E5C8
    }

    // -------------------------------------------------------------------------
    //  嵌套：按优先级排序的房间列表
    // -------------------------------------------------------------------------
    public class PriorityList
    {
        private static readonly AkRoom.PriorityList.CompareByPriority s_compareByPriority;   // 0x0
        private List<AkRoom> rooms;   // 0x10

        // RVA: 0x159E5D8
        public ulong GetHighestPriorityActiveAndEnabledRoomID()
        {
            AkRoom room = GetHighestPriorityActiveAndEnabledRoom();
            if (room == null)   // 0x159E648
            {
                return AkRoom.INVALID_ROOM_ID;
            }

            return room.GetID();   // 0x159E698
        }

        // RVA: 0x159E6A0
        public AkRoom GetHighestPriorityActiveAndEnabledRoom()
        {
            for (int i = 0; i < rooms.Count; i++)   // 0x159E6EC
            {
                if (rooms[i].isActiveAndEnabled)    // 0x159E718
                {
                    return rooms[i];                // 0x159E754
                }
            }

            return null;   // 0x159E72C
        }

        // RVA: 0x159E76C
        public int Count
        {
            get { return rooms.Count; }
        }

        // RVA: 0x159E7BC
        public void Clear()
        {
            rooms.Clear();   // 0x159E80C
        }

        // RVA: 0x159E814
        public void Add(AkRoom room)
        {
            int index = BinarySearch(room);   // 0x159E858
            if (index < 0)                    // 0x159E85C
            {
                rooms.Insert(~index, room);   // 0x159E89C
            }
        }

        // RVA: 0x159E980
        public void Remove(AkRoom room)
        {
            rooms.Remove(room);   // 0x159E9E0
        }

        // RVA: 0x159E9E8
        public bool Contains(AkRoom room)
        {
            if (!room)   // 0x159EA50
            {
                return false;
            }

            return rooms.Contains(room);   // 0x159EA78
        }

        // RVA: 0x159E8A4
        public int BinarySearch(AkRoom room)
        {
            if (!room)   // 0x159E90C
            {
                return -1;   // 0x159E970
            }

            return rooms.BinarySearch(room, s_compareByPriority);   // 0x159E964
        }

        // RVA: 0x159EA94
        public AkRoom this[int index]
        {
            get { return rooms[index]; }   // 0x159EAF8
        }

        // RVA: 0x159EB0C
        public PriorityList()
        {
            rooms = new List<AkRoom>();   // 0x159EB74
        }

        // RVA: 0x159EB7C
        static PriorityList()
        {
            s_compareByPriority = new AkRoom.PriorityList.CompareByPriority();   // 0x159EBC8
        }

        // RVA: 0x159EBF0
        private class CompareByPriority : IComparer<AkRoom>
        {
            public virtual int Compare(AkRoom a, AkRoom b)
            {
                int result = a.priority.CompareTo(b.priority);   // 0x159EC40
                if (result == 0)                                 // 0x159EC48
                {
                    result = a != b ? 1 : 0;                     // 0x159EC78
                }
                else
                {
                    result = -result;                            // 0x159EC88
                }

                return result;
            }

            // RVA: 0x159EBE8
            public CompareByPriority()
            {
            }
        }
    }
}
