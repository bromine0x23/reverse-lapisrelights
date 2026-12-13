// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  CMDInject
//  来源：dump_model.json + IDA ARM64（smallbatch5.json）
// =============================================================================

using System;
using System.IO;
using UnityEngine;

public class CMDInject
{
    public static Func<string, string, string, bool> NotifyGMCmd;

    // RVA: 0x19A3244
    public static void HotFixFolder(string folderPath)
    {
        DirectoryInfo info = new DirectoryInfo(Application.dataPath + folderPath);
        ListFiles(info);
    }

    // RVA: 0x19A32C4
    private static void ListFiles(FileSystemInfo info)
    {
        if (info == null) return;
        if (!info.Exists) return;

        DirectoryInfo directory = info as DirectoryInfo;
        if (directory == null) return;

        FileSystemInfo[] files = directory.GetFileSystemInfos();
        if (files == null) return;

        for (int i = 0; i < files.Length; i++)
        {
            FileSystemInfo entry = files[i];
            if (entry != null && entry is FileInfo file)
            {
                string name = file.Name;
                if (!name.EndsWith(".lua")) continue;
                if (name.Contains("GamePerform.lua")) continue;

                if (NotifyGMCmd != null)
                    NotifyGMCmd(string.Empty, "//HotLua", file.FullName);
            }
            else
            {
                ListFiles(entry);
            }
        }
    }

    // RVA: 0x19A3488
    public CMDInject() { }
}
