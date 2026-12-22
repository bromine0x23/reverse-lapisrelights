// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using SeanLib.Core;
using UnityEngine;
[CreateAssetMenu]
public class DefaultInterp : SettingInterp
{
	public AnimationCurve InterpCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
	public float InterpTime = 2f;
	[InspectorPlus.ReadOnly]
	public float weight;
	private float Interp_c;
// RVA: 0x12D3ECC
	public override void Start()
	{
		base.Start();
		Interp_c = 0f;
	}
// RVA: 0x12D3EF4
	public override void UpdateSettingInterp()
	{
		if (From == null || To == null) return;
		Interp_c += Time.deltaTime;
		float t = Interp_c / InterpTime;
		if (t <= 1f)
		{
			weight = InterpCurve.Evaluate(t);
			output.Interp(From, To, weight);
			return;
		}
		To = null;
		From = null;
		OnEnd?.Invoke();
	}
// RVA: 0x12D4038
	public DefaultInterp()
	{
	}
}
