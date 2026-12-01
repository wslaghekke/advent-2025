using System.Text.RegularExpressions;
using Google.OrTools.Sat;

namespace Advent.Y2025;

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
            totalResult += result;
        }

        return totalResult;
    }

    public long PartTwo(string input)
    {
        var totalResult = 0;
        var machines = input.Split('\n');
        foreach (var machine in machines)
        {
            var result = SolveMachinePartTwo(machine);
            totalResult += result;
        }

        return totalResult;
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

    private int SolveMachinePartTwo(string line)
    {
        var match = machineLineRegex.Match(line);
        var buttons = ParseButtonsPartTwo(match.Groups[2].Value);
        var goals = ParseGoalsPartTwo(match.Groups[3].Value);

        return FindMinimumButtonPresses(buttons, goals);
    }

    private List<List<int>> ParseButtonsPartTwo(string buttonsStr)
    {
        var buttons = new List<List<int>>();
        var matches = Regex.Matches(buttonsStr, @"\(([0-9,]+)\)");

        foreach (Match match in matches)
        {
            var indices = match.Groups[1].Value.Split(',').Select(int.Parse).ToList();
            buttons.Add(indices);
        }

        return buttons;
    }

    private List<int> ParseGoalsPartTwo(string goalsStr)
    {
        return goalsStr.Split(',').Select(int.Parse).ToList();
    }

    private int FindMinimumButtonPresses(List<List<int>> buttons, List<int> goals)
    {
        // Use OR-Tools CP-SAT solver for constraint programming
        var model = new CpModel();
        
        int numButtons = buttons.Count;
        int numCounters = goals.Count;
        
        // Create variables: how many times each button is pressed
        var buttonPresses = new IntVar[numButtons];
        int maxPresses = goals.Max() + 10; // Upper bound
        for (int i = 0; i < numButtons; i++)
        {
            buttonPresses[i] = model.NewIntVar(0, maxPresses, $"button_{i}");
        }
        
        // Add constraints: for each counter, sum of button presses must equal goal
        for (int counter = 0; counter < numCounters; counter++)
        {
            var terms = new List<IntVar>();
            var coeffs = new List<int>();
            
            for (int button = 0; button < numButtons; button++)
            {
                if (buttons[button].Contains(counter))
                {
                    terms.Add(buttonPresses[button]);
                    coeffs.Add(1);
                }
            }
            
            if (terms.Count > 0)
            {
                var sum = LinearExpr.WeightedSum(terms.ToArray(), coeffs.ToArray());
                model.Add(sum == goals[counter]);
            }
        }
        
        // Objective: minimize total button presses
        model.Minimize(LinearExpr.Sum(buttonPresses));
        
        // Solve
        var solver = new CpSolver();
        solver.StringParameters = "max_time_in_seconds:10.0";
        var status = solver.Solve(model);
        
        if (status == CpSolverStatus.Optimal || status == CpSolverStatus.Feasible)
        {
            int totalPresses = 0;
            for (int i = 0; i < numButtons; i++)
            {
                totalPresses += (int)solver.Value(buttonPresses[i]);
            }
            return totalPresses;
        }
        
        throw new Exception($"Solver failed with status: {status}");
    }
}