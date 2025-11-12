using System;
using System.Collections;
using System.Collections.Generic;

namespace MuniLink.DataStructures
{
    // ---------- Simple dynamic array (backbone) ----------
    public class SimpleArray<T> : IEnumerable<T>
    {
        private T[] _items;
        private int _count;

        public SimpleArray(int capacity = 4)
        {
            _items = new T[Math.Max(4, capacity)];
            _count = 0;
        }

        public int Count => _count;

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count) throw new IndexOutOfRangeException();
                return _items[index];
            }
            set
            {
                if (index < 0 || index >= _count) throw new IndexOutOfRangeException();
                _items[index] = value;
            }
        }

        public void Add(T item)
        {
            if (_count == _items.Length) Resize(_items.Length * 2);
            _items[_count++] = item;
        }

        public void Insert(int index, T item)
        {
            if (index < 0 || index > _count) throw new IndexOutOfRangeException();
            if (_count == _items.Length) Resize(_items.Length * 2);
            for (int i = _count; i > index; i--) _items[i] = _items[i - 1];
            _items[index] = item;
            _count++;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= _count) throw new IndexOutOfRangeException();
            for (int i = index; i < _count - 1; i++) _items[i] = _items[i + 1];
            _items[_count - 1] = default!;
            _count--;
            if (_count > 0 && _count == _items.Length / 4) Resize(_items.Length / 2);
        }

        public void Clear()
        {
            _items = new T[4];
            _count = 0;
        }

        public T[] ToArray()
        {
            var r = new T[_count];
            Array.Copy(_items, 0, r, 0, _count);
            return r;
        }

        private void Resize(int newSize)
        {
            var tmp = new T[newSize];
            Array.Copy(_items, tmp, _count);
            _items = tmp;
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < _count; i++) yield return _items[i];
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    // ---------- Stack ----------
    public class SimpleStack<T>
    {
        private SimpleArray<T> _arr = new SimpleArray<T>();

        public int Count => _arr.Count;
        public void Push(T item) => _arr.Add(item);
        public T Pop()
        {
            if (_arr.Count == 0) throw new InvalidOperationException("Stack empty");
            var v = _arr[_arr.Count - 1];
            _arr.RemoveAt(_arr.Count - 1);
            return v;
        }
        public T Peek()
        {
            if (_arr.Count == 0) throw new InvalidOperationException("Stack empty");
            return _arr[_arr.Count - 1];
        }
    }

    // ---------- Queue (circular buffer) ----------
    public class SimpleQueue<T> : IEnumerable<T>
    {
        private T[] _buffer;
        private int _head;
        private int _tail;
        private int _count;

        public SimpleQueue(int capacity = 4)
        {
            _buffer = new T[Math.Max(4, capacity)];
            _head = 0; _tail = 0; _count = 0;
        }

        public int Count => _count;

        public void Enqueue(T item)
        {
            if (_count == _buffer.Length) Resize(_buffer.Length * 2);
            _buffer[_tail] = item;
            _tail = (_tail + 1) % _buffer.Length;
            _count++;
        }

        public T Dequeue()
        {
            if (_count == 0) throw new InvalidOperationException("Queue empty");
            var v = _buffer[_head]!;
            _buffer[_head] = default!;
            _head = (_head + 1) % _buffer.Length;
            _count--;
            if (_count > 0 && _count == _buffer.Length / 4) Resize(_buffer.Length / 2);
            return v!;
        }

        public T Peek()
        {
            if (_count == 0) throw new InvalidOperationException("Queue empty");
            return _buffer[_head];
        }

        private void Resize(int newSize)
        {
            var tmp = new T[newSize];
            for (int i = 0; i < _count; i++) tmp[i] = _buffer[(_head + i) % _buffer.Length];
            _buffer = tmp;
            _head = 0;
            _tail = _count % _buffer.Length;
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < _count; i++) yield return _buffer[(_head + i) % _buffer.Length];
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    // ---------- Priority queue (binary min-heap by priority) ----------
    public class SimplePriorityQueue<TItem, TPriority> : IEnumerable<TItem>
        where TPriority : IComparable<TPriority>
    {
        private struct Node { public TItem Item; public TPriority Priority; }
        private Node[] _heap;
        private int _count;

        public SimplePriorityQueue(int capacity = 8)
        {
            _heap = new Node[Math.Max(8, capacity)];
            _count = 0;
        }

        public int Count => _count;

        public void Enqueue(TItem item, TPriority priority)
        {
            if (_count == _heap.Length) Resize(_heap.Length * 2);
            _heap[_count++] = new Node { Item = item, Priority = priority };
            SiftUp(_count - 1);
        }

        public TItem Dequeue()
        {
            if (_count == 0) throw new InvalidOperationException("PriorityQueue empty");
            var res = _heap[0].Item;
            _count--;
            _heap[0] = _heap[_count];
            _heap[_count] = default!;
            SiftDown(0);
            if (_count > 0 && _count == _heap.Length / 4) Resize(_heap.Length / 2);
            return res!;
        }

        public TItem Peek()
        {
            if (_count == 0) throw new InvalidOperationException("PriorityQueue empty");
            return _heap[0].Item;
        }

        private void SiftUp(int i)
        {
            while (i > 0)
            {
                int p = (i - 1) / 2;
                if (_heap[i].Priority.CompareTo(_heap[p].Priority) >= 0) break;
                var tmp = _heap[i]; _heap[i] = _heap[p]; _heap[p] = tmp;
                i = p;
            }
        }

        private void SiftDown(int i)
        {
            while (true)
            {
                int l = 2 * i + 1;
                int r = 2 * i + 2;
                int smallest = i;
                if (l < _count && _heap[l].Priority.CompareTo(_heap[smallest].Priority) < 0) smallest = l;
                if (r < _count && _heap[r].Priority.CompareTo(_heap[smallest].Priority) < 0) smallest = r;
                if (smallest == i) break;
                var tmp = _heap[i]; _heap[i] = _heap[smallest]; _heap[smallest] = tmp;
                i = smallest;
            }
        }

        private void Resize(int newSize)
        {
            var tmp = new Node[newSize];
            Array.Copy(_heap, tmp, _count);
            _heap = tmp;
        }

        public IEnumerator<TItem> GetEnumerator()
        {
            // not destructive: yield in heap order (which is not sorted)
            for (int i = 0; i < _count; i++) yield return _heap[i].Item;
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    // ---------- Simple hash map (open addressing, linear probing) ----------
    public class SimpleHashMap<TKey, TValue>
    {
        private struct Entry
        {
            public int Hash;
            public TKey Key;
            public TValue Value;
            public bool Used;
        }

        private Entry[] _entries;
        private int _count;

        public SimpleHashMap(int capacity = 16)
        {
            _entries = new Entry[capacity];
            _count = 0;
        }

        public int Count => _count;

        private int IndexForHash(int hash, int len) => (hash & 0x7fffffff) % len;

        public bool TryGetValue(TKey key, out TValue value)
        {
            if (_count == 0) { value = default!; return false; }
            int hash = key?.GetHashCode() ?? 0;
            int pos = IndexForHash(hash, _entries.Length);
            int start = pos;
            while (true)
            {
                var e = _entries[pos];
                if (!e.Used) { value = default!; return false; }
                if (e.Hash == hash && EqualityComparer<TKey>.Default.Equals(e.Key, key))
                {
                    value = e.Value; return true;
                }
                pos = (pos + 1) % _entries.Length;
                if (pos == start) { value = default!; return false; }
            }
        }

        public TValue? GetOrDefault(TKey key)
        {
            if (TryGetValue(key, out var v)) return v;
            return default;
        }

        public void AddOrUpdate(TKey key, TValue value)
        {
            if (_count * 2 >= _entries.Length) Resize(_entries.Length * 2);
            int hash = key?.GetHashCode() ?? 0;
            int pos = IndexForHash(hash, _entries.Length);
            while (true)
            {
                var e = _entries[pos];
                if (!e.Used)
                {
                    _entries[pos] = new Entry { Hash = hash, Key = key, Value = value, Used = true };
                    _count++;
                    return;
                }
                if (e.Hash == hash && EqualityComparer<TKey>.Default.Equals(e.Key, key))
                {
                    _entries[pos].Value = value;
                    return;
                }
                pos = (pos + 1) % _entries.Length;
            }
        }

        public bool Remove(TKey key)
        {
            if (_count == 0) return false;
            int hash = key?.GetHashCode() ?? 0;
            int pos = IndexForHash(hash, _entries.Length);
            int start = pos;
            while (true)
            {
                var e = _entries[pos];
                if (!e.Used) return false;
                if (e.Hash == hash && EqualityComparer<TKey>.Default.Equals(e.Key, key))
                {
                    // remove, then rehash cluster
                    _entries[pos].Used = false;
                    _entries[pos].Key = default!;
                    _entries[pos].Value = default!;
                    _count--;
                    RehashFrom((pos + 1) % _entries.Length);
                    return true;
                }
                pos = (pos + 1) % _entries.Length;
                if (pos == start) return false;
            }
        }

        private void RehashFrom(int pos)
        {
            int len = _entries.Length;
            int i = pos;
            while (true)
            {
                var e = _entries[i];
                if (!e.Used) break;
                // remove and reinsert
                _entries[i].Used = false;
                var k = e.Key; var v = e.Value;
                _count--;
                AddOrUpdate(k, v);
                i = (i + 1) % len;
            }
        }

        private void Resize(int newSize)
        {
            var old = _entries;
            _entries = new Entry[newSize];
            int oldCount = _count;
            _count = 0;
            foreach (var e in old)
            {
                if (e.Used) AddOrUpdate(e.Key, e.Value);
            }
            _count = oldCount;
        }

        public IEnumerable<TKey> Keys()
        {
            foreach (var e in _entries) if (e.Used) yield return e.Key;
        }

        public IEnumerable<TValue> Values()
        {
            foreach (var e in _entries) if (e.Used) yield return e.Value;
        }
    }

    // ---------- Simple set (backed by SimpleHashMap) ----------
    public class SimpleSet<T>
    {
        private readonly SimpleHashMap<T, byte> _map = new SimpleHashMap<T, byte>();

        public int Count => _map.Count;
        public void Add(T item) => _map.AddOrUpdate(item, 1);
        public bool Contains(T item)
        {
            return _map.TryGetValue(item, out var _);
        }

        public IEnumerable<T> Items() => _map.Keys();
    }

    // ---------- Simple sorted dictionary keyed by IComparable using sorted array ----------
    public class SimpleSortedDictionary<TKey, TValue> where TKey : IComparable<TKey>
    {
        private struct Entry { public TKey Key; public TValue Value; }
        private Entry[] _items;
        private int _count;

        public SimpleSortedDictionary(int capacity = 8)
        {
            _items = new Entry[Math.Max(8, capacity)];
            _count = 0;
        }

        public int Count => _count;

        public void AddOrUpdate(TKey key, TValue value)
        {
            int idx = BinarySearch(key);
            if (idx >= 0) { _items[idx].Value = value; return; }
            idx = ~idx; // insertion point
            if (_count == _items.Length) Resize(_items.Length * 2);
            for (int i = _count; i > idx; i--) _items[i] = _items[i - 1];
            _items[idx] = new Entry { Key = key, Value = value };
            _count++;
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            int idx = BinarySearch(key);
            if (idx >= 0) { value = _items[idx].Value; return true; }
            value = default!;
            return false;
        }

        public bool Remove(TKey key)
        {
            int idx = BinarySearch(key);
            if (idx < 0) return false;
            for (int i = idx; i < _count - 1; i++) _items[i] = _items[i + 1];
            _count--;
            _items[_count] = default!;
            return true;
        }

        private int BinarySearch(TKey key)
        {
            int lo = 0, hi = _count - 1;
            while (lo <= hi)
            {
                int mid = (lo + hi) >> 1;
                var cmp = _items[mid].Key.CompareTo(key);
                if (cmp == 0) return mid;
                if (cmp < 0) lo = mid + 1;
                else hi = mid - 1;
            }
            return ~lo; // not found, return bitwise complement insertion index
        }

        private void Resize(int newSize)
        {
            var tmp = new Entry[newSize];
            Array.Copy(_items, tmp, _count);
            _items = tmp;
        }

        public IEnumerable<TKey> Keys()
        {
            for (int i = 0; i < _count; i++) yield return _items[i].Key;
        }

        public IEnumerable<TValue> Values()
        {
            for (int i = 0; i < _count; i++) yield return _items[i].Value;
        }
    }
}
