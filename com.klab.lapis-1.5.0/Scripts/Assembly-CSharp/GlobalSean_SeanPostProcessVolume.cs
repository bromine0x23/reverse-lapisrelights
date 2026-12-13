// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using SeanLib.Core;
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
			return null;
		}
// RVA: 0x17D13D4
		set
		{
		}
	}
	public SettingInterp InterpSetting
	{
// RVA: 0x17D13FC
		get
		{
			return null;
		}
	}
	public SeanPostProcessSetting Setting
	{
// RVA: 0x17D14E4
		get
		{
			return null;
		}
	}
// RVA: 0x17D1570
	public static implicit operator SeanPostProcessSetting(SeanPostProcessVolume volume)
	{
		return null;
	}
// RVA: 0x17D15FC
	private void OnDrawGizmos()
	{
	}
// RVA: 0x17D1BBC
	public SeanPostProcessVolume()
	{
	}
}
