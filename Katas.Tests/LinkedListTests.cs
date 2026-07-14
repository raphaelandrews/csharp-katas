namespace Katas.Tests;

public class LinkedListTests
{
    [Fact]
    public void AddLast_ShouldAppendElements()
    {
        var list = new LinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);
        list.AddLast(3);

        Assert.Equal(3, list.Count);
        Assert.Equal(new[] { 1, 2, 3 }, list.ToArray());
    }

    [Fact]
    public void AddFirst_ShouldPrependElements()
    {
        var list = new LinkedList<int>();
        list.AddFirst(3);
        list.AddFirst(2);
        list.AddFirst(1);

        Assert.Equal(new[] { 1, 2, 3 }, list.ToArray());
    }

    [Fact]
    public void RemoveFirst_ShouldRemoveAndReturnHead()
    {
        var list2 = new LinkedList<int>();
        list2.AddLast(1);
        list2.AddLast(2);
        list2.AddLast(3);

        Assert.Equal(1, list2.RemoveFirst());
        Assert.Equal(2, list2.Count);
        Assert.Equal(new[] { 2, 3 }, list2.ToArray());
    }

    [Fact]
    public void RemoveLast_ShouldRemoveAndReturnTail()
    {
        var list = new LinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);
        list.AddLast(3);

        Assert.Equal(3, list.RemoveLast());
        Assert.Equal(2, list.Count);
        Assert.Equal(new[] { 1, 2 }, list.ToArray());
    }

    [Fact]
    public void RemoveFirst_EmptyList_ShouldThrow()
    {
        var list = new LinkedList<string>();
        Assert.Throws<InvalidOperationException>(() => list.RemoveFirst());
    }

    [Fact]
    public void RemoveLast_EmptyList_ShouldThrow()
    {
        var list = new LinkedList<string>();
        Assert.Throws<InvalidOperationException>(() => list.RemoveLast());
    }

    [Fact]
    public void Contains_ShouldFindExistingElement()
    {
        var list = new LinkedList<string>();
        list.AddLast("hello");
        list.AddLast("world");

        Assert.True(list.Contains("world"));
        Assert.False(list.Contains("missing"));
    }

    [Fact]
    public void IndexOf_ShouldReturnCorrectIndex()
    {
        var list = new LinkedList<char>();
        list.AddLast('a');
        list.AddLast('b');
        list.AddLast('c');

        Assert.Equal(0, list.IndexOf('a'));
        Assert.Equal(2, list.IndexOf('c'));
        Assert.Equal(-1, list.IndexOf('x'));
    }

    [Fact]
    public void Indexer_ShouldAccessByIndex()
    {
        var list = new LinkedList<int>();
        list.AddLast(10);
        list.AddLast(20);
        list.AddLast(30);

        Assert.Equal(10, list[0]);
        Assert.Equal(20, list[1]);
        Assert.Equal(30, list[2]);
    }

    [Fact]
    public void Indexer_OutOfRange_ShouldThrow()
    {
        var list = new LinkedList<int>();
        list.AddLast(1);

        Assert.Throws<ArgumentOutOfRangeException>(() => list[1]);
    }

    [Fact]
    public void Clear_ShouldResetCountAndHead()
    {
        var list = new LinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);

        list.Clear();

        Assert.Equal(0, list.Count);
        Assert.Empty(list.ToArray());
    }

    [Fact]
    public void RemoveLast_SingleElement_ShouldEmptyList()
    {
        var list = new LinkedList<int>();
        list.AddLast(42);

        Assert.Equal(42, list.RemoveLast());
        Assert.Equal(0, list.Count);
    }

    [Fact]
    public void GenericSupport_ShouldWorkWithReferenceType()
    {
        var list = new LinkedList<Person>();
        var p1 = new Person("Ana", 30);
        var p2 = new Person("Bruno", 25);

        list.AddLast(p1);
        list.AddLast(p2);

        Assert.Equal(2, list.Count);
        Assert.True(list.Contains(p1));
    }

    private record Person(string Name, int Age);
}
