using Advent.Y2026;

namespace Advent.Tests.Y2026;

public class Day2Tests
{
    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void PartOne(string input, long expected) => Assert.Equal(expected, new Day2().PartOne(input));

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void PartTwo(string input, long expected) => Assert.Equal(expected, new Day2().PartTwo(input));
}
