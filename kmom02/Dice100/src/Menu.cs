using System;

namespace Dice100.src;

public class Menu
{
    public void PrintMenu()
    {
        Console.WriteLine("Välj mellan dessa menyalternativ:");
        Console.WriteLine("1. Spela spelet");
        Console.WriteLine("2. Skriv ut reglerna");
        Console.WriteLine("3. Avsluta");

    }

    public void PrintRules()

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




    public void Run()
    {
        // Setup
        string choice = "";

        while (choice != "3")
        {
            PrintMenu();
            Console.WriteLine("\nDitt val: ");
            choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                break;
                case "2":
                PrintRules();
                    break;
                case "3":
                    Console.WriteLine("\nDu har valt att avsluta! Hej då!");
                    break;
                default:
                    Console.WriteLine("Ogiltigt menyval");
                    break;
            }
        }
    }
}
