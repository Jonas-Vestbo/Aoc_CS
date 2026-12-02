namespace _2022;

public static class Day1
{
    public static long Day1Part1()
    {
        var elfs = StructureElfs();

        var mostCalories = elfs.AsQueryable().Select(c => c.SumCalories()).OrderByDescending(e => e).First();

        Console.WriteLine(mostCalories);

        return mostCalories;
    }

    public static long Day1Part2()
    {
        var elfs = StructureElfs();

        var top3 = elfs.OrderByDescending(e => e.SumCalories()).Take(3);

        var sum = CalculateCalories(top3);

        Console.WriteLine(sum);

        return sum;
    }

    private static List<Elf> StructureElfs (){
        static void addElf(ref List<long> calories, List<Elf> elfs)
        {
            Console.WriteLine($"Adding {calories.Sum()} to elf");
            var elf = new Elf(calories);
            elfs.Add(elf);
            calories = [];
        }

        var lines = FileReader.GetEnumerator("./input/day1part1.txt");

        var calories = new List<long>();
        var elfs = new List<Elf>();
        var i = 1;
        while (lines.MoveNext())
        {
            if (!long.TryParse(lines.Current.ToString(), out var value))
            {
                addElf(ref calories, elfs);
            }

            calories.Add(value);
            i++;
        }

        addElf(ref calories, elfs);

        return elfs;
    }

    private static long CalculateCalories(IEnumerable<Elf> elfs)
        => elfs.Sum(c => c.SumCalories());

}

public record Elf(List<long> Calories)
{
    public long SumCalories()
    {
        long sum = 0;
        foreach (var colorie in Calories)
        {
            sum += colorie;
        }

        return sum;
    }
}
