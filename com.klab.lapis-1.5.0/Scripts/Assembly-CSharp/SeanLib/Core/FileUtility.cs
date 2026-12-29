// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================


using System;
using System.IO;
using System.Text;

namespace SeanLib.Core
{
public class FileUtility
{
// RVA: 0x194E908
	public static void CreateAndWriteFile(string path, string info)
	{
		var writer = new StreamWriter(new FileStream(path, FileMode.Create, FileAccess.ReadWrite));
		writer.Write(info);
		writer.Close();
	}
// RVA: 0x194E9C8
	public static string ReadFile(string path)
	{
		var result = new StringBuilder();
		try
		{
			using (var reader = new StreamReader(path, Encoding.GetEncoding("GB2312")))
			{
				string line;
				while ((line = reader.ReadLine()) != null)
					result.Append(line).Append("\r\n");
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("The file could not be read:");
			Console.WriteLine(ex.Message);
		}
		return result.ToString();
	}
// RVA: 0x194EC58
	public FileUtility()
	{
	}
}

}
