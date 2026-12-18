using System.Collections.Generic;
using Oz.GameFramework.Runtime;

namespace Oz.GameKit.Version
{
    public partial class VersionControl
    {
        public static List<string> CdnDomains
        {
            // RVA: 0x18917CC
            get;
            // RVA: 0x1891834
            private set;
        }
        public static List<string> ServerListURLs
        {
            // RVA: 0x18918A0
            get;
            // RVA: 0x1891908
            private set;
        }
        public static string ResVersion
        {
            // RVA: 0x1891974
            get;
            // RVA: 0x18919DC
            private set;
        }
        public static string NoticeKey
        {
            // RVA: 0x1891B98
            get;
            // RVA: 0x1891C00
            private set;
        }
        public static PatchInfo PatchInfo
        {
            // RVA: 0x1891C6C
            get;
            // RVA: 0x1891CD4
            private set;
        }
        public static bool hasVerUpdate;

        public static IPackageManifest Manifest
        {
            // RVA: 0x1891D40
            get;
            // RVA: 0x1891DA8
            private set;
        }

        public static string StrVersion
        {
            // RVA: 0x1891A48
            get => Manifest == null ? "0" : (Manifest as PackageManifest).Version;
        }
    }
}
