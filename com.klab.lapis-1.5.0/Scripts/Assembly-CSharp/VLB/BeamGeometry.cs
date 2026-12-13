// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System.Runtime.CompilerServices;
using UnityEngine;

namespace VLB
{
[ExecuteInEditMode]
[AddComponentMenu("")]
[HelpURL("http://saladgamer.com/vlb-doc/comp-lightbeam/")]
public class BeamGeometry : MonoBehaviour
{
	public bool front;
	public VolumetricLightBeam.LOD Lod;
	public Texture2D overrideTexture;
	private const int kNbSegments = 0;
	public VolumetricLightBeam m_Master;
	public MeshRenderer meshRenderer
	{
// RVA: 0x24E01D4
		[CompilerGenerated]
		get
		{
			return null;
		}
// RVA: 0x24E01DC
		[CompilerGenerated]
		private set
		{
		}
	}
	public MeshFilter meshFilter
	{
// RVA: 0x24E01E4
		[CompilerGenerated]
		get
		{
			return null;
		}
// RVA: 0x24E01EC
		[CompilerGenerated]
		private set
		{
		}
	}
	public Material material
	{
// RVA: 0x24E01F4
		[CompilerGenerated]
		get
		{
			return null;
		}
// RVA: 0x24E01FC
		[CompilerGenerated]
		private set
		{
		}
	}
	public Mesh coneMesh
	{
// RVA: 0x24E0204
		[CompilerGenerated]
		get
		{
			return null;
		}
// RVA: 0x24E020C
		[CompilerGenerated]
		private set
		{
		}
	}
	public bool visible
	{
// RVA: 0x24E0214
		get
		{
			return default(bool);
		}
// RVA: 0x24E0288
		set
		{
		}
	}
// RVA: 0x24E032C
	private void Start()
	{
	}
// RVA: 0x24E03EC
	private void OnDestroy()
	{
	}
// RVA: 0x24E0464
	public void Initialize(VolumetricLightBeam master)
	{
	}
// RVA: 0x24E0FB0
	public void ComputeBounds()
	{
	}
// RVA: 0x24E06EC
	public void ChangeMat(bool noise, bool depthBlend, bool ClippingPlane)
	{
	}
// RVA: 0x24E120C
	public void UpdateMaterialFast()
	{
	}
// RVA: 0x24E09AC
	public void UpdateMaterialAndBounds()
	{
	}
// RVA: 0x24E1580
	public void SetClippingPlane(Plane planeWS)
	{
	}
// RVA: 0x24E16F4
	public void SetClippingPlaneOff()
	{
	}
// RVA: 0x24E1788
	private void OnDrawGizmosSelected()
	{
	}
// RVA: 0x24E18AC
	private void DrawRendererBounds()
	{
	}
// RVA: 0x24E17B8
	private void DrawMeshBounds()
	{
	}
// RVA: 0x24E1948
	private void OnWillRenderObject()
	{
	}
// RVA: 0x24E1B50
	public BeamGeometry()
	{
	}
}

}
