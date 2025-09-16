namespace BinaryTree.Test;

public class BinaryTreeTest
{
    [Fact]
    public void EmptyBinaryTreeHasDepth0()
    {
        var tree = BinaryTree<int>.Empty;
        
        var result = tree.Depth;
        
        Assert.Equal(0, result);
    }

    [Fact]
    public void EmptyBinaryTreeHasCount0()
    {
        var tree = BinaryTree<int>.Empty;
        
        var result = tree.Count;
        
        Assert.Equal(0, result);
    }

    [Fact]
    public void Add_ReturnsTreeWithOneElement()
    {
        var tree = BinaryTree<int>.Empty;
        
        var result = tree.Add(1);
        
        Assert.Equal(1, result.Count);
    }
    
    [Fact]
    public void Add_DoesNotAddDuplicateElementsTwice()
    {
        var tree = BinaryTree<int>.Empty;
        
        var result = tree.Add(1).Add(1);
        
        Assert.Equal(1, result.Count);
    }

    [Fact]
    public void Add_PlacesTheValueInTheCorrectPosition_Increasing()
    {
        var tree = BinaryTree<int>.Empty;
        
        var result = tree.Add(1).Add(2).Add(3);
        
        Assert.Equal(3, result.Depth);
        Assert.Equal(3, result.Count);
    }
    
    [Fact]
    public void Add_PlacesTheValueInTheCorrectPosition_Balanced()
    {
        var tree = BinaryTree<int>.Empty;
        
        var result = tree.Add(2).Add(1).Add(3);
        
        Assert.Equal(2, result.Depth);
        Assert.Equal(3, result.Count);
    }
    
    [Fact]
    public void Add_PlacesTheValueInTheCorrectPosition_Decreasing()
    {
        var tree = BinaryTree<int>.Empty;
        
        var result = tree.Add(3).Add(2).Add(1);
        
        Assert.Equal(3, result.Depth);
        Assert.Equal(3, result.Count);
    }
    
    [Fact]
    public void Contains_ReturnsFalse_WhenValueIsNotInTree()
    {
        var tree = BinaryTree<int>.Empty.Add(1).Add(2).Add(3);
        
        var result = tree.Contains(4);
        
        Assert.False(result);
    }
    
    [Fact]
    public void Contains_ReturnsTrue_WhenValueIsInTree()
    {
        var tree = BinaryTree<int>.Empty.Add(1).Add(2).Add(3);
        
        var result = tree.Contains(2);
        
        Assert.True(result);
    }
    
    [Fact]
    public void Depth_ReturnsDepthOf4WithExampleTree()
    {
        var tree = GetExampleTree();
        
        var result = tree.Depth;
        
        Assert.Equal(4, result);
    }

    [Fact]
    public void Count_ReturnsCountOf9WithExampleTree()
    {
        var tree = GetExampleTree();
        
        var result = tree.Count;
        
        Assert.Equal(9, result);
    }

    [Fact]
    public void IEnumerable_ReturnsAllElementsInOrder()
    {
        var exampleTree = GetExampleTree();
        List<string> results = [];

        foreach (var result in exampleTree)
        {
            results.Add(result);
        }
        
        Assert.Equal("Adele", results[0]);
        Assert.Equal("Fatima", results[1]);
        Assert.Equal("Hannah", results[2]);
        Assert.Equal("Liselore", results[3]);
        Assert.Equal("Miranda", results[4]);
        Assert.Equal("Naomi", results[5]);
        Assert.Equal("Olga", results[6]);
        Assert.Equal("Priscilla", results[7]);
        Assert.Equal("Tina", results[8]);
    }

    [Fact]
    public void Indexer_ReturnsCorrectValue_Smallest()
    {
        var tree = GetExampleTree();

        var result = tree[0];
        
        Assert.Equal("Adele", result);
    }

    [Fact]
    public void Indexer_ReturnsCorrectValue_Fifth()
    {
        var tree = GetExampleTree();

        var result = tree[5];
        
        Assert.Equal("Naomi", result);
    }

    [Fact]
    public void AddRange_ReturnsTreeWithItemsAddedOneAfterAnother()
    {
        var tree = BinaryTree<int>.Empty;
        var expectedTree = BinaryTree<int>.Empty.Add(1).Add(2).Add(3);
        
        var result = tree.AddRange([1,2,3]);
        
        Assert.Equal(expectedTree.Count, result.Count);
        Assert.Equal(expectedTree.Depth, result.Depth);
        for (var i = 0; i < expectedTree.Count; i++)
            Assert.Equal(expectedTree[i], result[i]);
    }

    [Fact]
    public void Remove_ReturnsATreeWithoutTheRemovedElement()
    {
        var tree = GetExampleTree();

        var results = tree.Remove("Miranda");
        
        Assert.Equal("Adele", results[0]);
        Assert.Equal("Fatima", results[1]);
        Assert.Equal("Hannah", results[2]);
        Assert.Equal("Liselore", results[3]);
        Assert.Equal("Naomi", results[4]);
        Assert.Equal("Olga", results[5]);
        Assert.Equal("Priscilla", results[6]);
        Assert.Equal("Tina", results[7]);
    }

    private static BinaryTree<string> GetExampleTree()
    {
        return BinaryTree<string>.Empty.Add("Miranda")
            .Add("Hannah").Add("Tina")
            .Add("Fatima").Add("Liselore").Add("Olga")
            .Add("Adele").Add("Naomi").Add("Priscilla");
    }
}