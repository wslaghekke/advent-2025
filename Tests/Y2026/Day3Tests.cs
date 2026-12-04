using Advent.Y2026;

namespace Advent.Tests.Y2026;

public class Day3Tests
{
    [Theory]
    [InlineData("#...#\n.....\n.....\n.....\n#...#", 1)]
    [InlineData(".#..#\n.....\n.....\n.#..#\n.....", 1)]
    [InlineData(".....\n.....\n.##..\n.##..\n.....", 1)]
    [InlineData("#.###\n.##.#\n##.##\n.#.#.\n.##.#", 1)]
    [InlineData("#..#\n.##.\n.##.\n#..#", 2)]
    [InlineData("#...#\n.....\n..#.#\n.....\n#.#.#", 2)]
    [InlineData("#...#..\n.......\n..#...#\n.......\n#...#..\n.......\n..#...#", 2)]
    [InlineData(".##..\n.##.#\n.....\n#.##.\n..##.", 2)]
    [InlineData("#.#.#\n.....\n#.#.#\n.....\n#.#.#", 5)]
    [InlineData("#####\n#####\n#####\n#####\n#####", 30)]
    public void PartOne(string input, long expected) => Assert.Equal(expected, new Day3().PartOne(input));

    // [Theory]
    // [InlineData("rybryb", 32)]
    // [InlineData("vrvbvg", 33)]
    // [InlineData("groovyyoyo", 55)]
    // [InlineData("roygbvroygbvroygbv", 103)]
    // public void PartTwo(string input, long expected) => Assert.Equal(expected, new Day2().PartTwo(input));
}
