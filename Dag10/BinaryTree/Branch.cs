namespace BinaryTree;

internal class Branch<T>(T value, BinaryTree<T> left, BinaryTree<T> right) : BinaryTree<T> where T : IComparable
{
    private readonly T _value = value;
    private BinaryTree<T> _left = left;
    private BinaryTree<T> _right = right;
    
    public override int Depth => 1 + Math.Max(_left.Depth, _right.Depth);

    public override int Count => 1 + _left.Count + _right.Count;
    public override bool Contains(T value)
    {
        return value.CompareTo(_value) switch
        {
            < 0 => _left.Contains(value),
            0 => true,
            > 0 => _right.Contains(value),
        };
    }

    public override BinaryTree<T> Add(T value)
    {
        switch (value.CompareTo(_value))
        {
            case < 0:
                _left = _left.Add(value);
                return this;
            case 0:
                return this;
            case > 0:
                _right = _right.Add(value);
                return this;
        }
    }

    public override IEnumerator<T> GetEnumerator()
    {
        foreach (var value in _left)
        {
            yield return value;
        }
        yield return _value;
        foreach (var value in _right)
        {
            yield return value;
        }
    }

    public override BinaryTree<T> Remove(T value)
    {
        switch (value.CompareTo(_value))
        {
            case < 0:
                _left = _left.Remove(value);
                return this;
            case > 0:
                _right = _right.Remove(value);
                return this;
            case 0:
                return _right.Count > 0 ? _left.AddRange(_right) : _left;
        }
    }

    public override T this[int index] => (index - _left.Count) switch
    {
        < 0 => _left[index],
        0 => _value,
        > 0 => _right[index - _left.Count - 1]
    };
}