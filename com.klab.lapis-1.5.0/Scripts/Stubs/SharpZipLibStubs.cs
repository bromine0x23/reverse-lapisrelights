// =============================================================================
//  Lapis Re:Lights 1.5.0 — Stubs
//  ICSharpCode.SharpZipLib 最小桩（ScenarioSaveLoad / BootInfo / StateUpdateResourcesKc 引用）
// =============================================================================

using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.GZip
{
    public class GZipOutputStream : IDisposable
    {
        public GZipOutputStream(Stream baseOutputStream)
        {
        }

        public void Write(byte[] buffer, int offset, int count)
        {
        }

        public void Finish()
        {
        }

        public void Dispose()
        {
        }
    }

    public class GZipInputStream : IDisposable
    {
        public GZipInputStream(Stream baseInputStream)
        {
        }

        public int Read(byte[] buffer, int offset, int count)
        {
            return 0;
        }

        public void Dispose()
        {
        }
    }
}

namespace ICSharpCode.SharpZipLib.Zip.Compression.Streams
{
    public class InflaterInputStream : IDisposable
    {
        public InflaterInputStream(Stream baseInputStream)
        {
        }

        public void CopyTo(Stream destination)
        {
        }

        public void Dispose()
        {
        }
    }
}
