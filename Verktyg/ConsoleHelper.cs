namespace DevCommandCenter.Verktyg;

public static class ConsoleHelper
{
    public static void ShowHeader(string title)
    {
        Console.Clear();

        string line =
            new('=', Math.Max(title.Length, 25));

        Console.WriteLine(line);
        Console.WriteLine(title.ToUpper());
        Console.WriteLine(line);
        Console.WriteLine();
    }

    public static void WriteSuccess(string message)
    {
        Console.ForegroundColor =
            ConsoleColor.Green;

        Console.WriteLine(message);

        Console.ResetColor();
    }

    public static void WriteError(string message)
    {
        Console.ForegroundColor =
            ConsoleColor.Red;

        Console.WriteLine(message);

        Console.ResetColor();
    }

    public static void WriteInfo(string message)
    {
        Console.ForegroundColor =
            ConsoleColor.Cyan;

        Console.WriteLine(message);

        Console.ResetColor();
    }

    public static void Pause()
    {
        Console.WriteLine();

        Console.WriteLine(
            "Tryck på valfri tangent för att fortsätta...");

        Console.ReadKey(true);
    }
}
