namespace Advent.Y2025;

public class Day7: IDay
{
    public long PartOne(string input)
    {
        char[][] grid = input.Split('\n').Select(line => line.ToCharArray()).ToArray();

        int beamSplitCount = 0;
        for (var y = 0; y < grid.Length; y++)
        {
            for (var x = 0; x < grid[y].Length; x++)
            {
                switch (grid[y][x])
                {
                    case 'S':
                    case '|':
                        SafePutIfDot(grid, x, y + 1, '|');
                        break;
                    case '^':
                        if (SafeGet(grid, x, y - 1) != '|')
                        {
                            // Splitter skipped if no beam goes into it
                            break;
                        }
                        
                        beamSplitCount++;
                        SafePutIfDot(grid, x - 1, y, '|');
                        SafePutIfDot(grid, x + 1, y, '|');
                        // Manually handle beam to left of this splitter
                        // Because it won't be handled by the normal case above
                        // because we added it after it was visited
                        SafePutIfDot(grid, x - 1, y + 1, '|');
                        break;
                }
            }
        }
        
        foreach (var row in grid)
        {
            Console.WriteLine(row);
        }

        return beamSplitCount;
    }

    public long PartTwo(string input)
    {
        var lines = input.Split('\n');
        char[][] grid = lines.Select(line => line.ToCharArray()).ToArray();
        long[][] beamCountGrid = new long[lines.Length][];
        for (int i = 0; i < lines.Length; i++)
        {
            beamCountGrid[i] = new long[lines[0].Length];
            for (int j = 0; j < lines[0].Length; j++)
            {
                if (lines[i][j] == 'S')
                {
                    // S is where initial beam starts
                    beamCountGrid[i][j] = 1;
                }
            }
        }

        for (var y = 0; y < grid.Length; y++)
        {
            for (var x = 0; x < grid[y].Length; x++)
            {
                switch (grid[y][x])
                {
                    case 'S':
                    case '|':
                        SafeProjectBeam(grid, beamCountGrid, x, y + 1, x, y);
                        break;
                    case '^':
                        if (SafeGet(grid, x, y - 1) != '|')
                        {
                            // Splitter skipped if no beam goes into it
                            break;
                        }
                        
                        SafeProjectBeam(grid, beamCountGrid, x - 1, y, x, y - 1);
                        SafeProjectBeam(grid, beamCountGrid, x + 1, y, x, y - 1);
                        // Manually handle beam to left of this splitter
                        // Because it won't be handled by the normal case above
                        // because we added it after it was visited
                        SafeProjectBeam(grid, beamCountGrid, x - 1, y + 1, x, y - 1);
                        break;
                }
            }
        }
        
        // Result is sum of beamCounts in last row
        return beamCountGrid.Last().Sum();
    }

    private static void SafeProjectBeam(
        char[][] grid,
        long[][] beamCountGrid, 
        int x, 
        int y,
        int beamOriginX,
        int beamOriginY)
    {
        if (y < 0 || y > grid.Length - 1) return;
        if (x < 0 || x > grid[y].Length - 1) return;
        
        var originBeamCount = beamCountGrid[beamOriginY][beamOriginX];

        if (grid[y][x] == '.')
        {
            grid[y][x] = '|';
            beamCountGrid[y][x] = originBeamCount;
        } else if (grid[y][x] == '|')
        {
            // No need to update normal grid, already a beam
            beamCountGrid[y][x] += originBeamCount;
        }
    }

    private static void SafePutIfDot(char[][] grid, int x, int y, char c)
    {
        if (y < 0 || y > grid.Length - 1) return;
        if (x < 0 || x > grid[y].Length - 1) return;

        if (grid[y][x] == '.')
        {
            grid[y][x] = c;
        }
    }
    
    private static char SafeGet(char[][] grid, int x, int y)
    {
        if (y < 0 || y > grid.Length - 1)
        {
            return '.';
        }
        if (x < 0 || x > grid[y].Length - 1)
        {
            return '.';
        }
        
        return grid[y][x];
    }
}