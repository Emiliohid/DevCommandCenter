namespace DevCommandCenter.Verktyg;

public static class InputReader
{
    public static int ReadInt(string message)
    {
        while (true)
        {
            Console.Write(message);

            string input =
                Console.ReadLine() ?? "";

            if (int.TryParse(input, out int value))
            {
                return value;
            }

            ConsoleHelper.WriteError(
                "Ange ett giltigt heltal.");
        }
    }

    public static string ReadRequiredString(
        string message)
    {
        while (true)
        {
            Console.Write(message);

            string input =
                Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            ConsoleHelper.WriteError(
                "Värdet får inte vara tomt.");
        }
    }

    public static string ReadString(string message)
    {
        Console.Write(message);

        return Console.ReadLine()?.Trim() ?? "";
    }
}
