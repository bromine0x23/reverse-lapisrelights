// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkRoomPortal（Wwise 房间门户，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  说明：dump 中的 [Range]/[Tooltip] 等编辑器属性未还原。
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Wwise/AkRoomPortal")]
[RequireComponent(typeof(BoxCollider))]
[DisallowMultipleComponent]
public class AkRoomPortal : AkTriggerHandler
{
    public const int MAX_ROOMS_PER_PORTAL = 2;

    public AkRoomPortal.State initialState;   // 0x2C
    private bool active;                      // 0x30
    public List<int> closePortalTriggerList;  // 0x38
    [SerializeField] private AkRoom[] rooms;              // 0x40
    private AkRoom.PriorityList[] roomList;               // 0x48
    private AkTransform portalTransform;                  // 0x50
    private BoxCollider portalCollider;                   // 0x58
    private bool portalSet;                               // 0x60

    public enum State
    {
        Closed = 0,
        Open = 1,
    }

    // RVA: 0x15A052C
    public bool portalActive
    {
        get { return active; }
        // RVA: 0x15A0534
        set
        {
            active = value;
            AkRoomManager.RegisterPortalUpdate(this);   // 0x15A053C
        }
    }

    // RVA: 0x15A0540
    private ulong frontRoomID
    {
        get
        {
            if (IsRoomActive(frontRoom))   // 0x15A0584
            {
                return frontRoom.GetID();  // 0x15A059C
            }

            return AkRoom.INVALID_ROOM_ID; // 0x15A05CC
        }
    }

    // RVA: 0x15A0670
    private ulong backRoomID
    {
        get
        {
            if (IsRoomActive(backRoom))    // 0x15A06B4
            {
                return backRoom.GetID();   // 0x15A06CC
            }

            return AkRoom.INVALID_ROOM_ID; // 0x15A06FC
        }
    }

    // RVA: 0x15A070C
    public AkRoom GetRoom(int index)
    {
        return rooms[index];
    }

    // RVA: 0x159FD64
    public AkRoom frontRoom
    {
        get { return rooms[0]; }
    }

    // RVA: 0x159FD9C
    public AkRoom backRoom
    {
        get { return rooms[1]; }
    }

    // RVA: 0x15A0748
    private void SetRoomPortal()
    {
        if (!enabled)   // 0x15A07A8
        {
            return;
        }

        ulong front = frontRoomID;   // 0x15A07B0
        ulong back = backRoomID;     // 0x15A07BC

        if (front == back)           // 0x15A07C4
        {
            Debug.LogError(name + " has identical front and back rooms. It will not be sent to Spatial Audio.");   // 0x15A0818

            if (portalSet)           // 0x15A081C
            {
                AkSoundEngine.RemovePortal((ulong)(long)GetInstanceID());   // 0x15A085C
            }

            portalSet = false;       // 0x15A0860
            return;
        }

        Vector3 center = portalCollider.bounds.center;   // 0x15A0898
        Vector3 forward = transform.forward;             // 0x15A08BC
        Vector3 up = transform.up;                       // 0x15A08E0

        portalTransform.Set(center, forward, up);        // 0x15A0910

        Vector3 extent = Vector3.Scale(portalCollider.size, transform.localScale) / 2f;   // 0x15A099C

        AkSoundEngine.SetRoomPortal(
            (ulong)(long)GetInstanceID(), portalTransform, extent, active, front, back);   // 0x15A0A24

        portalSet = true;                                // 0x15A0A2C
    }

    // RVA: 0x159FFB4
    public void UpdateRoomPortal()
    {
        UpdateRooms();     // 0x159FFC4
        SetRoomPortal();   // 0x159FFD4
    }

    // RVA: 0x159FDD0
    public bool Overlaps(AkRoom room)
    {
        FindOverlappingRooms(roomList);   // 0x159FDF0

        for (int i = 0; i < roomList.Length; i++)   // 0x159FE08
        {
            if (roomList[i].Contains(room))          // 0x159FE20
            {
                return true;                         // 0x159FE38
            }
        }

        return false;   // 0x159FE30
    }

    // RVA: 0x15A0A58
    public bool IsValid
    {
        get { return frontRoomID != backRoomID; }   // 0x15A0A80
    }

    // RVA: 0x15A0A8C
    public ulong GetID()
    {
        return (ulong)(long)GetInstanceID();   // 0x15A0A9C
    }

    // RVA: 0x15A0EAC
    protected override void Awake()
    {
        portalCollider = GetComponent<BoxCollider>();   // 0x15A0EF8
        portalCollider.isTrigger = true;                // 0x15A0F08
        portalTransform = new AkTransform();            // 0x15A0F30
        active = initialState != 0;                     // 0x15A0F3C
        AkRoomManager.RegisterPortalUpdate(this);       // 0x15A0F40

        RegisterTriggers(closePortalTriggerList, new AkTriggerBase.Trigger(ClosePortal));   // 0x15A0F84
        base.Awake();                                    // 0x15A0F9C
    }

    // RVA: 0x15A0FA4
    protected override void Start()
    {
        base.Start();   // 0x15A0FE0

        if (closePortalTriggerList.Contains(START_TRIGGER_ID))   // 0x15A1000
        {
            active = false;                                      // 0x15A1008
            AkRoomManager.RegisterPortalUpdate(this);            // 0x15A1018
        }
    }

    // RVA: 0x15A1034
    public override void HandleEvent(GameObject in_gameObject)
    {
        active = true;                                // 0x15A1038
        AkRoomManager.RegisterPortalUpdate(this);     // 0x15A103C
    }

