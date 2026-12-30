// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using SeanLib.Core;
public class TimeLineInterp : DirectInterp
{
	[InspectorPlus.ReadOnly]
	public float weight;
// RVA: 0x144E3C0
	public override void UpdateSettingInterp()
	{
		if (output == null || From == null || To == null) return;
		output.Interp(From, To, weight);
	}
// RVA: 0x144E474
	public TimeLineInterp()
	{
	}
}
