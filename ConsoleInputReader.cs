internal static class ConsoleInputReader
{
    //Return text or whitespace if null
    private static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        string? text = Console.ReadLine();

        if (text == null)
        {
            return "";
        }

        return text.Trim();
    }

    //For input where null or whitespace is not okay
    public static string ReadNonEmptyText(string prompt)
    {
        while (true)
        {
            string text = ReadLine(prompt);

            if (text != "")
            {
                return text;
            }

            Console.WriteLine("This field cannot be empty.");
        }
    }

    //If the need for returning null choose this
    public static string? ReadOptionalText(string prompt)
    {
        string text = ReadLine(prompt);
        if (text != "")
        {
            return text;
        }
        return null;
    }

    //Break to give user time to read
    public static void WaitForAnyKey()
    {
        Console.WriteLine("---- Press key to continue ----");
        Console.ReadKey();
    }
}
