// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================


namespace SeanLib.Core
{
public class LoadPath
{
	public static string streamingAssetsPath;
	public static string saveLoadPath;
	public static string readLoadPath;
// RVA: 0x1951518
	static LoadPath()
	{
		saveLoadPath = UnityEngine.Application.persistentDataPath + "/";
		readLoadPath = "jar:file://" + UnityEngine.Application.persistentDataPath + "/";
		streamingAssetsPath = "jar:file://" + UnityEngine.Application.dataPath + "!/assets/";
	}
// RVA: 0x19515F4
	public static string replace(string FilePath)
	{
		return FilePath;
	}
// RVA: 0x19515F8
	public static string replaceToUnity(string FilePath)
	{
		return FilePath;
	}
// RVA: 0x19515FC
	public LoadPath()
	{
	}
}

}
