// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using SeanLib.Core;
using UnityEngine;
[CreateAssetMenu]
public class DefaultInterp : SettingInterp
{
	public AnimationCurve InterpCurve;
	public float InterpTime;
	[InspectorPlus.ReadOnly]
	public float weight;
	private float Interp_c;
// RVA: 0x12D3ECC
	public override void Start()
	{
	}
// RVA: 0x12D3EF4
	public override void UpdateSettingInterp()
	{
	}
// RVA: 0x12D4038
	public DefaultInterp()
	{
	}
}
