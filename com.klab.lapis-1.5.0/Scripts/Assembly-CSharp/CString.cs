// =============================================================================
//  Lapis Re:Lights 1.5.0 — CString / StringPool / ArrayPool / IStringBlock
//  来源：Cpp2IL DiffableCs（CString 程序集）声明 + IDA 0x2E74A50 等
//  说明：以 char[] 为后端的可用实现，覆盖 Debugger/LuaInterface 使用的 API；
//        数值格式化采用标准 ToString，与 NumberFormatter 的内部路径不同。
// =============================================================================

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

public interface IStringBlock : IDisposable
{
}

public class ArrayPool<T>
{
    private Queue<T[]>[] pool;

    public ArrayPool()
    {
        pool = new Queue<T[]>[32];
    }

    public T[] Alloc(int n)
    {
        int slot = GetSlot(n);
        Queue<T[]> queue = pool[slot];
        if (queue != null && queue.Count > 0)
        {
            return queue.Dequeue();
        }
        return new T[NextPowerOfTwo(n)];
    }

    public void Collect(T[] buffer)
    {
        if (buffer == null) return;
        int slot = GetSlot(buffer.Length);
        Queue<T[]> queue = pool[slot];
        if (queue == null)
        {
            queue = new Queue<T[]>();
            pool[slot] = queue;
        }
        queue.Enqueue(buffer);
    }

    private int GetSlot(int value)
    {
        int slot = 0;
        value--;
        while (value > 0)
        {
            value >>= 1;
            slot++;
        }
        return slot;
    }

    public int NextPowerOfTwo(int v)
    {
        int result = 1;
        while (result < v)
        {
            result <<= 1;
        }
        return result;
    }
}

public class CString : IDisposable
{
    public class CStringBlock : IStringBlock, IDisposable
    {
        private List<CString> list;
        private bool beDisposed;

        public CStringBlock()
        {
            list = new List<CString>();
        }

        public void Init()
        {
            list.Clear();
            beDisposed = false;
        }

        public void Push(CString str)
        {
            if (beDisposed)
            {
                str.Dispose();
                return;
            }
            list.Add(str);
        }

        public void Dispose()
        {
            if (beDisposed) return;
            beDisposed = true;

            for (int i = 0; i < list.Count; i++)
            {
                list[i].Dispose();
            }
            list.Clear();

            if (currentBlock == this)
            {
                currentBlock = null;
            }
            stack.Push(this);
        }
    }

    private static ArrayPool<char> pool = new ArrayPool<char>();
    private static Queue<CString> queue = new Queue<CString>();
    private static Queue<CStringBlock> blocks = new Queue<CStringBlock>();
    private static Stack<CStringBlock> stack = new Stack<CStringBlock>();
    private static CStringBlock currentBlock;
    private static string NewLine = Environment.NewLine;
    private static readonly char[] WhiteChars = new char[] { ' ', '\t', '\r', '\n' };
    private static List<CString> splitList = new List<CString>();
    private static char[] numbuffer = new char[32];

    private char[] _buffer;
    private int length;
    private bool beDisposed;

    public char this[int index]
    {
        get
        {
            if (index < 0 || index >= length) throw new IndexOutOfRangeException();
            return _buffer[index];
        }
    }

    public int Length
    {
        get { return length; }
    }

    private CString()
    {
        _buffer = new char[0];
        length = 0;
    }

    public CString(int count)
    {
        _buffer = pool.Alloc(count <= 0 ? 1 : count);
        length = 0;
        beDisposed = false;
    }

    public static CString Alloc(int size)
    {
        CString str;
        if (queue.Count > 0)
        {
            str = queue.Dequeue();
            str.beDisposed = false;
            str.EnsureCapacity(size);
            str.length = 0;
        }
        else
        {
            str = new CString(size);
        }

        if (currentBlock != null)
        {
            currentBlock.Push(str);
        }
        return str;
    }

    public int EnsureCapacity(int capacity)
    {
        if (_buffer != null && capacity <= _buffer.Length)
        {
            return _buffer.Length;
        }

        int size = pool.NextPowerOfTwo(capacity);
        char[] buffer = pool.Alloc(size);
        if (_buffer != null)
        {
            CharCopy(buffer, _buffer, length);
            ClearBuffer(_buffer);
            pool.Collect(_buffer);
        }
        _buffer = buffer;
        return size;
    }

    private void ClearBuffer(char[] buffer)
    {
        if (buffer != null)
        {
            Array.Clear(buffer, 0, buffer.Length);
        }
    }

    public static IStringBlock Block()
    {
        CStringBlock block;
        if (stack.Count > 0)
        {
            block = stack.Pop();
            block.Init();
        }
        else
        {
            block = new CStringBlock();
        }
        currentBlock = block;
        return block;
    }

    public void Clear()
    {
        length = 0;
    }

    public void Dispose()
    {
        if (beDisposed) return;
        beDisposed = true;

        ClearBuffer(_buffer);
        pool.Collect(_buffer);
        _buffer = null;
        length = 0;
        queue.Enqueue(this);
    }

    public CString Append(char value)
    {
        EnsureCapacity(length + 1);
        _buffer[length++] = value;
        return this;
    }

    public CString Append(int value)
    {
        return Append(value.ToString(CultureInfo.InvariantCulture));
    }

    public CString Append(string value)
    {
        if (string.IsNullOrEmpty(value)) return this;
        EnsureCapacity(length + value.Length);
        value.CopyTo(0, _buffer, length, value.Length);
        length += value.Length;
        return this;
    }

    public CString Append(string value, int startIndex, int count)
    {
        if (value == null) return this;
        EnsureCapacity(length + count);
        value.CopyTo(startIndex, _buffer, length, count);
        length += count;
        return this;
    }

