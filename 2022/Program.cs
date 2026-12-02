using System.Diagnostics;
using _2022.Days;

var days = typeof(IDay).Assembly.GetTypes()
    .Where(t => typeof(IDay).IsAssignableFrom(t) && t is { IsClass: true, IsAbstract: false })
    .Select(t => (IDay)Activator.CreateInstance(t)!)
    .OrderBy(d => d.Number)
    .ToList();

var useExample = args.Contains("--example");
var dayArg = args.FirstOrDefault(a => int.TryParse(a, out _));

if (dayArg is not null)
    days = days.Where(d => d.Number == int.Parse(dayArg)).ToList();

if (days.Count == 0)
{
    Console.Error.WriteLine($"Day {dayArg} is not implemented.");
    return 1;
}


foreach (var day in days)
{
    var file = Path.Combine(AppContext.BaseDirectory, "Inputs",
        $"day{day.Number:D2}{(useExample ? ".example" : "")}.txt");
    if (!File.Exists(file))
    {
        Console.Error.WriteLine($"Missing input: {file}");
        continue;
    }

    var input = File.ReadAllBytes(file);
    Console.WriteLine($"--- Day {day.Number} ---");
    Run("Part 1", () => day.Part1(input));
    Run("Part 2", () => day.Part2(input));
}


static void Run(string label, Func<object> part)
{
    var sw = Stopwatch.StartNew();
    try
    {
        var result = part();
        Console.WriteLine($"{label}: {result}  ({sw.Elapsed.TotalMilliseconds:F2} ms)");
    }
    catch (NotImplementedException)
    {
        Console.WriteLine("Not implemented yet");
        return;
    }
}

return 0;
