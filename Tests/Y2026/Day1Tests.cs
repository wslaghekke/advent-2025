using Advent.Y2026;

namespace Advent.Tests.Y2026;

public class Day1Tests
{
    private const string Example = """
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
        """;

    [Theory]
    [InlineData(Example, 186276)]
    public void PartOne(string input, long expected) => Assert.Equal(expected, new Day1().PartOne(input));

    [Theory]
    [InlineData(Example, 193050)]
    public void PartTwo(string input, long expected) => Assert.Equal(expected, new Day1().PartTwo(input));
}