    public CString Append(CString right)
    {
        if (right == null) return this;
        EnsureCapacity(length + right.length);
        CharCopy(_buffer, length, right._buffer, 0, right.length);
        length += right.length;
        return this;
    }

    public CString ToLower()
    {
        return ToLower(CultureInfo.CurrentCulture);
    }

    public CString ToLower(CultureInfo culture)
    {
        return ToLower(culture.TextInfo);
    }

    internal CString ToLowerInvariant()
    {
        return ToLower(CultureInfo.InvariantCulture.TextInfo);
    }

    internal CString ToLower(TextInfo text)
    {
        for (int i = 0; i < length; i++)
        {
            _buffer[i] = text.ToLower(_buffer[i]);
        }
        return this;
    }

    public override string ToString()
    {
        return new string(_buffer, 0, length);
    }

    public string CopyToString(string str)
    {
        if (str == null) throw new ArgumentNullException(nameof(str));
        if (str.Length < length) throw new ArgumentException("target string is too short", nameof(str));

        unsafe
        {
            fixed (char* dest = str)
            {
                for (int i = 0; i < length; i++)
                {
                    dest[i] = _buffer[i];
                }
            }
        }
        return str;
    }

    public static bool Equals(CString a, CString b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a == null || b == null) return false;
        if (a.length != b.length) return false;
        for (int i = 0; i < a.length; i++)
        {
            if (a._buffer[i] != b._buffer[i]) return false;
        }
        return true;
    }

    public override bool Equals(object obj)
    {
        return Equals(this, obj as CString);
    }

    public override int GetHashCode()
    {
        int hash = 5381;
        for (int i = 0; i < length; i++)
        {
            hash = ((hash << 5) + hash) ^ _buffer[i];
        }
        return hash;
    }

    internal CString SubstringUnchecked(int startIndex, int len)
    {
        CString result = Alloc(len);
        CharCopy(result._buffer, 0, _buffer, startIndex, len);
        result.length = len;
        return result;
    }

    internal int IndexOfUnchecked(char value, int startIndex, int count)
    {
        int end = startIndex + count;
        for (int i = startIndex; i < end; i++)
        {
            if (_buffer[i] == value) return i;
        }
        return -1;
    }

    internal int IndexOfOrdinalUnchecked(string value, int startIndex, int count)
    {
        if (value == null || value.Length == 0) return startIndex;
        int end = startIndex + count;
        for (int i = startIndex; i + value.Length <= end; i++)
        {
            bool match = true;
            for (int j = 0; j < value.Length; j++)
            {
                if (_buffer[i + j] != value[j])
                {
                    match = false;
                    break;
                }
            }
            if (match) return i;
        }
        return -1;
    }

    public CString Replace(char oldChar, char newChar)
    {
        return Replace(oldChar, newChar, 0, length);
    }

    public CString Replace(char oldChar, char newChar, int startIndex, int count)
    {
        int end = startIndex + count;
        for (int i = startIndex; i < end && i < length; i++)
        {
            if (_buffer[i] == oldChar) _buffer[i] = newChar;
        }
        return this;
    }

    public CString Replace(string oldValue, string newValue)
    {
        return ReplaceFallback(oldValue, newValue, 0);
    }

    private CString ReplaceUnchecked(string oldValue, string newValue)
    {
        return ReplaceFallback(oldValue, newValue, 0);
    }

    private CString ReplaceFallback(string oldValue, string newValue, int testedCount)
    {
        string current = ToString();
        string replaced = current.Replace(oldValue, newValue);
        Clear();
        Append(replaced);
        return this;
    }

    internal static unsafe void memset(byte* dest, int val, int len)
    {
        for (int i = 0; i < len; i++)
        {
            dest[i] = (byte)val;
        }
    }

    private static unsafe void memcpy4(byte* dest, byte* src, int size)
    {
        for (int i = 0; i < size; i++)
        {
            dest[i] = src[i];
        }
    }

    private static unsafe void memcpy2(byte* dest, byte* src, int size)
    {
        for (int i = 0; i < size; i++)
        {
            dest[i] = src[i];
        }
    }

    internal static unsafe void CharCopy(char* dest, char* src, int count)
    {
        for (int i = 0; i < count; i++)
        {
            dest[i] = src[i];
        }
    }

    internal static void CharCopy(char[] target, char[] source, int count)
    {
        Array.Copy(source, target, count);
    }

    internal static void CharCopy(char[] target, int targetIndex, char[] source, int sourceIndex, int count)
    {
        Array.Copy(source, sourceIndex, target, targetIndex, count);
    }
}

public static class StringPool
{
    public static Dictionary<int, Queue<string>> map = new Dictionary<int, Queue<string>>();

    public static void PreAlloc(int size, int count)
    {
        Queue<string> queue;
        if (!map.TryGetValue(size, out queue))
        {
            queue = new Queue<string>();
            map[size] = queue;
        }

        for (int i = 0; i < count; i++)
        {
            queue.Enqueue(new string('\xCC', size));
        }
    }

    public static string Alloc(int size)
    {
        if (size == 0) return string.Empty;

        Queue<string> queue;
        if (map.TryGetValue(size, out queue) && queue.Count > 0)
        {
            return queue.Dequeue();
        }

        return new string('\xCC', size);
    }

    public static void Collect(string str)
    {
        if (str == null) return;

        Queue<string> queue;
        if (!map.TryGetValue(str.Length, out queue))
        {
            queue = new Queue<string>();
            map[str.Length] = queue;
        }
        queue.Enqueue(str);
    }
}
