namespace _2022.Days;
public interface IDay
{
    int Number { get; }
    object Part1(byte[] input);
    object Part2(byte[] input);
}


