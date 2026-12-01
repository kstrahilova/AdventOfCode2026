using Challenges.Solutions;

Console.WriteLine("Advent of Code 2026");

string result = "";

if (args.Length > 0)
{
    var command = args[0];
    // Got an argument so treat as custom command

    try
    {
        switch (command)
        {
            case "1":
                result = Day1.Solve();
                break;
            case "2":
                result = Day2.Solve();
                break;
        }
    }
    catch
    {
        Console.WriteLine($"Command {command} failed");
        throw;
    }
    Console.WriteLine($"Result for {command} is {result}");
}
else
{
    Console.WriteLine("No challenge day was provided, none was run");
}
