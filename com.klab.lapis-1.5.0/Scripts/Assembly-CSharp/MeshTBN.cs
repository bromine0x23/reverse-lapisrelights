// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  MeshTBN
//  来源：dump_model.json + IDA ARM64（0x1F892F4/0x1F8965C）
// =============================================================================

using UnityEngine;

public class MeshTBN : MonoBehaviour
{
    public float tbnLen;                  // 0x18
    public bool showNormal;               // 0x1C
    public bool showTangent;              // 0x1D
    public bool showBiTangent;            // 0x1E
    private MeshFilter meshFilter;        // 0x20
    private Mesh sharedMesh;              // 0x28
    private Matrix4x4 localToWorld;       // 0x30
    private Matrix4x4 localToWorldInverseTranspose; // 0x70

    // RVA: 0x1F892F4
    private void OnDrawGizmos()
    {
        meshFilter = GetComponent<MeshFilter>();
        if (meshFilter == null) return;

        sharedMesh = meshFilter.sharedMesh;
        if (meshFilter == null) return;

        localToWorld = meshFilter.transform.localToWorldMatrix;
        localToWorldInverseTranspose = localToWorld.inverse.transpose;

        Vector3[] vertices = sharedMesh.vertices;
        Vector3[] normals = sharedMesh.normals;
        Vector4[] tangents = sharedMesh.tangents;

        int count = tangents != null ? tangents.Length : 0;
        Vector3[] bitangents = new Vector3[count];
        Vector3[] tangentVectors = new Vector3[count];

        for (int i = 0; i < count; i++)
        {
            Vector3 tangent = tangents[i];
            tangentVectors[i] = tangent;
            bitangents[i] = Vector3.Cross(normals[i], tangent) * tangents[i].w;
        }

        if (showNormal)
            DrawVectors(vertices, normals, ref localToWorld, ref localToWorldInverseTranspose, Color.red, tbnLen);

        if (showTangent)
            DrawVectors(vertices, tangentVectors, ref localToWorld, ref localToWorld, Color.green, tbnLen);

        if (showBiTangent)
            DrawVectors(vertices, bitangents, ref localToWorld, ref localToWorld, Color.blue, tbnLen);
    }

    // RVA: 0x1F8965C
    private void DrawVectors(Vector3[] vertexs, Vector3[] vectors, ref Matrix4x4 vertexMatrix, ref Matrix4x4 vectorMatrix, Color color, float vectorLen)
    {
        Gizmos.color = color;

        if (vertexs == null || vectors == null) return;
        if (vertexs.Length != vectors.Length) return;

        for (int i = 0; i < vertexs.Length; i++)
        {
            Vector3 from = vertexMatrix.MultiplyPoint(vertexs[i]);
            Vector3 direction = vectorMatrix.MultiplyVector(vectors[i]).normalized * vectorLen;
            Gizmos.DrawLine(from, from + direction);
        }
    }

    // RVA: 0x1F89870
    public MeshTBN() : base()
    {
        tbnLen = 0.01f;
        showNormal = true;
        showTangent = true;
        showBiTangent = true;
    }
}
