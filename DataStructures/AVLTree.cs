using System;
using System.Collections.Generic;

namespace MuniLink.DataStructures
{
    /// <summary>
    /// A self-balancing AVL Tree for O(log n) insertion, deletion, and search.
    /// Used to store ServiceRequest by RequestId.
    /// </summary>
    public class AVLTree<TKey, TValue>
        where TKey : IComparable<TKey>
    {
        private AVLTreeNode<TKey, TValue>? _root = null; // ← nullable, initialized

        public void Insert(TKey key, TValue value)
        {
            _root = InsertRecursive(_root, key, value);
        }

        private AVLTreeNode<TKey, TValue> InsertRecursive(AVLTreeNode<TKey, TValue>? node, TKey key, TValue value)
        {
            if (node == null)
                return new AVLTreeNode<TKey, TValue>(key, value);

            int compare = key.CompareTo(node.Key);
            if (compare < 0)
                node.Left = InsertRecursive(node.Left, key, value);
            else if (compare > 0)
                node.Right = InsertRecursive(node.Right, key, value);
            else
                return node;

            node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
            int balance = GetBalance(node);

            // Left Left
            if (balance > 1 && key.CompareTo(node.Left!.Key) < 0)
                return RotateRight(node);

            // Right Right
            if (balance < -1 && key.CompareTo(node.Right!.Key) > 0)
                return RotateLeft(node);

            // Left Right
            if (balance > 1 && key.CompareTo(node.Left!.Key) > 0)
            {
                node.Left = RotateLeft(node.Left);
                return RotateRight(node);
            }


            // Right Left
            if (balance < -1 && key.CompareTo(node.Right!.Key) < 0)
            {
                node.Right = RotateRight(node.Right);
                return RotateLeft(node);
            }

            return node;
        }

        public TValue Search(TKey key)
        {
            return SearchRecursive(_root, key);
        }

        private TValue SearchRecursive(AVLTreeNode<TKey, TValue>? node, TKey key)
        {
            if (node == null)
                throw new KeyNotFoundException($"Key '{key}' not found.");

            int compare = key.CompareTo(node.Key);
            if (compare == 0)
                return node.Value;
            if (compare < 0)
                return SearchRecursive(node.Left, key);
            else
                return SearchRecursive(node.Right, key);
        }

        // ✅ Fixed: TValue? in out parameter
        public bool TryGetValue(TKey key, out TValue? value)
        {
            var found = _root != null;
            try
            {
                value = Search(key);
                return true;
            }
            catch (KeyNotFoundException)
            {
                value = default; // null for reference types
                return false;
            }
        }

        public List<TValue> ToList()
        {
            var list = new List<TValue>();
            InOrderTraversal(_root, list);
            return list;
        }

        private void InOrderTraversal(AVLTreeNode<TKey, TValue>? node, List<TValue> list)
        {
            if (node != null)
            {
                InOrderTraversal(node.Left, list);
                list.Add(node.Value);
                InOrderTraversal(node.Right, list);
            }
        }

        private int GetHeight(AVLTreeNode<TKey, TValue>? node)
        {
            return node?.Height ?? 0;
        }

        private int GetBalance(AVLTreeNode<TKey, TValue>? node)
        {
            return node == null ? 0 : GetHeight(node.Left) - GetHeight(node.Right);
        }

        private AVLTreeNode<TKey, TValue> RotateRight(AVLTreeNode<TKey, TValue> y)
        {
            var x = y.Left!;
            var T2 = x.Right;

            x.Right = y;
            y.Left = T2;

            y.Height = Math.Max(GetHeight(y.Left), GetHeight(y.Right)) + 1;
            x.Height = Math.Max(GetHeight(x.Left), GetHeight(x.Right)) + 1;

            return x;
        }

        private AVLTreeNode<TKey, TValue> RotateLeft(AVLTreeNode<TKey, TValue> x)
        {
            var y = x.Right!;
            var T2 = y.Left;

            y.Left = x;
            x.Right = T2;

            x.Height = Math.Max(GetHeight(x.Left), GetHeight(x.Right)) + 1;
            y.Height = Math.Max(GetHeight(y.Left), GetHeight(y.Right)) + 1;

            return y;
        }
    }
}