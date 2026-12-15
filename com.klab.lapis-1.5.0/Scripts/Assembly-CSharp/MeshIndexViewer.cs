// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  MeshIndexViewer
//  Start 从 MeshFilter/SkinnedMeshRenderer 取网格并缓存顶点/UV/三角形信息。
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public class MeshIndexViewer : MonoBehaviour
{
    private MeshFilter _meshFilter;
    private Mesh _mesh;
    private SkinnedMeshRenderer skinRender;
    public List<Vector3> verticesList;
    public List<Vector2> uvList;
    public List<int> triList;
    public int index;
    public int count;

    // RVA: 0x1F887C4
    public void AddIndex()
    {
        index++;
    }

    // RVA: 0x1F887D4
    public void DecIndex()
    {
        index = Mathf.Max(0, index - 1);
    }

    // RVA: 0x1F8884C
    private void Start()
    {
        _meshFilter = GetComponent<MeshFilter>();
        if (_meshFilter)
        {
            _mesh = _meshFilter.mesh;
        }
        else
        {
            skinRender = GetComponent<SkinnedMeshRenderer>();
            _mesh = skinRender.sharedMesh;
        }
        ReadMeshInfo();
    }

    // RVA: 0x1F8891C
    private void ReadMeshInfo()
    {
        int vertexCount = _mesh.vertexCount;
        for (int i = 0; i < vertexCount; i++)
        {
            verticesList.Add(_mesh.vertices[i]);
            uvList.Add(_mesh.uv[i]);
        }
        int[] triangles = _mesh.triangles;
        for (int i = 0; i < triangles.Length; i++)
        {
            triList.Add(_mesh.triangles[i]);
        }
    }

    // RVA: 0x1F88AC4
    public MeshIndexViewer()
    {
        verticesList = new List<Vector3>();
        uvList = new List<Vector2>();
        triList = new List<int>();
        count = 100;
    }
}
