namespace Advent.Y2025;

public class Day3 : IDay
{
    public long PartOne(string input)
    {
        var joltages = input
            .Split('\n')
            .Select(bankStr => FindLargestDigitSubsequence(bankStr, 2))
            .ToList();
        return joltages.Sum();
    }

    public long PartTwo(string input)
    {
        var bankStrings = input.Split('\n');
        // var joltages = new long[bankStrings.Length];

        var joltages = bankStrings.Select(bankStr => FindLargestDigitSubsequence(bankStr, 12));
        // var options = new ParallelOptions { MaxDegreeOfParallelism = 16 };
        // Parallel.ForEach(bankStrings, options, (bankStr, state, index) =>
        // {
        //     joltages[index] = GetPossibleLargeJoltages(bankStr).Max();
        // });
        //
        return joltages.Sum();
    }

    private IEnumerable<int> GetPossibleJoltages(string bankStr)
    {
        for (var i = 0; i < bankStr.Length - 1; i++)
        {
            for (var j = i + 1; j < bankStr.Length; j++)
            {
                yield return (bankStr[i] - '0') * 10 +  (bankStr[j] - '0');
            }
        }
    }
    
    // Generate all possible 12-digit concatenations from digits in `bankStr`
    // where the 12 chosen indices are strictly increasing. Returns values as long.
    private IEnumerable<long> GetPossibleLargeJoltages(string bankStr)
    {
        const int take = 12;
        int n = bankStr.Length;
        if (n < take) yield break;

        // Use an explicit stack of positions to generate combinations iteratively.
        int[] indices = new int[take];
        for (int i = 0; i < take; i++) indices[i] = i;

        while (true)
        {
            // Build the concatenated number for current indices
            long value = 0;
            for (int k = 0; k < take; k++)
            {
                int digit = bankStr[indices[k]] - '0';
                value = value * 10 + digit;
            }
            yield return value;

            // Advance combination lexicographically
            int pos = take - 1;
            while (pos >= 0 && indices[pos] == n - take + pos) pos--;
            if (pos < 0) break;
            indices[pos]++;
            for (int j = pos + 1; j < take; j++) indices[j] = indices[j - 1] + 1;
        }
    }

    private long FindLargestDigitSubsequence(string bankStr, int digitsNeeded)
    {
        var n = bankStr.Length;

        if (n < digitsNeeded)
        {
            throw new Exception("Not enough digits");
        }

        var result = new char[digitsNeeded];

        var currentSearchStart = 0;

        for (int positionToFill = 0; positionToFill < digitsNeeded; positionToFill++)
        {
            var digitsStillNeeded = digitsNeeded - positionToFill - 1;
            var searchEndIndex = n - digitsStillNeeded - 1;
            var bestDigit = '0';
            var bestIndex = -1;

            for (int i = currentSearchStart; i <= searchEndIndex; i++)
            {
                if (bankStr[i] > bestDigit)
                {
                    bestDigit = bankStr[i];
                    bestIndex = i;
                }
            }

            result[positionToFill] = bestDigit;

            currentSearchStart = bestIndex + 1;
        }

        long value = 0;
        foreach (int digit in result)
        {
            value = value * 10 + (digit - '0');
        }
        
        return value;
    }
}