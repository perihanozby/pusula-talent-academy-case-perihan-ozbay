using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Xml.Linq;

public static class Solution
{
    public static string FilterPeopleFromXml(string xmlData)
    {
        if (string.IsNullOrWhiteSpace(xmlData))
            return JsonSerializer.Serialize(
                new
                {
                    Names = new List<string>(),
                    TotalSalary = 0,
                    AverageSalary = 0,
                    MaxSalary = 0,
                    Count = 0,
                }
            );

        try
        {
            var doc = XDocument.Parse(xmlData);

            var cutoff = new DateTime(2019, 1, 1);

            var filtered = new List<(string Name, int Salary)>();

            foreach (var p in doc.Descendants("Person"))
            {
                string name = (p.Element("Name")?.Value ?? "").Trim();
                string dept = (p.Element("Department")?.Value ?? "").Trim();

                if (!int.TryParse((p.Element("Age")?.Value ?? "").Trim(), out int age))
                    continue;

                if (!int.TryParse((p.Element("Salary")?.Value ?? "").Trim(), out int salary))
                    continue;

                var hireStr = (p.Element("HireDate")?.Value ?? "").Trim();
                if (!DateTime.TryParse(hireStr, out DateTime hireDate))
                    continue;

                if (
                    age > 30
                    && string.Equals(dept, "IT", StringComparison.OrdinalIgnoreCase)
                    && salary > 5000
                    && hireDate < cutoff
                )
                {
                    filtered.Add((name, salary));
                }
            }

            var names = filtered
                .Select(t => t.Name)
                .Where(n => !string.IsNullOrEmpty(n))
                .OrderBy(n => n, StringComparer.Ordinal)
                .ToList();

            int count = filtered.Count;
            int total = filtered.Sum(t => t.Salary);
            int max = count > 0 ? filtered.Max(t => t.Salary) : 0;
            int average = count > 0 ? total / count : 0;

            var result = new
            {
                Names = names,
                TotalSalary = total,
                AverageSalary = average,
                MaxSalary = max,
                Count = count,
            };

            return JsonSerializer.Serialize(result);
        }
        catch
        {
            return JsonSerializer.Serialize(
                new
                {
                    Names = new List<string>(),
                    TotalSalary = 0,
                    AverageSalary = 0,
                    MaxSalary = 0,
                    Count = 0,
                }
            );
        }
    }
}
