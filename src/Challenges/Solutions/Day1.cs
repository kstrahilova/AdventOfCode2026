namespace Challenges.Solutions;
public class Day1
{
    public static string Solve(string inputFolder, bool partTwo)
    {
        var filePath = $"src/Challenges/{inputFolder}/Day1.txt";

        Dictionary<int, int> counts = [];
        
        StreamReader reader = File.OpenText(filePath);
        string? line;

        while (!string.IsNullOrEmpty(line = reader.ReadLine()))
        {
            int number = int.Parse(line);
            // Console.WriteLine($"Number {number}");
            if (counts.ContainsKey(number))
            {
                counts[number] += 1;
            }
            else
            {
                counts[number] = 1;
            }
        }

        var sorted = (from entry in counts orderby entry.Value descending select entry.Key).ToArray();
        var resultPt1 = sorted[0] * sorted[1] * sorted[2];
        var resultPt2 = sorted[^1] * sorted[^2] * sorted[^3];

        if (partTwo)
        {
            return resultPt2.ToString();
        }

        return resultPt1.ToString();
    } 
}