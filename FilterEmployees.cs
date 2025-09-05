using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public static class Solution
{
    public static string FilterEmployees(
        IEnumerable<(
            string Name,
            int Age,
            string Department,
            decimal Salary,
            DateTime HireDate
        )> employees
    )
    {
        if (employees == null)
        {
            return JsonSerializer.Serialize(
                new
                {
                    Names = new List<string>(),
                    TotalSalary = 0m,
                    AverageSalary = 0m,
                    MinSalary = 0m,
                    MaxSalary = 0m,
                    Count = 0,
                }
            );
        }

        var hireCutoff = new DateTime(2017, 1, 1);

        var filtered = employees
            .Where(e =>
                e.Age >= 25
                && e.Age <= 40
                && (
                    string.Equals(e.Department, "IT", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(e.Department, "Finance", StringComparison.OrdinalIgnoreCase)
                )
                && e.Salary >= 5000m
                && e.Salary <= 9000m
                && e.HireDate >= hireCutoff
            )
            .ToList();

        var orderedNames = filtered
            .Select(e => e.Name ?? string.Empty)
            .OrderByDescending(n => n.Length)
            .ThenBy(n => n, StringComparer.Ordinal)
            .ToList();

        int count = filtered.Count;
        decimal total = filtered.Sum(e => e.Salary);
        decimal min = count > 0 ? filtered.Min(e => e.Salary) : 0m;
        decimal max = count > 0 ? filtered.Max(e => e.Salary) : 0m;

        decimal average = 0m;
        if (count > 0)
        {
            average = Math.Round(total / count, 2, MidpointRounding.AwayFromZero);
        }

        var result = new
        {
            Names = orderedNames,
            TotalSalary = total,
            AverageSalary = average,
            MinSalary = min,
            MaxSalary = max,
            Count = count,
        };

        return JsonSerializer.Serialize(result);
    }
}
