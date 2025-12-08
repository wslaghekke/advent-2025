namespace Advent;

public class Day8 : IDay
{
    public long PartOne(string input)
    {
        var points = input.Split('\n').Select(line =>
        {
            var parts = line.Split(',');
            return new Point3D(int.Parse(parts[0]), int.Parse(parts[1]), int.Parse(parts[2]));
        }).ToList();


        int maxConnectCount = 1000;
        var visitedPairs = new HashSet<Tuple<Point3D, Point3D>>();
        
        for (int connectCount = 0; connectCount < maxConnectCount; connectCount++)
        {
            var pair = FindClosestUnconnectedPair(points, visitedPairs);

            pair.Item1.Connect(pair.Item2);
            Console.WriteLine($"Iteration {connectCount} / {maxConnectCount}");
        }
        
        var circuits = new HashSet<ISet<Point3D>>();

        foreach (var point in points)
        {
            if (point.Circuit != null)
            {
                circuits.Add(point.Circuit);
            }
        }

        return circuits.Select(item => item.Count)
            .OrderDescending()
            .Take(3)
            .Aggregate((a, b) => a * b);
    }

    public long PartTwo(string input)
    {
        var points = input.Split('\n').Select(line =>
        {
            var parts = line.Split(',');
            return new Point3D(int.Parse(parts[0]), int.Parse(parts[1]), int.Parse(parts[2]));
        }).ToList();


        var visitedPairs = new HashSet<Tuple<Point3D, Point3D>>();
        
        var circuits = new HashSet<ISet<Point3D>>();
        var singleCount = 0;

        int i = 0;
        while (true)
        {
            var pair = FindClosestUnconnectedPair(points, visitedPairs);

            pair.Item1.Connect(pair.Item2);
            
            // Check if we are finished
            singleCount = 0;
            circuits.Clear();
            foreach (var point in points)
            {
                if (point.Circuit != null)
                {
                    circuits.Add(point.Circuit);
                }
                else
                {
                    singleCount++;
                }
            }
            
            Console.WriteLine($"Iteration {i++}, {circuits.Count} circuits, {singleCount} singles remaining");
            if (circuits.Count == 1 && singleCount == 0)
            {
                // Finished
                return (long)pair.Item1.X * pair.Item2.X;
            }
        }
    }

    private static Tuple<Point3D, Point3D> FindClosestUnconnectedPair(
        List<Point3D> points,
        HashSet<Tuple<Point3D, Point3D>> visitedPairs)
    {
        var smallestDistance = double.MaxValue;
        Tuple<Point3D, Point3D>? closest = null;
        for (var i = 0; i < points.Count; i++)
        {
            for (var j = i + 1; j < points.Count; j++)
            {
                var dist = points[i].EuclideanDistance(points[j]);
                if (dist < smallestDistance)
                {
                    var tuple = NormalizedTuple(points[i], points[j]);
                    if (!visitedPairs.Contains(tuple))
                    {
                        smallestDistance = dist;
                        closest = tuple;
                    }
                }
            }
        }

        if (closest == null)
        {
            throw new Exception("Failed to find unConnected pair");
        }

        visitedPairs.Add(closest);
        return closest;
    }

    private static Tuple<Point3D, Point3D> NormalizedTuple(Point3D a, Point3D b)
    {
        int compare = a.CompareTo(b);
        if (compare == 1)
        {
            return new Tuple<Point3D, Point3D>(a, b);
        }
        else if (compare == -1)
        {
            return new Tuple<Point3D, Point3D>(b, a);
        }
        else
        {
            return new Tuple<Point3D, Point3D>(a, b);
        }
    }

    public class Point3D(int x, int y, int z) : IComparable<Point3D>
    {
        public int X { get; init; } = x;
        public int Y { get; init; } = y;
        public int Z { get; init; } = z;

        public ISet<Point3D>? Circuit { get; private set; } = null;
        
        /**
         * Returns a hashSet if a new circuit
         */
        public void Connect(Point3D other)
        {
            if (other == this)
            {
                throw new ArgumentException("Cannot connect to self");
            }

            if (Circuit == null && other.Circuit == null)
            {
                // New circuit containing both
                Circuit = new HashSet<Point3D>();
                Circuit.Add(this);
                Circuit.Add(other);
                other.Circuit = Circuit;
            }
            else if (Circuit != null && other.Circuit != null)
            {
                // Merge circuits
                if (Circuit != other.Circuit)
                {
                    Circuit.UnionWith(other.Circuit);
                    foreach (var point in other.Circuit)
                    {
                        // Update merged points circuit
                        point.Circuit = Circuit;
                    }
                }
                else
                {
                    // No-op, same circuit
                }
            }
            else if (Circuit != null)
            {
                // Other's circuit is null
                Circuit.Add(other);
                other.Circuit = Circuit;
            }
            else if (other.Circuit != null)
            {
                // This circuit is null
                other.Circuit.Add(this);
                Circuit = other.Circuit;
            }
            else
            {
                throw new ArgumentException("Impossible scenario, multi-threaded access?");
            }
        }

        public bool IsConnectedTo(Point3D other)
        {
            return Circuit?.Contains(other) ?? false;
        }

        public double EuclideanDistance(Point3D other)
        {
            return Math.Sqrt(
                Math.Pow(X - other.X, 2) +
                Math.Pow(Y - other.Y, 2) +
                Math.Pow(Z - other.Z, 2));
        }

        public override string ToString()
        {
            return
                $"Point3D({X},{Y},{Z}) {(Circuit == null ? "Unconnected" : $"{Circuit.Count} (#{Circuit.GetHashCode()})")}";
        }

        public int CompareTo(Point3D? other)
        {
            if (other == null) return 1;
            
            var xComparison = X.CompareTo(other.X);
            if (xComparison != 0) return xComparison;
            
            var yComparison = Y.CompareTo(other.Y);
            if (yComparison != 0) return yComparison;
            
            return Z.CompareTo(other.Z);
        }
    }
}