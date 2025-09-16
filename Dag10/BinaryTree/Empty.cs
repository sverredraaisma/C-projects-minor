namespace BinaryTree;

internal class Empty<T> : BinaryTree<T> where T : IComparable
{
    public override int Depth => 0;
    public override int Count => 0;
    public override bool Contains(T value) => false;

    public override BinaryTree<T> Add(T value)
    {
        return new Branch<T>(value, Empty, Empty);
    }
    
    public override IEnumerator<T> GetEnumerator()
    {
        yield break;
    }

    public override BinaryTree<T> Remove(T value)
    {
        return this;
    }

    public override T this[int index] => throw new IndexOutOfRangeException();
}