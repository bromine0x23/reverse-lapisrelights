// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkRoomManager（Wwise 空间音频房间/门户/反射体更新调度，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System.Collections.Generic;

public class AkRoomManager
{
    private readonly List<AkRoomPortal> m_Portals;                  // 0x10
    private readonly List<AkRoomPortal> m_PortalsToUpdate;          // 0x18
    private readonly List<AkSurfaceReflector> m_Reflectors;         // 0x20
    private readonly List<AkSurfaceReflector> m_ReflectorsToUpdate; // 0x28
    private static AkRoomManager m_Instance;                        // 0x0

    // RVA: 0x159F76C
    public static void Init()
    {
        if (m_Instance == null)               // 0x159F7B0
        {
            m_Instance = new AkRoomManager(); // 0x159F7B4
        }
    }

    // RVA: 0x159F8A8
    public static void Terminate()
    {
        if (m_Instance != null)   // 0x159F8EC
        {
            m_Instance = null;    // 0x159F8F0
        }
    }

    // RVA: 0x159F900
    public static void RegisterPortal(AkRoomPortal portal)
    {
        if (m_Instance == null)   // 0x159F94C
        {
            return;
        }

        if (!m_Instance.m_Portals.Contains(portal))          // 0x159F968
        {
            m_Instance.m_Portals.Add(portal);                // 0x159F998
        }

        if (!m_Instance.m_PortalsToUpdate.Contains(portal))  // 0x159F9BC
        {
            m_Instance.m_PortalsToUpdate.Add(portal);        // 0x159FA08
        }
    }

    // RVA: 0x159FA10
    public static void UnregisterPortal(AkRoomPortal portal)
    {
        if (m_Instance == null)   // 0x159FA5C
        {
            return;
        }

        m_Instance.m_Portals.Remove(portal);          // 0x159FA78
        m_Instance.m_PortalsToUpdate.Remove(portal);  // 0x159FAA8
    }

    // RVA: 0x159FAC0
    public static void RegisterReflector(AkSurfaceReflector reflector)
    {
        if (m_Instance == null)   // 0x159FB0C
        {
            return;
        }

        if (!m_Instance.m_Reflectors.Contains(reflector))          // 0x159FB28
        {
            m_Instance.m_Reflectors.Add(reflector);                // 0x159FB58
        }

        if (!m_Instance.m_ReflectorsToUpdate.Contains(reflector))  // 0x159FB7C
        {
            m_Instance.m_ReflectorsToUpdate.Add(reflector);        // 0x159FBC8
        }
    }

    // RVA: 0x159FBD0
    public static void UnregisterReflector(AkSurfaceReflector reflector)
    {
        if (m_Instance == null)   // 0x159FC1C
        {
            return;
        }

        m_Instance.m_Reflectors.Remove(reflector);          // 0x159FC38
        m_Instance.m_ReflectorsToUpdate.Remove(reflector);  // 0x159FC68
    }

    // RVA: 0x159FC80
    public static void RegisterPortalUpdate(AkRoomPortal portal)
    {
        if (m_Instance == null)   // 0x159FCCC
        {
            return;
        }

        if (!m_Instance.m_Portals.Contains(portal))   // 0x159FCE8
        {
            return;
        }

        if (m_Instance.m_PortalsToUpdate.Contains(portal))   // 0x159FD10
        {
            return;
        }

        m_Instance.m_PortalsToUpdate.Add(portal);   // 0x159FD5C
    }

    // RVA: 0x159D99C
    public static void RegisterRoomUpdate(AkRoom room)
    {
        if (m_Instance == null)   // 0x159D9F0
        {
            return;
        }

        for (int i = 0; i < m_Instance.m_Portals.Count; i++)   // 0x159DA10
        {
            AkRoomPortal portal = m_Instance.m_Portals[i];    // 0x159DA5C

            if (m_Instance.m_PortalsToUpdate.Contains(portal))   // 0x159DAA4
            {
                continue;
            }

            if (room == portal.frontRoom          // 0x159DAA4
                || room == portal.backRoom        // 0x159DAE0
                || portal.Overlaps(room))         // 0x159DAF0
            {
                m_Instance.m_PortalsToUpdate.Add(portal);   // 0x159DB18
            }
        }

        for (int i = 0; i < m_Instance.m_Reflectors.Count; i++)   // 0x159DB48
        {
            AkSurfaceReflector reflector = m_Instance.m_Reflectors[i];   // 0x159DB94

            if (m_Instance.m_ReflectorsToUpdate.Contains(reflector))     // 0x159DB9C
            {
                continue;
            }

            if (reflector.AssociatedRoom == room)                        // 0x159DBD0
            {
                m_Instance.m_ReflectorsToUpdate.Add(reflector);          // 0x159DBF8
            }
        }
    }

    // RVA: 0x159FE5C
    public static void Update()
    {
        if (m_Instance == null)   // 0x159FEA4
        {
            return;
        }

        for (int i = 0; i < m_Instance.m_PortalsToUpdate.Count; i++)   // 0x159FEAC
        {
            // 汇编中 UpdateRoomPortal 被内联为 UpdateRooms + SetRoomPortal（0x159FEE0）。
            m_Instance.m_PortalsToUpdate[i].UpdateRoomPortal();
        }

        m_Instance.m_PortalsToUpdate.Clear();   // 0x159FF18

        for (int i = 0; i < m_Instance.m_ReflectorsToUpdate.Count; i++)   // 0x159FF30
        {
            m_Instance.m_ReflectorsToUpdate[i].UpdateGeometry();          // 0x159FF68
        }

        m_Instance.m_ReflectorsToUpdate.Clear();   // 0x159FFA0
    }

    // RVA: 0x159F7D8
    public AkRoomManager()
    {
        m_Portals = new List<AkRoomPortal>();                  // 0x159F830
        m_PortalsToUpdate = new List<AkRoomPortal>();          // 0x159F848
        m_Reflectors = new List<AkSurfaceReflector>();         // 0x159F870
        m_ReflectorsToUpdate = new List<AkSurfaceReflector>(); // 0x159F888
    }
}
