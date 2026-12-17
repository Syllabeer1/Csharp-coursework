namespace MenuApp2.src;

public class Menu
{
    private void PrintMenu()
    {
        Console.WriteLine("Välj mellan dessa menyalternativ:");
        Console.WriteLine("1. Skriv hälsning");
        Console.WriteLine("2. Skriv ut en slumptal mellan 10 och 20");
        Console.WriteLine("3. Kolla myndighetsålder");
        Console.WriteLine("e. Avsluta");

    }

    public void Run()
    {
        // Setup
        Helpers.GetTerminalReady("MENY"); // anrop direkt på klassen med statiska metoder
        string choice = "";

        while (choice != "e")
        {
            PrintMenu();
            Console.WriteLine("\nDitt val: ");
            choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    Console.WriteLine("\nHej på dig!\n");
                    AsciiArt.PrintDie(1);
                    AsciiArt.PrintDie(6);
                    break;
                case "2":
                    Console.WriteLine("\nRandom value: " + Helpers.GetRandomNumberFrom10To20());
                    break;
                case "3":
                    string message = Helpers.CheckIfAdult(Helpers.ReadIntFromTerminal("Vilken är din ålder?"));
                    Console.WriteLine("\n" + message);
                    break;
                case "4":
                    Console.WriteLine("\n Temperaturen just nu! " + Helpers.PrintDateAndTime());
                    break;
                case "e":
                    Console.WriteLine("\nDu har valt att avsluta! Hej då!");
                    break;
                default:
                    Console.WriteLine("Ogiltligt menyval");
                    break;
            }
        }
    }
}
