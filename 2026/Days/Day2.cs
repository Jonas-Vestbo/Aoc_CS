namespace _2026.Days;

public class Day2 : IDay
{
    public int Number => 2;

    public const int limit = 6;
    public Dictionary<char, int> values = new Dictionary<char, int>(){
        {'r', 0},
        {'o', 1},
        {'y', 2},
        {'g', 3},
        {'b', 4},
        {'v', 5},
    };

    public object Part1(string input)
    {
        char[] waypoint = input.ToCharArray();
        char currentPos = 'r';
        int walked = 0;

        foreach(var checkPoint in waypoint)
        {
            Console.WriteLine($"Currently at {currentPos}");
            if (!char.IsAsciiLetter(checkPoint)) continue;
            char nextPos = checkPoint;
            walked += CalculateDistance(currentPos, nextPos);
            currentPos = nextPos;
            Console.WriteLine($"Total walked: {walked}");
        }

        return walked;
    }

    public object Part2(string input)
    {
        List<char> waypoint = [.. input];
        char currentPos = 'r';
        int walked = 0;

        walk(ref waypoint, currentPos, ref walked);

        return walked;
    }

    private void walk(ref List<char> waypoint, char currentPos, ref int walked)
    {
        if (waypoint.Count == 1) return;
        char nextPos = '0';
        int longest = 0;

        foreach (var checkPoint in waypoint)
        {
            Console.WriteLine($"Current longest: {nextPos}:{longest}");
            if (!char.IsAsciiLetter(checkPoint)) continue;
            var check = CalculateDistance(currentPos, checkPoint);
            if (check > longest){
                Console.WriteLine($"New next position, {checkPoint}:{check}");
                longest = check;
                nextPos = checkPoint;
            }
        }

        walked += longest;
        waypoint.Remove(nextPos);

        walk(ref waypoint, nextPos, ref walked);
    }

    private int CalculateDistance(char currentPos, char nextPos)
    {
            Console.WriteLine($"Distance between {currentPos} and {nextPos}");
            if ((values[nextPos] - values[currentPos]) == 0)
            {
                Console.WriteLine("6");
                return 6;
            }
            else if ((values[nextPos] - values[currentPos]) < 0)
            {
                Console.WriteLine($"{6 + (values[nextPos] - values[currentPos])}");
                return 6 + (values[nextPos] -values[currentPos]);
            } else {
                Console.WriteLine($"{values[nextPos] - values[currentPos]}");
                return values[nextPos] - values[currentPos];
            }
    }
}


