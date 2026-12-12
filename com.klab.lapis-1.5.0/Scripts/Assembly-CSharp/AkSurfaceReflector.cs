// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkSurfaceReflector（Wwise 空间音频几何体组件，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  说明：dump 中的 [Tooltip]/[Range] 等编辑器属性未还原；
//        AddComponentMenu 的菜单字符串位于特性 Blob 中，按 Wwise 包惯例补全。
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[AddComponentMenu("Wwise/Spatial Audio/AkSurfaceReflector")]
[ExecuteInEditMode]
public class AkSurfaceReflector : MonoBehaviour
{
    public Mesh Mesh;                                  // 0x18
    public AK.Wwise.AcousticTexture[] AcousticTextures; // 0x20
    public float[] OcclusionValues;                    // 0x28
    public bool EnableDiffraction;                     // 0x30
    public bool EnableDiffractionOnBoundaryEdges;      // 0x31
    public AkRoom AssociatedRoom;                      // 0x38
    [HideInInspector]
    [SerializeField]
    [FormerlySerializedAs("AcousticTexture")]
    private AK.Wwise.AcousticTexture AcousticTextureInternal; // 0x40

    // RVA: 0x1CB6370
    private ulong GetID()
    {
        return (ulong)GetInstanceID();   // 0x1CB6380（sxtw）
    }

    // RVA: 0x1CB638C
    private static void SetGeometryFromMesh(
        Mesh mesh,
        AK.Wwise.AcousticTexture[] acousticTextures,
        float[] occlusionValues,
        Transform transform,
        ulong geometryID,
        ulong associatedRoomID,
        bool enableDiffraction,
        bool enableDiffractionOnBoundaryEdges,
        string name = "")
    {
        Vector3[] meshVertices = mesh.vertices;                       // 0x1CB6410
        int[] indicesMap = new int[meshVertices.Length];              // 0x1CB642C
        List<Vector3> verticesList = new List<Vector3>();             // 0x1CB6458
        Dictionary<Vector3, int> verticesMap = new Dictionary<Vector3, int>();   // 0x1CB647C

        for (int v = 0; v < meshVertices.Length; v++)                 // 0x1CB64AC
        {
            int index;
            if (!verticesMap.TryGetValue(meshVertices[v], out index))  // 0x1CB64D0
            {
                index = verticesList.Count;                           // 0x1CB64DC
                verticesList.Add(meshVertices[v]);                    // 0x1CB6508
                verticesMap.Add(meshVertices[v], index);              // 0x1CB652C
            }

            indicesMap[v] = index;                                    // 0x1CB6548
        }

        Vector3[] geometryVertices = new Vector3[verticesList.Count];  // 0x1CB6574
        for (int v = 0; v < verticesList.Count; v++)                   // 0x1CB6590
        {
            geometryVertices[v] = transform.TransformPoint(verticesList[v]);   // 0x1CB65C0
        }

        int subMeshCount = mesh.subMeshCount;                          // 0x1CB65FC
        if (mesh.triangles.Length % 3 != 0)                            // 0x1CB660C / 0x1CB6620
        {
            Debug.LogFormat("SetGeometryFromMesh({0}): Wrong number of triangles", mesh.name);   // 0x1CB66D8
        }

        using (AkAcousticSurfaceArray surfaces = new AkAcousticSurfaceArray(subMeshCount))       // 0x1CB66F8
        using (AkTriangleArray triangles = new AkTriangleArray(mesh.triangles.Length / 3))       // 0x1CB6728
        {
            int triangleIndex = 0;                                     // [sp+0x84]

            for (int s = 0; s < subMeshCount; s++)                     // 0x1CB675C
            {
                AkAcousticSurface surface = surfaces[s];               // 0x1CB6770
                int[] subTriangles = mesh.GetTriangles(s);             // 0x1CB6788
                int triangleCount = subTriangles.Length / 3;           // 0x1CB67AC

                if (subTriangles.Length % 3 != 0)                      // 0x1CB67B4
                {
                    Debug.LogFormat(
                        "SetGeometryFromMesh({0}): Wrong number of triangles in submesh {1}",
                        mesh.name, s);                                 // 0x1CB6888
                }

                AK.Wwise.AcousticTexture acousticTexture = null;
                float occlusionValue = 1.0f;   // s9 = 1.0（0x1CB6750）

                // 汇编对两个数组均无空判断：为 null 时直接由 Length 访问抛出
                // NullReferenceException（0x1CB6890 / 0x1CB68B4 → 0x1CB70E8/0x1CB70EC）。
                if (s < acousticTextures.Length)     // 0x1CB689C
                {
                    acousticTexture = acousticTextures[s];   // 0x1CB68B0
                }

                if (s < occlusionValues.Length)      // 0x1CB68D0
                {
                    occlusionValue = occlusionValues[s];     // 0x1CB68E8
                }

                // 注：越界分支的汇编为 mov v8.16b, v9.16b，而此前 w9 已被
                // occlusionValues.Length 覆写（0x1CB68C4），实际位模式等于数组长度
                // 的整数位。源码语义为默认值 1.0f，此处按语义还原。
                surface.textureID = acousticTexture == null
                    ? AK.Wwise.BaseType.InvalidId                        // 0x1CB6914
                    : acousticTexture.Id;                                // 0x1CB6904
                surface.occlusion = occlusionValue;                      // 0x1CB6940
                surface.strName = name + "_" + mesh.name + "_" + s;      // 0x1CB6A74

                for (int i = 0; i < triangleCount; i++)                  // 0x1CB6AB0
                {
                    AkTriangle triangle = triangles[triangleIndex];      // 0x1CB6AC4
                    triangle.point0 = (ushort)indicesMap[subTriangles[3 * i + 0]];   // 0x1CB6B04
                    triangle.point1 = (ushort)indicesMap[subTriangles[3 * i + 1]];   // 0x1CB6B40
                    triangle.point2 = (ushort)indicesMap[subTriangles[3 * i + 2]];   // 0x1CB6B78
                    triangle.surface = (ushort)s;                    // 0x1CB6B84

                    if (triangle.point0 != triangle.point1
                        && triangle.point0 != triangle.point2
                        && triangle.point1 != triangle.point2)       // 0x1CB6B88
                    {
                        triangleIndex++;                             // 0x1CB6AA8
                    }
                    else
                    {
                        Debug.LogFormat(
                            "SetGeometryFromMesh({0}): Skipped degenerate triangle({1}, {2}, {3}) in submesh {4}",
                            mesh.name, 3 * i + 0, 3 * i + 1, 3 * i + 2, s);   // 0x1CB6D80
                    }
                }
            }

            // 汇编在 subMeshCount < 1 时直接跳入此告警分支（0x1CB6738 → 0x1CB6E44）。
            if (triangleIndex > 0)                                   // 0x1CB6DC4
            {
                AkSoundEngine.SetGeometry(
                    geometryID,
                    triangles,
                    (uint)triangleIndex,                             // 0x1CB6E14
                    geometryVertices,
                    (uint)geometryVertices.Length,                   // 0x1CB6E04
                    surfaces,
                    (uint)surfaces.Count(),                          // 0x1CB6DD0
                    associatedRoomID,
                    enableDiffraction,
                    enableDiffractionOnBoundaryEdges);               // 0x1CB6E38
            }
            else
            {
                Debug.LogFormat(
                    "SetGeometry({0}): No valid triangle was found. Geometry was not set",
                    mesh.name);                                      // 0x1CB6EC8
            }
        }
    }

