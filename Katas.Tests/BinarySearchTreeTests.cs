namespace Katas.Tests;

public class BinarySearchTreeTests
{
    [Fact]
    public void Insert_And_Contains_ShouldWork()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(5);
        bst.Insert(3);
        bst.Insert(7);
        bst.Insert(1);
        bst.Insert(9);

        Assert.Equal(5, bst.Count);
        Assert.True(bst.Contains(5));
        Assert.True(bst.Contains(1));
        Assert.True(bst.Contains(9));
        Assert.False(bst.Contains(99));
    }

    [Fact]
    public void FindMin_ShouldReturnSmallestValue()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(5);
        bst.Insert(3);
        bst.Insert(7);
        bst.Insert(1);
        bst.Insert(9);

        Assert.Equal(1, bst.FindMin());
    }

    [Fact]
    public void FindMax_ShouldReturnLargestValue()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(5);
        bst.Insert(3);
        bst.Insert(7);
        bst.Insert(1);
        bst.Insert(9);

        Assert.Equal(9, bst.FindMax());
    }

    [Fact]
    public void FindMin_EmptyTree_ShouldThrow()
    {
        var bst = new BinarySearchTree<int>();
        Assert.Throws<InvalidOperationException>(() => bst.FindMin());
    }

    [Fact]
    public void InOrderTraversal_ShouldReturnSortedSequence()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(5);
        bst.Insert(3);
        bst.Insert(7);
        bst.Insert(1);
        bst.Insert(4);
        bst.Insert(6);
        bst.Insert(9);

        var sorted = bst.InOrderTraversal();
        Assert.Equal(new[] { 1, 3, 4, 5, 6, 7, 9 }, sorted);
    }

    [Fact]
    public void PreOrderTraversal_ShouldVisitRootFirst()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(5);
        bst.Insert(3);
        bst.Insert(7);
        bst.Insert(1);
        bst.Insert(9);

        var result = bst.PreOrderTraversal();
        Assert.Equal(new[] { 5, 3, 1, 7, 9 }, result);
    }

    [Fact]
    public void PostOrderTraversal_ShouldVisitLeavesFirst()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(5);
        bst.Insert(3);
        bst.Insert(7);
        bst.Insert(1);
        bst.Insert(9);

        var result = bst.PostOrderTraversal();
        Assert.Equal(new[] { 1, 3, 9, 7, 5 }, result);
    }

    [Fact]
    public void Delete_LeafNode_ShouldRemoveWithoutRestructuring()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(5);
        bst.Insert(3);
        bst.Insert(7);

        bst.Delete(3);

        Assert.False(bst.Contains(3));
        Assert.Equal(2, bst.Count);
        Assert.Equal(new[] { 5, 7 }, bst.InOrderTraversal());
    }

    [Fact]
    public void Delete_NodeWithOneChild_ShouldReplaceWithChild()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(5);
        bst.Insert(3);
        bst.Insert(7);
        bst.Insert(1);

        bst.Delete(3);

        Assert.False(bst.Contains(3));
        Assert.Equal(3, bst.Count);
        Assert.Equal(new[] { 1, 5, 7 }, bst.InOrderTraversal());
    }

    [Fact]
    public void Delete_NodeWithTwoChildren_ShouldUseInOrderSuccessor()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(5);
        bst.Insert(3);
        bst.Insert(7);
        bst.Insert(4);
        bst.Insert(6);
        bst.Insert(8);

        bst.Delete(5);

        Assert.False(bst.Contains(5));
        Assert.Equal(5, bst.Count);
        Assert.Equal(new[] { 3, 4, 6, 7, 8 }, bst.InOrderTraversal());
    }

    [Fact]
    public void Delete_Root_SingleElement_ShouldEmptyTree()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(42);

        bst.Delete(42);

        Assert.Equal(0, bst.Count);
        Assert.Empty(bst.InOrderTraversal());
    }

    [Fact]
    public void GenericSupport_ShouldWorkWithStrings()
    {
        var bst = new BinarySearchTree<string>();
        bst.Insert("banana");
        bst.Insert("apple");
        bst.Insert("cherry");

        Assert.Equal(3, bst.Count);
        Assert.Equal(new[] { "apple", "banana", "cherry" }, bst.InOrderTraversal());
    }
}
