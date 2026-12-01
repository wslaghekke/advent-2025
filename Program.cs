using System.Diagnostics;
using System.Reflection;
using System.Text.RegularExpressions;
using Advent;

// All implementations, keyed by (year, day), discovered from Advent.Y{year}.Day{day} classes
var days = Assembly.GetExecutingAssembly().GetTypes()
    .Where(t => typeof(IDay).IsAssignableFrom(t) && !t.IsAbstract)
    .Select(t => (type: t, match: Regex.Match(t.FullName ?? "", @"^Advent\.Y(\d{4})\.Day(\d+)$")))
    .Where(x => x.match.Success)
    .ToDictionary(x => (year: int.Parse(x.match.Groups[1].Value), day: int.Parse(x.match.Groups[2].Value)),
        x => x.type);

if (days.Count == 0)
{
    Console.WriteLine("Error: No day implementations found");
    return 1;
}

// Usage: [test] [year] [day|all] [part]
var (yearArg, dayArg, specificPart, useTestInput, error) = ParseArguments(args);
if (error != null)
{
    Console.WriteLine(error);
    return 1;
}

int year = yearArg ?? days.Keys.Max(k => k.year);
var daysInYear = days.Keys.Where(k => k.year == year).Select(k => k.day).Order().ToList();
if (daysInYear.Count == 0)
{
    Console.WriteLine($"Error: No day implementations found for {year}");
    return 1;
}

if (dayArg == null)
{
    return RunDay(year, daysInYear.Last(), specificPart, useTestInput);
}

if (dayArg.ToLower() == "all")
{
    int result = 0;
    foreach (int d in daysInYear)
    {
        result |= RunDay(year, d, specificPart, useTestInput);
    }

    return result;
}

if (int.TryParse(dayArg, out int day))
{
    return RunDay(year, day, specificPart, useTestInput);
}

Console.WriteLine($"Error: Invalid day argument '{dayArg}'. Usage: [test] [year] [day|all] [part]");
return 1;

// ===== Local Functions =====

(int? year, string? dayArg, int? specificPart, bool useTestInput, string? error) ParseArguments(string[] args)
{
    var rest = new Queue<string>(args);
    bool useTestInput = rest.TryPeek(out var first) && first.ToLower() == "test";
    if (useTestInput) rest.Dequeue();

    // A number >= 2015 (first AoC year) can't be a day, so it's a year
    int? year = null;
    if (rest.TryPeek(out var maybeYear) && int.TryParse(maybeYear, out int y) && y >= 2015)
    {
        year = y;
        rest.Dequeue();
    }

    rest.TryDequeue(out var dayArg);

    int? specificPart = null;
    if (rest.TryDequeue(out var partArg))
    {
        if (partArg is not ("1" or "2"))
        {
            return (null, null, null, false, "Error: Part argument must be 1 or 2");
        }

        specificPart = int.Parse(partArg);
    }

    return (year, dayArg, specificPart, useTestInput, null);
}

string GetInputPath(int year, int day, bool useTestInput)
{
    string inputFolder = useTestInput ? "TestInput" : "Input";
    return Path.Combine(Directory.GetCurrentDirectory(), inputFolder, year.ToString(), $"day{day}.txt");
}

int RunDay(int year, int day, int? specificPart, bool useTestInput)
{
    if (!days.TryGetValue((year, day), out var dayType))
    {
        Console.WriteLine($"Error: {year} Day{day} implementation not found");
        return 1;
    }

    string inputPath = GetInputPath(year, day, useTestInput);
    if (!File.Exists(inputPath))
    {
        Console.WriteLine($"Error: Input file not found for {year} Day {day}: {inputPath}");
        return 1;
    }

    var dayInstance = (IDay)Activator.CreateInstance(dayType)!;
    string input = File.ReadAllText(inputPath);

    if (specificPart is null or 1)
    {
        var sw = Stopwatch.StartNew();
        long answer = dayInstance.PartOne(input);
        sw.Stop();
        Console.WriteLine($"{year} Day {day} - Part 1: {answer} (took {FormatElapsed(sw.Elapsed)})");
    }

    if (specificPart is null or 2)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            long answer = dayInstance.PartTwo(input);
            sw.Stop();
            Console.WriteLine($"{year} Day {day} - Part 2: {answer} (took {FormatElapsed(sw.Elapsed)})");
        }
        catch (NotImplementedException)
        {
            Console.WriteLine($"{year} Day {day} - Part 2: <Not implemented>");
        }
    }

    return 0;
}

string FormatElapsed(TimeSpan elapsed)
{
    if (elapsed.TotalSeconds >= 1)
    {
        return $"{elapsed.TotalSeconds:F3}s";
    }

    if (elapsed.TotalMilliseconds >= 1)
    {
        return $"{elapsed.TotalMilliseconds:F2}ms";
    }

    return $"{elapsed.TotalMicroseconds:F0}µs";
}