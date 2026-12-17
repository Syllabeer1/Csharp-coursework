// Övning 1
// Create random class
Random random = new Random();

// Get random value from 1 (1 included) up to 101 (101 not included)
int number1 = random.Next(1, 101);
int number2 = random.Next(1, 101);

// Present the two random values
Console.WriteLine("\nFirst random value: " + number1);
Console.WriteLine("Second random value: " + number2);

// Övning 2
// Clean console och sätt titel
Console.Clear();
Console.Title = "Min första C# app";

// Input
Console.WriteLine("\nVilken är din ålder?");
string input = Console.ReadLine() ?? "1"; // input får defaultvärdet "1" om inget matas in
int age = int.Parse(input);

// Check age
string message;
if (age < 18)
{
    message = "Du är inte myndig";
}
else
{
    message = "Grattis - du är myndig";
}

// Present the result
Console.WriteLine("\n" + message);


// Övning 3
// Methods
static void GetTerminalReady(string title)
{
    Console.Clear();
    Console.Title = title;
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

// Input
GetTerminalReady("Min första C# app");
Console.WriteLine("\nVilken är din ålder?");
string input2 = Console.ReadLine() ?? "1"; // ta bort string om input redan är deklarerad
int age2 = int.Parse(input2); // ta bort int om age redan är deklarerad

// Call method
string message2 = CheckIfAdult(age2); // ta bort string om message redan är deklarerad

// Present the result
Console.WriteLine("\n" + message2);

// Övning 4
// String interpolation
string firstName = "Murphy";
int noOfPets = 2;
string info = $"Du heter {firstName} och har {noOfPets} husdjur.";
Console.WriteLine("\n" + info);
noOfPets = 4;
Console.WriteLine(info);
Console.WriteLine($"Antalet djur är nu: {noOfPets}");

// Övning 5
// Tuples
(string, int) infoTuple = (firstName, noOfPets);
Console.WriteLine($"\n{infoTuple}");
Console.WriteLine($"{infoTuple.Item2}");

// Övning 6
// Cast and convert
int intNo = 123;
float floatNo = intNo;
Console.WriteLine($"\n{floatNo}");
Console.WriteLine($"{floatNo:F1}"); // skriv ut med en decimal

double doubleNo = 123.123;
int intNo2 = (int)doubleNo;
Console.WriteLine($"\n{intNo2}");

Console.WriteLine($"\n{Convert.ToString(doubleNo)}");

string hi = "Hej";
try
{
    Console.WriteLine($"\n{Convert.ToInt32(hi)}");
}
catch (Exception error)
{
    Console.WriteLine($"\nDet gick inte att konvertera {hi} med klassen Convert och ToInt32.");
    Console.WriteLine(error.Message);
}

int number;
bool success = int.TryParse(hi, out number);
Console.WriteLine($"\n{success} och numret blev {number}");

string strNo = "123";
bool success2 = int.TryParse(strNo, out number);
Console.WriteLine($"\n{success2} och numret blev {number}");
