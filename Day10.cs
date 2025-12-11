using System.Text.RegularExpressions;

namespace Advent;

public partial class Day10 : IDay
{
    private static Regex machineLineRegex = new Regex(@"\[([.#]+)\] ((?:\([\d,]+\) )+)\{([\d,]+)\}");

    public long PartOne(string input)
    {
        var totalResult = 0;
        var machines = input.Split('\n');
        foreach (var machine in machines)
        {
            var result = SolveMachine(machine);
            Console.WriteLine($"Result: {result}, {machine}");
            totalResult += result;
        }

        return totalResult;
    }

    public long PartTwo(string input)
    {
        throw new NotImplementedException();
    }

    private struct MachineState(
        int indicator,
        int[] joltages
    )
    {
        public MachineState NextState(int button)
        {
            var newJoltages = (int[])joltages.Clone();
            for (int i = 0; i < 32; i++)
            {
                if ((button & (1 << i)) != 0)
                {
                    newJoltages[i]++;
                }
            }
            
            return new MachineState(
                indicator ^ button,
                newJoltages
            );
        }
        
        public bool IsGoal(
            int indicatorGoal,
            int[] joltageGoal)
        {
            if (indicator != indicatorGoal)
            {
                return false;
            }

            for (var i = 0; i < joltageGoal.Length; i++)
            {
                if (joltageGoal[i] != joltages[i])
                {
                    return false;
                }
            }
            
            return true;
        }
        
        public int GoalDistance(
            int indicatorGoal,
            int[] joltageGoal)
        {
            int distance = 0;
            distance += CountDifferentBits(indicator, indicatorGoal);
            for (var i = 0; i < joltageGoal.Length; i++)
            {
                if (joltages[i] > joltageGoal[i])
                {
                    // Impossible to reach goal now to max distance
                    return int.MaxValue;
                }
                // Less than or equal to goal
                distance += joltageGoal[i] - joltages[i];
            }
            
            return distance;
        }
    }


    private int SolveMachine(string line)
    {
        var match = machineLineRegex.Match(line);
        var goal = ParseGoal(match.Groups[1].Value);
        var buttons = ParseButtons(match.Groups[2].Value);

        return AStarPathLength(0, goal, buttons);
    }

    private int ParseGoal(string goalStr)
    {
        int result = 0;
        for (int i = 0; i < goalStr.Length; i++)
        {
            if (goalStr[i] == '#')
            {
                result |= (1 << i);
            }
        }

        return result;
    }

    private List<int> ParseButtons(string buttonsStr)
    {
        var buttons = new List<int>();
        var matches = Regex.Matches(buttonsStr, @"\(([0-9,]+)\)");

        foreach (Match match in matches)
        {
            var indices = match.Groups[1].Value.Split(',');
            int buttonValue = 0;
            foreach (var index in indices)
            {
                buttonValue |= (1 << int.Parse(index));
            }

            buttons.Add(buttonValue);
        }

        return buttons;
    }

    public int AStarPathLength(int start, int goal, List<int> buttons)
    {
        var openSet = new PriorityQueue<int, int>();
        openSet.Enqueue(start, CountDifferentBits(start, goal));

        var cameFrom = new Dictionary<int, int>();

        var gScore = new Dictionary<int, int>();
        gScore[start] = 0;

        var fScore = new Dictionary<int, int>();
        fScore[start] = CountDifferentBits(start, goal);

        while (openSet.Count > 0)
        {
            var current = openSet.Dequeue();
            if (current == goal)
                return ReconstructPathAndGetLength(cameFrom, goal);

            foreach (var button in buttons)
            {
                var neighbor = current ^ button;
                var tentativeGScore = gScore[current] + 100;
                if (tentativeGScore < gScore.GetValueOrDefault(neighbor, int.MaxValue))
                {
                    cameFrom[neighbor] = current;
                    gScore[neighbor] = tentativeGScore;
                    fScore[neighbor] = tentativeGScore + CountDifferentBits(neighbor, goal);
                    if (openSet.UnorderedItems.All(x => x.Element != neighbor))
                    {
                        openSet.Enqueue(neighbor, fScore[neighbor]);
                    }
                }
            }
        }

        throw new Exception("Failed to find path");
    }

    public static int ReconstructPathAndGetLength(Dictionary<int, int> cameFrom, int end)
    {
        var current = end;
        var totalLength = 0;
        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            totalLength++;
        }

        return totalLength;
    }

    public static int CountDifferentBits(int a, int b)
    {
        // Returns number of bits difference between two ints ignoring the "value" of bits
        return System.Numerics.BitOperations.PopCount((uint)(a ^ b));
    }
}