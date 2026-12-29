// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using UnityEngine;

namespace VLB
{
public static class MeshGenerator
{
	private const float kMinTruncatedRadius = 0.001f;
// RVA: 0x2C6A658
	public static Mesh GenerateConeZ_RadiusAndAngle(float lengthZ, float radiusStart, float coneAngle, int numSides, int numSegments, bool cap)
	{
		float end = Mathf.Tan(coneAngle * Mathf.Deg2Rad * 0.5f) * lengthZ;
		return GenerateConeZ_Radius(lengthZ, radiusStart, end, numSides, numSegments, cap);
	}
// RVA: 0x2C6ADA8
	public static Mesh GenerateConeZ_Angle(float lengthZ, float coneAngle, int numSides, int numSegments, bool cap)
	{
		return GenerateConeZ_RadiusAndAngle(lengthZ, 0f, coneAngle, numSides, numSegments, cap);
	}
// RVA: 0x2C6A714
	public static Mesh GenerateConeZ_Radius(float lengthZ, float radiusStart, float radiusEnd, int numSides, int numSegments, bool cap)
	{
		var mesh = new Mesh();
		cap = radiusStart > 0f && cap;
		radiusStart = Mathf.Max(radiusStart, kMinTruncatedRadius);
		int rings = numSegments + 2;
		int center = numSides * rings;
		var vertices = new Vector3[center + (cap ? numSides + 1 : 0)];
		for (int side = 0; side < numSides; side++)
		{
			float angle = side * (2f * Mathf.PI) / numSides;
			float x = Mathf.Cos(angle), y = Mathf.Sin(angle);
			for (int ring = 0; ring < rings; ring++)
			{
				float t = (float)ring / (numSegments + 1);
				float r = Mathf.Lerp(radiusStart, radiusEnd, t);
				vertices[ring * numSides + side] = new Vector3(x * r, y * r, t * lengthZ);
			}
		}
		if (cap)
		{
			vertices[center] = Vector3.zero;
			for (int side = 0; side < numSides; side++)
			{
				float angle = side * (2f * Mathf.PI) / numSides;
				vertices[center + 1 + side] = new Vector3(radiusStart * Mathf.Cos(angle), radiusStart * Mathf.Sin(angle), 0f);
			}
		}
		mesh.vertices = vertices;
		var uv = new Vector2[vertices.Length];
		for (int i = 0; i < center; i++) uv[i] = Vector2.zero;
		if (cap)
			for (int i = center; i < uv.Length; i++) uv[i] = Vector2.one;
		mesh.uv = uv;
		var indices = new int[numSides * Mathf.Max(numSegments + 1, 1) * 6 + (cap ? numSides * 3 : 0)];
		int index = 0;
		for (int side = 0; side < numSides; side++)
		{
			int a = side, b = side + 1 == numSides ? 0 : side + 1;
			for (int ring = 0; ring <= numSegments; ring++)
			{
				indices[index++] = a;
				indices[index++] = b;
				indices[index++] = a + numSides;
				indices[index++] = b + numSides;
				indices[index++] = a + numSides;
				indices[index++] = b;
				a += numSides;
				b += numSides;
			}
		}
		if (cap)
		{
			for (int side = 0; side < numSides - 1; side++)
			{
				indices[index++] = center;
				indices[index++] = center + side + 1;
				indices[index++] = center + side + 2;
			}
			indices[index++] = center;
			indices[index++] = center + numSides;
			indices[index] = center + 1;
		}
		mesh.triangles = indices;
		return mesh;
	}
// RVA: 0x2C6ADB8
	public static Mesh GetSharedConeZ_Mesh(int numSides)
	{
		if (Config.Instance.SharedMeshConeZ == null)
			Config.Instance.SharedMeshConeZ = GenerateConeZ_Radius(1f, 1f, 1f, numSides, 0, false);
		return Config.Instance.SharedMeshConeZ;
	}
// RVA: 0x2C6AE84
	public static Mesh GetSharedCubeZ_Mesh(int numSides)
	{
		if (Config.Instance.SharedMeshCubeZ == null)
			Config.Instance.SharedMeshCubeZ = GenerateConeZ_Radius(1f, 1f, 1f, 3, 0, true);
		return Config.Instance.SharedMeshCubeZ;
	}
}

}
