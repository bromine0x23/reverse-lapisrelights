// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using SeanLib.Core;
public class InterpRange : InspectorPlus.InspectorPlusAttribute
{
	public float Min
	{
// RVA: 0x1763220
		get;
// RVA: 0x1763228
		private set;
	}
	public float Max
	{
// RVA: 0x1763230
		get;
// RVA: 0x1763238
		private set;
	}
// RVA: 0x1763240
	public InterpRange(float min, float max)
	{
		Min = min;
		Max = max;
	}
}
