// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using Google.Developers;

namespace Com.Google.Android.Gms.Common.Api
{
public class PendingResult<R> : JavaObjWrapper where R : Result
{
	private const string CLASS_NAME = "com/google/android/gms/common/api/PendingResult";
// RVA: 0x28CFEF0
	public PendingResult(IntPtr ptr)
	{
	}
// RVA: 0x28CFF08
	public PendingResult()
	{
	}
// RVA: 0x28CFF64
	public R await(long arg_long_1, object arg_object_2)
	{
		return default(R);
	}
// RVA: 0x28D0098
	public R await()
	{
		return default(R);
	}
// RVA: 0x28D01A4
	public bool isCanceled()
	{
		return default(bool);
	}
// RVA: 0x28D02A8
	public void cancel()
	{
	}
// RVA: 0x28D03A4
	public void setResultCallback(ResultCallback<R> arg_ResultCallback_1)
	{
	}
// RVA: 0x28D0474
	public void setResultCallback(ResultCallback<R> arg_ResultCallback_1, long arg_long_2, object arg_object_3)
	{
	}
}

}
