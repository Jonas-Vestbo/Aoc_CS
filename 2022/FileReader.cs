using System.Collections;

namespace _2022;

public static class FileReader
{
    public static IEnumerator GetEnumerator(string filePath)
    {
        try
        {
            var lines = File.ReadAllLines(filePath);
            return lines.GetEnumerator();
        }
        catch (IOException)
        {
            Console.WriteLine("Could not find file");
            throw;
        }
    }
}


