


//Methods
// metod för att printa menyn
static void PrintMenu()
{
    Console.WriteLine("Välj mellan dessa menyalternativ:");
    Console.WriteLine("1. Skriv hälsning");
    Console.WriteLine("2. Skriv ut ett slumptal");
    Console.WriteLine("3. Kolla myndighetsålder");
    Console.WriteLine("e. Avsluta");



}

static void GetTerminalReady(string title)
{
    Console.Clear();
    Console.Title = title;

}

static int ReadIntFromTerminal(string info)
{
    Console.WriteLine("\n" + info);
    string input = Console.ReadLine() ?? "1";

    return int.Parse(input);
}





static int RandomNumber()
{
    Random random = new Random();

    return random.Next(10, 21);


}

static string CheckIfAdult(int age)
{

    if (age < 18)
    {
        return "Du är inte myndig";
    }
    else
    {
        return "Grattis - du är myndig";
    }




}




PrintMenu();





// Methods
// metod för att printa menyn
// metod för kolla om myndig från övning 3

// Setup

static void Run()
{

    GetTerminalReady("MENY");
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
                break;
            case "2":
                Console.WriteLine("Du har valt menyval 2" + RandomNumber());
                break;
            case "3":
                string message = "Du har valt menyval 3" + CheckIfAdult(ReadIntFromTerminal("Vilken är din ålder?"));
                Console.WriteLine("\n" + message);
                break;
            case "e":
                Console.WriteLine("\nDu har valt att avsluta! Hej då!");
                break;
            default:
                Console.WriteLine("Ogiltigt menyval");
                break;
        }

    }
}
Run();



// Variabeldeklarationer

// Menu
// Kör till användaren matar in ett "e", då stoppas iterationen
// Skriv ut menyn

// Input
// Läs in menyvalet

// Do stuff
// Välj en switch som gör
// menyval 1. skriver ut "Hej på dig!"
// menyval 2 skriver ut ett slumptal mellan 10 och 20
// menyval 3 anropar metoden vi gjorde i övning 3, CheckIfAdult()
// menyval e avslutar programmet
// default, skriver ut menyn igen

// Exit message
