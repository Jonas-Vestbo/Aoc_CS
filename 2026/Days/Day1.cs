namespace _2026.Days;

public class Day1 : IDay
{
    public int Number => 1;

    public object Part1(string input){

        var occurences = GetOccurence(input).OrderByDescending(x => x.Value).Select(x => x.Key).ToArray();

        return occurences[0] * occurences[1] * occurences[2];
    }

    public object Part2(string input)
    {
        var occurences = GetOccurence(input).OrderBy(x => x.Value).Select(x => x.Key).ToArray();

        return occurences[0] * occurences[1] * occurences[2];
    }

    public Dictionary<int, int> GetOccurence(string input)
    {
        var occurences = new Dictionary<int,int>();
        var lines = input.Split('\n');

        foreach (var line in lines)
        {
            if (string.IsNullOrEmpty(line))continue;
             if (!int.TryParse(line, out var id)){
                 Console.WriteLine(line);
                 throw new IOException("Could not parse string to int");
             }

             if (!occurences.TryGetValue(id, out var numOfOccurences)){
                 occurences.Add(id, 1);
                 continue;
             }

             occurences[id] = numOfOccurences + 1;
        }
        return occurences;
    }
}


