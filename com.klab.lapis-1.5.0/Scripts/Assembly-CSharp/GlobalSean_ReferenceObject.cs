// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using UnityEngine;
[DisallowMultipleComponent]
[ExecuteInEditMode]
public class ReferenceObject : MonoBehaviour
{
	public SceneObject Data;
	public virtual Color color
	{
// RVA: 0x1B723FC
		get
		{
			return default(Color);
		}
	}
	public string GUID
	{
// RVA: 0x1B725C0
		get
		{
			return null;
		}
// RVA: 0x1B725DC
		set
		{
		}
	}
// RVA: 0x1B72404
	private void Start()
	{
	}
// RVA: 0x1544980
	public virtual T Resolve<T>() where T : Component
	{
		return null;
	}
// RVA: 0x1B72584
	public virtual Object Resolve(string TypeName)
	{
		return null;
	}
// RVA: 0x1B725B8
	public virtual Object Resolve()
	{
		return null;
	}
// RVA: 0x1B725F8
	[ContextMenu("SetSceneData")]
	public virtual void SetSceneData()
	{
	}
// RVA: 0x1B72940
	public virtual void PuToScene()
	{
	}
// RVA: 0x1B72408
	public void TryInit()
	{
	}
// RVA: 0x1B72CC8
	protected virtual void OnDrawGizmos()
	{
	}
// RVA: 0x1B72D20
	public ReferenceObject()
	{
	}
}
