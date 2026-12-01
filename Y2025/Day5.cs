namespace Advent.Y2025;

public class Day5: IDay
{
    public long PartOne(string input)
    {
        var ranges = new List<LongRange>();
        var ids = new List<long>();
        var finishedRanges = false;
        
        foreach (string line in input.Split('\n'))
        {
            if (line == "")
            {
                finishedRanges = true;
            } else if (finishedRanges)
            {
                ids.Add(long.Parse(line));
            } else
            {
                var parts = line.Split('-');
                ranges.Add(new LongRange(long.Parse(parts[0]), long.Parse(parts[1])));
            }
        }

        long freshCount = 0;
        foreach (var id in ids)
        {
            if (ranges.Exists(x => x.Contains(id)))
            {
                freshCount++;
            }
        }
        
        return freshCount;
    }

    public long PartTwo(string input)
    {
        var ranges = new List<LongRange>();
        
        foreach (string line in input.Split('\n'))
        {
            if (line == "")
            {
                break;
            }

            var parts = line.Split('-');
            ranges.Add(new LongRange(long.Parse(parts[0]), long.Parse(parts[1])));
        }
        
        // Start merging ranges
        bool merged = true;
        while (merged)
        {
            merged = false;
            var newRanges = new List<LongRange>();
            var processed = new HashSet<int>();

            for (int i = 0; i < ranges.Count; i++)
            {
                if (processed.Contains(i)) continue;
                
                var current = ranges[i];
                processed.Add(i);
                
                // Try to merge with remaining ranges
                for (int j = i + 1; j < ranges.Count; j++)
                {
                    if (processed.Contains(j)) continue;
                    
                    if (current.Overlaps(ranges[j]))
                    {
                        current = current.Merge(ranges[j]);
                        processed.Add(j);
                        merged = true;
                    }
                }
                
                newRanges.Add(current);
            }

            ranges = newRanges;
        }

        return ranges.Sum(x => x.Length);
    }

    class LongRange(long start, long end)
    {
        public long Start => start;
        public long End => end;

        public LongRange Merge(LongRange other)
        {
            return new LongRange(
                Math.Min(start, other.Start),
                Math.Max(end, other.End));
        }

        public bool Overlaps(LongRange other)
        {
            return start <= other.End && end >= other.Start;
        }
        
        public bool Contains(long value)
        {
            return value >= start && value <= end;
        }
        
        public long Length => end - start + 1;
    }
}