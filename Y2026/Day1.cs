namespace Advent.Y2026;

public class Day1: IDay
{
    public long PartOne(string input)
    {
       return input.Split('\n')
            .CountBy(s => s)
            .OrderByDescending(p => p.Value)
            .Take(3)
            .Aggregate(1L, (acc, pair) => acc * long.Parse(pair.Key));
    }

    public long PartTwo(string input)
    {
        return input.Split('\n')
            .CountBy(s => s)
            .OrderBy(p => p.Value)
            .Take(3)
            .Aggregate(1L, (acc, pair) => acc * long.Parse(pair.Key));
    }
}