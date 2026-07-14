namespace Katas.Tests;

public class QuicksortTests
{
    [Fact]
    public void Sort_RandomArray_ShouldBeSorted()
    {
        var arr = new[] { 5, 2, 9, 1, 7, 6, 3, 8, 4 };
        Sorter.Quicksort(arr);

        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, arr);
    }

    [Fact]
    public void Sort_AlreadySorted_ShouldRemainSorted()
    {
        var arr = new[] { 1, 2, 3, 4, 5 };
        Sorter.Quicksort(arr);

        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, arr);
    }

    [Fact]
    public void Sort_ReverseSorted_ShouldBeSorted()
    {
        var arr = new[] { 9, 8, 7, 6, 5, 4, 3, 2, 1 };
        Sorter.Quicksort(arr);

        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, arr);
    }

    [Fact]
    public void Sort_SingleElement_ShouldDoNothing()
    {
        var arr = new[] { 42 };
        Sorter.Quicksort(arr);

        Assert.Equal(new[] { 42 }, arr);
    }

    [Fact]
    public void Sort_EmptyArray_ShouldDoNothing()
    {
        var arr = Array.Empty<int>();
        Sorter.Quicksort(arr);

        Assert.Empty(arr);
    }

    [Fact]
    public void Sort_WithDuplicates_ShouldSortStably()
    {
        var arr = new[] { 3, 1, 3, 2, 1 };
        Sorter.Quicksort(arr);

        Assert.Equal(new[] { 1, 1, 2, 3, 3 }, arr);
    }

    [Fact]
    public void Sort_Strings_ShouldSortAlphabetically()
    {
        var arr = new[] { "zebra", "apple", "monkey", "dog" };
        Sorter.Quicksort(arr);

        Assert.Equal(new[] { "apple", "dog", "monkey", "zebra" }, arr);
    }

    [Fact]
    public void Sort_Decimals_ShouldBeSorted()
    {
        var arr = new[] { 3.5m, 1.2m, 4.8m, 2.1m, 0.9m };
        Sorter.Quicksort(arr);

        Assert.Equal(new[] { 0.9m, 1.2m, 2.1m, 3.5m, 4.8m }, arr);
    }
}
