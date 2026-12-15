// =============================================================================
//  Lapis Re:Lights 1.5.0 - Assembly-CSharp.dll
//  LuaResLoader（全局命名空间）
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Kc.Config;
using Kc.Utility;
using LuaInterface;
using Oz.GameFramework.Runtime.Resource;
using UnityEngine;

public class LuaResLoader : LuaFileUtils
{
    private Dictionary<string, string> luaHashTable; // 0x28
    private const int SHA1_KEY_LEN = 20;
    public const int KEY_SIZE = 10;

    // RVA: 0x1F83C70
    public LuaResLoader()
    {
        LuaFileUtils.instance = this;
        beZip = false;
        luaHashTable = new Dictionary<string, string>();
    }

    // RVA: 0x1F83D14
    private byte[] DecryptLuaFile(byte[] fileData)
    {
        if (fileData.Length <= 19)
        {
            throw new Exception("content length less than 20!");
        }

        byte[] prefix = new byte[20];
        byte[] payload = new byte[fileData.Length - 52];
        byte[] suffix = new byte[32];

        Array.Copy(fileData, prefix, 20);
        Array.Copy(fileData, 20, payload, 0, payload.Length);
        Array.Copy(fileData, payload.Length + 20, suffix, 0, 32);

        string prefixStr = Encoding.UTF8.GetString(prefix);
        string md5 = CryptographyUtil.GetMd5(prefixStr + Oz.Framework.Launcher.Instance.LuaMgr.LuaDesKey, 0);
        string suffixStr = Encoding.UTF8.GetString(suffix);
        byte[] sha1 = new SHA1CryptoServiceProvider().ComputeHash(payload);

        if (!ByteEquals(prefix, sha1))
        {
            throw new Exception("SHA1 KEY IS NOT CORRECT");
        }

        if (md5 != suffixStr)
        {
            throw new Exception("MD5 VERIFY FAILED");
        }

        return payload;
    }

    // RVA: 0x1F83FE8
    private bool ByteEquals(byte[] b1, byte[] b2)
    {
        if (b1.Length != b2.Length)
        {
            return false;
        }

        for (int i = 0; i < b1.Length; i++)
        {
            if (b1[i] != b2[i])
            {
                return false;
            }
        }

        return true;
    }

    // RVA: 0x1F84064
    public override byte[] ReadFile(string fileName)
    {
        byte[] fileData = ReadResourceFile(fileName);
        if (fileData == null)
        {
            fileData = base.ReadFile(fileName);
        }

        if (KcAppSetting.LuaEncrypt)
        {
            fileData = DecryptLuaFile(fileData);
        }

        string hashKey = fileName.Replace(".lua", "");
        if (IntPtr.Size == 4)
        {
            hashKey = "Luajit32/" + hashKey;
        }
        else if (IntPtr.Size == 8)
        {
            hashKey = "Luajit64/" + hashKey;
        }

        if (!luaHashTable.ContainsKey(hashKey))
        {
            luaHashTable.Add(hashKey, CryptographyUtil.GetSha1BytesHash(fileData));
        }

        return fileData;
    }

    // RVA: 0x1F843E0
    public Dictionary<string, string> GetRadLuaHash(int num = 3)
    {
        if (num < 1)
        {
            return null;
        }

        List<string> keys = new List<string>(luaHashTable.Keys);
        Dictionary<string, string> result = new Dictionary<string, string>();
        System.Random random = new System.Random();

        for (int i = 0; i < num; i++)
        {
            int index = random.Next(0, keys.Count);
            string key = keys[index];
            result.Add(key, luaHashTable[key]);
        }

        return result;
    }

    // RVA: 0x1F84598
    public override string FindFileError(string fileName)
    {
        if (Path.IsPathRooted(fileName))
        {
            return fileName;
        }

        if (Path.GetExtension(fileName) == ".lua")
        {
            fileName = fileName.Substring(0, fileName.Length - 4);
        }

        using (CString.Block())
        {
            CString sb = CString.Alloc(512);

            for (int i = 0; i < searchPaths.Count; i++)
            {
                sb.Append("\n\tno file '").Append(searchPaths[i]).Append('\'');
            }

            sb.Append("\n\tno file './Resources/").Append(fileName).Append(".lua'");
            sb.Append("\n\tno file '").Append(LuaConst.luaResDir).Append('/').Append(fileName).Append(".lua'");
            sb = sb.Replace("?", fileName);

            return sb.ToString();
        }
    }

    // RVA: 0x1F841FC
    private byte[] ReadResourceFile(string fileName)
    {
        if (!fileName.EndsWith(".lua"))
        {
            fileName += ".lua";
        }

        string path = string.Empty;
        if (IntPtr.Size == 4)
        {
            path = "Luajit32/" + fileName;
        }
        else if (IntPtr.Size == 8)
        {
            path = "Luajit64/" + fileName;
        }

        if (string.IsNullOrEmpty(path))
        {
            return null;
        }

        AssetRef assetRef = ResourceManager.LoadSync(path, typeof(TextAsset));
        if (assetRef != null)
        {
            TextAsset textAsset = assetRef.Asset as TextAsset;
            byte[] bytes = textAsset.bytes;
            ResourceManager.Unload(assetRef);
            return bytes;
        }

        return null;
    }

    // RVA: 0x1F84998
    private byte[] ReadDownLoadFile(string fileName)
    {
        if (!fileName.EndsWith(".lua"))
        {
            fileName += ".lua";
        }

        if (!Path.IsPathRooted(fileName))
        {
            fileName = string.Format("{0}/{1}", LuaConst.luaResDir, fileName);
        }

        if (File.Exists(fileName))
        {
            return File.ReadAllBytes(fileName);
        }

        return null;
    }
}
