namespace Katas.Tests;

public class LinqKatasTests
{
    [Fact]
    public void TotalSalaryByCity_ShouldGroupAndSum()
    {
        var people = LinqKatas.GetSampleData();
        var result = LinqKatas.TotalSalaryByCity(people);

        Assert.Equal(4, result.Count);
        Assert.Equal(8500m + 4500m + 9500m + 11000m, result["São Paulo"]);
        Assert.Equal(12000m + 3200m, result["Rio de Janeiro"]);
    }

    [Fact]
    public void TotalSalaryByCity_ShouldIncludeOnlyAdults()
    {
        var people = new[]
        {
            new LinqKatas.Person("Teen", 16, "SP", 1000m),
            new LinqKatas.Person("Adult", 25, "SP", 5000m),
        };

        var result = LinqKatas.TotalSalaryByCity(people);

        Assert.Equal(5000m, result["SP"]);
    }

    [Fact]
    public void Top3HighestPaid_ShouldReturnTop3OrderedDescending()
    {
        var people = LinqKatas.GetSampleData();
        var result = LinqKatas.Top3HighestPaid(people);

        Assert.Equal(3, result.Length);
        Assert.Equal("João", result[0].Name);
        Assert.Equal("Gabriela", result[1].Name);
        Assert.Equal("Diego", result[2].Name);
        Assert.True(result[0].Salary >= result[1].Salary);
        Assert.True(result[1].Salary >= result[2].Salary);
    }

    [Fact]
    public void Top3HighestPaid_WithFewerThan3People_ShouldReturnAll()
    {
        var people = new[]
        {
            new LinqKatas.Person("A", 30, "X", 1000m),
            new LinqKatas.Person("B", 25, "Y", 2000m),
        };

        var result = LinqKatas.Top3HighestPaid(people);

        Assert.Equal(2, result.Length);
    }

    [Fact]
    public void StatsByAgeGroup_ShouldComputeCorrectAverages()
    {
        var people = LinqKatas.GetSampleData();
        var result = LinqKatas.StatsByAgeGroup(people);

        Assert.True(result.ContainsKey("Under30"));
        Assert.True(result.ContainsKey("Between30And40"));
        Assert.True(result.ContainsKey("Over40"));

        var under30 = result["Under30"];
        Assert.True(under30.AvgAge < 30);
        Assert.True(under30.AvgSalary > 0);

        var between = result["Between30And40"];
        Assert.True(between.AvgAge >= 30 && between.AvgAge <= 40);

        var over40 = result["Over40"];
        Assert.True(over40.AvgAge > 40);
    }
}
