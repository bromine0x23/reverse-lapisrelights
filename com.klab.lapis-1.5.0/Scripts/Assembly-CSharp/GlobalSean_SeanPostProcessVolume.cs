// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using SeanLib.Core;
using SeanLib.PostProcessV2;
using System.Collections.Generic;
using UnityEngine;
public class SeanPostProcessVolume : MonoBehaviour
{
	[SerializeField]
	public SettingsProfile profile;
	[SerializeField]
	[InspectorPlus.SetProperty("InterpSettingTemplate")]
	private SettingInterp interpSettingTemplate;
	[InspectorPlus.Expandable]
	[SerializeField]
	private SettingInterp interpSetting;
	public SettingInterp InterpSettingTemplate
	{
// RVA: 0x17D13CC
		get
		{
			return interpSettingTemplate;
		}
// RVA: 0x17D13D4
		set
		{
			_ = InterpSetting;
			interpSettingTemplate = value;
		}
	}
	public SettingInterp InterpSetting
	{
// RVA: 0x17D13FC
		get
		{
			if (interpSetting == null && interpSettingTemplate != null)
				interpSetting = Instantiate(interpSettingTemplate);
			return interpSetting;
		}
	}
	public SeanPostProcessSetting Setting
	{
// RVA: 0x17D14E4
		get
		{
			return profile ? profile.setting : null;
		}
	}
// RVA: 0x17D1570
	public static implicit operator SeanPostProcessSetting(SeanPostProcessVolume volume)
	{
		return volume ? volume.Setting : null;
	}
// RVA: 0x17D15FC
	private void OnDrawGizmos()
	{
		if (GetComponent<SeanPostProcessLayer>()) return;
		var colliders = new List<Collider>();
		GetComponents(colliders);
		Gizmos.color = new Color(0f, 0.5f, 0f, 0.5f);
		Vector3 scale = transform.lossyScale;
		_ = new Vector3(1f / scale.x, 1f / scale.y, 1f / scale.z);
		Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, scale);
		foreach (Collider collider in colliders)
		{
			if (!collider.enabled) continue;
			var type = collider.GetType();
			if (type == typeof(BoxCollider))
			{
				var box = (BoxCollider)collider;
				Gizmos.DrawCube(box.center, box.size);
			}
			else if (type == typeof(SphereCollider))
			{
				var sphere = (SphereCollider)collider;
				Gizmos.DrawSphere(sphere.center, sphere.radius);
			}
			else if (type == typeof(MeshCollider))
			{
				var mesh = (MeshCollider)collider;
				if (!mesh.convex) mesh.convex = true;
				Gizmos.DrawMesh(mesh.sharedMesh);
			}
		}
		colliders.Clear();
	}
// RVA: 0x17D1BBC
	public SeanPostProcessVolume()
	{
	}
}
