internal static class ConsoleInputReader
{
    //Handles text for other methods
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

            Console.WriteLine("Du måste fylla i alla fält innan du går vidare");
        }
    }

    //Ask for and return datetime
    public static DateTime ReadDateTime(string prompt)
    {
        while (true)
        {
            string text = ReadLine(prompt);
            bool ok = DateTime.TryParse(text, out DateTime date);
            if (ok)
            {
                return date;
            }

            Console.WriteLine("Ogiltigt datum, försök igen (ÅÅÅÅ-MM-DD)");
        }
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            string text = ReadLine(prompt);
            int.TryParse(text, out int number);
            if (number > 0)
            {
                return number;
            }

            Console.WriteLine("Du måste ange ett nummer som är minst 1.");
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
        Console.WriteLine();
        Console.WriteLine("---- Tryck på valfri tangent för att fortsätta ----");
        Console.ReadKey();
    }

    public static bool ReadYesOrNo(string prompt)
    {
        while (true)
        {
            string text = ReadLine(prompt + " (j/n): ");

            if (text == "j" || text == "J")
            {
                return true;
            }

            if (text == "n" || text == "N")
            {
                return false;
            }

            Console.WriteLine("Var god välj j eller n.");
        }
    }
}
