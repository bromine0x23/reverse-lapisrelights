// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TcpServer.ConcurrentDictionary<TKey, TValue>
//  来源：Il2CppDumper 元数据（字段/方法/嵌套类型）+ libil2cpp.so
//  说明：泛型共享方法在 IL2CPP 元数据中没有 RVA，无法逐条取反汇编；
//        该类型是 Mono mscorlib 中 ConcurrentDictionary 的内嵌副本（字段布局、
//        DEFAULT_CONCURRENCY_MULTIPLIER=4、DEFAULT_CAPACITY=31 均与 Mono 一致）。
//        此处按同语义委托给运行时自带的同实现，公开 API 保持一致，标注 [推断]。
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;

namespace TcpServer
{
    // [推断] 方法体无 RVA，语义等价于 Mono mscorlib 的同名类型。
    public class ConcurrentDictionary<TKey, TValue> :
        IDictionary<TKey, TValue>,
        ICollection<KeyValuePair<TKey, TValue>>,
        IEnumerable<KeyValuePair<TKey, TValue>>,
        IEnumerable,
        IDictionary,
        ICollection
    {
        private const int DEFAULT_CONCURRENCY_MULTIPLIER = 4;
        private const int DEFAULT_CAPACITY = 31;

        // Node[] m_buckets / object[] m_locks / int[] m_countPerLock / IEqualityComparer m_comparer
        // 由运行时实现持有；本副本保持委托。
        private readonly System.Collections.Concurrent.ConcurrentDictionary<TKey, TValue> _impl;

        internal class Node
        {
            internal TKey m_key;
            internal TValue m_value;
            internal Node m_next;
            internal int m_hashcode;

            internal Node(TKey key, TValue value, int hashcode)
                : this(key, value, hashcode, null) { }

            internal Node(TKey key, TValue value, int hashcode, Node next)
            {
                m_key = key;
                m_value = value;
                m_hashcode = hashcode;
                m_next = next;
            }
        }

        private class DictionaryEnumerator : IDictionaryEnumerator
        {
            private IEnumerator<KeyValuePair<TKey, TValue>> m_enumerator;

            internal DictionaryEnumerator(ConcurrentDictionary<TKey, TValue> dictionary)
            {
                m_enumerator = dictionary.GetEnumerator();
            }

            public DictionaryEntry Entry
            {
                get
                {
                    KeyValuePair<TKey, TValue> current = m_enumerator.Current;
                    return new DictionaryEntry(current.Key, current.Value);
                }
            }

            public object Key => m_enumerator.Current.Key;

            public object Value => m_enumerator.Current.Value;

            public object Current => Entry;

            public bool MoveNext() => m_enumerator.MoveNext();

            public void Reset() => m_enumerator.Reset();
        }

        private static int DefaultConcurrencyLevel => DEFAULT_CONCURRENCY_MULTIPLIER * Environment.ProcessorCount;

        public ConcurrentDictionary()
        {
            _impl = new System.Collections.Concurrent.ConcurrentDictionary<TKey, TValue>(
                DefaultConcurrencyLevel, DEFAULT_CAPACITY, EqualityComparer<TKey>.Default);
        }

        public ConcurrentDictionary(int concurrencyLevel, int capacity)
        {
            _impl = new System.Collections.Concurrent.ConcurrentDictionary<TKey, TValue>(
                concurrencyLevel, capacity, EqualityComparer<TKey>.Default);
        }

        public ConcurrentDictionary(IEnumerable<KeyValuePair<TKey, TValue>> collection)
            : this(collection, EqualityComparer<TKey>.Default) { }

        public ConcurrentDictionary(IEqualityComparer<TKey> comparer)
        {
            _impl = new System.Collections.Concurrent.ConcurrentDictionary<TKey, TValue>(
                DefaultConcurrencyLevel, DEFAULT_CAPACITY, comparer ?? EqualityComparer<TKey>.Default);
        }

        public ConcurrentDictionary(IEnumerable<KeyValuePair<TKey, TValue>> collection,
            IEqualityComparer<TKey> comparer)
        {
            if (collection == null) throw new ArgumentNullException(nameof(collection));
            _impl = new System.Collections.Concurrent.ConcurrentDictionary<TKey, TValue>(
                DefaultConcurrencyLevel, DEFAULT_CAPACITY,
                comparer ?? EqualityComparer<TKey>.Default);
            InitializeFromCollection(collection);
        }

        public ConcurrentDictionary(int concurrencyLevel,
            IEnumerable<KeyValuePair<TKey, TValue>> collection, IEqualityComparer<TKey> comparer)
        {
            if (collection == null) throw new ArgumentNullException(nameof(collection));
            _impl = new System.Collections.Concurrent.ConcurrentDictionary<TKey, TValue>(
                concurrencyLevel, DEFAULT_CAPACITY,
                comparer ?? EqualityComparer<TKey>.Default);
            InitializeFromCollection(collection);
        }

        private void InitializeFromCollection(IEnumerable<KeyValuePair<TKey, TValue>> collection)
        {
            foreach (KeyValuePair<TKey, TValue> pair in collection)
            {
                if (!TryAdd(pair.Key, pair.Value))
                {
                    throw new ArgumentException("An item with the same key has already been added.");
                }
            }
        }

        public ConcurrentDictionary(int concurrencyLevel, int capacity, IEqualityComparer<TKey> comparer)
        {
            _impl = new System.Collections.Concurrent.ConcurrentDictionary<TKey, TValue>(
                concurrencyLevel, capacity, comparer ?? EqualityComparer<TKey>.Default);
        }

        public bool TryAdd(TKey key, TValue value) => _impl.TryAdd(key, value);

        public bool ContainsKey(TKey key) => _impl.ContainsKey(key);

        public bool TryRemove(TKey key, out TValue value) => _impl.TryRemove(key, out value);

        private bool TryRemoveInternal(TKey key, out TValue value, bool matchValue, TValue oldValue)
        {
            if (!_impl.TryGetValue(key, out value)) return false;
            if (matchValue && !EqualityComparer<TValue>.Default.Equals(value, oldValue)) return false;
            return _impl.TryRemove(key, out value);
        }

        public bool TryGetValue(TKey key, out TValue value) => _impl.TryGetValue(key, out value);

        public bool TryUpdate(TKey key, TValue newValue, TValue comparisonValue)
            => _impl.TryUpdate(key, newValue, comparisonValue);

        public void Clear() => _impl.Clear();

        void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index)
        {
            if (array == null) throw new ArgumentNullException(nameof(array));
            if (index < 0) throw new ArgumentOutOfRangeException(nameof(index));
            CopyToPairs(array, index);
        }

