// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using Google.Developers;
using UnityEngine;

namespace Com.Google.Android.Gms.Common.Api
{
public abstract class ResultCallbackProxy<R> : JavaInterfaceProxy, ResultCallback<R> where R : Result
{
	private const string CLASS_NAME = "com/google/android/gms/common/api/ResultCallback";
// RVA: 0x28D05C4
	public ResultCallbackProxy()
	{
	}
	public abstract void OnResult(R arg_Result_1);
// RVA: 0x28D0620
	public void onResult(R arg_Result_1)
	{
	}
// RVA: 0x28D063C
	public void onResult(AndroidJavaObject arg_Result_1)
	{
	}
}

}
