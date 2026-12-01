using System.Text;

namespace Advent.Y2025;

public class Day6: IDay
{
    public long PartOne(string input)
    {
        var lines = input.Split('\n');

        var problems = new List<MathProblem>();
        var result = 0L;
        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (i == 0)
            {
                problems.AddRange(parts.Select(part => new MathProblem(long.Parse(part))));
            }
            else if (i  == lines.Length - 1)
            {
                result += parts.Select((t, j) => problems[j].Calculate(t[0])).Sum();
            }
            else
            {
                for (var j = 0; j < parts.Length; j++)
                {
                    problems[j].AddNumber(long.Parse(parts[j]));
                }
            }
        }

        return result;
    }

    public long PartTwo(string input)
    {
        var lines = input.Split('\n');

        var problems = new List<CephalopodsMathProblem>();
        string firstLine = lines[0];
        int startIndex = 0;
        for (var i = 0; i < firstLine.Length; i++)
        {
            // Check if all rows have space in column
            if (lines.All(line => line[i] == ' '))
            {
                // End of part, add part and move onto next
                problems.Add(new CephalopodsMathProblem(firstLine.Substring(startIndex, i - startIndex)));
                // Next startIndex is after this space
                startIndex = i + 1;
            }
        }
        problems.Add(new CephalopodsMathProblem(firstLine.Substring(startIndex, firstLine.Length - startIndex)));

        // var problems = lines[0]
        //     .Split(' ', StringSplitOptions.RemoveEmptyEntries)
        //     .Select(part => new CephalopodsMathProblem(part))
        //     .ToArray();
        
        var result = 0L;
        for (var i = 1; i < lines.Length; i++)
        {
            int offset = 0;
            for (var j = 0; j < problems.Count; j++)
            {
                string subStr = lines[i].Substring(offset, problems[j].RowLength);
                if (i == lines.Length - 1)
                {
                    // TODO: Operator
                    char op = subStr.Trim()[0];
                    result += problems[j].Calculate(op);
                }
                else
                {
                    problems[j].AddRow(subStr);
                }

                offset += subStr.Length + 1;
            }
        }

        return result;
    }

    class CephalopodsMathProblem(string initialRow)
    {
        public int RowLength => initialRow.Length;
        private List<string> rows = [initialRow];
        private long result = 0;
        private char operation;

        public void AddRow(string row)
        {
            rows.Add(row);
        }

        public IEnumerable<long> Numbers()
        {
            var numberCount = rows.Max(row => row.Length);
            var numberBuilder = new StringBuilder();
            for (int i = RowLength - 1; i >= 0; i--)
            {
                numberBuilder.Clear();
                
                foreach (var row in rows)
                {
                    if (row[i] != ' ')
                    {
                        numberBuilder.Append(row[i]);
                    }
                }
                
                yield return long.Parse(numberBuilder.ToString());
            }
        }
        
        public long Calculate(char op)
        {
            operation = op;
            switch (operation)
            {
                case '+':
                {
                    result = Numbers().Sum();
                    break;
                }
                case '*':
                {
                    result = Numbers().Aggregate((x, y) => x * y);
                    break;
                }
            }
            
            return result;
        }
    }

    class MathProblem(long initialNumber)
    {
        private List<long> numbers = [initialNumber];
        private long result = 0;
        private char operation;

        public void AddNumber(long number)
        {
            numbers.Add(number);
        }

        public long Calculate(char op)
        {
            operation = op;
            switch (operation)
            {
                case '+':
                {
                    result = numbers.Sum();
                    break;
                }
                case '*':
                {
                    result = numbers.Aggregate((x, y) => x * y);
                    break;
                }
            }
            
            return result;
        }
        
    }
}