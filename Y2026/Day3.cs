namespace Advent.Y2026;

public class Day3: IDay
{
    public long PartOne(string input)
    {
        var treeGrid = input.Split('\n').Select(line => line.Select(c => c == '#').ToArray()).ToArray();
        var treeCount = 0L;

        for (var y = 0; y < treeGrid.Length; y++)
        {
            for (var x = 0; x < treeGrid[y].Length; x++)
            {
                // Has a tree
                if (treeGrid[y][x])
                {
                    // Find neighboring tree
                    for (var n = y + 1; n < treeGrid.Length; n++)
                    {
                        if (treeGrid[n][x])
                        {
                            // Check for square
                            var x2 = x + (n - y);
                            if (x2 < treeGrid[y].Length && treeGrid[y][x2] && treeGrid[n][x2])
                            {
                                // Square found
                                treeCount++;
                            }
                        }
                    }
                    
                    
                }
            }
        }

        return treeCount;
    }

    public long PartTwo(string input)
    {
        throw new NotImplementedException();
    }
    
    private static bool SafeGet(bool[][] grid, int x, int y)
    {
        if (y < 0 || y > grid.Length - 1)
        {
            return false;
        }
        if (x < 0 || x > grid[y].Length - 1)
        {
            return false;
        }
        
        return grid[y][x];
    }
}