    // RVA: 0x15A102C
    public void ClosePortal(GameObject in_gameObject)
    {
        active = false;                               // 0x15A102C
        AkRoomManager.RegisterPortalUpdate(this);     // 0x15A1030
    }

    // RVA: 0x15A1054
    protected override void OnDestroy()
    {
        base.OnDestroy();   // 0x15A1094

        UnregisterTriggers(closePortalTriggerList, new AkTriggerBase.Trigger(ClosePortal));   // 0x15A10E4
    }

    // RVA: 0x15A10E8
    private void OnEnable()
    {
        UpdateRooms();                             // 0x15A10F8
        AkRoomManager.RegisterPortal(this);        // 0x15A1108
    }

    // RVA: 0x15A110C
    private void OnDisable()
    {
        AkRoomManager.UnregisterPortal(this);      // 0x15A1144

        if (portalSet)                             // 0x15A1148
        {
            AkSoundEngine.RemovePortal((ulong)(long)GetInstanceID());   // 0x15A1188
        }

        portalSet = false;                         // 0x15A118C
    }

    // RVA: 0x15A05DC
    private bool IsRoomActive(AkRoom in_room)
    {
        if (in_room != null)     // 0x15A0640
        {
            return in_room.isActiveAndEnabled;   // 0x15A0658
        }

        return false;            // 0x15A0660
    }

    // RVA: 0x15A1040
    public void Open()
    {
        active = true;                             // 0x15A1044
        AkRoomManager.RegisterPortalUpdate(this);  // 0x15A1048
    }

    // RVA: 0x15A104C
    public void Close()
    {
        active = false;                            // 0x15A104C
        AkRoomManager.RegisterPortalUpdate(this);  // 0x15A1050
    }

    // RVA: 0x15A0D4C
    public void FindOverlappingRooms(AkRoom.PriorityList[] roomList)
    {
        BoxCollider boxCollider = gameObject.GetComponent<BoxCollider>();   // 0x15A0DA8
        if (boxCollider == null)                                           // 0x15A0DE0
        {
            return;
        }

        Vector3 halfExtent = boxCollider.size.z * 0.5f * Vector3.forward;   // 0x15A0E44

        FillRoomList(halfExtent * -1f, roomList[0]);   // 0x15A0E5C
        FillRoomList(halfExtent, roomList[1]);         // 0x15A0E98
    }

    // RVA: 0x15A119C
    private void FillRoomList(Vector3 position, AkRoom.PriorityList list)
    {
        list.Clear();   // 0x15A11F8

        Vector3 worldPosition = transform.TransformPoint(position);   // 0x15A121C
        Collider[] colliders = Physics.OverlapSphere(worldPosition, 0f, -1, QueryTriggerInteraction.Collide);   // 0x15A1230

        for (int i = 0; i < colliders.Length; i++)   // 0x15A1244
        {
            AkRoom room = colliders[i].gameObject.GetComponent<AkRoom>();   // 0x15A1280
            if (room != null && !list.Contains(room))                       // 0x15A12B0 / 0x15A12C4
            {
                list.Add(room);                                            // 0x15A12D0
            }
        }
    }

    // RVA: 0x15A0BE4
    public void UpdateRooms()
    {
        FindOverlappingRooms(roomList);   // 0x15A0C2C

        bool changed = false;
        for (int i = 0; i < roomList.Length; i++)   // 0x15A0C50
        {
            AkRoom room = roomList[i].GetHighestPriorityActiveAndEnabledRoom();   // 0x15A0C68
            changed |= room != rooms[i];                                         // 0x15A0CB0
            rooms[i] = room;                                                     // 0x15A0CEC
        }

        if (changed)   // 0x15A0CF8
        {
            AkRoomManager.RegisterPortalUpdate(this);   // 0x15A0D14
        }
    }

    // RVA: 0x15A1310
    [Obsolete]
    public void SetRoom(int in_roomIndex, AkRoom in_room)
    {
        Debug.LogFormat("SetRoom is deprecated. Highest priority, active and enabled room will be automatically chosen. Make sure room priorities and game object placements are correct.");   // 0x15A1408
    }

    // RVA: 0x15A140C
    [Obsolete]
    public void SetFrontRoom(AkRoom room)
    {
        Debug.LogFormat("SetFrontRoom is deprecated. Highest priority, active and enabled room will be automatically chosen. Make sure room priorities and game object placements are correct.");   // 0x15A1504
    }

    // RVA: 0x15A1508
    [Obsolete]
    public void SetBackRoom(AkRoom room)
    {
        Debug.LogFormat("SetBackRoom is deprecated. Highest priority, active and enabled room will be automatically chosen. Make sure room priorities and game object placements are correct.");   // 0x15A1600
    }

    // RVA: 0x15A1604
    [Obsolete]
    public void UpdateSoundEngineRoomIDs()
    {
        UpdateRooms();     // 0x15A1614
        SetRoomPortal();   // 0x15A1624
    }

    // RVA: 0x15A1628
    [Obsolete]
    public void UpdateOverlappingRooms()
    {
        UpdateRooms();   // 0x15A1628
    }

    // RVA: 0x15A162C
    public AkRoomPortal()
    {
        active = true;                                    // 0x15A1668
        closePortalTriggerList = new List<int>();         // 0x15A1690
        rooms = new AkRoom[MAX_ROOMS_PER_PORTAL];         // 0x15A16A8
        roomList = new AkRoom.PriorityList[MAX_ROOMS_PER_PORTAL];   // 0x15A1740
        roomList[0] = new AkRoom.PriorityList();          // 0x15A1704
        roomList[1] = new AkRoom.PriorityList();          // 0x15A173C
    }
}
