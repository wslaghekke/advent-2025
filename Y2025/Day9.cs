namespace Advent.Y2025;

public class Day9 : IDay
{
    public long PartOne(string input)
    {
        var tiles = input.Split('\n').Select(line =>
        {
            var parts = line.Split(',');
            return new Tuple<long, long>(long.Parse(parts[0]), long.Parse(parts[1]));
        }).ToList();

        var largestArea = 0L;
        for (var i = 0; i < tiles.Count; i++)
        {
            for (var j = i + 1; j < tiles.Count; j++)
            {
                var width = Math.Abs(tiles[i].Item1 - tiles[j].Item1) + 1;
                var height = Math.Abs(tiles[i].Item2 - tiles[j].Item2) + 1;
                var surfaceArea = width * height;
                if (surfaceArea > largestArea)
                {
                    largestArea = surfaceArea;
                }
            }
        }

        return largestArea;
    }

    public long PartTwo(string input)
    {
        var tiles = input.Split('\n').Select(line =>
        {
            var parts = line.Split(',');
            return new Point(long.Parse(parts[0]), long.Parse(parts[1]));
        }).ToList();

        // Precompute polygon edges
        var polyEdges = new List<(Point, Point)>();
        for (int i = 0; i < tiles.Count; i++)
        {
            polyEdges.Add((tiles[i], tiles[(i + 1) % tiles.Count]));
        }

        long largestArea = 0;
        for (var i = 0; i < tiles.Count; i++)
        {
            for (var j = i + 1; j < tiles.Count; j++)
            {
                long dx = Math.Abs(tiles[i].X - tiles[j].X);
                long dy = Math.Abs(tiles[i].Y - tiles[j].Y);
                long width = dx + 1;
                long height = dy + 1;
                long surfaceArea = width * height;
                
                if (surfaceArea > largestArea)
                {
                    long minX = Math.Min(tiles[i].X, tiles[j].X);
                    long maxX = Math.Max(tiles[i].X, tiles[j].X);
                    long minY = Math.Min(tiles[i].Y, tiles[j].Y);
                    long maxY = Math.Max(tiles[i].Y, tiles[j].Y);
                    
                    var rect = new Point[]
                    {
                        new Point(minX, minY),
                        new Point(maxX, minY),
                        new Point(maxX, maxY),
                        new Point(minX, maxY)
                    };
                    
                    if (IsRectangleInsideOutline(rect, tiles, polyEdges, minX, maxX, minY, maxY))
                    {
                        largestArea = surfaceArea;
                    }
                }
            }
        }

        return largestArea;
    }

    private static Point[] MakeRect(
        Point cornerOne,
        Point cornerTwo
    )
    {
        // Create rectangle from two opposite corners
        long minX = Math.Min(cornerOne.X, cornerTwo.X);
        long maxX = Math.Max(cornerOne.X, cornerTwo.X);
        long minY = Math.Min(cornerOne.Y, cornerTwo.Y);
        long maxY = Math.Max(cornerOne.Y, cornerTwo.Y);
        
        return new Point[]
        {
            new Point(minX, minY), // Top-left
            new Point(maxX, minY), // Top-right
            new Point(maxX, maxY), // Bottom-right
            new Point(minX, maxY)  // Bottom-left
        };
    }

    private static bool IsRectangleInsideOutline(
        Point[] rectCorners,
        List<Point> outlinePoints,
        List<(Point, Point)> polyEdges,
        long minX, long maxX, long minY, long maxY)
    {
        // Check if all rectangle corners are inside (or on) the polygon
        foreach (var corner in rectCorners)
        {
            if (!IsPointInOrOnPolygon(corner, outlinePoints, polyEdges))
                return false;
        }

        // Check if rectangle edges cross polygon edges (not just touch)
        if (EdgesIntersect(rectCorners, polyEdges))
            return false;

        return true;
    }

    // Ray casting algorithm - point inside polygon
    private static bool IsPointInPolygon(Point point, List<Point> polygon)
    {
        bool inside = false;
        int n = polygon.Count;

        Point p1 = polygon[0];
        for (int i = 1; i <= n; i++)
        {
            Point p2 = polygon[i % n];

            if (point.Y > Math.Min(p1.Y, p2.Y))
            {
                if (point.Y <= Math.Max(p1.Y, p2.Y))
                {
                    if (point.X <= Math.Max(p1.X, p2.X))
                    {
                        if (p1.Y != p2.Y)
                        {
                            // Use double for accurate intersection calculation
                            double xIntersection = (double)(point.Y - p1.Y) * (p2.X - p1.X) /
                                (p2.Y - p1.Y) + p1.X;

                            if (p1.X == p2.X || point.X <= xIntersection)
                                inside = !inside;
                        }
                    }
                }
            }

            p1 = p2;
        }

        return inside;
    }

    // Check if point is inside OR on the boundary
    private static bool IsPointInOrOnPolygon(Point point, List<Point> polygon, List<(Point, Point)> polyEdges)
    {
        // First check if point is ON the boundary
        if (IsPointOnBoundary(point, polyEdges))
            return true;

        // Then check if inside
        return IsPointInPolygon(point, polygon);
    }

