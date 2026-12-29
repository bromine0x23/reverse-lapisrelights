// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;

namespace SeanLib.Core
{
public class GUIDHelper
{
// RVA: 0x194EC60
	public static string GuidTo16String(Guid guid)
	{
		unchecked
		{
			long product = 1;
			foreach (byte b in guid.ToByteArray()) product *= b + 1;
			return string.Format("{0:x}", product - DateTime.Now.Ticks);
		}
	}
// RVA: 0x194ED88
	public static long GuidToLongID(Guid guid)
	{
		return BitConverter.ToInt64(guid.ToByteArray(), 0);
	}
// RVA: 0x194EE14
	public static long Identity()
	{
		return GuidToLongID(Guid.NewGuid());
	}
// RVA: 0x194EECC
	public static string NewGUID()
	{
		return Guid.NewGuid().ToString();
	}
// RVA: 0x194EF4C
	public GUIDHelper()
	{
	}
}

}
