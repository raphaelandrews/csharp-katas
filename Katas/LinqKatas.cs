namespace Katas;

public static class LinqKatas
{
    public record Person(string Name, int Age, string City, decimal Salary);

    public static Person[] GetSampleData() =>
    [
        new("Ana", 28, "São Paulo", 8500m),
        new("Bruno", 35, "Rio de Janeiro", 12000m),
        new("Carla", 22, "São Paulo", 4500m),
        new("Diego", 41, "Belo Horizonte", 15000m),
        new("Elena", 30, "São Paulo", 9500m),
        new("Fábio", 19, "Rio de Janeiro", 3200m),
        new("Gabriela", 45, "Belo Horizonte", 18000m),
        new("Hugo", 27, "Curitiba", 7200m),
        new("Isabela", 33, "São Paulo", 11000m),
        new("João", 50, "Curitiba", 20000m),
    ];

    // KATA 1: Filtrar adultos (>= 18), agrupar por cidade, retornar soma dos salários por cidade
    public static Dictionary<string, decimal> TotalSalaryByCity(Person[] people)
    {
        return people
            .Where(p => p.Age >= 18)
            .GroupBy(p => p.City)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(p => p.Salary)
            );
    }

    // KATA 2: Top 3 pessoas com maior salário, ordenadas do maior pro menor
    public static Person[] Top3HighestPaid(Person[] people)
    {
        return people
            .OrderByDescending(p => p.Salary)
            .Take(3)
            .ToArray();
    }

    // KATA 3: Média de idade e salário médio por faixa etária (abaixo de 30, 30-40, acima de 40)
    public static Dictionary<string, (double AvgAge, decimal AvgSalary)> StatsByAgeGroup(Person[] people)
    {
        return people
            .GroupBy(p =>
                p.Age < 30 ? "Under30" :
                p.Age <= 40 ? "Between30And40" :
                "Over40"
            )
            .ToDictionary(
                g => g.Key,
                g => (
                    AvgAge: g.Average(p => (double)p.Age),
                    AvgSalary: g.Average(p => p.Salary)
                )
            );
    }
}
