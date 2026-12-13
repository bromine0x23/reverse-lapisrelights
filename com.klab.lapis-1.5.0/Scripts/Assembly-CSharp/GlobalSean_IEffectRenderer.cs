// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

public interface IEffectRenderer
{
	string KeyWords
	{
		get;
	}
	bool Enable
	{
		get;
		set;
	}
	void Prepare();
	void RenderImage();
	void Release();
	void Finally();
	void PostRender();
	bool CheckSupport();
	void DebugRender();
	string SupportInfo();
}
