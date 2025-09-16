using System.Collections;

namespace BinaryTree;

public abstract class BinaryTree<T> : IEnumerable<T> where T : IComparable
{
    public static readonly BinaryTree<T> Empty = new Empty<T>();
    
    public abstract int Depth { get; }
    public abstract int Count { get; }
    public abstract bool Contains(T value);
    public abstract BinaryTree<T> Add(T value);
    public abstract IEnumerator<T> GetEnumerator();
    
    public abstract T this[int index] { get; }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public BinaryTree<T> AddRange(IEnumerable<T> values)
    {
        var result = this;
        
        foreach (var value in values)
        {
            result = result.Add(value);
        }
        
        return result;
    }

    public abstract BinaryTree<T> Remove(T value);
}