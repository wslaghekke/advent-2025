namespace Advent.Y2025;

public class Day2: IDay
{
    public long PartOne(string input)
    {
        var invalidIds = input.Split(',').SelectMany(rangeStr =>
        {
            var parts = rangeStr.Split('-');
            var start = long.Parse(parts[0]);
            var end = long.Parse(parts[1]);
            return LongRange(start, end);
        }).Where(IsInvalidId).ToList();

        return invalidIds.Sum();
    }

    public long PartTwo(string input)
    {
        var invalidIds = input.Split(',').SelectMany(rangeStr =>
        {
            var parts = rangeStr.Split('-');
            var start = long.Parse(parts[0]);
            var end = long.Parse(parts[1]);
            return LongRange(start, end);
        }).Where(IsInvalidIdComplex).ToList();

        return invalidIds.Sum();
    }

    private bool IsInvalidId(long id)
    {
        string idStr = id.ToString();
        if (idStr.Length % 2 != 0) return false;
        int halfLength = idStr.Length / 2;
        for (int i = 0; i < halfLength; i++)
        {
            if (idStr[i] != idStr[i + halfLength])
            {
                return false;
            }
        }

        return true;
    }

    private bool IsInvalidIdComplex(long id)
    {
        string idStr = id.ToString();
        // to repeat a specific sequence needs to occur at least 2 times so length / 2
        int maxRepeatedSequenceLength = idStr.Length / 2;
        
        // ID is invalid if it consists of a single number repeated or a series of numbers repeated
        for (int seqLength = 1; seqLength <= maxRepeatedSequenceLength; seqLength++)
        {
            // Pre-check if sequence length fits in str without remainder
            if (idStr.Length % seqLength != 0) continue;

            bool isRepeatedSequence = true;
            string sequence = idStr.Substring(0, seqLength);
            for (int i = 0; i < idStr.Length / seqLength; i++)
            {
                if (idStr.Substring(i * seqLength, seqLength) != sequence)
                {
                    isRepeatedSequence = false;
                    break;
                }
            }

            if (isRepeatedSequence)
            {
                return true;
            }
        }

        return false;
    }
    
    private static IEnumerable<long> LongRange(long start, long end)
    {
        if (start > end)
        {
            throw new ArgumentOutOfRangeException(nameof(end));
        }
        
        for (long current = start; ; current++)
        {
            yield return current;
            if (current == end) yield break;
        }
    }
}