namespace Advent.Y2026;

public class Day2 : IDay
{
    // roygbv

    public long PartOne(string input)
    {
        var counter = new DistCounter();
        foreach (var c in input)
        {
            counter.MoveTo(c);
        }

        return counter.GetDistance();
    }

    public long PartTwo(string input)
    {
        var counter = new FarMover(input);
        return counter.DoMove();
    }

    private class DistCounter
    {
        private char _current = 'r';
        private long _distance = 0;

        public long GetDistance()
        {
            return _distance;
        }

        public long MoveTo(char dest)
        {
            _distance += _current switch
            {
                'r' => dest switch
                {
                    'r' => 6,
                    'o' => 1,
                    'y' => 2,
                    'g' => 3,
                    'b' => 4,
                    'v' => 5,
                    _ => throw new ArgumentException()
                },
                'o' => dest switch
                {
                    'r' => 5,
                    'o' => 6,
                    'y' => 1,
                    'g' => 2,
                    'b' => 3,
                    'v' => 4,
                    _ => throw new ArgumentException()
                },
                'y' => dest switch
                {
                    'r' => 4,
                    'o' => 5,
                    'y' => 6,
                    'g' => 1,
                    'b' => 2,
                    'v' => 3,
                    _ => throw new ArgumentException()
                },
                'g' => dest switch
                {
                    'r' => 3,
                    'o' => 4,
                    'y' => 5,
                    'g' => 6,
                    'b' => 1,
                    'v' => 2,
                    _ => throw new ArgumentException()
                },
                'b' => dest switch
                {
                    'r' => 2,
                    'o' => 3,
                    'y' => 4,
                    'g' => 5,
                    'b' => 6,
                    'v' => 1,
                    _ => throw new ArgumentException()
                },
                'v' => dest switch
                {
                    'r' => 1,
                    'o' => 2,
                    'y' => 3,
                    'g' => 4,
                    'b' => 5,
                    'v' => 6,
                    _ => throw new ArgumentException()
                },
                _ => throw new ArgumentException()
            };
            _current = dest;
            return _distance;
        }
    }

    private class FarMover
    {
        private string _colors = "roygbv";
        private int _current = 0;

        private long _distance = 0;

        private int[] _charCnt;

        public FarMover(string input)
        {
            var charCnt = input.CountBy(c => c).ToDictionary();
            _charCnt =
            [
                charCnt.GetValueOrDefault('r', 0),
                charCnt.GetValueOrDefault('o', 0),
                charCnt.GetValueOrDefault('y', 0),
                charCnt.GetValueOrDefault('g', 0),
                charCnt.GetValueOrDefault('b', 0),
                charCnt.GetValueOrDefault('v', 0)
            ];
        }

        public long DoMove()
        {
            var hasMoved = false;
            do
            {
                for (int i = 6; i >= 0; i--)
                {
                    if (TryMove(i))
                    {
                        hasMoved = true;
                        break;
                    }
                    else
                    {
                        hasMoved = false;
                    }
                }
            } while (hasMoved);

            Console.WriteLine();

            return _distance;
        }

        private bool TryMove(int dist)
        {
            // check if we have step like that available
            var newCurrent = (_current + dist) % 6;
            if (_charCnt[newCurrent] > 0)
            {
                _charCnt[newCurrent]--;
                _distance += dist;
                _current = newCurrent;
                Console.Write(_colors[newCurrent]);
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}