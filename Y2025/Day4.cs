namespace Advent.Y2025;

public class Day4: IDay
{
    public long PartOne(string input)
    {
        char[][] grid = input.Split('\n').Select(row => row.ToCharArray()).ToArray();

        int accessibleRollCount = 0;
        for (var y = 0; y < grid.Length; y++)
        {
            for (var x = 0; x < grid[y].Length; x++)
            {
                if (grid[y][x] == '@' && CountAdjacentPaper(grid, x, y) < 4)
                {
                    accessibleRollCount++;
                    grid[y][x] = 'x';
                }
            }
        }
        
        return accessibleRollCount;
    }

    public long PartTwo(string input)
    {
        char[][] grid = input.Split('\n').Select(row => row.ToCharArray()).ToArray();

        var removedRollCount = 0;
        while (true)
        {
            bool removedAnyRolls = false;
            for (var y = 0; y < grid.Length; y++)
            {
                for (var x = 0; x < grid[y].Length; x++)
                {
                    if (grid[y][x] == '@' && CountAdjacentPaper(grid, x, y) < 4)
                    {
                        removedRollCount++;
                        removedAnyRolls = true;
                        grid[y][x] = '.';
                    }
                }
            }
            
            if (!removedAnyRolls) break;
        }

        return removedRollCount;
    }

    private static int CountAdjacentPaper(char[][] grid, int x, int y)
    {
        int count = 0;
        if (SafeGet(grid, x - 1, y - 1) != '.') count++;
        if (SafeGet(grid, x - 1, y)  != '.') count++;
        if (SafeGet(grid, x - 1, y + 1)  != '.') count++;
        
        if (SafeGet(grid, x, y - 1)  != '.') count++;
        if (SafeGet(grid, x, y + 1)  != '.') count++;
        
        if (SafeGet(grid, x + 1, y - 1) != '.') count++;
        if (SafeGet(grid, x + 1, y)  != '.') count++;
        if (SafeGet(grid, x + 1, y + 1)  != '.') count++;

        return count;
    }

    private static char SafeGet(char[][] grid, int x, int y)
    {
        if (y < 0 || y > grid.Length - 1)
        {
            return '.';
        }
        
        var row = grid[y];
        if (x < 0 || x > row.Length - 1)
        {
            return '.';
        }
        
        return row[x];
    }
}