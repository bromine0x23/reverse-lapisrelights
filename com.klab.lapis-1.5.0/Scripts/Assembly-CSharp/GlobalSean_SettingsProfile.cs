// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu]
public class SettingsProfile : ScriptableObject
{
	public SeanPostProcessSetting setting;
// RVA: 0x17D60F0
	public SettingsProfile()
	{
		setting = new SeanPostProcessSetting();
	}
}