        public KeyValuePair<TKey, TValue>[] ToArray()
        {
            var array = new KeyValuePair<TKey, TValue>[Count];
            CopyToPairs(array, 0);
            return array;
        }

        private void CopyToPairs(KeyValuePair<TKey, TValue>[] array, int index)
        {
            foreach (KeyValuePair<TKey, TValue> pair in _impl) array[index++] = pair;
        }

        private void CopyToEntries(DictionaryEntry[] array, int index)
        {
            foreach (KeyValuePair<TKey, TValue> pair in _impl)
            {
                array[index++] = new DictionaryEntry(pair.Key, pair.Value);
            }
        }

        private void CopyToObjects(object[] array, int index)
        {
            foreach (KeyValuePair<TKey, TValue> pair in _impl) array[index++] = pair;
        }

        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() => _impl.GetEnumerator();

        private bool TryAddInternal(TKey key, TValue value, bool updateIfExists, bool acquireLock,
            out TValue resultingValue)
        {
            if (!acquireLock)
            {
                resultingValue = value;
                return false;
            }
            if (updateIfExists)
            {
                TValue newValue = _impl.AddOrUpdate(key, value, (k, old) => value);
                resultingValue = newValue;
                return true;
            }
            resultingValue = value;
            return _impl.TryAdd(key, value);
        }

        public TValue this[TKey key]
        {
            get => _impl[key];
            set => _impl[key] = value;
        }

        public int Count => _impl.Count;

        public TValue GetOrAdd(TKey key, Func<TKey, TValue> valueFactory)
            => _impl.GetOrAdd(key, valueFactory);

        public TValue GetOrAdd(TKey key, TValue value) => _impl.GetOrAdd(key, value);

        public TValue AddOrUpdate(TKey key, Func<TKey, TValue> addValueFactory,
            Func<TKey, TValue, TValue> updateValueFactory)
            => _impl.AddOrUpdate(key, addValueFactory, updateValueFactory);

        public TValue AddOrUpdate(TKey key, TValue addValue,
            Func<TKey, TValue, TValue> updateValueFactory)
            => _impl.AddOrUpdate(key, addValue, updateValueFactory);

        public bool IsEmpty => _impl.IsEmpty;