    // Check if point lies on any edge of the polygon
    private static bool IsPointOnBoundary(Point point, List<(Point, Point)> polyEdges)
    {
        foreach (var (p1, p2) in polyEdges)
        {
            if (IsPointOnSegment(point, p1, p2))
                return true;
        }

        return false;
    }

    // Check if point is on line segment
    private static bool IsPointOnSegment(Point point, Point segStart, Point segEnd)
    {
        // Check if point is collinear with segment
        long crossProduct = (point.Y - segStart.Y) * (segEnd.X - segStart.X) -
                              (point.X - segStart.X) * (segEnd.Y - segStart.Y);

        if (crossProduct != 0)
            return false; // Not collinear

        // Check if point is within segment bounds
        long minX = segStart.X < segEnd.X ? segStart.X : segEnd.X;
        long maxX = segStart.X > segEnd.X ? segStart.X : segEnd.X;
        long minY = segStart.Y < segEnd.Y ? segStart.Y : segEnd.Y;
        long maxY = segStart.Y > segEnd.Y ? segStart.Y : segEnd.Y;
        
        return point.X >= minX && point.X <= maxX &&
               point.Y >= minY && point.Y <= maxY;
    }

    // Check if rectangle edges intersect with polygon edges
    private static bool EdgesIntersect(
        Point[] rectCorners,
        List<(Point, Point)> polyEdges)
    {
        // Rectangle edges: bottom-left to bottom-right, bottom-right to top-right, etc.
        var rectEdges = new (Point, Point)[4]
        {
            (rectCorners[0], rectCorners[1]),
            (rectCorners[1], rectCorners[2]),
            (rectCorners[2], rectCorners[3]),
            (rectCorners[3], rectCorners[0])
        };

        for (int i = 0; i < polyEdges.Count; i++)
        {
            var polyEdge = polyEdges[i];
            for (int j = 0; j < 4; j++)
            {
                if (LineSegmentsIntersect(polyEdge.Item1, polyEdge.Item2,
                        rectEdges[j].Item1, rectEdges[j].Item2))
                    return true;
            }
        }

        return false;
    }

    // Check if two line segments intersect
    private static bool LineSegmentsIntersect(
        Point p1, Point p2, Point p3, Point p4)
    {
        double d = (double)(p2.X - p1.X) * (p4.Y - p3.Y) - (double)(p2.Y - p1.Y) * (p4.X - p3.X);

        if (Math.Abs(d) < 1e-10)
            return false; // Parallel or collinear

        double t = ((double)(p3.X - p1.X) * (p4.Y - p3.Y) - (double)(p3.Y - p1.Y) * (p4.X - p3.X)) / d;
        double u = ((double)(p3.X - p1.X) * (p2.Y - p1.Y) - (double)(p3.Y - p1.Y) * (p2.X - p1.X)) / d;

        // Segments intersect (strict intersection, not just touching at endpoints)
        return t > 1e-10 && t < 1 - 1e-10 && u > 1e-10 && u < 1 - 1e-10;
    }

    private static void DrawPolygonToSvg(List<Point> points, string filename = "polygon.svg")
    {
        if (points.Count < 2) return;
        
        // Find bounds
        double minX = points.Min(p => p.X);
        double maxX = points.Max(p => p.X);
        double minY = points.Min(p => p.Y);
        double maxY = points.Max(p => p.Y);
        
        // Add padding (percentage-based for viewBox)
        double padding = 20;
        double width = maxX - minX + 2 * padding;
        double height = maxY - minY + 2 * padding;
        
        // Build SVG with viewBox for responsive scaling
        var svg = new System.Text.StringBuilder();
        svg.AppendLine($"<svg viewBox=\"0 0 {width} {height}\" background=\"black\" xmlns=\"http://www.w3.org/2000/svg\" style=\"width: 100%; height: 100vh;\">");
        
        // Create polygon points string (transform coordinates)
        var pointsStr = string.Join(" ", points.Select(p => 
            $"{p.X - minX + padding},{p.Y - minY + padding}"));
        
        svg.AppendLine($"  <polygon points=\"{pointsStr}\" fill=\"#567D30\" stroke=\"#355829\" stroke-width=\"2\"/>");
        
        // Draw dots at each point
        foreach (var p in points)
        {
            svg.AppendLine($"  <circle cx=\"{p.X - minX + padding}\" cy=\"{p.Y - minY + padding}\" r=\"3\" fill=\"red\"/>");
        }
        
        svg.AppendLine("</svg>");
        
        File.WriteAllText(filename, svg.ToString());
        Console.WriteLine($"Polygon saved to {filename}");
    }

    // Simple Point struct
    public struct Point
    {
        public long X { get; set; }
        public long Y { get; set; }

        public Point(long x, long y)
        {
            X = x;
            Y = y;
        }
    }
}