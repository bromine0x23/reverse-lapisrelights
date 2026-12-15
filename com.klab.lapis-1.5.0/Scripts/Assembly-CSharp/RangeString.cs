// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  RangeString
//  来源：dump_model.json + IDA ARM64（0x153FC98 / 0x153FCE4 / 0x153FDC4 / 0x153FE4C）
//  说明：ToString 复用 RedDotManager.CachedSb 以避免临时分配。
// =============================================================================

using System;

public struct RangeString : IEquatable<RangeString>
{
    private string m_Source;                // 0x0
    private int m_StartIndex;               // 0x8
    private int m_EndIndex;                 // 0xC
    private int m_Length;                   // 0x10
    private bool m_IsSourceNullOrEmpty;     // 0x14
    private int m_HashCode;                 // 0x18

    // RVA: 0x153FC98
    public RangeString(string source, int startIndex, int endIndex)
    {
        m_Source = source;
        m_StartIndex = startIndex;
        m_EndIndex = endIndex;
        m_Length = 1 - startIndex + endIndex;
        m_IsSourceNullOrEmpty = string.IsNullOrEmpty(source);
        m_HashCode = 0;
    }

    // RVA: 0x153FCE4
    public bool Equals(RangeString other)
    {
        bool otherEmpty = string.IsNullOrEmpty(other.m_Source);

        if (otherEmpty && m_IsSourceNullOrEmpty)
        {
            return true;
        }

        if (otherEmpty || m_IsSourceNullOrEmpty)
        {
            return false;
        }

        if (m_Length != other.m_Length)
        {
            return false;
        }

        int i = m_StartIndex;
        int j = other.m_StartIndex;
        if (i > m_EndIndex)
        {
            return true;
        }

        while (m_Source[i] == other.m_Source[j])
        {
            i++;
            j++;
            if (i > m_EndIndex)
            {
                return true;
            }
        }

        return false;
    }

    // RVA: 0x153FDC4
    public override int GetHashCode()
    {
        if (m_HashCode != 0)
        {
            return m_HashCode;
        }

        if (m_IsSourceNullOrEmpty)
        {
            return 0;
        }

        int i = m_StartIndex;
        if (i > m_EndIndex)
        {
            return 0;
        }

        int hash = 0;
        do
        {
            hash = hash * 31 + m_Source[i];
            i++;
            m_HashCode = hash;
        }
        while (i <= m_EndIndex);

        return hash;
    }

    // RVA: 0x153FE4C
    public override string ToString()
    {
        System.Text.StringBuilder builder = RedDotManager.CachedSb;
        builder.Clear();

        for (int i = m_StartIndex; i <= m_EndIndex; i++)
        {
            builder.Append(m_Source[i]);
        }

        return builder.ToString();
    }
}
