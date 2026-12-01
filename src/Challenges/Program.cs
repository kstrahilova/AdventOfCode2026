using Challenges.Solutions;

Console.WriteLine("Advent of Code 2026");

string result = "";

if (args.Length > 0)
{
    var command = args[0];
    var inputFolder = args.Contains("test-input") ? "TestInput" : "Input";
    var partTwo = args.Contains("part-two");

    try
    {
        switch (command)
        {
            case "1":
                result = Day1.Solve(inputFolder, partTwo);
                break;
            case "2":
                result = Day2.Solve(inputFolder, partTwo);
                break;
        }
    }
    catch
    {
        Console.WriteLine($"Command {command} failed");
        throw;
    }
    Console.WriteLine($"Result for day {command} is {result}");
}
else
{
    Console.WriteLine("No challenge day was provided, none was run");
}
