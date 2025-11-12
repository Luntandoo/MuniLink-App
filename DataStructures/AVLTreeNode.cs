namespace MuniLink.DataStructures
{
    internal class AVLTreeNode<TKey, TValue>
        where TKey : IComparable<TKey>
    {
        public TKey Key;
        public TValue Value;
        public AVLTreeNode<TKey, TValue>? Left;
        public AVLTreeNode<TKey, TValue>? Right;
        public int Height;

        public AVLTreeNode(TKey key, TValue value)
        {
            Key = key;
            Value = value;
            Height = 1;
        }
    }
}