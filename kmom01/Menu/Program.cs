using System.Runtime.CompilerServices;
using System.Linq; // För att kunna verifiera personnummer
[assembly: InternalsVisibleTo("Menu.Tests")]


static void PrintMenu()
{
    Console.WriteLine("Välj mellan dessa menyalternativ:");
    Console.WriteLine("1. Skriv hälsning");
    Console.WriteLine("2. Celsius till Fahrenheit konverterare");
    Console.WriteLine("3. Upprepa bokstäver");
    Console.WriteLine("4. Skapa akronym");
    Console.WriteLine("5. Summa och medelvärde");
    Console.WriteLine("6. Social security verifier");
    Console.WriteLine("e. Avsluta");



}

static void GetTerminalReady(string title)
{
    Console.Clear();
    Console.Title = title;

}

static void PrintInfoAboutCsharp()
{
    Console.WriteLine("\n C# är ett modernt och kraftfullt programmeringsspråk utvecklat av Microsoft. Det används för att skapa appar, spel och webbtjänster. Språket är objektorienterat och relativt lätt att lära sig. Språket är skrivet av en dansk vid namn Anders.\n");

}


static double ReadDoubleFromTerminal(string info)
{
    Console.WriteLine(info);
    string input = Console.ReadLine() ?? "1";

    return double.Parse(input);
}



static double ConvertCelsiusToFahrenheit(double tempCelsius)
{

    double FahrenTemp = tempCelsius * 9 / 5 + 32;

    return Math.Ceiling(FahrenTemp * 100) / 100;


}

static string RepeatLetters()

{

    Console.WriteLine("Skriv in ett ord!");

    string word = Console.ReadLine() ?? "1";
    int counter = 0;
    string final_word = "";

    foreach (char letter in word)
    {

        for (int i = 0; i <= counter; i++)
        {
            final_word += letter;


        }
        counter++;
        final_word += "-";
    }


    return final_word.TrimEnd('-');

}



static string CreateAcronym()

{
    Console.WriteLine("Skriv in så många namn som du vill, Stora bokstäver sparas till ett akronym!");
    string name = Console.ReadLine() ?? "1";
    string acronym = "";

    foreach (char letter in name)
    {
        if ("QWERTYUIOPÅASDFGHJKLÖÄZXCVBNM".Contains(letter))
        {
            acronym += letter;

        }
    }

    return acronym;

}

static string CountSumAndAverage()

{
    Console.WriteLine("Hej! Mata in så många tal du vill, när du är klar skriver du 'klar' så får du summan och medelvärdet på samtliga tal");

    string input = "";
    double sum = 0;
    int counter = 0;
    string resultavg = "";



    while (input != "klar")
    {
        input = Console.ReadLine() ?? "";
        if (input == "klar")
        {
            break;

        }
        sum += double.Parse(input);
        counter++;
    }

    double average = sum / counter;

    if (average % 1 == 0)
    {
        resultavg = $"{average:F0}";
    }
    else
    {
        resultavg = $"{average:F2}";
    }



    return $"Summan={sum} och medelvärdet={resultavg}";
}

static bool ValidateSsn()

{
    int total = 0;
    Console.WriteLine("Enter personnummer, 10 numbers please");

    string socialSN = Console.ReadLine() ?? "";

    socialSN = socialSN.Replace("-", "");

    if (socialSN.Length != 10 || !socialSN.All(char.IsDigit))
    {
        return false;
    }
    else
    {

        for (int i = 0; i < 10; i += 2)
        {
            int number1 = int.Parse(socialSN[i].ToString());
            number1 *= 2;

            if (number1 > 9)
            {
                number1 = (number1 / 10) + (number1 % 10);
            }
            total += number1;
        }
        for (int i2 = 1; i2 < 10; i2 += 2)
        {
            int number2 = int.Parse(socialSN[i2].ToString());
            total += number2;
        }
        if (total % 10 == 0)
        {
            return true;
        }
        else
        {
            return false;
        }


    }


}



PrintMenu();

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
                Console.WriteLine("Du har valt menyval 1");
                PrintInfoAboutCsharp();
                break;
            case "2":
                Console.WriteLine("\nVad är temperaturen i Celsius just nu? ");
                double input = ReadDoubleFromTerminal("Ange temperatur: ");
                double fahrenTemperature = ConvertCelsiusToFahrenheit(input);
                Console.WriteLine(Math.Round(fahrenTemperature, 2) + " Är temperaturen i Fahrenheit just nu");
                break;
            case "3":
                string word = RepeatLetters();
                Console.WriteLine(word);
                break;
            case "4":
                string acronym = CreateAcronym();
                Console.WriteLine(acronym);
                break;
            case "5":
                string result = CountSumAndAverage();
                Console.WriteLine("output:" + result);
                break;
            case "6":
                bool isValid = ValidateSsn();
                if (isValid)
                {
                    Console.WriteLine("Valid");
                }
                else
                {
                    Console.WriteLine("Not valid");
                }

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




//Menyval 6: Metodnamn: Bool ValidateSsn()

// Hälsningsfras som ber användaren mata in personnummer

// Behöver ha en int total = 0 först;

// Input för att mata in perssonnummer, 10 siffror

// If-sats för att ta bort "-" omedelbart om det matas in. Villkoret ska även täcka ifall det är mer eller mindre än 10 stycken då ska det returna false direkt

// Om det är 10 tecken så ska det räknas ut vida Luhn-algoritmen. Det gör vi med 2 for-loopar, 

// en för varannan tecken for (int 1 = 0; i <= 10; i+=2) --> uträkning och för den andra for (int i = 1; i < 9; i++). Om något tal som multipliceras med 2 blir större än 9 så ska det ersättas med dess siffersumma (if sats)

// Det är totalen som ska returnas. om det är 







