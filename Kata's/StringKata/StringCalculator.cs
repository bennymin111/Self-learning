using System;
using System.Collections.Generic;
using System.Linq;

namespace StringKata;

public class StringCalculator
{
    public int Add(string input)
    {
        if (string.IsNullOrEmpty(input)) return 0;

        var delimiters = GetDelimiters(input);
        var numberSection = GetNumberSection(input);

        var numbers = SplitNumbers(numberSection, delimiters)
            .Select(int.Parse)
            .ToArray();

        CheckForNegatives(numbers);

        return NumbersLessThan1001(numbers).Sum();
    }

    private static string[] SplitNumbers(string numberSection, List<string> delimiters)
        => numberSection.Split(delimiters.ToArray(), StringSplitOptions.None);

    private static List<string> GetDelimiters(string input)
    {
        var delimiters = new List<string> { ",", "\n" };

        if (!HasCustomDelimiter(input)) return delimiters;

        var firstLine = input.Split('\n')[0]; // e.g. "//;"
        var custom = firstLine.TrimStart('/');
        delimiters.Add(custom);

        return delimiters;
    }

    private static string GetNumberSection(string input)
    {
        if (!HasCustomDelimiter(input)) return input;

        var parts = input.Split('\n');
        return string.Join("\n", parts.Skip(1));
    }

    private static bool HasCustomDelimiter(string input)
        => input.StartsWith("//");

    private static void CheckForNegatives(IEnumerable<int> numbers)
    {
        var negatives = numbers.Where(n => n < 0).ToArray();
        if (negatives.Length > 0)
            throw new Exception($"Negative numbers not allowed:{string.Join(",", negatives)} ");
    }

    private static IEnumerable<int> NumbersLessThan1001(IEnumerable<int> numbers)
        => numbers.Where(n => n < 1001);
}
