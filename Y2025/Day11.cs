namespace Advent.Y2025;

public class Day11 : IDay
{
    public long PartOne(string input)
    {
        var nodes = new Dictionary<string, Node>();

        foreach (var line in input.Split('\n'))
        {
            var parts = line.Split(' ');
            var label = parts[0].Substring(0, 3);

            var node = nodes.GetOrCreateNode(label);

            foreach (var output in parts.Skip(1))
            {
                node.AddOutput(nodes.GetOrCreateNode(output));
            }
        }

        // Now we can start tracing paths
        var options = new Queue<Node[]>();
        options.Enqueue([nodes.GetOrCreateNode("you")]);

        var pathCount = 0;

        while (options.Count > 0)
        {
            var path = options.Dequeue();
            var possibleNext = path.Last().Outputs;
            foreach (var node in possibleNext)
            {
                if (node.Label == "out")
                {
                    var pathStr = String.Join(" -> ", path.Select(it => it.Label)) + " -> out";
                    Console.WriteLine($"Found path: {pathStr}");
                    pathCount++;
                }
                // Avoid loops by ensuring path doesnt contain that label yet
                else if (path.Any(it => it.Label == node.Label) == false)
                {
                    var newPath = new Node[path.Length + 1];
                    path.CopyTo(newPath, 0);
                    newPath[path.Length] = node;

                    options.Enqueue(newPath);
                }
            }
        }

        return pathCount;
    }

    public long PartTwo(string input)
    {
        var nodes = new Dictionary<string, Node>();

        foreach (var line in input.Split('\n'))
        {
            var parts = line.Split(' ');
            var label = parts[0].Substring(0, 3);

            var node = nodes.GetOrCreateNode(label);

            foreach (var output in parts.Skip(1))
            {
                node.AddOutput(nodes.GetOrCreateNode(output));
            }
        }


        var topologicalOrder = TopologicalSort(nodes);
        var dp_00 = new Dictionary<string, long>(); // no visits
        var dp_01 = new Dictionary<string, long>(); // dac visited
        var dp_10 = new Dictionary<string, long>(); // fft visited
        var dp_11 = new Dictionary<string, long>(); // both visited

        // Initialize all nodes to 0
        foreach (var node in nodes.Values)
        {
            dp_00[node.Label] = 0;
            dp_01[node.Label] = 0;
            dp_10[node.Label] = 0;
            dp_11[node.Label] = 0;
        }

        foreach (var node in topologicalOrder)
        {
            if (node.Label == "svr")
            {
                dp_00[node.Label] = 1; // start with no visits
            }

            foreach (var child in node.Outputs)
            {
                if (node.Label == "fft")
                {
                    dp_10[child.Label] += dp_00[node.Label]; // 00→10 transition
                    dp_11[child.Label] += dp_01[node.Label]; // 01→11 transition
                }
                else if (node.Label == "dac")
                {
                    dp_01[child.Label] += dp_00[node.Label]; // 00→01 transition
                    dp_11[child.Label] += dp_10[node.Label]; // 10→11 transition
                }
                else
                {
                    dp_00[child.Label] += dp_00[node.Label];
                    dp_01[child.Label] += dp_01[node.Label];
                    dp_10[child.Label] += dp_10[node.Label];
                    dp_11[child.Label] += dp_11[node.Label];
                }
            }
        }

        return dp_11.GetValueOrDefault("out", 0);
    }

    int CountPaths(Node current, HashSet<string> visited, bool seenFft, bool seenDac)
    {
        if (current.Label == "out")
            return (seenFft && seenDac) ? 1 : 0;

        int count = 0;
        foreach (var next in current.Outputs)
        {
            if (!visited.Contains(next.Label)) // ← Cycle check (same as your path.Any())
            {
                visited.Add(next.Label); // ← Mark as visited
                count += CountPaths(next, visited,
                    seenFft || next.Label == "fft",
                    seenDac || next.Label == "dac");
                visited.Remove(next.Label); // ← BACKTRACK: unmark when done
            }
        }

        return count;
    }

    List<Node> TopologicalSort(Dictionary<string, Node> nodes)
    {
        // 1. Count incoming edges for each node
        var inDegree = new Dictionary<string, int>();
        foreach (var node in nodes.Values)
        {
            if (!inDegree.ContainsKey(node.Label))
                inDegree[node.Label] = 0;

            foreach (var child in node.Outputs)
            {
                inDegree[child.Label] = inDegree.GetValueOrDefault(child.Label, 0) + 1;
            }
        }

        // 2. Start with nodes that have no incoming edges
        var queue = new Queue<Node>();
        foreach (var node in nodes.Values)
        {
            if (inDegree[node.Label] == 0)
                queue.Enqueue(node);
        }

        // 3. Process nodes, removing edges as we go
        var sorted = new List<Node>();
        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            sorted.Add(node);

            foreach (var child in node.Outputs)
            {
                inDegree[child.Label]--;
                if (inDegree[child.Label] == 0)
                    queue.Enqueue(child);
            }
        }

        // 4. If we didn't visit all nodes, there's a cycle
        if (sorted.Count != nodes.Count)
            throw new Exception("Graph has a cycle!");

        return sorted;
    }


    public class Node(string label)
    {
        private readonly List<Node> outputs = [];

        public void AddOutput(Node node)
        {
            outputs.Add(node);
        }

        public List<Node> Outputs => outputs;

        public string Label => label;
    }
}

public static class Extensions
{
    extension(Dictionary<string, Day11.Node> nodes)
    {
        public Day11.Node GetOrCreateNode(string label)
        {
            var node = nodes.GetValueOrDefault(label);
            if (node == null)
            {
                node = new Day11.Node(label);
                nodes.Add(label, node);
            }

            return node;
        }
    }
}