using System;
using System.Collections.Generic;


namespace Dice100.src;

public static class Menu
{
    public static void PrintMenu()
    {
        Console.WriteLine("Välj mellan dessa menyalternativ:");
        Console.WriteLine("1. Spela spelet");
        Console.WriteLine("2. Skriv ut reglerna");
        Console.WriteLine("3. Visa topplistan");
        Console.WriteLine("4. Avsluta");

    }

    public static void PrintRules()

    {

       Console.WriteLine("\nVälkommen till Dice100!");
       Console.WriteLine("Målet med spelet är att bli den första spelaren att nå 100 poäng.");
       Console.WriteLine("Spelet spelas med 5 tärningar.");
       Console.WriteLine("\nRegler:");

       Console.WriteLine("1. När det är din tur kastar du alla fem tärningarna samtidigt.");
       Console.WriteLine("2. Om ingen tärning visar 1 får du poäng motsvarande summan av tärningarnas värden.");
       Console.WriteLine("3. Poängen läggs till din tillfälliga poängsumma för rundan.");
       Console.WriteLine("4. Du kan välja att kasta alla fem tärningarna igen för att samla fler poäng.");
       Console.WriteLine("5. Du kan också välja att stanna och lägga till rundans poäng till din totalpoäng.");
       Console.WriteLine("6. Om någon av tärningarna visar 1 förlorar du alla poäng du samlat under den aktuella rundan.");
       Console.WriteLine("7. När rundan avslutas räknas antalet spelade rundor upp, oavsett om du stannar eller får en etta.");
       Console.WriteLine("8. Spelet fortsätter tills en spelare når minst 100 poäng.");
       Console.WriteLine("Lycka till!\n");
                


    }

    public static string GetInput (string message)
    {
        Console.Write(message);
        return Console.ReadLine() ?? "";

    }

    public static void PrintMessage(string message)
    {
        Console.WriteLine(message);
    }

    public static void PrintTopList()
    {
        List<string> results = FileHandler.GetTopList();

        Console.WriteLine("\nTopplistan för Dice100");
        Console.WriteLine("Antal rundor  Namn  Total poäng  Antal tärningssidor");

        foreach (string result in results)
        {
            string[] parts = result.Split(',');

            Console.WriteLine($"{parts[0],-14}{parts[1],-12}{parts[2],-14}{parts[3]}");
        }
    }


}
