class program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("Välkommen till hotell Blåklockan!");
            Console.WriteLine("---------------------------------");
            Console.WriteLine("------------- MENY ------------");
            Console.WriteLine("1.Boka   2.Checka in/ut  3.Avboka    4.Recension");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    //Boka
                    break;

                case "2":
                    // Checka in/ut
                    break;

                case "3":
                    //Avboka
                    break;

                case "4":
                    //recension
                    break;
            }
        }
    }
}
