using System.Diagnostics;
using System.Reflection;
using Advent;

// Parse arguments
var (dayArg, specificPart, useTestInput, error) = ParseArguments(args);
if (error != null)
{
    Console.WriteLine(error);
    return 1;
}

// Execute based on day argument
if (dayArg == null)
{
    int? highestDay = FindHighestDay();
    if (highestDay == null)
    {
        Console.WriteLine("Error: No day implementations found");
        return 1;
    }
    return RunDay(highestDay.Value, specificPart, useTestInput);
}
else if (dayArg.ToLower() == "all")
{
    return RunAllDays(specificPart, useTestInput);
}
else if (int.TryParse(dayArg, out int day))
{
    return RunDay(day, specificPart, useTestInput);
}
else
{
    Console.WriteLine($"Error: Invalid day argument '{dayArg}'. Use a number (1-25), 'all', or 'test <day>'");
    return 1;
}

// ===== Local Functions =====

(string? dayArg, int? specificPart, bool useTestInput, string? error) ParseArguments(string[] args)
{
    string? dayArg = args.Length > 0 ? args[0] : null;
    int? specificPart = null;
    bool useTestInput = false;

    // Check if first argument is "test"
    if (dayArg?.ToLower() == "test")
    {
        useTestInput = true;
        dayArg = args.Length > 1 ? args[1] : null;
        
        if (args.Length > 2 && !TryParsePartArgument(args[2], out specificPart))
        {
            return (null, null, false, "Error: Part argument must be 1 or 2");
        }
    }
    else if (args.Length > 1 && !TryParsePartArgument(args[1], out specificPart))
    {
        return (null, null, false, "Error: Part argument must be 1 or 2");
    }

    return (dayArg, specificPart, useTestInput, null);
}

bool TryParsePartArgument(string arg, out int? part)
{
    if (int.TryParse(arg, out int parsedPart) && (parsedPart == 1 || parsedPart == 2))
    {
        part = parsedPart;
        return true;
    }
    part = null;
    return false;
}

string GetInputPath(int day, bool useTestInput)
{
    string inputFolder = useTestInput ? "TestInput" : "Input";
    return Path.Combine(Directory.GetCurrentDirectory(), inputFolder, $"day{day}.txt");
}

Type? GetDayType(int day)
{
    Type? dayType = Assembly.GetExecutingAssembly().GetType($"Advent.Day{day}");
    return dayType != null && typeof(IDay).IsAssignableFrom(dayType) ? dayType : null;
}

(IDay? instance, string? error) LoadDay(int day, bool useTestInput)
{
    string inputPath = GetInputPath(day, useTestInput);
    
    if (!File.Exists(inputPath))
    {
        return (null, $"Error: Input file not found for Day {day}: {inputPath}");
    }

    Type? dayType = GetDayType(day);
    if (dayType == null)
    {
        return (null, $"Error: Day{day} implementation not found");
    }

    IDay? dayInstance = Activator.CreateInstance(dayType) as IDay;
    if (dayInstance == null)
    {
        return (null, $"Error: Could not create instance of Day{day}");
    }

    return (dayInstance, null);
}

void ExecuteParts(IDay dayInstance, string input, int day, int? specificPart)
{
    if (specificPart == null || specificPart == 1)
    {
        var sw = Stopwatch.StartNew();
        long answer = dayInstance.PartOne(input);
        sw.Stop();
        Console.WriteLine($"Day {day} - Part 1: {answer} (took {FormatElapsed(sw.Elapsed)})");
    }
    
    if (specificPart == null || specificPart == 2)
    {
        var sw = Stopwatch.StartNew();
        long answer = dayInstance.PartTwo(input);
        sw.Stop();
        Console.WriteLine($"Day {day} - Part 2: {answer} (took {FormatElapsed(sw.Elapsed)})");
    }
}

string FormatElapsed(TimeSpan elapsed)
{
    if (elapsed.TotalSeconds >= 1)
    {
        return $"{elapsed.TotalSeconds:F3}s";
    }
    else if (elapsed.TotalMilliseconds >= 1)
    {
        return $"{elapsed.TotalMilliseconds:F2}ms";
    }
    else
    {
        return $"{elapsed.TotalMicroseconds:F0}µs";
    }
}

int RunDay(int day, int? specificPart, bool useTestInput)
{
    var (dayInstance, error) = LoadDay(day, useTestInput);
    if (error != null)
    {
        Console.WriteLine(error);
        return 1;
    }

    string input = File.ReadAllText(GetInputPath(day, useTestInput));
    ExecuteParts(dayInstance!, input, day, specificPart);
    return 0;
}

int RunAllDays(int? specificPart, bool useTestInput)
{
    bool hasError = false;
    
    for (int day = 1; day <= 25; day++)
    {
        Type? dayType = GetDayType(day);
        if (dayType == null)
        {
            continue; // Skip days that aren't implemented yet
        }

        var (dayInstance, error) = LoadDay(day, useTestInput);
        if (error != null)
        {
            Console.WriteLine(error);
            hasError = true;
            continue;
        }

        string input = File.ReadAllText(GetInputPath(day, useTestInput));
        ExecuteParts(dayInstance!, input, day, specificPart);
    }

    return hasError ? 1 : 0;
}

int? FindHighestDay()
{
    for (int day = 25; day >= 1; day--)
    {
        if (GetDayType(day) != null)
        {
            return day;
        }
    }
    return null;
}