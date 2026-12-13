// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

public abstract class InterpValue
{
	public bool Override;
// RVA: 0x1763278
	public InterpValue()
	{
	}
// RVA: 0x13D207C
	public T GetValue<T>()
	{
		return ((InterpValue<T>)this).value;
	}
	public abstract bool Interp(InterpValue from, InterpValue to, float t);
}
