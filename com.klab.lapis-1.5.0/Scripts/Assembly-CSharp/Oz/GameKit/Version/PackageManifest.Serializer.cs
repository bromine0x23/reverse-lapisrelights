// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  PackageManifest.Serializer（包清单加密/压缩序列化）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using ICSharpCode.SharpZipLib.GZip;
using Oz.GameFramework.Runtime;

namespace Oz.GameKit.Version
{
    public partial class PackageManifest
    {
        public static class Serializer
        {
            // RVA: 0x1881690
            public static bool ReadFromStream(Stream stream, out IPackageManifest packageManifest)
            {
                using (RijndaelManaged rijndael = new RijndaelManaged())
                {
                    rijndael.Mode = CipherMode.CBC;          // 0x1881710
                    rijndael.Padding = PaddingMode.PKCS7;   // 0x1881728
                    rijndael.BlockSize = 128;               // 0x1881740
                    rijndael.KeySize = 128;                 // 0x1881754
                    rijndael.Key = AppConst.rgbKey;         // 0x1881770
                    rijndael.IV = AppConst.rgbIV;           // 0x188178C

                    using (CryptoStream crypto = new CryptoStream(
                        stream, rijndael.CreateDecryptor(), CryptoStreamMode.Read))   // 0x18817CC
                    using (GZipInputStream gzip = new GZipInputStream(crypto))         // 0x18817EC
                    {
                        BinaryFormatter formatter = new BinaryFormatter();             // 0x1881808
                        packageManifest = formatter.Deserialize(gzip) as IPackageManifest;   // 0x188181C
                    }
                }

                return true;
            }

            // RVA: 0x1881BB8
            public static bool WriteToStream(IPackageManifest packageManifest, Stream stream)
            {
                using (RijndaelManaged rijndael = new RijndaelManaged())
                {
                    rijndael.Mode = CipherMode.CBC;
                    rijndael.Padding = PaddingMode.PKCS7;
                    rijndael.BlockSize = 128;
                    rijndael.KeySize = 128;
                    rijndael.Key = AppConst.rgbKey;
                    rijndael.IV = AppConst.rgbIV;

                    using (CryptoStream crypto = new CryptoStream(
                        stream, rijndael.CreateEncryptor(), CryptoStreamMode.Write))   // 0x1881CF0
                    using (GZipOutputStream gzip = new GZipOutputStream(crypto))          // 0x1881D10
                    {
                        BinaryFormatter formatter = new BinaryFormatter();                // 0x1881D2C
                        formatter.Serialize(gzip, packageManifest);                       // 0x1881D44
                    }
                }

                return true;
            }

            // RVA: 0x1882090
            public static bool WriteToStreamOrigin(IPackageManifest packageManifest, Stream stream)
            {
                try
                {
                    BinaryFormatter formatter = new BinaryFormatter();   // 0x18820E4
                    formatter.Serialize(stream, packageManifest);        // 0x18820FC
                    return true;
                }
                catch (SerializationException)   // 0x1882148
                {
                    return false;
                }
            }
        }
    }
}
