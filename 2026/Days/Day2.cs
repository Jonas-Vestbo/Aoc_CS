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

        foreach (var checkPoint in waypoint)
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

        List<char> sorted = waypoint.OrderByDescending(w => CalculateDistance('r', w)).ToList();

        char currentPos = 'r';
        int walked = 0;
        foreach (var point in sorted)
        {
            walked += CalculateDistance(currentPos, point);
            currentPos = point;
        }
        return walked;
    }

    private int CalculateDistance(char currentPos, char nextPos)
    {
        if (!char.IsAsciiLetter(nextPos)) return 0;
        int current = values[currentPos];
        int next = values[nextPos];
        if ((next - current) == 0)
        {
            return 6;
        }
        else if ((next - current) < 0)
        {
            return limit + (next - current);
        }
        else
        {
            return next - current;
        }
    }
}