    // RVA: 0x1CB76D8
    public void SetAssociatedRoom(AkRoom room)
    {
        if (AssociatedRoom != room)          // 0x1CB7744
        {
            AssociatedRoom = room;           // 0x1CB7750
            RemoveGeometry();                // 0x1CB7754
            SetGeometry();                   // 0x1CB775C

            if (AssociatedRoom != null)      // 0x1CB7788
            {
                AkRoomManager.RegisterReflector(this);     // 0x1CB77A4
            }
            else
            {
                AkRoomManager.UnregisterReflector(this);   // 0x1CB77CC
            }
        }
    }

    // RVA: 0x1CB77D0
    public void UpdateGeometry()
    {
        RemoveGeometry();
        SetGeometry();
    }

    // RVA: 0x1CB77F4
    public void SetGeometry()
    {
        if (!AkSoundEngine.IsInitialized())   // 0x1CB7860
        {
            return;
        }

        if (Mesh == null)                     // 0x1CB7898
        {
            Debug.LogFormat("SetGeometry({0}): No mesh found!", gameObject.name);   // 0x1CB794C
            return;
        }

        SetGeometryFromMesh(
            Mesh,                                                       // 0x1CB7950
            AcousticTextures,                                           // 0x1CB7950
            OcclusionValues,                                            // 0x1CB7954
            transform,                                                  // 0x1CB7960
            (ulong)GetInstanceID(),                                     // 0x1CB7970
            AkRoom.GetAkRoomID(
                AssociatedRoom && AssociatedRoom.enabled ? AssociatedRoom : null),   // 0x1CB7998
            EnableDiffraction,                                          // 0x1CB79F8
            EnableDiffractionOnBoundaryEdges,                           // 0x1CB79FC
            name);                                                      // 0x1CB7A0C
    }

    // RVA: 0x1CB7A74
    public void RemoveGeometry()
    {
        AkSoundEngine.RemoveGeometry(GetID());   // 0x1CB7AEC
    }