        void IDictionary<TKey, TValue>.Add(TKey key, TValue value)
        {
            if (!TryAdd(key, value)) throw new ArgumentException("An item with the same key has already been added.");
        }

        bool IDictionary<TKey, TValue>.Remove(TKey key) => TryRemove(key, out _);

        public ICollection<TKey> Keys => new ReadOnlyCollection<TKey>(GetKeys());

        public ICollection<TValue> Values => new ReadOnlyCollection<TValue>(GetValues());

        void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair)
            => ((IDictionary<TKey, TValue>)this).Add(keyValuePair.Key, keyValuePair.Value);

        bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair)
        {
            TValue value;
            return TryGetValue(keyValuePair.Key, out value)
                   && EqualityComparer<TValue>.Default.Equals(value, keyValuePair.Value);
        }

        bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly => false;

        bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair)
            => TryRemoveInternal(keyValuePair.Key, out _, true, keyValuePair.Value);

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        void IDictionary.Add(object key, object value)
        {
            if (key == null) throw new ArgumentNullException(nameof(key));
            if (value == null && default(TValue) != null) throw new ArgumentNullException(nameof(value));
            ((IDictionary<TKey, TValue>)this).Add((TKey)key, (TValue)value);
        }

        bool IDictionary.Contains(object key)
        {
            if (key == null) throw new ArgumentNullException(nameof(key));
            return key is TKey && ContainsKey((TKey)key);
        }

        IDictionaryEnumerator IDictionary.GetEnumerator() => new DictionaryEnumerator(this);

        bool IDictionary.IsFixedSize => false;

        bool IDictionary.IsReadOnly => false;

        ICollection IDictionary.Keys => new ReadOnlyCollection<TKey>(GetKeys());

        void IDictionary.Remove(object key)
        {
            if (key == null) throw new ArgumentNullException(nameof(key));
            if (key is TKey) TryRemove((TKey)key, out _);
        }

        ICollection IDictionary.Values => new ReadOnlyCollection<TValue>(GetValues());

        object IDictionary.this[object key]
        {
            get
            {
                if (key == null) throw new ArgumentNullException(nameof(key));
                TValue value;
                if (key is TKey && TryGetValue((TKey)key, out value)) return value;
                return null;
            }
            set
            {
                if (key == null) throw new ArgumentNullException(nameof(key));
                if (value == null && default(TValue) != null) throw new ArgumentNullException(nameof(value));
                this[(TKey)key] = (TValue)value;
            }
        }

        void ICollection.CopyTo(Array array, int index)
        {
            if (array == null) throw new ArgumentNullException(nameof(array));
            if (index < 0) throw new ArgumentOutOfRangeException(nameof(index));
            var pairs = array as KeyValuePair<TKey, TValue>[];
            if (pairs != null) { CopyToPairs(pairs, index); return; }
            var entries = array as DictionaryEntry[];
            if (entries != null) { CopyToEntries(entries, index); return; }
            var objects = array as object[];
            if (objects != null) { CopyToObjects(objects, index); return; }
            throw new ArgumentException("array is of an invalid type", nameof(array));
        }

        bool ICollection.IsSynchronized => false;

        object ICollection.SyncRoot => this;

        private void GrowTable(Node[] buckets) { /* 由运行时实现负责扩容 */ }

        private void GetBucketAndLockNo(int hashcode, out int bucketNo, out int lockNo, int bucketCount)
        {
            bucketNo = (hashcode & 0x7FFFFFFF) % bucketCount;
            lockNo = bucketNo % DefaultConcurrencyLevel;
        }

        private void AcquireAllLocks(ref int locksAcquired) { locksAcquired = 0; }

        private void AcquireLocks(int fromInclusive, int toExclusive, ref int locksAcquired)
        {
            locksAcquired = toExclusive - fromInclusive;
        }

        private void ReleaseLocks(int fromInclusive, int toExclusive) { }

        private ReadOnlyCollection<TKey> GetKeys()
        {
            var keys = new List<TKey>(_impl.Keys);
            return new ReadOnlyCollection<TKey>(keys);
        }

        private ReadOnlyCollection<TValue> GetValues()
        {
            var values = new List<TValue>(_impl.Values);
            return new ReadOnlyCollection<TValue>(values);
        }

        private void Assert(bool condition)
        {
            if (!condition) throw new InvalidOperationException();
        }

        private string GetResource(string key) => key;

        private void OnSerializing(StreamingContext context) { }

        private void OnDeserialized(StreamingContext context) { }
    }
}
