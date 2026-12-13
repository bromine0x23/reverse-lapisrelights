// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using SeanLib.PostProcessV2;
public class DataSourcePipline : EffectRenderWithSetting<PiplineSetting>
{
	public override bool Enable
	{
// RVA: 0x12CDB98
		get
		{
			return default(bool);
		}
// RVA: 0x12CDBA0
		set
		{
		}
	}
	public override PiplineSetting Setting
	{
// RVA: 0x12CDBA4
		get
		{
			return null;
		}
	}
// RVA: 0x12CDAE8
	public DataSourcePipline()
	{
	}
// RVA: 0x12CDB38
	public DataSourcePipline(SeanPostProcessContext context)
	{
	}
// RVA: 0x12CDBCC
	public override string SupportInfo()
	{
		return null;
	}
// RVA: 0x12CDD48
	public override void OnSettingChanged()
	{
	}
// RVA: 0x12CDE68
	public override void Prepare()
	{
	}
// RVA: 0x12CE8D0
	public override void PostRender()
	{
	}
// RVA: 0x12CE8FC
	public override void DebugRender()
	{
	}
// RVA: 0x12CE93C
	public override void RenderImage()
	{
	}
// RVA: 0x12CE9AC
	public override void Release()
	{
	}
}
