using System;
using System.Collections.Generic;

namespace MuniLink.DataStructures
{
    /// <summary>
    /// A min-heap implementation for priority-based ordering.
    /// Used to surface high-priority (low-number) service requests first.
    /// </summary>
    public class MinHeap<T>
    {
        private readonly List<T> _heap;
        private readonly IComparer<T> _comparer;

        /// <summary>
        /// Initializes a new min-heap using the default comparer.
        /// </summary>
        public MinHeap()
            : this(Comparer<T>.Default)
        {
        }

        /// <summary>
        /// Initializes a new min-heap using a custom comparer.
        /// </summary>
        public MinHeap(IComparer<T> comparer)
        {
            _comparer = comparer ?? throw new ArgumentNullException(nameof(comparer));
            _heap = new List<T>();
        }

        /// <summary>
        /// Inserts an item into the heap.
        /// </summary>
        public void Insert(T item)
        {
            _heap.Add(item);
            HeapifyUp(_heap.Count - 1);
        }

        /// <summary>
        /// Removes and returns the smallest item (highest priority).
        /// Throws InvalidOperationException if heap is empty.
        /// </summary>
        public T ExtractMin()
        {
            if (_heap.Count == 0)
                throw new InvalidOperationException("Heap is empty.");

            T min = _heap[0];
            T last = _heap[_heap.Count - 1];
            _heap.RemoveAt(_heap.Count - 1);

            if (_heap.Count > 0)
            {
                _heap[0] = last;
                HeapifyDown(0);
            }

            return min;
        }

        /// <summary>
        /// Returns the smallest item without removing it.
        /// </summary>
        public T Peek()
        {
            if (_heap.Count == 0)
                throw new InvalidOperationException("Heap is empty.");
            return _heap[0];
        }

        /// <summary>
        /// Returns true if the heap contains no elements.
        /// </summary>
        public bool IsEmpty() => _heap.Count == 0;

        /// <summary>
        /// Returns the number of elements in the heap.
        /// </summary>
        public int Count => _heap.Count;

        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parentIndex = (index - 1) / 2;
                if (_comparer.Compare(_heap[index], _heap[parentIndex]) >= 0)
                    break;

                Swap(index, parentIndex);
                index = parentIndex;
            }
        }

        private void HeapifyDown(int index)
        {
            int leftChild, rightChild, smallest;

            while (true)
            {
                leftChild = 2 * index + 1;
                rightChild = 2 * index + 2;
                smallest = index;

                if (leftChild < _heap.Count && _comparer.Compare(_heap[leftChild], _heap[smallest]) < 0)
                    smallest = leftChild;

                if (rightChild < _heap.Count && _comparer.Compare(_heap[rightChild], _heap[smallest]) < 0)
                    smallest = rightChild;

                if (smallest == index)
                    break;

                Swap(index, smallest);
                index = smallest;
            }
        }

        private void Swap(int i, int j)
        {
            T temp = _heap[i];
            _heap[i] = _heap[j];
            _heap[j] = temp;
        }

        /// <summary>
        /// Creates a shallow clone of the heap (useful for read-only operations).
        /// </summary>
        public MinHeap<T> Clone()
        {
            var newHeap = new MinHeap<T>(_comparer);
            foreach (var item in _heap)
            {
                newHeap._heap.Add(item);
            }
            return newHeap;
        }
    }
}