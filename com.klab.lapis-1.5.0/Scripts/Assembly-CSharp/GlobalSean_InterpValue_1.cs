// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;

[Serializable]
public abstract class InterpValue<T> : InterpValue
{
	public T value;
// RVA: 0x1BB118C
	public InterpValue(T DefaulValue)
	{
		value = DefaulValue;
	}
// RVA: 0x1BB11C4
	public InterpValue()
	{
	}
// RVA: 0x1BB11DC
	public override bool Interp(InterpValue from, InterpValue to, float t)
	{
		if (!to.Override) return false;
		Interp(from.GetValue<T>(), to.GetValue<T>(), t);
		return true;
	}
// RVA: 0x1BB128C
	public static implicit operator T(InterpValue<T> interpValue)
	{
		return interpValue.value;
	}
// RVA: 0x1BB12A4
	protected virtual void Interp(T from, T to, float t)
	{
		value = t > 0f ? to : from;
	}
// RVA: 0x147F300
	public virtual T1 Clone<T1>() where T1 : InterpValue<T>
	{
		return MemberwiseClone() as T1;
	}
}