    [Obsolete] // RVA: 0x1257C8C
    // RVA: 0x1CB7AF0
    public static void RemoveGeometrySet(MeshFilter meshFilter)
    {
        if (meshFilter != null)                                  // 0x1CB7B50
        {
            AkSoundEngine.RemoveGeometry(GetAkGeometrySetID(meshFilter));   // 0x1CB7BA0
        }
    }

    // RVA: 0x1CB7BD8
    private void Awake()
    {
        if (Mesh == null)                                        // 0x1CB7C40
        {
            MeshFilter meshFilter = GetComponent<MeshFilter>();  // 0x1CB7C58
            if (meshFilter != null)                              // 0x1CB7C88
            {
                Mesh = meshFilter.sharedMesh;                     // 0x1CB7C9C
            }
        }
    }

    // RVA: 0x1CB7CB8
    private void OnEnable()
    {
        SetGeometry();                                           // 0x1CB7CF0

        if (AssociatedRoom != null)                              // 0x1CB7D24
        {
            AkRoomManager.RegisterReflector(this);               // 0x1CB7D3C
        }
    }

    // RVA: 0x1CB7D4C
    private void OnDisable()
    {
        RemoveGeometry();                                        // 0x1CB7D5C
        AkRoomManager.UnregisterReflector(this);                 // 0x1CB7D70
    }

    [Obsolete] // RVA: 0x1257CC4
    // RVA: 0x1CB7BB4
    public static ulong GetAkGeometrySetID(MeshFilter meshFilter)
    {
        return (ulong)meshFilter.GetInstanceID();   // 0x1CB7BC4
    }

    [Obsolete] // RVA: 0x1257CFC
    // RVA: 0x1CB7D74
    public static void AddGeometrySet(
        AK.Wwise.AcousticTexture acousticTexture,
        MeshFilter meshFilter,
        ulong roomID,
        bool enableDiffraction,
        bool enableDiffractionOnBoundaryEdges)
    {
        if (!AkSoundEngine.IsInitialized())   // 0x1CB7DF0
        {
            return;
        }

        if (meshFilter == null)               // 0x1CB7E24
        {
            Debug.LogFormat("AddGeometrySet: No mesh found!");   // 0x1CB7F08
            return;
        }

        AK.Wwise.AcousticTexture[] acousticTextures = new AK.Wwise.AcousticTexture[1];   // 0x1CB7F1C
        acousticTextures[0] = acousticTexture;                                           // 0x1CB7F48

        float[] occlusionValues = new float[1];   // 0x1CB7F5C
        occlusionValues[0] = 1.0f;                // 0x1CB7F70

        SetGeometryFromMesh(
            meshFilter.sharedMesh,                       // 0x1CB7F84
            acousticTextures,
            occlusionValues,
            meshFilter.transform,                        // 0x1CB7F94
            (ulong)meshFilter.GetInstanceID(),           // 0x1CB7FA4
            roomID,                                      // 0x1CB7FD8
            enableDiffraction,                           // 0x1CB7FB8
            enableDiffractionOnBoundaryEdges,            // 0x1CB7FBC
            meshFilter.name);                            // 0x1CB7FB4
    }

    [Obsolete] // RVA: 0x1264E60
    public AK.Wwise.AcousticTexture AcousticTexture
    {
        // RVA: 0x1CB801C
        get
        {
            return (AcousticTextures == null || AcousticTextures.Length < 1)
                ? null
                : AcousticTextures[0];
        }

        // RVA: 0x1CB8040
        set
        {
            int numAcousticTextures = Mesh == null ? 1 : Mesh.subMeshCount;   // 0x1CB80B4 / 0x1CB80D0

            if (AcousticTextures == null || AcousticTextures.Length < numAcousticTextures)   // 0x1CB80E0
            {
                AcousticTextures = new AK.Wwise.AcousticTexture[numAcousticTextures];        // 0x1CB80FC
            }

            for (int i = 0; i < numAcousticTextures; i++)   // 0x1CB8108
            {
                AcousticTextures[i] = new AK.Wwise.AcousticTexture();   // 0x1CB8138
                AcousticTextures[i].WwiseObjectReference =
                    value != null ? value.WwiseObjectReference : null;  // 0x1CB8140
            }
        }
    }

    // RVA: 0x1CB81C4
    public AkSurfaceReflector()
    {
        AcousticTextures = new AK.Wwise.AcousticTexture[1];   // 0x1CB820C
        OcclusionValues = new float[1];
        OcclusionValues[0] = 1.0f;                           // 0x1CB8234
        AcousticTextureInternal = new AK.Wwise.AcousticTexture();   // 0x1CB8258
    }
}
