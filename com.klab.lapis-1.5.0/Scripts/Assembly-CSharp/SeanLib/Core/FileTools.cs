// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ARM64 0x194E4BC–0x194E908、System.IO 调用与 FileStream 虚表
// =============================================================================

using System.IO;
using System.Text;

namespace SeanLib.Core
{
public static class FileTools
{
// RVA: 0x194E4BC
	public static DirectoryInfo VerifyDirection(string path)
	{
		string directory = Path.GetDirectoryName(path);
		return Directory.Exists(directory) ? null : Directory.CreateDirectory(directory);
	}
// RVA: 0x194E550
	public static void Copy(string fromDir, string toDir, bool overwrite)
	{
		VerifyDirection(toDir);
		File.Copy(fromDir, toDir, overwrite);
	}
// RVA: 0x194E594
	public static object Create(string dir)
	{
		VerifyDirection(dir);
		return File.Create(dir);
	}
// RVA: 0x194E5BC
	public static void Delete(string dir)
	{
		File.Delete(dir);
	}
// RVA: 0x194E5C4
	public static bool Exists(string dir)
	{
		return File.Exists(dir);
	}
// RVA: 0x194E5CC
	public static void Move(string fromdir, string todir)
	{
		VerifyDirection(todir);
		File.Move(fromdir, todir);
	}
// RVA: 0x194E600
	public static FileStream Open(string dir, FileMode mode)
	{
		return File.Open(dir, mode);
	}
// RVA: 0x194E608
	public static byte[] ReadAllBytes(string dir)
	{
		int length = (int)new FileInfo(dir).Length;
		var stream = new FileStream(dir, FileMode.Open);
		var bytes = new byte[length];
		stream.Read(bytes, 0, length);
		stream.Close();
		return bytes;
	}
// RVA: 0x194E704
	public static string ReadAllText(string dir)
	{
		if (!Exists(dir)) (Create(dir) as FileStream).Close();
		return File.ReadAllText(dir);
	}
// RVA: 0x194E7B8
	public static void WriteAllBytes(string dir, byte[] bs)
	{
		VerifyDirection(dir);
		File.WriteAllBytes(dir, bs);
	}
// RVA: 0x194E7E8
	public static void WriteAllText(string dir, string datas)
	{
		VerifyDirection(dir);
		File.WriteAllText(dir, datas, Encoding.UTF8);
	}
// RVA: 0x194E824
	public static void DeleteDirectory(string directoryPath)
	{
		foreach (string file in Directory.GetFiles(directoryPath)) File.Delete(file);
		// 0x194E8AC、0x194E8E0 均重新枚举，删除后索引继续递增。
		for (int i = 0; i < Directory.GetDirectories(directoryPath).Length; i++)
			Directory.Delete(Directory.GetDirectories(directoryPath)[i], true);
	}
}

}
