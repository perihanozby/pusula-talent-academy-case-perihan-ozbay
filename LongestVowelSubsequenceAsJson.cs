using System.Collections.Generic;
using System.Text.Json;

public static class Solution
{
    public static string LongestVowelSubsequenceAsJson(List<string> words)
    {
        if (words == null || words.Count == 0)
            return JsonSerializer.Serialize(new List<object>());

        var results = new List<object>(capacity: words.Count);

        foreach (var w in words)
        {
            if (string.IsNullOrEmpty(w))
            {
                results.Add(
                    new
                    {
                        word = w ?? "",
                        sequence = "",
                        length = 0,
                    }
                );
                continue;
            }

            int bestStart = 0,
                bestLen = 0;
            int currentStart = 0,
                currentLen = 0;

            for (int i = 0; i < w.Length; i++)
            {
                if (IsVowel(w[i]))
                {
                    if (currentLen == 0)
                        currentStart = i;
                    currentLen++;

                    if (currentLen > bestLen)
                    {
                        bestLen = currentLen;
                        bestStart = currentStart;
                    }
                }
                else
                {
                    currentLen = 0;
                }
            }

            string seq = bestLen > 0 ? w.Substring(bestStart, bestLen) : "";
            results.Add(
                new
                {
                    word = w,
                    sequence = seq,
                    length = bestLen,
                }
            );
        }

        return JsonSerializer.Serialize(results);
    }

    private static bool IsVowel(char c)
    {
        switch (char.ToLowerInvariant(c))
        {
            case 'a':
            case 'e':
            case 'i':
            case 'o':
            case 'u':
                return true;
            default:
                return false;
        }
    }
}
