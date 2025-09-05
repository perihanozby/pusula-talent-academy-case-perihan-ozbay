using System.Collections.Generic;
using System.Text.Json;

public static class Solution
{
    public static string MaxIncreasingSubarrayAsJson(List<int> numbers)
    {
        if (numbers == null || numbers.Count == 0) //Boş ya da null ise
            return JsonSerializer.Serialize(new List<int>()); //JSON olarak [] döndür.

        int bestStart = 0,
            bestEnd = 0;
        long bestSum = long.MinValue;

        int currentStart = 0;
        long currentSum = numbers[0];

        for (int i = 1; i < numbers.Count; i++)
        {
            if (numbers[i] > numbers[i - 1])
            {
                currentSum += numbers[i];
            }
            else
            {
                if (currentSum > bestSum)
                {
                    bestSum = currentSum;
                    bestStart = currentStart;
                    bestEnd = i - 1;
                }
                currentStart = i;
                currentSum = numbers[i];
            }
        }

        if (currentSum > bestSum)
        {
            bestSum = currentSum;
            bestStart = currentStart;
            bestEnd = numbers.Count - 1;
        }

        var result = new List<int>();
        for (int i = bestStart; i <= bestEnd; i++)
            result.Add(numbers[i]);

        return JsonSerializer.Serialize(result);
    }
}
