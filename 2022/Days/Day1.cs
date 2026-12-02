using System.Buffers.Binary;

namespace _2022.Days;

public class Day1 : IDay
{
    public int Number => 1;

    public object Part1(byte[] input) => Get3Highest(input).part1;

    public object Part2(byte[] input) => Get3Highest(input).part2;

    private static (int part1, int part2) Get3Highest(byte[] input)
    {
        int highest = 0;
        int middle = 0;
        int lowest = 0;
        int calories = 0;

        int cursor = 0;
        ulong eightBytes = BinaryPrimitives.ReadUInt64LittleEndian(input);
        Console.WriteLine(eightBytes);

        // foreach (var line in input.EnumerateLines())
        // {
        //     if (line.IsEmpty)
        //     {
        //         Check(ref highest, ref middle, ref lowest, ref calories);
        //         continue;
        //     }
        //
        //     calories += Parse(line);
        // }
        //
        // Check(ref highest, ref middle, ref lowest, ref calories);

        return (highest, highest + lowest + middle);
    }

    private void Something(ReadOnlySpan<byte> bytes)
    {
    }

    private static int Parse(ReadOnlySpan<char> chars){
        int result = 0;
        foreach (var ch in chars)
        {
            result = (result * 10) + (ch - '0');
        }
        return result;
    }

    private static void Check(ref int highest, ref int middle, ref int lowest, ref int calories)
    {

        if (calories < lowest)
        {
            calories = 0;
            return;
        }
        if (calories < middle)
        {
            lowest = calories;
            calories = 0;
            return;
        }
        if (calories < highest)
        {
            lowest = middle;
            middle = calories;
            calories = 0;
            return;
        }
        lowest = middle;
        middle = highest;
        highest = calories;
        calories = 0;
        return;
    }
}
